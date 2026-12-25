using System.Diagnostics;
using Imapster.Diagnostics;

namespace Imapster.ContentViews;

public partial class EmailListView : ContentView
{
    private int _lastSelectedIndex = -1;

    public EmailListView()
    {
        InitializeComponent();
    }

    private void OnRowTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject bo || bo.BindingContext is not EmailViewModel email)
        {
            return;
        }

        if (BindingContext is not MainViewModel viewModel)
        {
            return;
        }

        var items = viewModel.FilteredEmails;
        var index = items.IndexOf(email);
        if (index < 0)
        {
            return;
        }

        var selectionSw = Stopwatch.StartNew();
        viewModel.SelectedEmail = email;
        LoadTrace.Log($"row tap: SelectedEmail assignment took {selectionSw.ElapsedMilliseconds} ms");

        if (IsCtrlPressed()) // Ctrl+click: toggle this row's selection
        {
            email.IsSelected = !email.IsSelected;
            _lastSelectedIndex = index;
        }
        else if (IsShiftPressed() && _lastSelectedIndex >= 0) // Shift+click: select the range
        {
            var start = Math.Min(_lastSelectedIndex, index);
            var end = Math.Max(_lastSelectedIndex, index);
            for (var i = start; i <= end; i++)
            {
                items[i].IsSelected = true;
            }

            _lastSelectedIndex = index;
        }
        else // Plain click: select only this row
        {
            foreach (var item in items)
            {
                item.IsSelected = false;
            }

            email.IsSelected = true;
            _lastSelectedIndex = index;
        }

        viewModel.UpdateSelectionStatus();
    }

    private bool IsCtrlPressed()
    {
#if WINDOWS
        return Microsoft.UI.Input.InputKeyboardSource
            .GetKeyStateForCurrentThread(Windows.System.VirtualKey.Control)
            .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
#elif MACCATALYST
        return Foundation.NSApplication.SharedApplication.ModifierFlags.HasFlag(Foundation.NSModifierFlags.Control);
#else
        return false;
#endif
    }

    private bool IsShiftPressed()
    {
#if WINDOWS
        return Microsoft.UI.Input.InputKeyboardSource
            .GetKeyStateForCurrentThread(Windows.System.VirtualKey.Shift)
            .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
#elif MACCATALYST
        return Foundation.NSApplication.SharedApplication.ModifierFlags.HasFlag(Foundation.NSModifierFlags.Shift);
#else
        return false;
#endif
    }
}