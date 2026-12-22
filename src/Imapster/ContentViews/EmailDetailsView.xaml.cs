using System.Diagnostics;
using Imapster.Diagnostics;

namespace Imapster.ContentViews;

public partial class EmailDetailsView : ContentView
{
    public static readonly BindableProperty EmailProperty =
        BindableProperty.Create(nameof(Email), typeof(EmailViewModel), typeof(EmailDetailsView),
            null, BindingMode.TwoWay, propertyChanged: OnEmailChanged);

    public EmailViewModel? Email
    {
        get => (EmailViewModel?)GetValue(EmailProperty);
        set => SetValue(EmailProperty, value);
    }

    private Action? _unsubscribeImagesLoaded;

    // Set when a new email is selected: the top-of-scroll reset must be re-asserted once the
    // new body height has been applied, because the BodyHtml binding can update after this
    // property change and a same-height email never raises ContentHeightChanged.
    private bool _scrollResetPending;

    private static void OnEmailChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not EmailDetailsView view)
            return;

        view.UpdateVisibility();

        // A new selection starts at the top, even if the previous email was scrolled down.
        view._scrollResetPending = true;
        view.ResetBodyScroll();

        if (newValue is EmailViewModel newEmail)
        {
            LoadTrace.Log($"open email: '{newEmail.Subject}' (id {newEmail.Id}, body {newEmail.Body?.Length:N0} chars)");

            // Fire-and-forget: the old code used .Result on the UI thread, which deadlocked
            // whenever the SQLite query did not complete synchronously (e.g. database locked).
            var sw = Stopwatch.StartNew();
            _ = newEmail.UpdateCanArchiveAsync();
            sw.Stop();
            LoadTrace.Log($"  UpdateCanArchiveAsync dispatched: {sw.ElapsedMilliseconds} ms");

            // The raw body view is populated on demand instead of bound; refresh it here
            // when it is the visible body view.
            if (view.RawContentGrid.IsVisible)
                view.RawContentGrid.Text = newEmail.Body ?? string.Empty;
        }

        // Wire the image provider and fire the inline image load (fire-and-forget):
        // the body renders immediately with placeholders and images appear when the
        // load completes. Called once here (not also from the Email setter path above),
        // so the provider and subscription are set up exactly once per email change.
        view.WireImageProvider();
    }

    /// <summary>
    /// Wires the body viewer's image provider to the current email's inline image provider,
    /// subscribes to ImagesLoaded to refresh the viewer, and cancels any in-flight load
    /// from the previous selection.
    /// </summary>
    private void WireImageProvider()
    {
        // Unsubscribe from the previous email's ImagesLoaded
        _unsubscribeImagesLoaded?.Invoke();
        _unsubscribeImagesLoaded = null;

        if (Email is not { } email)
        {
            // No email: clear the provider so the viewer shows placeholders
            BodyViewer.ImageProvider = null;
            return;
        }

        // Cancel any in-flight load from the previous selection
        email.CancelImageLoad();

        // Set a fresh closure over the current email's provider, so a cid:signature from
        // the previous email can never leak into this one.
        BodyViewer.ImageProvider = email.InlineImageProvider;

        // Subscribe to ImagesLoaded to refresh the viewer when images arrive
        _unsubscribeImagesLoaded = () => email.ImagesLoaded -= OnImagesLoaded;
        email.ImagesLoaded += OnImagesLoaded;

        // Fire the initial load (fire-and-forget)
        _ = email.LoadImagesAsync();
    }

    private void OnImagesLoaded()
    {
        BodyViewer.RefreshImages();
    }

    public EmailDetailsView()
    {
        InitializeComponent();
        BodyViewer.ContentHeightChanged += OnBodyContentHeightChanged;
    }

    /// <summary>
    /// The body viewer pushes a new height straight to its native canvas (HeightRequest),
    /// which resizes the canvas but does not make the MAUI layout re-run for the scroll
    /// content. Without that re-measure the ScrollView's scrollable extent stays at the
    /// previous email's height, so the bottom of a taller email is unreachable. Re-measure
    /// the scroll view (its native element re-measures its content on the next layout
    /// pass) so the extent and the managed ContentSize follow the new height.
    /// </summary>
    private void OnBodyContentHeightChanged(object? sender, EventArgs e)
    {
        LoadTrace.Log("  body height changed: re-measuring scroll content");
        HtmlContentGrid.InvalidateMeasure();

        // The new email's height lands after the selection change: re-assert the top position
        // now that the new content is in place, so a stale scroll offset from the previous
        // (possibly much taller) email cannot show whitespace.
        if (_scrollResetPending)
        {
            _scrollResetPending = false;
            ResetBodyScroll();
        }
    }

    private void ResetBodyScroll()
    {
        HtmlContentGrid.ScrollToAsync(0, 0, false);
        RawContentScroll.ScrollToAsync(0, 0, false);
    }

    private void UpdateVisibility()
    {
        if (Email != null)
        {
            EmptyStateGrid.IsVisible = false;
            DetailsScrollView.IsVisible = true;
        }
        else
        {
            EmptyStateGrid.IsVisible = true;
            DetailsScrollView.IsVisible = false;
        }
    }

    private void ToggleSwitchView_Toggled(object? sender, bool isShowingRaw)
    {
            HtmlContentGrid.IsVisible = !isShowingRaw;
            RawContentGrid.IsVisible = isShowingRaw;

            // Populate the raw view on demand: the full HTML body can be 100+ KB, and
            // pushing it through the WinUI text control on every email open made large
            // mails take minutes to open. Clear it when hidden to keep the body out of
            // the text control.
            RawContentGrid.Text = isShowingRaw ? Email?.Body ?? string.Empty : string.Empty;
    }

    private void ToggleFromButtonClicked(object? sender, EventArgs e)
    {
        if (FromToDetailsGrid.IsVisible)
        {
            FromToDetailsGrid.IsVisible = false;
            FromPill.IsVisible = true;
            ToggleFromButton.Text = "Gegevens";
        }
        else
        {
            FromToDetailsGrid.IsVisible = true;
            FromPill.IsVisible = false;
            ToggleFromButton.Text = "Verbergen";
        }
    }

    private void ToggleAuthButtonClicked(object? sender, EventArgs e)
    {
        if (AuthDetailsGrid.IsVisible)
        {
            AuthDetailsGrid.IsVisible = false;
            ToggleAuthButton.Text = "Auth";
        }
        else
        {
            AuthDetailsGrid.IsVisible = true;
            ToggleAuthButton.Text = "Verbergen";
        }
    }
}
