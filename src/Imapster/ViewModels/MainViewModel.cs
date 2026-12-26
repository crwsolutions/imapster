using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Storage;
using Microsoft.Maui.Storage;
using System.Diagnostics;
using System.Text.Json;
using Imapster.Diagnostics;
using Imapster.Extensions;
using Imapster.Models;
using Imapster.Popups;
using Imapster.Repositories;
using Imapster.Services;

namespace Imapster.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    private readonly IImapSyncService _imapSyncService;
    private readonly IFolderRepository _folderRepository;
    private readonly IEmailRepository _emailRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly EmailAiService _emailAiService;
    private readonly IPromptRepository _promptRepository;
    private readonly IPopupService _popupService;
    private readonly IFolderPicker _folderPicker;
    private readonly IEmailImageService _emailImageService;

    [ObservableProperty]
    public partial string StatusText { get; set; } = "Not connected";

    [ObservableProperty]
    public partial string SearchText { get; set; } = string.Empty;

    partial void OnSearchTextChanged(string value) => ApplyFilters();

    // Filter state backing the chips and the filter popup
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CategoryChipText))]
    public partial string? FilterCategory { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FromChipText))]
    public partial string? FilterFrom { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DateChipText))]
    public partial EmailDateFilter FilterDate { get; set; } = EmailDateFilter.AnyTime;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AttachmentsChipText))]
    public partial EmailAttachmentFilter FilterAttachments { get; set; } = EmailAttachmentFilter.Any;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DeleteChipText))]
    public partial EmailDeleteFilter FilterDelete { get; set; } = EmailDeleteFilter.Any;

    // Sort state backing the sort popup
    [ObservableProperty]
    public partial EmailSortField SortField { get; set; } = EmailSortField.Date;

    [ObservableProperty]
    public partial bool SortDescending { get; set; } = true;

    public string CategoryChipText => string.IsNullOrWhiteSpace(FilterCategory) ? "Category: All" : $"Category: {FilterCategory}";
    public string FromChipText => string.IsNullOrWhiteSpace(FilterFrom) ? "From: Anyone" : $"From: {FilterFrom}";
    public string DateChipText => FilterDate switch
    {
        EmailDateFilter.Today => "Date: Today",
        EmailDateFilter.ThisWeek => "Date: This week",
        EmailDateFilter.ThisMonth => "Date: This month",
        _ => "Date: Any time",
    };
    public string AttachmentsChipText => FilterAttachments switch
    {
        EmailAttachmentFilter.WithAttachments => "Attachments: With",
        EmailAttachmentFilter.WithoutAttachments => "Attachments: Without",
        _ => "Attachments: Any",
    };
    public string DeleteChipText => FilterDelete switch
    {
        EmailDeleteFilter.SaveToDelete => "Delete: Save to delete",
        EmailDeleteFilter.DoNotDelete => "Delete: Do not delete",
        _ => "Delete: Any",
    };

    partial void OnFilterCategoryChanged(string? value) => ApplyFilters();
    partial void OnFilterFromChanged(string? value) => ApplyFilters();
    partial void OnFilterDateChanged(EmailDateFilter value) => ApplyFilters();
    partial void OnFilterAttachmentsChanged(EmailAttachmentFilter value) => ApplyFilters();
    partial void OnFilterDeleteChanged(EmailDeleteFilter value) => ApplyFilters();
    partial void OnSortFieldChanged(EmailSortField value) => ApplyFilters();
    partial void OnSortDescendingChanged(bool value) => ApplyFilters();

    [ObservableProperty]
    public partial FolderViewModel? SelectedFolder { get; set; }

    [ObservableProperty]
    public partial bool IsConnected { get; set; } = false;

    [ObservableProperty]
    public partial int RowCount { get; set; } = 0;

    private bool _isLoading = true;
    private CancellationTokenSource? _aiCancellationTokenSource;

    partial void OnSelectedFolderChanged(FolderViewModel? value)
    {
        if (value is null || _isLoading) return;

        // Reset selected email when folder changes
        SelectedEmail = null;
        UpdateSelectionStatus();

        _ = LoadEmailsForFolderAsync(value.Id);
    }

    [ObservableProperty]
    public partial ImapAccountViewModel? SelectedAccount { get; set; }

    partial void OnSelectedAccountChanged(ImapAccountViewModel? value)
    {
        if (value is null) return;

        // Restore persisted sort/filter before the loading guard: the initial account
        // selection happens while _isLoading is true, but the options still apply.
        RestoreListOptions(value.Id);

        // When account changes, reload folders and emails for that account
        if (_isLoading) return;

        SelectedAccount = value;
        SelectedFolder = null;
        Folders.Clear();
        _ = LoadFoldersAndEmailsFromLocaAsync();
    }

    public ObservableCollection<ImapAccountViewModel> Accounts { get; } = [];

    public ObservableCollection<FolderViewModel> Folders { get; } = [];

    private System.Collections.Specialized.NotifyCollectionChangedEventHandler? _emailsChangedHandler;

    [ObservableProperty]
    public partial ObservableCollection<EmailViewModel>? Emails { get; set; } = [];

    partial void OnEmailsChanged(ObservableCollection<EmailViewModel>? oldValue, ObservableCollection<EmailViewModel>? newValue)
    {
        if (_emailsChangedHandler is not null && oldValue is not null)
        {
            oldValue.CollectionChanged -= _emailsChangedHandler;
        }

        if (newValue is not null)
        {
            _emailsChangedHandler = (_, _) => ApplyFilters();
            newValue.CollectionChanged += _emailsChangedHandler;
        }

        ApplyFilters();
    }

    [ObservableProperty]
    public partial ObservableCollection<EmailViewModel> FilteredEmails { get; set; } = [];

    [ObservableProperty]
    public partial EmailViewModel? SelectedEmail { get; set; }

    public MainViewModel(IImapSyncService imapSyncService,
                          IFolderRepository folderRepository,
                          IEmailRepository emailRepository,
                          IAccountRepository accountRepository,
                          EmailAiService emailAiService,
                          IPromptRepository promptRepository,
                          IPopupService popupService,
                          IFolderPicker folderPicker,
                          IEmailImageService emailImageService)
    {
        _imapSyncService = imapSyncService;
        _folderRepository = folderRepository;
        _emailRepository = emailRepository;
        _accountRepository = accountRepository;
        _emailAiService = emailAiService;
        _promptRepository = promptRepository;
        _popupService = popupService;
        _folderPicker = folderPicker;
        _emailImageService = emailImageService;

        // Legacy cleanup: the removed DataGridView used to persist its column state here.
        Preferences.Remove("DefaultDataGrid");

        Title = "IMAP Client";
    }

    private void ApplyFilters()
    {
        var source = Emails ?? [];
        IEnumerable<EmailViewModel> query = source;

        var search = SearchText?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(e =>
                (e.FromDisplay?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.To?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.Subject?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (!string.IsNullOrWhiteSpace(FilterCategory))
        {
            query = query.Where(e => string.Equals(e.AiCategory, FilterCategory, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(FilterFrom))
        {
            query = query.Where(e =>
                (e.FromDisplay?.Contains(FilterFrom, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.From?.Contains(FilterFrom, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        var today = DateTime.Today;
        query = FilterDate switch
        {
            EmailDateFilter.Today => query.Where(e => e.Date.Date == today),
            EmailDateFilter.ThisWeek => query.Where(e => e.Date >= today.AddDays(-(int)today.DayOfWeek + 1)),
            EmailDateFilter.ThisMonth => query.Where(e => e.Date >= new DateTime(today.Year, today.Month, 1)),
            _ => query,
        };

        query = FilterAttachments switch
        {
            EmailAttachmentFilter.WithAttachments => query.Where(e => e.HasAttachments),
            EmailAttachmentFilter.WithoutAttachments => query.Where(e => !e.HasAttachments),
            _ => query,
        };

        query = FilterDelete switch
        {
            EmailDeleteFilter.SaveToDelete => query.Where(e => e.AiDelete),
            EmailDeleteFilter.DoNotDelete => query.Where(e => !e.AiDelete),
            _ => query,
        };

        IComparer<EmailViewModel> comparer = SortField switch
        {
            EmailSortField.From => Comparer<EmailViewModel>.Create((a, b) =>
                string.Compare(a.FromDisplay, b.FromDisplay, StringComparison.OrdinalIgnoreCase)),
            EmailSortField.To => Comparer<EmailViewModel>.Create((a, b) =>
                string.Compare(a.To, b.To, StringComparison.OrdinalIgnoreCase)),
            EmailSortField.Subject => Comparer<EmailViewModel>.Create((a, b) =>
                string.Compare(a.Subject, b.Subject, StringComparison.OrdinalIgnoreCase)),
            EmailSortField.Size => Comparer<EmailViewModel>.Create((a, b) =>
                Nullable.Compare(a.Size, b.Size)),
            _ => Comparer<EmailViewModel>.Create((a, b) => a.Date.CompareTo(b.Date)),
        };

        var sorted = query.ToList();
        sorted.Sort(comparer);
        if (SortDescending)
        {
            sorted.Reverse();
        }

        // Reconcile FilteredEmails in place instead of replacing the instance: the
        // CollectionView only keeps its scroll offset (ItemsUpdatingScrollMode)
        // while the bound collection instance stays the same, so replacing it would
        // make the list jump to the top on every delete/move/filter change.
        var current = FilteredEmails;
        var targetIndex = new Dictionary<EmailViewModel, int>(ReferenceEqualityComparer.Instance);
        for (var i = 0; i < sorted.Count; i++)
        {
            targetIndex[sorted[i]] = i;
        }

        // Remove items that are no longer in the filtered list (back to front, so
        // indices of the remaining items stay valid).
        for (var i = current.Count - 1; i >= 0; i--)
        {
            if (!targetIndex.ContainsKey(current[i]))
            {
                current.RemoveAt(i);
            }
        }

        // Insert new items and move reordered ones into place. After the removals
        // above, current holds a subset of sorted in relative order, so walking
        // forward and aligning index by index converges.
        for (var i = 0; i < sorted.Count; i++)
        {
            var email = sorted[i];
            var index = current.IndexOf(email);
            if (index == -1)
            {
                current.Insert(i, email);
            }
            else if (index != i)
            {
                current.Move(index, i);
            }
        }

        RowCount = FilteredEmails.Count;
    }

    [RelayCommand]
    private async Task ShowFilterPopup()
    {
        var categories = (Emails ?? [])
            .Select(e => e.AiCategory)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();

        var current = new EmailFilterResult(FilterCategory, FilterFrom, FilterDate, FilterAttachments, FilterDelete);
        var result = await _popupService.ShowPopupAsync<EmailFilterPopupViewModel>(
            Shell.Current,
            options: null,
            shellParameters: new Dictionary<string, object>
            {
                { "categories", categories },
                { "current", current },
            });

        if (result is IPopupResult<EmailFilterResult> { Result: { } filter })
        {
            FilterCategory = filter.Category;
            FilterFrom = filter.From;
            FilterDate = filter.Date;
            FilterAttachments = filter.Attachments;
            FilterDelete = filter.Delete;
            SaveListOptions();
        }
    }

    [RelayCommand]
    private async Task ShowSortPopup()
    {
        var current = new EmailSortResult(SortField, SortDescending);
        var result = await _popupService.ShowPopupAsync<EmailSortPopupViewModel>(
            Shell.Current,
            options: null,
            shellParameters: new Dictionary<string, object> { { "current", current } });

        if (result is IPopupResult<EmailSortResult> { Result: { } sort })
        {
            SortField = sort.Field;
            SortDescending = sort.Descending;
            SaveListOptions();
        }
    }

    // Persisted per account so sort/filter survive an app restart (Preferences JSON).
    private static string ListOptionsKey(int accountId) => $"EmailListOptions.{accountId}";

    private sealed record PersistedListOptions(EmailSortResult Sort, EmailFilterResult Filter);

    private void SaveListOptions()
    {
        if (SelectedAccount is null)
        {
            return;
        }

        var state = new PersistedListOptions(
            new EmailSortResult(SortField, SortDescending),
            new EmailFilterResult(FilterCategory, FilterFrom, FilterDate, FilterAttachments, FilterDelete));
        Preferences.Set(ListOptionsKey(SelectedAccount.Id), JsonSerializer.Serialize(state));
    }

    private void RestoreListOptions(int accountId)
    {
        var json = Preferences.Get(ListOptionsKey(accountId), string.Empty);
        if (string.IsNullOrEmpty(json))
        {
            return;
        }

        try
        {
            var state = JsonSerializer.Deserialize<PersistedListOptions>(json);
            if (state is null)
            {
                return;
            }

            SortField = state.Sort.Field;
            SortDescending = state.Sort.Descending;
            FilterCategory = state.Filter.Category;
            FilterFrom = state.Filter.From;
            FilterDate = state.Filter.Date;
            FilterAttachments = state.Filter.Attachments;
            FilterDelete = state.Filter.Delete;
        }
        catch (JsonException)
        {
            // Corrupt stored options: fall back to defaults
        }
    }

    [RelayCommand]
    private void SelectAll()
    {
        foreach (var email in FilteredEmails)
        {
            email.IsSelected = true;
        }

        UpdateSelectionStatus();
    }

    [RelayCommand]
    private void ClearSelection()
    {
        foreach (var email in FilteredEmails)
        {
            email.IsSelected = false;
        }

        UpdateSelectionStatus();
    }

    public void UpdateSelectionStatus()
    {
        var count = FilteredEmails?.Count(item => item.IsSelected) ?? 0;
        StatusText = count == 0
            ? "Ready"
            : $"{count} {(count == 1 ? "message" : "messages")} selected";
    }

    internal async Task LoadDataAsync()
    {
        try
        {
            _isLoading = true;
            IsBusy = true;

            // Load accounts
            var accounts = await _accountRepository.GetAllAccountsAsync();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }

            // If we have accounts, select the first one by default
            if (accounts.Count > 0)
            {
                SelectedAccount = accounts.First();
                await LoadFoldersAndEmailsFromLocaAsync();
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Error loading data: {ex.Message}";
        }
        finally
        {
            _isLoading = false;
            IsBusy = false;
        }
    }

    private async Task LoadFoldersAndEmailsFromLocaAsync()
    {
        try
        {
            IsBusy = true;

            if (SelectedAccount is null)
            {
                StatusText = "No account selected";
                return;
            }

            Emails = [];

            // Load folders for the selected account from local storage
            if (SelectedFolder is null)
            {
                await LoadFoldersFromLocalAsync();

                if (SelectedFolder is null)
                {
                    return;
                }
            }

            await LoadEmailsForFolderAsync(SelectedFolder.Id);
        }
        catch (Exception ex)
        {
            StatusText = $"Error loading data: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadFoldersFromLocalAsync()
    {
        if (SelectedAccount is null)
        {
            StatusText = "No account selected";
            return;
        }

        Folders.Clear();
        var folders = await _folderRepository.GetAllFoldersAsync(SelectedAccount.Id);

        // Build the folder hierarchy tree
        BuildFolderHierarchy(folders);

        if (Folders?.Count > 0)
        {
            // Only set default folder if none is selected or it's not in the list anymore
            if (SelectedFolder == null || !Folders.Any(f => f.Id == SelectedFolder.Id))
            {
                SelectedFolder = Folders.FirstOrDefault(f => string.Equals(f.Name, "inbox", StringComparison.OrdinalIgnoreCase)) ?? Folders.First();

                StatusText = $"Selected folder '{SelectedFolder.Name}'";
            }
        }
    }

    private void BuildFolderHierarchy(List<FolderViewModel> flatFolders)
    {
        Folders.Clear();
        var hierarchy = flatFolders.BuildHierarchy();

        foreach (var folder in hierarchy)
        {
            Folders.Add(folder);
        }
    }

    private async Task LoadEmailsForFolderAsync(string id)
    {
        if (SelectedAccount is null)
        {
            StatusText = "No account selected";
            return;
        }

        IsBusy = true;
        StatusText = $"Getting local emails of '{id}'";

        // Load emails from local storage in background thread
        var sw = Stopwatch.StartNew();
        var emails = await _emailRepository.GetEmailsByFolderIdAsync(SelectedAccount.Id, id);
        sw.Stop();
        LoadTrace.Log($"folder '{id}': local DB read {sw.ElapsedMilliseconds} ms ({emails.Count:N0} emails, " +
            $"{(emails.Count > 0 ? emails.Sum(e => e.Body?.Length ?? 0) / 1024.0 / 1024.0 : 0.0):N1} MB body text)");
        var uiEmails = new ObservableCollection<EmailViewModel>();
        foreach (var email in emails)
        {
            uiEmails.Add(email);
        }

        // Update UI on main thread
        //await MainThread.InvokeOnMainThreadAsync(() =>
        //{
            Emails = uiEmails;
        //});
        LoadTrace.Log($"folder '{id}': email list handed to UI");

        StatusText = $"Retrieved {emails.Count} emails";

        IsBusy = false;
    }

    [RelayCommand]
    private async Task AddAccount()
    {
        var result = await _popupService.ShowPopupAsync<AddAccountPopup, bool>(Shell.Current);

        if (result.Result is true)
        {
            // Reload accounts
            Accounts.Clear();
            var accounts = await _accountRepository.GetAllAccountsAsync();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }

            StatusText = "Account added successfully";
        }
    }

    [RelayCommand]
    private async Task EditAccount()
    {
        if (SelectedAccount == null)
        {
            StatusText = "Please select an account to edit";
            return;
        }

        var result = await _popupService.ShowPopupAsync<EditAccountPopup, bool>(
            Shell.Current,
            shellParameters: new Dictionary<string, object> { { "account", SelectedAccount } });

        if (result.Result is true)
        {
            // Reload accounts
            Accounts.Clear();
            var accounts = await _accountRepository.GetAllAccountsAsync();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }

            StatusText = "Account updated successfully";
        }
    }

    [RelayCommand]
    private async Task Connect()
    {
        if (SelectedAccount == null)
        {
            StatusText = "Please select an account first";
            return;
        }

        StatusText = "Connecting to server...";
        IsBusy = true;

        try
        {
            await _imapSyncService.ConnectAsync(SelectedAccount);

            // Sync folders from server to local storage
            await SyncFoldersAsync();

            // The selected folder may have been removed from the server; if so, drop it and let the default folder be picked
            if (SelectedFolder != null && !await FolderStillExistsAsync(SelectedFolder.Id))
            {
                SelectedFolder = null;
            }

            // Sync emails from server to local storage (for selected folder)
            if (SelectedFolder != null)
            {
                await SyncEmailsAsync(SelectedFolder.Id);
            }

            // Reload folders and emails from local storage
            await LoadFoldersAndEmailsFromLocaAsync();

            IsConnected = true;
            StatusText = $"Connected to {SelectedAccount.Name}";

            // Recompute archive state for the currently displayed email,
            // since the SelectedEmail instance does not change on connect.
            if (SelectedEmail is { } email)
                await email.UpdateCanArchiveAsync();
        }
        catch (Exception ex)
        {
            StatusText = $"Connection failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Disconnect()
    {
        _imapSyncService.Dispose();
        _emailImageService.Clear();
        IsConnected = false;
        StatusText = "Disconnected";

        // Recompute archive state so the archive button disables on disconnect.
        // Fire-and-forget: Disconnect is a synchronous command handler on the UI thread,
        // so the old .Result-based call would deadlock here too.
        if (SelectedEmail is { } email)
            _ = email.UpdateCanArchiveAsync();
    }

    [RelayCommand]
    private async Task Ai()
    {
        if (FilteredEmails is null || FilteredEmails.Count == 0)
        {
            return;
        }

        // Cancel any ongoing classification first
        _aiCancellationTokenSource?.Cancel();
        _aiCancellationTokenSource?.Dispose();

        IsBusy = true;
        _aiCancellationTokenSource = new CancellationTokenSource();

        StatusText = "Connecting to AI...";

        // Show cancel popup (fire-and-forget: stays open while the work runs,
        // and is closed via Shell.Current.ClosePopupAsync() below).
        _popupService.ShowPopup<CancelAiViewModel>(
            Shell.Current,
            options: new PopupOptions { CanBeDismissedByTappingOutsideOfPopup = false },
            shellParameters: new Dictionary<string, object> { { "cts", _aiCancellationTokenSource } });

        int i = 0;
        // Use FilteredEmails to only process visible emails
        var selectedEmails = FilteredEmails.Where(e => e.IsSelected).ToList();
        if (selectedEmails.Count > 0)
        {
            StatusText = $"Processing {selectedEmails.Count} selected emails...";
        }
        else
        {
            // Only process new emails that are visible (filtered)
            selectedEmails = [.. FilteredEmails.Where(e => string.IsNullOrWhiteSpace(e.AiSummary))];
            StatusText = $"Processing all new emails ({selectedEmails.Count} emails)...";
        }

        try
        {
            await Parallel.ForEachAsync(selectedEmails, new ParallelOptions
            {
                MaxDegreeOfParallelism = 3,
                CancellationToken = _aiCancellationTokenSource.Token
            }, async (email, token) =>
            {
                try
                {
                    var classification = await _emailAiService.ClassifyEmailAsync(email, token);
                    email.AiSummary = classification.Summary;
                    email.AiCategory = classification.Category;
                    email.AiDelete = classification.Delete;
                    email.AiDeleteMotivation = classification.Reason;
                    await _emailRepository.UpdateEmailAsync(email);

                    i = Interlocked.Increment(ref i);
                    StatusText = $"Generated summary for email '{email.Subject}' : Delete? -> {email.AiDelete}";
                }
                catch (Exception ex)
                {
                    // Set error state and save the email
                    email.AiCategory = "Error";
                    email.AiSummary = ex.Message;

                    i = Interlocked.Increment(ref i);
                    StatusText = $"Error generating summary for '{email.Subject}': {ex.Message}";
                }
            });
        }
        catch (OperationCanceledException)
        {
            StatusText = "AI classification cancelled";
        }
        finally
        {
            IsBusy = false;
            // Close the popup
            await Shell.Current.ClosePopupAsync();
        }

        if (selectedEmails.Any())
        {
            StatusText = $"AI processed {i} selected emails.";
        }
        else
        {
            StatusText = $"AI processed {i} emails.";
        }
    }

    [RelayCommand]
    private void CancelAiClassification()
    {
        _aiCancellationTokenSource?.Cancel();
        StatusText = "AI classification cancelled";
    }

    [RelayCommand]
    private async Task Refresh()
    {
        if (SelectedAccount == null)
        {
            StatusText = "Please connect to an account first";
            return;
        }

        StatusText = "Refreshing...";
        IsBusy = true;

        try
        {
            // Refresh folders from server to local storage
            await SyncFoldersAsync();

            // The selected folder may have been removed from the server; if so, drop it and let the default folder be picked
            if (SelectedFolder != null && !await FolderStillExistsAsync(SelectedFolder.Id))
            {
                SelectedFolder = null;
            }

            // Refresh emails for the selected folder from server to local storage
            if (SelectedFolder != null)
            {
                await SyncEmailsAsync(SelectedFolder.Id);
            }

            // Reload folders and emails from local storage
            await LoadFoldersAndEmailsFromLocaAsync();

            StatusText = "Refreshed successfully";
        }
        catch (Exception ex)
        {
            StatusText = $"Refresh failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task EditPrompt()
    {
        if (_promptRepository == null)
        {
            StatusText = "Prompt repository not available";
            return;
        }

        var parameters = new Dictionary<string, object>
        {
            { "promptRepository", _promptRepository }
        };

        await _popupService.ShowPopupAsync<PromptEditorPopupViewModel>(
            Shell.Current,
            options: new PopupOptions { Shape = null, Shadow = null },
            shellParameters: parameters
        );
    }

    [RelayCommand]
    private async Task Trash()
    {
        if (!IsConnected)
        {
            StatusText = "Please connect to server first";
            return;
        }

        if (FilteredEmails is null || FilteredEmails.Count == 0 || SelectedFolder == null)
        {
            StatusText = "No emails to trash";
            return;
        }

        // Get selected emails from displayed (visible) items only
        var selectedEmails = FilteredEmails.Where(e => e.IsSelected).ToList();
        if (selectedEmails.Count == 0)
        {
            StatusText = "No emails selected";
            return;
        }

        try
        {
            IsBusy = true;
            StatusText = $"Moving {selectedEmails.Count} emails to trash...";

            // Get email IDs for the selected emails
            var emailIds = selectedEmails.Select(e => e.Id).ToList();

            // Move emails to trash on server via IMAP service
            var result = await _imapSyncService.MoveEmailsToTrashAsync(SelectedFolder.Id, emailIds);

            // Remove from local collection (for fastest UI response)
            foreach (var email in selectedEmails.ToList()) // Use ToList() to avoid modification during enumeration
            {
                Emails!.Remove(email);
            }

            // Update row count
            RowCount = FilteredEmails.Count;

            StatusText = $"Moved {selectedEmails.Count} emails to trash";
        }
        catch (Exception ex)
        {
            StatusText = $"Failed to move emails to trash: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task Move()
    {
        if (!IsConnected)
        {
            StatusText = "Please connect to server first";
            return;
        }

        if (FilteredEmails is null || FilteredEmails.Count == 0 || SelectedFolder == null)
        {
            StatusText = "No emails to move";
            return;
        }

        // Get selected emails from displayed (visible) items only
        var selectedEmails = FilteredEmails.Where(e => e.IsSelected).ToList();
        if (selectedEmails.Count == 0)
        {
            StatusText = "No emails selected";
            return;
        }

        try
        {
            IsBusy = true;

            var parameters = new Dictionary<string, object>
            {
                { "folderRepository", _folderRepository },
                { "accountId", SelectedAccount!.Id },
                { "sourceFolderId", SelectedFolder.Id }
            };

            var popupResult = await _popupService.ShowPopupAsync<MoveFolderPopupViewModel>(
                Shell.Current,
                options: new PopupOptions { Shape = null, Shadow = null },
                shellParameters: parameters
                );

            var pr = popupResult as IPopupResult<string>;

            if (pr?.Result is string result)
            {
                var emailIds = selectedEmails.Select(e => e.Id).ToList();
                var moveResult = await _imapSyncService.MoveEmailsToFolderAsync(SelectedFolder.Id, result, emailIds);

                foreach (var email in selectedEmails.ToList())
                {
                    Emails!.Remove(email);
                }

                RowCount = FilteredEmails.Count;
                StatusText = moveResult;
            }
            else
            {
                StatusText = "Move cancelled";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Failed to move emails: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task EmptyTrash(FolderViewModel folder)
    {
        var page = Application.Current?.Windows[0].Page!;

        // Sanity check: ensure this is actually a trash folder
        if (folder?.IsTrash != true)
        {
            await page.DisplayAlertAsync("Invalid Operation", "This is not a trash folder.", "OK");
            return;
        }
        bool confirmed = await page.DisplayAlertAsync(
            "Empty Trash",
            "Are you sure you want to permanently delete all items in the trash folder?\nThis will remove emails from both local storage and the mail server.",
            "Yes", "No");

        if (!confirmed)
        {
            return;
        }

        try
        {
            IsBusy = true;
            StatusText = "Emptying trash...";

            if (SelectedAccount != null)
            {
                // EmptyFolderAsync handles both remote and local deletion
                await _imapSyncService.EmptyFolderAsync(SelectedAccount.Id, folder.Id);
            }

            // Refresh the email list if trash folder is currently selected
            if (SelectedFolder?.Id == folder.Id)
            {
                Emails = [];
                RowCount = 0;
            }

            StatusText = "Trash emptied successfully";
        }
        catch (Exception ex)
        {
            StatusText = $"Error emptying trash: {ex.Message}";
            var errorPage = Application.Current?.Windows[0].Page;
            if (errorPage != null)
            {
                await errorPage.DisplayAlertAsync("Error", $"Failed to empty trash: {ex.Message}", "OK");
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SyncFoldersAsync()
    {
        await _imapSyncService.FoldersAsync();
    }

    private async Task SyncEmailsAsync(string id)
    {
        await _imapSyncService.EmailsAsync(id);
    }

    private async Task<bool> FolderStillExistsAsync(string folderId)
    {
        var folders = await _folderRepository.GetAllFoldersAsync(SelectedAccount!.Id);
        return folders.Any(f => f.Id == folderId);
    }
}
