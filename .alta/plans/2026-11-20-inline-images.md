---
title: Show inline (cid:) email images in the body, never load remote ones
status: done
created: 2026-11-20
summary: HtmlViewer currently discards every <img>. After this work, cid-embedded images render in the HTML body at the right size and position, and images whose src is a URL show a placeholder without ever being fetched.
---

# Inline Images

Today, `<img>` tags in email HTML are parsed but never laid out or drawn — the layout engine counts them as zero characters and the renderer knows nothing about them. Signature logos, banners and product images are invisible in the body.

When this work is done:

- **Embedded images** (`<img src="cid:...">`) are drawn in the HTML body at their correct size and position, and text wraps around them.
- **Remote sources** (`src="http://..."`) are **never fetched** — they render as a gray placeholder box with the image's alt text. That is the only behavior.

## What changes

### The HtmlViewer renders images as inline objects

The layout engine today measures lines from text only ([LayoutEngine.cs](src/Imapster.HtmlViewer/Layout/LayoutEngine.cs)). Images join the text flow as atomic inline objects using the Unicode object-replacement character `U+FFFC` — the same construct browsers' layout engines use. Each `<img>` contributes one `U+FFFC` to a line's text, and measurement substitutes the image's width for that character's width. Line height and baseline follow the CSS rule for replaced elements: the image's bottom sits on the shared line baseline, and the line grows upward to fit a tall image (signature next to "Best regards,").

```csharp
// LayoutNode — new fields
public double ImageWidth { get; set; }
public double ImageHeight { get; set; }
public bool ImageAvailable { get; set; }   // false -> draw placeholder
public SKBitmap? ImageBitmap { get; set; } // decoded, cached by the viewer

// HtmlViewer — new API
public Func<string, byte[]?>? ImageProvider { get; set; } // src -> bytes; null = unavailable
public void RefreshImages();                            // re-layout once the provider has data
```

Source classification — the "never load remote" gate — lives in one place, the layout engine:

| `src` | Treatment |
| --- | --- |
| `cid:logo` (case-insensitive, `<...>` stripped) | looked up via `ImageProvider` |
| `http://`, `https://`, `//host/...`, any other absolute URL | **never** looked up — placeholder |
| bare name / relative path | `ImageProvider` is asked (the app returns null) — placeholder |

Sizing: an explicit `width` (attribute or `style`) is honored and clamped to the container width; the aspect ratio comes from the decoded bitmap. The `height` attribute is currently dropped wholesale by the parser ([HtmlParser.cs](src/Imapster.HtmlViewer/Parsing/HtmlParser.cs#L153) — a guard against spacer images with `height="9999"`). Instead of dropping it, the parser keeps it and the layout engine clamps any explicit dimension above 4096px, so spacer images stay a 1px line while real `width`/`height` pairs work. Missing images (unknown cid, remote, undecodable) render as a rounded gray box with the alt text centered — 160×120 by default, or the attribute size when present.

### Flow when the user opens an email

The body renders immediately (images as placeholders); the message is then fetched on demand from IMAP — the same pattern the attachment flow already uses — and the images appear without a second user action.

```mermaid
flowchart LR
  A[User selects email] --> B[Body renders,<br/>images are placeholders]
  B --> C[EmailViewModel.LoadImagesAsync<br/>fire-and-forget]
  C --> D{IEmailImageService<br/>LRU cache}
  D -->|hit| G
  D -->|miss| E[IMAP GetMessageAsync<br/>+ MIME tree walk]
  E --> F[ImageParts with ContentId<br/>keyed by lowercased cid]
  F --> G[viewer.SetImageProvider<br/>+ RefreshImages]
  G --> H[re-layout: images drawn in place]
```

### New app service: IEmailImageService

`Services/EmailImageService.cs`:

```csharp
public interface IEmailImageService
{
    Task<IReadOnlyDictionary<string, byte[]>> GetInlineImagesAsync(int accountId, string folderId, uint emailId);
    void Invalidate(int accountId, string folderId, uint emailId); // after Re-fetch
    void Clear();                                                  // on Disconnect
}
```

It walks the MIME tree of the `MimeMessage` from the existing `IImapSyncService.GetMessageAsync`: an image `MimePart` **with** a `ContentId` is collected, keyed by the lowercased `ContentId.Id`. Image parts **without** a `ContentId` are ignored — they are plain attachments and stay in the existing, untouched attachments list. An in-memory LRU (16 messages / ~32 MB) keeps flipping between rows cheap. No DB schema change.

### EmailDetailsView wiring

`OnEmailChanged` (the existing code-behind hook): set `BodyViewer.ImageProvider` to a closure over `email.InlineImageProvider` — a fresh closure per email, which clears the viewer's bitmap cache so a `cid:signature` from the previous email can never leak into the next one — subscribe to `email.ImagesLoaded` → `BodyViewer.RefreshImages()`, and fire `email.LoadImagesAsync(token)` with a CTS cancelled on the next selection. When not connected the load is skipped silently (placeholders stay, no alert). `EmailViewModel.ReFetchEmailAsync` invalidates the cache entry and reloads; `MainViewModel.Disconnect` calls `Clear()` (service injected in the constructor).

## Steps

- [x] 1. `Imapster.HtmlViewer/Layout`: new `LayoutNode` image fields; in `ConvertHtmlNode` resolve each `Image` node (classify src, decode `SKBitmap`, compute display size: width clamp, aspect scaling, 4096px clamp, 160×120 missing default); parser change in [HtmlParser.cs](src/Imapster.HtmlViewer/Parsing/HtmlParser.cs#L153) to keep the `height` attribute for `img`.
- [x] 2. Inline flow in [LayoutEngine.cs](src/Imapster.HtmlViewer/Layout/LayoutEngine.cs): `U+FFFC` in `CollectInlineContent`, `MapInlineChildSource` (map the object char to the image node itself, even when wrapped in a link) and `CollectTextFromNode`; object-aware measurement in `BreakTextIntoLines` (word widths and the emitted line width; no-op when the line has no `U+FFFC`); line height/baseline rule (grow the line so the image bottom sits on the shared baseline); `LayoutInlineChildrenOnLines` positions image children (`X`, `Y = line top + baseline - height`, no LineBoxes); `CalculateCharacterPositions` uses the same measurement.
- [x] 3. Renderer in [HtmlViewer.cs](src/Imapster.HtmlViewer/Rendering/HtmlViewer.cs): in the `RenderLine`/`DrawSpan` span loop, draw the bitmap at the image rect (bottom on the span baseline) or the placeholder box + centered alt text; advance X by the image width, skip decorations for the object char; add `ImageProvider`, `RefreshImages()` and the per-viewer bitmap cache (cleared when provider or `Html` changes); map `U+FFFC` → alt text in selection copy.
- [x] 4. Tests in `Imapster.HtmlViewer.Tests` (xunit, driving parser + engine directly, same style as `LineBreakTests`).
- [x] 5. `Services/EmailImageService.cs` (`IEmailImageService` + LRU + MIME walk); register in [MauiProgram.cs](src/Imapster/MauiProgram.cs#L86); `Invalidate` from `ReFetchEmailAsync`, `Clear` from `Disconnect`.
- [x] 6. `EmailViewModel`: `InlineImageProvider`, `LoadImagesAsync`, `ImagesLoaded`.
- [x] 7. [EmailDetailsView](src/Imapster/ContentViews/EmailDetailsView.xaml): name the viewer (`x:Name="BodyViewer"`), wire provider/load/refresh with CTS.
- [x] 8. `LoadTrace` lines (image count, bytes, decode and re-layout time); clean build; manual QA.

## How it is verified

- `dotnet build src/Imapster/Imapster.csproj` — compiles without warnings.
- `dotnet test src/Imapster.HtmlViewer.Tests/Imapster.HtmlViewer.Tests.csproj` — the existing layout suite still passes (the text path is untouched when a line has no `U+FFFC`), plus new tests:
  - `cid:` src — provider called with the normalized id; node gets the bitmap's intrinsic size; line height grows; image bottom on the line baseline.
  - `src="http://..."` — a counting provider is **never** called; a placeholder is laid out at the attribute/default size.
  - `width` attribute scales the height proportionally; `height="9999"` spacer image stays a 1px line (regression guard for the original drop).
  - A wide image takes its own line; text before and after wraps correctly.
  - Unknown cid with alt text — placeholder sized by attributes, alt recorded for the renderer.
- Manual QA (Windows):
  - Open a marketing/newsletter email with `cid:` banners and a signature image — images appear at the right size and position, body height adjusts.
  - Open an email with `src="http://..."` images (tracker pixel or remote logo) — placeholder boxes, no network access.
  - RAW tab, Re-fetch, Disconnect/Connect all behave as before; the attachments section is unchanged (Archive/Open still work).

## Decisions

| Decision | Choice | Why |
| --- | --- | --- |
| When images are fetched | On demand when the email is opened, in-memory LRU | Mirrors the existing attachment flow; no schema change, no disk growth, sync stays fast |
| Remote `src` | Never fetched; placeholder box with alt text | Fundamental principle of this app; the placeholder makes it visible instead of a silent gap |
| Image placement | True inline objects (`U+FFFC`) in the text flow | Fixes the cause (the engine has no inline-object concept); a block-only shortcut would misplace signature images next to text |
| `height` attribute | Keep it and clamp > 4096px instead of dropping in the parser | The drop protected against spacer images (`height="9999"`); the clamp keeps that protection while real width/height pairs work |
| Persistence | None (no DB change) | Images are available while connected, like the body/attachments today |

## Risks

- The inline text path in `LayoutEngine` is shared by every email — mitigated: object-aware measurement is a no-op for lines without `U+FFFC`, and the existing layout test suite covers the text path.
- Memory from many large inline images — LRU cap (16 messages / ~32 MB) and the bitmap cache clears per email.
- First open of each email pays one IMAP round trip — the body renders immediately with placeholders; the load is fire-and-forget and never blocks the UI.
- Animated GIFs render their first frame (SkiaSharp still decode) — acceptable for email.

## Out of scope

- Attached image parts (e.g. a View/preview in the attachments section) — separate feature.
- Storing images on disk / offline image display.
- Rendering a bare image-only email body as the body.
- Selecting text inside images (an image is a single object character for selection/copy).
