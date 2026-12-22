using CommunityToolkit.Maui.Extensions;
using Imapster.ContentViews;
using Imapster.Extensions;
using Imapster.Popups;
using Imapster.Repositories;
using Imapster.Services;
using MailKit;
using MimeKit;
using System.Diagnostics;
using Imapster.Diagnostics;
using System.Text.RegularExpressions;

namespace Imapster.ViewModels;

[DebuggerDisplay("Email: From = {From}, Date = {Date} '{Subject}'")]
public partial class EmailViewModel : ObservableObject, IDataGridItem, IEquatable<EmailViewModel>
{
    private IAttachmentService? _attachmentService;
    private IImapSyncService? _imapSyncService;
    private IAccountRepository? _accountRepository;
    private EmailAiService? _emailAiService;
    private IEmailRepository? _emailRepository;
    private IEmailImageService? _emailImageService;

    private CancellationTokenSource? _cancellationTokenSource;
    private CancellationTokenSource? _imageLoadCts;

    /// <summary>
    /// Provides image bytes for the viewer's image provider.
    /// Returns null when the image is not available (remote source, unknown cid, etc.).
    /// </summary>
    public Func<string, byte[]?> InlineImageProvider { get; set; } = _ => null;

    /// <summary>
    /// Raised when inline images have been loaded and the viewer should refresh.
    /// </summary>
    public event Action? ImagesLoaded;

    /// <summary>
    /// Loads inline images for this email from IMAP. Fire-and-forget; the body
    /// renders immediately with placeholders and images appear when the load completes.
    /// When not connected, the load is skipped silently.
    /// </summary>
    public async Task LoadImagesAsync(CancellationToken cancellationToken = default)
    {
        _imageLoadCts?.Cancel();
        _imageLoadCts?.Dispose();
        _imageLoadCts = new CancellationTokenSource();
        var token = _imageLoadCts.Token;

        try
        {
            _imapSyncService ??= App.Services.GetRequiredService<IImapSyncService>();
            if (!_imapSyncService.IsConnected())
                return; // Not connected: skip silently, placeholders stay

            _emailImageService ??= App.Services.GetRequiredService<IEmailImageService>();

            var sw = Stopwatch.StartNew();
            var images = await _emailImageService.GetInlineImagesAsync(AccountId, FolderId, Id);
            sw.Stop();

            LoadTrace.Log($"inline images loaded: {images.Count:N0} images ({sw.ElapsedMilliseconds} ms)");

            // Replace the provider with one that knows the loaded images
            var imageDict = images;
            InlineImageProvider = id => imageDict.TryGetValue(id, out var bytes) ? bytes : null;

            // Notify the viewer to refresh
            ImagesLoaded?.Invoke();
        }
        catch (OperationCanceledException)
        {
            // Cancelled by a newer selection — ignore
        }
        catch (Exception)
        {
            // Silently skip: the body stays with placeholders
        }
        finally
        {
            if (!token.IsCancellationRequested)
            {
                _imageLoadCts?.Dispose();
                _imageLoadCts = null;
            }
        }
    }

    /// <summary>
    /// Cancels any in-flight image load.
    /// </summary>
    public void CancelImageLoad()
    {
        _imageLoadCts?.Cancel();
        _imageLoadCts?.Dispose();
        _imageLoadCts = null;
    }

    /// <summary>
    /// Invalidates the image cache for this email and reloads.
    /// Called from ReFetchEmailAsync.
    /// </summary>
    public void InvalidateImages()
    {
        _emailImageService?.Invalidate(AccountId, FolderId, Id);
        InlineImageProvider = _ => null;
        ImagesLoaded?.Invoke();
    }

    [GeneratedRegex("<[^>]+>", RegexOptions.IgnoreCase)]
    private static partial Regex HtmlRegEx { get; }

    [GeneratedRegex(@"^""?(?<display>[^""<]+)""?\s*<.*>$")]
    private static partial Regex EmailRegEx { get; }

    [GeneratedRegex(@";\s*d=([^;]+)", RegexOptions.IgnoreCase)]
    private static partial Regex DkimDomainRegex { get; }

    [GeneratedRegex(@"SPF_(?:PASS|FAIL|SOFTFAIL|NONE|NEUTRAL|TEMPERROR|PERMERROR)")]
    private static partial Regex SpfTokenRegex { get; }

    [GeneratedRegex(@"\[(?<ip>[\da-fA-F.:]+)\]")]
    private static partial Regex OriginIpRegex { get; }

    [GeneratedRegex(@"by\s+(?<host>\S+)")]
    private static partial Regex OriginHostRegex { get; }
    [ObservableProperty]

    public partial uint Id { get; set; } = default!;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FromDisplay))]
    public partial string From { get; set; } = default!;

    public string FromDisplay
    {
        get
        {
            if (string.IsNullOrWhiteSpace(From))
            {
                return From ?? string.Empty;
            }

            var match = EmailRegEx.Match(From);
            return match.Success && !string.IsNullOrWhiteSpace(match.Groups["display"].Value)
                ? match.Groups["display"].Value.Trim()
                : From!;
        }
    }

    [ObservableProperty]
    public partial string To { get; set; } = default!;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCc))]
    public partial string? Cc { get; set; }

    public bool HasCc => !string.IsNullOrWhiteSpace(Cc);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasBcc))]
    public partial string? Bcc { get; set; }

    public bool HasBcc => !string.IsNullOrWhiteSpace(Bcc);

    // Sender-auth provenance (Return-Path, DKIM, SPF, originating hop). Persisted so it
    // survives offline; parsed from the MIME headers in FromMessage.
    [ObservableProperty]
    public partial string? ReturnPath { get; set; }

    [ObservableProperty]
    public partial string? MessageId { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasEnvelopeTo))]
    public partial string? EnvelopeTo { get; set; }

    public bool HasEnvelopeTo => !string.IsNullOrWhiteSpace(EnvelopeTo);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDeliveredTo))]
    public partial string? DeliveredTo { get; set; }

    public bool HasDeliveredTo => !string.IsNullOrWhiteSpace(DeliveredTo);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDkim))]
    public partial string? DkimDomain { get; set; }

    public bool HasDkim => !string.IsNullOrWhiteSpace(DkimDomain);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSpf))]
    public partial string? SpfResult { get; set; }

    public bool HasSpf => !string.IsNullOrWhiteSpace(SpfResult);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasOrigin))]
    [NotifyPropertyChangedFor(nameof(OriginDisplay))]
    public partial string? OriginIp { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasOrigin))]
    [NotifyPropertyChangedFor(nameof(OriginDisplay))]
    public partial string? OriginHost { get; set; }

    public bool HasOrigin => !string.IsNullOrWhiteSpace(OriginIp) || !string.IsNullOrWhiteSpace(OriginHost);

    public string OriginDisplay => HasOrigin ? $"{OriginHost} [{OriginIp}]" : string.Empty;

    [ObservableProperty]
    public partial DateTime Date { get; set; } = default!;

    [ObservableProperty]
    public partial string Subject { get; set; } = default!;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BodyHtml))]
    public partial string Body { get; set; } = default!;

    public string BodyHtml => HtmlRegEx.IsMatch(Body) ?  Body.Trim() : $"<html><pre>{Body.Trim()}</pre></html>";

    [ObservableProperty]
    public partial bool IsRead { get; set; } = default!;

    [ObservableProperty]
    public partial string FolderId { get; set; } = default!;

    [ObservableProperty]
    public partial int AccountId { get; set; }

    [ObservableProperty]
    public partial long? Size { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasAttachments))]
    [NotifyPropertyChangedFor(nameof(AttachmentList))]
    [NotifyPropertyChangedFor(nameof(CanArchiveAll))]
    public partial string? Attachments { get; set; }

    public bool HasAttachments => !string.IsNullOrWhiteSpace(Attachments);

    public ObservableCollection<AttachmentViewModel> AttachmentList =>
        string.IsNullOrWhiteSpace(Attachments)
            ? []
            : new ObservableCollection<AttachmentViewModel>(
                Attachments
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(a => new AttachmentViewModel { FileName = a.Trim() })
            );

    // AI Properties
    [ObservableProperty]
    public partial string? AiSummary { get; set; }

    [ObservableProperty]
    public partial string? AiCategory { get; set; }

    [ObservableProperty]
    public partial bool AiDelete { get; set; }

    [ObservableProperty]
    public partial string? AiDeleteMotivation { get; set; }

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    public string FormattedSize => Size is null ? "-" : Size.Value.FormatSize();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanArchiveAll))]
    public partial bool CanArchive { get; set; }

    public bool CanArchiveAll => CanArchive && HasAttachments;

    private static string? GetHeaderValue(MimeMessage message, string field) =>
        message.Headers.FirstOrDefault(h => string.Equals(h.Field, field, StringComparison.OrdinalIgnoreCase))?.Value;

    private static List<string> GetHeaderValues(MimeMessage message, string field) =>
        [.. message.Headers.Where(h => string.Equals(h.Field, field, StringComparison.OrdinalIgnoreCase)).Select(h => h.Value)];

    private static string? ParseSpfResult(MimeMessage message)
    {
        var receivedSpf = GetHeaderValue(message, "Received-SPF");
        if (!string.IsNullOrWhiteSpace(receivedSpf))
            return receivedSpf;

        var spamStatus = GetHeaderValue(message, "X-Spam-Status");
        if (string.IsNullOrWhiteSpace(spamStatus))
            return null;

        var m = SpfTokenRegex.Match(spamStatus);
        return m.Success ? m.Value : null;
    }

    private static (string? ip, string? host) ParseOriginHop(MimeMessage message)
    {
        var received = GetHeaderValues(message, "Received");
        if (received.Count == 0)
            return (null, null);

        // Received headers are newest-first; the last one is the originating hop.
        var origin = received[^1];
        var ip = OriginIpRegex.Match(origin);
        var host = OriginHostRegex.Match(origin);
        return (ip.Success ? ip.Groups["ip"].Value : null, host.Success ? host.Groups["host"].Value : null);
    }

    public static EmailViewModel FromMessage(MimeMessage message, UniqueId id, string folderId, int accountId, long? size, MessageFlags? flags)
    {
        var attachments = message.Attachments
            .OfType<MimeEntity>()
            .Select(a => 
            {
                // Try ContentDisposition.FileName first, fall back to ContentType.Name
                var fileName = a.ContentDisposition?.FileName ?? a.ContentType?.Name;
                return fileName;
            })
            .Where(a => !string.IsNullOrWhiteSpace(a))
            .ToList();
        var attachmentsString = attachments.Count > 0
            ? string.Join(",", attachments)
            : null;

        var (originIp, originHost) = ParseOriginHop(message);
        var dkimMatch = DkimDomainRegex.Match(GetHeaderValue(message, "DKIM-Signature") ?? string.Empty);

        return new EmailViewModel
        {
            Id = id.Id,
            From = message.From.ToString(),
            To = message.To.ToString(),
            Cc = message.Cc.ToString(),
            Bcc = message.Bcc.ToString(),
            ReturnPath = GetHeaderValue(message, "Return-Path"),
            MessageId = message.MessageId,
            EnvelopeTo = GetHeaderValue(message, "Envelope-to"),
            DeliveredTo = GetHeaderValue(message, "Delivered-To"),
            DkimDomain = dkimMatch.Success ? dkimMatch.Groups[1].Value.Trim() : null,
            SpfResult = ParseSpfResult(message),
            OriginIp = originIp,
            OriginHost = originHost,
            Date = message.Date.DateTime,
            Subject = message.Subject ?? "-",
            Body = message.HtmlBody?.Trim() ?? message.TextBody?.Trim() ?? "",
            IsRead = flags?.HasFlag(MessageFlags.Seen) is true,
            FolderId = folderId,
            AccountId = accountId,
            Size = size,
            Attachments = attachmentsString
        };
    }

    public object? GetValue(string key) => key switch
    {
        nameof(FromDisplay) => FromDisplay,
        nameof(From) => From,
        nameof(To) => To,
        nameof(Cc) => Cc,
        nameof(Bcc) => Bcc,
        nameof(ReturnPath) => ReturnPath,
        nameof(MessageId) => MessageId,
        nameof(EnvelopeTo) => EnvelopeTo,
        nameof(DeliveredTo) => DeliveredTo,
        nameof(DkimDomain) => DkimDomain,
        nameof(SpfResult) => SpfResult,
        nameof(OriginIp) => OriginIp,
        nameof(OriginHost) => OriginHost,
        nameof(AiDelete) => AiDelete,
        nameof(Id) => Id,
        nameof(Date) => Date,
        nameof(Subject) => Subject,
        nameof(Body) => Body,
        nameof(IsRead) => IsRead,
        nameof(FolderId) => FolderId,
        nameof(AccountId) => AccountId,
        nameof(AiSummary) => AiSummary,
        nameof(Size) => Size,
        nameof(Attachments) => Attachments,
        nameof(AiCategory) => AiCategory,
        nameof(AiDeleteMotivation) => AiDeleteMotivation,
        _ => null,
    };

    override public int GetHashCode() => HashCode.Combine(Id, FolderId, AccountId);

    override public bool Equals(object? obj)
    {
        if (obj is EmailViewModel other)
        {
            return Equals(other);
        }
        return base.Equals(obj);
    }

    public bool Equals(EmailViewModel? other) =>
        other is not null &&
        Id == other.Id &&
        FolderId == other.FolderId &&
        AccountId == other.AccountId;

    /// <summary>
    /// Recomputes <see cref="CanArchive"/> from the account settings and IMAP connection
    /// state. Fire-and-forget when called from a synchronous context (e.g. a property
    /// change handler on the UI thread); the old code used <c>.Result</c> which deadlocked
    /// the UI thread whenever the SQLite query did not complete synchronously.
    /// </summary>
    internal async Task UpdateCanArchiveAsync()
    {
        _accountRepository ??= App.Services.GetRequiredService<IAccountRepository>();
        _imapSyncService ??= App.Services.GetRequiredService<IImapSyncService>();

        var account = await _accountRepository.GetAccountByIdAsync(AccountId);
        var hasPath = !string.IsNullOrWhiteSpace(account?.AttachmentArchivePath);
        var isConnected = _imapSyncService.IsConnected();
        CanArchive = hasPath && isConnected;
    }

    [RelayCommand]
    private async Task ArchiveAttachmentAsync(AttachmentViewModel attachment)
    {
        try
        {
            _attachmentService ??= App.Services.GetRequiredService<IAttachmentService>();
            var result = await _attachmentService.ArchiveAttachmentAsync(
                AccountId,
                FolderId,
                Id,
                attachment.FileName);

            var openDocument = await Application.Current!.Windows[0]!.Page!.DisplayAlertAsync(
                "Success",
                $"Attachment archived to: {result}. Do you want to open the document?",
                "Yes",
                "No");

            if (openDocument)
            {
                Process.Start(new ProcessStartInfo(result) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            await Application.Current!.Windows[0]!.Page!.DisplayAlertAsync(
                "Error",
                $"Failed to archive attachment: {ex.Message}",
                "OK");
        }
    }

    [RelayCommand]
    private async Task ArchiveAllAttachmentsAsync()
    {
        if (!CanArchiveAll)
        {
            return;
        }

        var main = App.Services.GetRequiredService<MainViewModel>();

        try
        {
            _attachmentService ??= App.Services.GetRequiredService<IAttachmentService>();
            main.IsBusy = true;
            main.StatusText = "Archiving attachments...";

            var result = await _attachmentService.ArchiveAllAttachmentsAsync(AccountId, FolderId, Id);

            main.StatusText = result.FailedNames.Count == 0
                ? $"Exported {result.ArchivedCount} of {result.TotalCount} attachments to {result.ArchivePath}"
                : $"Exported {result.ArchivedCount} of {result.TotalCount} attachments to {result.ArchivePath}. Failed: {string.Join(", ", result.FailedNames)}";
        }
        catch (Exception ex)
        {
            main.StatusText = $"Failed to archive attachments: {ex.Message}";
        }
        finally
        {
            main.IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RedoAiClassificationAsync()
    {
        // Cancel any ongoing classification first
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();

        var main = App.Services.GetRequiredService<MainViewModel>();

        main.StatusText = "Running AI classification...";
        main.IsBusy = true;

        _emailAiService ??= App.Services.GetRequiredService<EmailAiService>();
        _emailRepository ??= App.Services.GetRequiredService<IEmailRepository>();

        _cancellationTokenSource = new CancellationTokenSource();

        // Show cancel popup (fire-and-forget: stays open while the work runs,
        // and is closed via Shell.Current.ClosePopupAsync() below).
        var popupService = App.Services.GetRequiredService<IPopupService>();
        popupService.ShowPopup<CancelAiViewModel>(
            Shell.Current,
            options: new PopupOptions { CanBeDismissedByTappingOutsideOfPopup = false },
            shellParameters: new Dictionary<string, object> { { "cts", _cancellationTokenSource } });

        try
        {
            var classification = await _emailAiService.ClassifyEmailAsync(this, _cancellationTokenSource.Token);
            AiSummary = classification.Summary;
            AiCategory = classification.Category;
            AiDelete = classification.Delete;
            AiDeleteMotivation = classification.Reason;
            await _emailRepository.UpdateEmailAsync(this);
            main.StatusText = "AI classification completed";
        }
        catch (OperationCanceledException)
        {
            main.StatusText = "AI classification cancelled";
        }
        catch (Exception exception)
        {
            // Set error state and save the email
            AiCategory = "Error";
            AiSummary = exception.Message;
            await _emailRepository.UpdateEmailAsync(this);
            main.StatusText = $"AI classification failed: {exception.Message}";
        }
        finally
        {
            main.IsBusy = false;
            await Shell.Current.ClosePopupAsync();
        }
    }

    [RelayCommand]
    private void CancelAiClassification()
    {
        _cancellationTokenSource?.Cancel();
        var main = App.Services.GetRequiredService<MainViewModel>();
        main.StatusText = "AI classification cancelled";
    }

    [RelayCommand]
    private async Task OpenAttachmentAsync(AttachmentViewModel attachment)
    {
        try
        {
            _attachmentService ??= App.Services.GetRequiredService<IAttachmentService>();
            var tempPath = await _attachmentService.OpenAttachmentAsync(
                AccountId,
                FolderId,
                Id,
                attachment.FileName);

            Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            await Application.Current!.Windows[0]!.Page!.DisplayAlertAsync(
                "Error",
                $"Failed to open attachment: {ex.Message}",
                "OK");
        }
    }

    [RelayCommand]
    private async Task CopyAddressAsync(string address)
    {
        var text = address switch
        {
            "To" => To,
            "Cc" => Cc,
            "Bcc" => Bcc,
            _ => From,
        };
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        await Clipboard.SetTextAsync(text);
    }

    /// <summary>
    /// Copies the raw body to the clipboard — exactly what the RAW view shows
    /// (RawContentGrid is populated from Body).
    /// </summary>
    [RelayCommand]
    private async Task CopyRawBodyAsync()
    {
        if (string.IsNullOrWhiteSpace(Body))
        {
            return;
        }

        await Clipboard.SetTextAsync(Body);
    }

    [RelayCommand]
    private async Task ReFetchEmailAsync()
    {
        var main = App.Services.GetRequiredService<MainViewModel>();

        try
        {
            main.StatusText = "Re-fetching email...";
            main.IsBusy = true;

            _imapSyncService ??= App.Services.GetRequiredService<IImapSyncService>();
            _emailRepository ??= App.Services.GetRequiredService<IEmailRepository>();

            if (!_imapSyncService.IsConnected())
            {
                main.StatusText = "Not connected to IMAP server";
                return;
            }

            var message = await _imapSyncService.GetMessageAsync(AccountId, FolderId, Id);
            LoadTrace.Log($"re-fetch uid {Id}: To='{message.To}' Cc='{message.Cc}' Bcc='{message.Bcc}'");

            var newEmail = FromMessage(
                message,
                new UniqueId(Id),
                FolderId,
                AccountId,
                Size,
                null);

            From = newEmail.From;
            To = newEmail.To;
            Cc = newEmail.Cc;
            Bcc = newEmail.Bcc;
            ReturnPath = newEmail.ReturnPath;
            MessageId = newEmail.MessageId;
            EnvelopeTo = newEmail.EnvelopeTo;
            DeliveredTo = newEmail.DeliveredTo;
            DkimDomain = newEmail.DkimDomain;
            SpfResult = newEmail.SpfResult;
            OriginIp = newEmail.OriginIp;
            OriginHost = newEmail.OriginHost;
            Date = newEmail.Date;
            Subject = newEmail.Subject;
            Body = newEmail.Body;
            IsRead = newEmail.IsRead;
            Size = newEmail.Size;
            Attachments = newEmail.Attachments;
            AiSummary = newEmail.AiSummary;
            AiCategory = newEmail.AiCategory;
            AiDelete = newEmail.AiDelete;
            AiDeleteMotivation = newEmail.AiDeleteMotivation;
            main.StatusText = "Email re-fetched successfully";

            // Invalidate the inline image cache so the viewer re-fetches on next load
            InvalidateImages();

            await _emailRepository.UpdateEmailAsync(this);
        }
        catch (Exception ex)
        {
            main.StatusText = $"Failed to re-fetch email: {ex.Message}";
        }
        finally
        {
            main.IsBusy = false;
        }
    }
}
