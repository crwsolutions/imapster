using Imapster.Models;

namespace Imapster.ViewModels;

public partial class EmailFilterPopupViewModel : ObservableObject, IQueryAttributable
{
    public string[] DateOptions { get; } = ["Any time", "Today", "This week", "This month"];
    public string[] AttachmentOptions { get; } = ["Any", "With attachments", "Without attachments"];

    private EmailDateFilter _dateFilter = EmailDateFilter.AnyTime;
    private EmailAttachmentFilter _attachmentFilter = EmailAttachmentFilter.Any;

    [ObservableProperty]
    public partial List<string> CategoryOptions { get; set; } = [];

    [ObservableProperty]
    public partial string? SelectedCategory { get; set; }

    [ObservableProperty]
    public partial string? FromText { get; set; }

    [ObservableProperty]
    public partial string SelectedDateText { get; set; } = "Any time";

    [ObservableProperty]
    public partial string SelectedAttachmentText { get; set; } = "Any";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("categories", out var categoriesObj) && categoriesObj is IEnumerable<string> categories)
        {
            CategoryOptions = ["All", .. categories];
        }

        if (query.TryGetValue("current", out var currentObj) && currentObj is EmailFilterResult current)
        {
            SelectedCategory = current.Category;
            FromText = current.From;
            SelectedDateText = DateOptions[(int)current.Date];
            SelectedAttachmentText = AttachmentOptions[(int)current.Attachments];
        }
    }

    public EmailFilterResult BuildResult() => new(
        string.IsNullOrWhiteSpace(SelectedCategory) || SelectedCategory == "All" ? null : SelectedCategory,
        string.IsNullOrWhiteSpace(FromText) ? null : FromText.Trim(),
        Array.IndexOf(DateOptions, SelectedDateText) is var dateIndex && dateIndex >= 0 ? (EmailDateFilter)dateIndex : EmailDateFilter.AnyTime,
        Array.IndexOf(AttachmentOptions, SelectedAttachmentText) is var attachmentIndex && attachmentIndex >= 0 ? (EmailAttachmentFilter)attachmentIndex : EmailAttachmentFilter.Any);

    [RelayCommand]
    private void Reset()
    {
        SelectedCategory = "All";
        FromText = null;
        SelectedDateText = DateOptions[0];
        SelectedAttachmentText = AttachmentOptions[0];
    }
}