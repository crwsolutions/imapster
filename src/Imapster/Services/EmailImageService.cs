using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Imapster.Diagnostics;
using MimeKit;

namespace Imapster.Services;

/// <summary>
/// Provides inline (cid-embedded) images for the HTML body of an email.
/// Images are fetched on demand from IMAP and cached in an in-memory LRU.
/// </summary>
public interface IEmailImageService
{
    /// <summary>
    /// Returns the inline images of the given email, keyed by lowercased content-id.
    /// </summary>
    Task<IReadOnlyDictionary<string, byte[]>> GetInlineImagesAsync(int accountId, string folderId, uint emailId);

    /// <summary>
    /// Invalidates the cache entry for the given email (after a re-fetch).
    /// </summary>
    void Invalidate(int accountId, string folderId, uint emailId);

    /// <summary>
    /// Clears the entire cache (on disconnect).
    /// </summary>
    void Clear();
}

/// <summary>
/// Implementation of <see cref="IEmailImageService"/> with an LRU cache.
/// </summary>
public class EmailImageService : IEmailImageService
{
    private readonly IImapSyncService _imapSyncService;
    private readonly ILogger<EmailImageService> _logger;

    // LRU cache: keyed by (accountId, folderId, emailId)
    private sealed class CacheKey
    {
        public int AccountId { get; }
        public string FolderId { get; }
        public uint EmailId { get; }

        public CacheKey(int accountId, string folderId, uint emailId)
        {
            AccountId = accountId;
            FolderId = folderId;
            EmailId = emailId;
        }

        public override bool Equals(object? obj) =>
            obj is CacheKey other &&
            AccountId == other.AccountId &&
            FolderId == other.FolderId &&
            EmailId == other.EmailId;

        public override int GetHashCode() => HashCode.Combine(AccountId, FolderId, EmailId);
    }

    private sealed class CacheEntry
    {
        public IReadOnlyDictionary<string, byte[]> Images { get; }
        public long LastAccess { get; set; }

        public CacheEntry(IReadOnlyDictionary<string, byte[]> images)
        {
            Images = images;
            LastAccess = Environment.TickCount64;
        }
    }

    private const int MaxCachedMessages = 16;
    private const long MaxTotalBytes = 32 * 1024 * 1024; // ~32 MB

    private readonly Dictionary<CacheKey, CacheEntry> _cache = new();
    private long _totalBytes;

    public EmailImageService(IImapSyncService imapSyncService, ILogger<EmailImageService> logger)
    {
        _imapSyncService = imapSyncService;
        _logger = logger;
    }

    public async Task<IReadOnlyDictionary<string, byte[]>> GetInlineImagesAsync(int accountId, string folderId, uint emailId)
    {
        var key = new CacheKey(accountId, folderId, emailId);
        var entry = _cache.TryGetValue(key, out var existing) ? existing : null;

        if (entry is not null)
        {
            // Touch the cache entry to keep it fresh in the LRU
            entry.LastAccess = Environment.TickCount64;
            return entry.Images;
        }

        // Cache miss: fetch the message and extract inline images
        var sw = Stopwatch.StartNew();
        var message = await _imapSyncService.GetMessageAsync(accountId, folderId, emailId);
        var images = ExtractInlineImages(message);
        sw.Stop();

        LoadTrace.Log($"inline images: fetched {images.Count:N0} images from IMAP ({sw.ElapsedMilliseconds} ms, {TotalBytes(images)} bytes)");
        _logger.LogDebug("Fetched {Count} inline images for email {EmailId} in {Ms} ms", images.Count, emailId, sw.ElapsedMilliseconds);

        // Evict if needed
        EvictIfNeeded();

        // Add to cache
        _cache[key] = new CacheEntry(images);
        _totalBytes += TotalBytes(images);

        return images;
    }

    public void Invalidate(int accountId, string folderId, uint emailId)
    {
        var key = new CacheKey(accountId, folderId, emailId);
        if (_cache.Remove(key, out var entry))
        {
            _totalBytes -= TotalBytes(entry.Images);
            _logger.LogDebug("Invalidated inline images cache for email {EmailId}", emailId);
        }
    }

    public void Clear()
    {
        _cache.Clear();
        _totalBytes = 0;
        _logger.LogDebug("Cleared inline images cache");
    }

    /// <summary>
    /// Walks the MIME tree of the message and collects image parts that have a ContentId.
    /// Parts without a ContentId are plain attachments and are ignored.
    /// </summary>
    private static IReadOnlyDictionary<string, byte[]> ExtractInlineImages(MimeMessage message)
    {
        var images = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

        // The message body is a MimeEntity (MimePart or Multipart); walk it recursively.
        // MimeMessage itself is not a MimeEntity, so we start from its Body.
        if (message.Body is MimeEntity body)
        {
            WalkMimeTree(body, images);
        }

        return images;
    }

    private static void WalkMimeTree(MimeEntity entity, Dictionary<string, byte[]> images)
    {
        if (entity is MimePart mimePart)
        {
            var contentId = mimePart.ContentId;
            if (!string.IsNullOrWhiteSpace(contentId))
            {
                // MimeType is the full "type/subtype" (e.g. "image/jpeg"); MediaType alone is
                // only "image", so a StartsWith("image/") check on it would never match.
                var mimeType = mimePart.ContentType?.MimeType ?? string.Empty;
                if (mimeType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                {
                    var key = contentId.Trim().Trim('<', '>').Trim().ToLowerInvariant();
                    if (!string.IsNullOrEmpty(key) && mimePart.Content is not null)
                    {
                        try
                        {
                            using var stream = mimePart.Content.Open();
                            using var ms = new MemoryStream();
                            stream.CopyTo(ms);
                            images[key] = ms.ToArray();
                        }
                        catch (Exception)
                        {
                            // Skip parts that fail to read
                        }
                    }
                }
            }
        }

        // Recurse into multipart children
        if (entity is Multipart multipart)
        {
            foreach (var child in multipart)
            {
                WalkMimeTree(child, images);
            }
        }
    }

    private void EvictIfNeeded()
    {
        // Evict while over the message count or byte limit
        while (_cache.Count > MaxCachedMessages || _totalBytes > MaxTotalBytes)
        {
            if (_cache.Count == 0) break;

            // Find the entry with the oldest LastAccess
            CacheKey? evictKey = null;
            long oldest = long.MaxValue;
            foreach (var (key, entry) in _cache)
            {
                if (entry.LastAccess < oldest)
                {
                    oldest = entry.LastAccess;
                    evictKey = key;
                }
            }

            if (evictKey is null) break;

            if (_cache.Remove(evictKey, out var evicted))
            {
                _totalBytes -= TotalBytes(evicted.Images);
            }
        }
    }

    private static long TotalBytes(IReadOnlyDictionary<string, byte[]> images)
    {
        long total = 0;
        foreach (var bytes in images.Values)
            total += bytes.Length;
        return total;
    }
}
