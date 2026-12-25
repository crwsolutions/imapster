using CommunityToolkit.Maui.Views;
using Imapster.Models;

namespace Imapster.Popups;

public partial class EmailSortPopup : Popup<EmailSortResult>
{
    public EmailSortPopup(EmailSortPopupViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void ApplyButtonClicked(object? sender, EventArgs e)
    {
        if (BindingContext is EmailSortPopupViewModel viewModel)
        {
            await CloseAsync(viewModel.BuildResult());
        }
    }

    private async void CancelButtonClicked(object? sender, EventArgs e)
    {
        await CloseAsync();
    }
}