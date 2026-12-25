using Imapster.Models;

namespace Imapster.ViewModels;

public partial class EmailSortPopupViewModel : ObservableObject, IQueryAttributable
{
    public string[] FieldOptions { get; } = ["From", "Date", "Subject", "Size"];
    public string[] DirectionOptions { get; } = ["Ascending", "Descending"];

    [ObservableProperty]
    public partial string SelectedFieldText { get; set; } = "Date";

    [ObservableProperty]
    public partial string SelectedDirectionText { get; set; } = "Descending";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("current", out var currentObj) && currentObj is EmailSortResult current)
        {
            SelectedFieldText = FieldOptions[(int)current.Field];
            SelectedDirectionText = DirectionOptions[current.Descending ? 1 : 0];
        }
    }

    public EmailSortResult BuildResult() => new(
        Array.IndexOf(FieldOptions, SelectedFieldText) is var fieldIndex && fieldIndex >= 0 ? (EmailSortField)fieldIndex : EmailSortField.Date,
        SelectedDirectionText == "Descending");

    [RelayCommand]
    private void Reset()
    {
        SelectedFieldText = "Date";
        SelectedDirectionText = "Descending";
    }
}