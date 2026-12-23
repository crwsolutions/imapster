---
title: HtmlViewer - style-blocks werken: hidden filtering + class-based styling
status: in-progress
created: 2026-12-23
summary: <style>-blokken worden gelezen en als regels toegepast op de HtmlNode-boom: display:none (ook binnen @media, tegen de echte viewport-breedte) verwijdert elementen (commit 1); daarna matching van element-/class-/id-selectors met lagere prioriteit dan inline styles (commit 2).
---

# HtmlViewer stylesheet-regels

De parser (`src/Imapster.HtmlViewer/Parsing/HtmlParser.cs`) leest alleen inline `style`-attributen en gooit
`<style>`-blokken weg via `NonRenderedTags`. Daardoor lekt content die via `@media` verborgen hoort te worden,
en werken class-based stylingregels niet. Na dit werk geldt de cascade: stylesheet-regels (lagere prioriteit)
→ inline styles (winnen), en elementen met `display:none` uit een stylesheet komen nooit in de layout.
Twee afzonderlijke commits: eerst hidden filtering (faithfulness), daarna styling.

## What changes

### Commit 1 — verborgen content filteren

**Nieuw bestand `src/Imapster.HtmlViewer/Parsing/CssStyleBlock.cs`**: een handgeschreven tokenizer voor
stylesheet-tekst (geen regex; `Split`/brace-depth-scans, conform de bestaande performance-stijl):

- comments weg (`/* … */`, hergebruik het `StripCssComments`-patroon),
- top-level `@media <cond> { … }`-blokken splitsen op brace-depth van gewone regels,
- regel = comma-separated selector-lijst + declaraties; in commit 1 alleen `tag`, `.class` en `*`-selectors,
- media-voorwaarden: `all`, `screen`, `only` en `(min-width: Npx)` / `(max-width: Npx)`, gekoppeld met
  `and` of `,`; een voorwaarde die we niet kennen wordt **nooit** toegepast.

**`HtmlParser`** krijgt `Parse(string html, double viewportWidth = 0)`:

```csharp
// Verzamel alle <style>-tekst (ook in head/tabellen) vóór de body-traversal:
var sheets = document.GetElementsByTagName("style")
    .Select(s => CssStyleBlock.Parse(s.TextContent, viewportWidth))
    .ToList();
```

In `ParseNode` worden de `display`-declaraties van matchende regels vóór de bestaande
`Display.IsNone(node.Style.Display)`-check in het `HtmlStyle` geschreven; verborgen elementen worden
overgeslagen zoals nu bij inline `display:none`. `viewportWidth = 0` betekent "onbekend": dan gelden
alleen onvoorwaardelijke regels (spiegelt een desktop-browser brede viewport).

**`HtmlViewer.EnsureParsed`** geeft de echte breedte door en cached op `(html, width)`:

```csharp
var width = _lastRenderedWidth > 0 ? _lastRenderedWidth : Bounds.Width;
if (_htmlRoot is not null && _parsedHtml == html && Math.Abs(_parsedWidth - width) < 0.1) return _htmlRoot;
_htmlRoot = _htmlParser.Parse(html, width);
```

Een resize parsed dus opnieuw; afmetingsveranderingen zijn zeldzaam en layout draait op die breedte
alsniet, dus dit blijft binnen het bestaande performance-budget.

Voorbeeldgedrag:

```html
<style>@media only screen and (max-width:480px){ .mobile-hide{ display:none !important } }</style>
<div class="mobile-hide">CTA voor mobiel</div>
```

`Parse(html, 480)` verwijdert de div; `Parse(html, 800)` laat hem zien.

### Commit 2 — class-based styling (volledige cascade)

- De switch uit `ParseInlineStyles` wordt getrokken naar een gedeelde statische applier
  (`CssPropertyApplier.Apply(HtmlStyle style, string property, string propertyValue)`) die zowel het
  inline-pad als het stylesheet-pad gebruikt; shorthand-logica (`margin`, `border`, …) komt mee.
- Volgorde in `ParseNode`: eerst stylesheet-regels (op specificiteit: id 100 / class 10 / tag 1,
  bij gelijkspel latere regel wint), daarna inline styles — **inline wint altijd**, ook van
  `!important` in een stylesheet (zoals nu: `!important` wordt overal gestript).
- Selector-extensie t.o.v. commit 1: `#id`, compound selectors (`td.cta`, `div#main p`),
  descendant-combinator (ancestor-keten tag/class wordt doorgegeven in de `ParseNode`-recursie) en
  pseudo-classes strippen (`a:hover` telt als `a`). Attribute-selectors en `>`/`+`/`~`-regels worden
  genegeerd.
- Matching blijft lineair-per-element goedkoop via `FrozenDictionary`-indexen tag→regels,
  class→regels en id→regels; per element alleen de kandidaten van diens tag/classes/id, daarna
  volledige selector-check.

```mermaid
flowchart LR
  A[AngleSharp DOM] --> B[Style-blocks tokenizer<br/>CssStyleBlock]
  A --> C[ParseNode traversal]
  B --> D{rule matches?<br/>FrozenDict index}
  D -- display:none --> E[node skipped]
  D -- properties --> F[HtmlStyle ← CSS-regels]
  F --> G[HtmlStyle ← inline overschrijft]
  C --> H[HtmlNode boom → LayoutEngine]
  G --> H
```

## Steps

- [x] 1. `CssStyleBlock.cs`: tokenizer (comments, `@media`-blokken, rules, selector-lijsten, media-voorwaarden) + `display`-toepassing voor `tag`/`.class`/`*`.
- [x] 2. `HtmlParser.Parse(html, viewportWidth)`: stylesheets verzamelen via `GetElementsByTagName("style")`, rules toepassen vóór de `Display.IsNone`-check.
- [x] 3. `HtmlViewer.EnsureParsed`: effectieve breedte doorgeven, cache-key `(html, width)`.
- [x] 4. Tests commit 1 (`StyleSheetHiddenContentTests.cs`): style-blok met `display:none` op class + op tag verwijdert element; idem binnen `@media (max-width:480px)` bij parse-breedte 480, zichtbaar bij 800; onbekende media-voorwaarde negeert de regel.
- [x] 5. Refactor: declaration-switch uit `ParseInlineStyles` naar gedeelde `CssPropertyApplier`; beide paden draaien erop.
- [x] 6. Selector-matching uitbreiden: `#id`, compound, descendant-combinator, pseudo-strip; specificiteit + bron-orde; inline na CSS toepassen.
- [x] 7. Tests commit 2 (`StyleSheetStyleTests.cs`): class- en id-regel stylen font-size/color; inline style overrulet CSS-regel; specificiteit class vs tag; descendant-selector `td .cta`; bestaande 258 tests groen.

## How it is verified

- [x] `dotnet test src/Imapster.HtmlViewer.Tests` — alle nieuwe + bestaande tests groen (289: 276 bestaand + 13 nieuw).
- [x] Nieuwe test: `<style>` met `display:none` binnen `@media (max-width:480px)` verwijdert het element bij parse-breedte 480.
- [x] Nieuwe test: inline styles blijven CSS-regels overrulen (kleur én font-size).
- [x] Trace van `HtmlViewer` ongewijzigd: parse-tijd binnen de vorige marge (geen regex in de hot path).

## Decisions

| Decision | Choice | Why |
| --- | --- | --- |
| Viewport-breedte voor @media | Echte render-breedte uit `HtmlViewer`; `0` = geen @media-regels | Browser-faithful; resize-parses zijn zeldzaam |
| Inline vs `!important` in stylesheet | Inline wint altijd | `!important` wordt nu overal gestript; geen cascade-complexiteit |
| Selectors | tag, `.class`, `#id`, compound, descendant, `*`; pseudo gestript; attribute/`>`/`+`/`~` genegeerd | Dekt e-mailpatronen af zonder selector-engine |
| Externe stylesheets | Alleen `<style>`-tekst uit de DOM; geen `<link>`, geen `@import` | Bewust ontwerpbesluit: niets van external hosts |
| Parser-signatuur | `Parse(html, viewportWidth = 0)` met default | Bestaande tests/callers compilen ongewijzigd |

## Risks

- Commit 2 verandert de rendering van e-mails met style-blokken; reproduce-testfiles kunnen eraan
  aangepast moeten worden als ze oude (ongestijde) output vastleggen. Mitigatie: suite per failure bekijken.
- `EnsureParsed` kan vóór de eerste layout draaien (`_lastRenderedWidth = -1`); val terug op
  `Bounds.Width`, en `0` als die ook onbekend is (dan geen @media — veilige default).

## Out of scope

- External resources (`<link>`, `@import`, fetchen van hosts).
- `visibility:hidden`, JS-gedrag, `!important`-cascade, `>`/`+`/`~`/attribute-selectors.
- Property-set breder dan wat de inline-applier nu ondersteunt.