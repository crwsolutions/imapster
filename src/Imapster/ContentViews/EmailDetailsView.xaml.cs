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

    private static void OnEmailChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not EmailDetailsView view)
            return;

        view.UpdateVisibility();

        // A new selection starts at the top, even if the previous email was scrolled down.
        // Deferred until after the current dispatcher work: a synchronous ScrollToAsync in
        // the middle of the selection cascade interacts badly with the pending re-measure
        // of the new body height (small-to-large emails then keep the previous extent).
        view.Dispatcher.Dispatch(() => view.ResetBodyScroll());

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

        // Delegate through to the email's current provider: the load replaces
        // InlineImageProvider with a fresh closure over the fetched images, and a stable
        // wrapper here means the viewer's provider (and its bitmap cache) is not reset
        // mid-render — assigning a new delegate would dispose bitmaps the live layout
        // tree still references (DrawBitmap on a disposed bitmap = access violation).
        var current = email;
        BodyViewer.ImageProvider = id => current.InlineImageProvider(id);

        // Subscribe to ImagesLoaded to refresh the viewer when images arrive
        _unsubscribeImagesLoaded = () => email.ImagesLoaded -= OnImagesLoaded;
        email.ImagesLoaded += OnImagesLoaded;

        // Fire the initial load (fire-and-forget)
        _ = email.LoadImagesAsync();
    }

    private void OnImagesLoaded()
    {
        // No re-wiring here: the viewer's provider delegates through to the email's
        // current InlineImageProvider (see WireImageProvider), so it already returns
        // the freshly loaded images. Re-assigning would clear the bitmap cache while
        // the live layout tree still references it (disposed bitmaps = crash).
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
    /// previous email's height, so the bottom of a taller email is unreachable.
    /// </summary>
    private void OnBodyContentHeightChanged(object? sender, EventArgs e)
    {
        LoadTrace.Log("  body height changed: re-asserting scroll extent");
        ReassertScrollExtent();
    }

    // Number of extent re-assert retries for the current height change. The first deferred
    // pass does not always reach the viewer's MeasureOverride (MAUI skips the re-measure
    // when nothing around it changed); a follow-up pass does. Bounded so a stuck extent
    // cannot loop forever.
    private int _extentRetryCount;

    /// <summary>
    /// Makes the body scroll view's extent follow the viewer's new height: invalidate the
    /// whole chain (ScrollViewer -> content Grid -> viewer), re-run measure/arrange via
    /// ForceLayout, and re-derive the extent with UpdateLayout on the native ScrollViewer.
    /// Retries on later dispatcher passes until the extent matches, because the first pass
    /// does not always reach the viewer (selecting a taller email otherwise kept the
    /// previous extent until an unrelated pass happened to re-measure).
    /// </summary>
    private void ReassertScrollExtent()
    {
        _extentRetryCount = 0;
        ScheduleExtentReassert();
    }

    private void ScheduleExtentReassert()
    {
        HtmlContentGrid.Dispatcher.Dispatch(() =>
        {
            var scrollViewer = HtmlContentGrid.Handler?.PlatformView as global::Microsoft.UI.Xaml.Controls.ScrollViewer;
            var desired = BodyViewer.HeightRequest;

            BodyScrollContent.InvalidateMeasure();
            BodyViewer.InvalidateMeasure();
#pragma warning disable CS0618 // ForceLayout re-runs measure/arrange synchronously within this dispatch.
            HtmlContentGrid.ForceLayout();
#pragma warning restore CS0618
            scrollViewer?.UpdateLayout();

            var extent = scrollViewer?.ExtentHeight ?? double.NaN;
            if (Math.Abs(extent - desired) > 1)
            {
                if (_extentRetryCount < 10)
                {
                    _extentRetryCount++;
                    ScheduleExtentReassert();
                }
                else
                {
                    LoadTrace.Log($"  re-assert: extent {extent:F0} stuck != body {desired:F0}, giving up");
                }
            }
        });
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

    // FontAwesome chevrons: down when collapsed, up when expanded
    private const string ChevronDownGlyph = "\uf078";
    private const string ChevronUpGlyph = "\uf077";

    private void ChevronClicked(object? sender, EventArgs e)
    {
        var expand = !DetailsExpandedGrid.IsVisible;
        DetailsExpandedGrid.IsVisible = expand;
        ChevronButton.Glyph = expand ? ChevronUpGlyph : ChevronDownGlyph;
    }
}
