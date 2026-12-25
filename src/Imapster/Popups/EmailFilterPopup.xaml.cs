using CommunityToolkit.Maui.Views;
using Imapster.Models;

namespace Imapster.Popups;

public partial class EmailFilterPopup : Popup<EmailFilterResult>
{
    public EmailFilterPopup(EmailFilterPopupViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void ApplyButtonClicked(object? sender, EventArgs e)
    {
        if (BindingContext is EmailFilterPopupViewModel viewModel)
        {
            await CloseAsync(viewModel.BuildResult());
        }
    }

    private async void CancelButtonClicked(object? sender, EventArgs e)
    {
        await CloseAsync();
    }
}