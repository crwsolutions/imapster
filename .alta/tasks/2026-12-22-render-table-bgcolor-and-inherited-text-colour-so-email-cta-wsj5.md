---
title: "Render table bgcolor and inherited text colour so email CTA buttons look like buttons"
kind: gap
status: pending
created: 2026-12-22
summary: "The HtmlViewer draws CTA tables (bgcolor=\"#111111\") without their black background and paints link text in the default blue instead of the inherited white, so marketing-email buttons render as plain links."
---

## Why

In the demo Adidas mail the three CTA buttons (`SHOP HEREN / DAMES / KIDS`) are plain blue links in our viewer, while Outlook/most mail clients show black buttons with white uppercase text. The button is pure HTML/CSS, no image:

- black background: `<table bgcolor="#111111">` (HTML attribute) — `src/Imapster.HtmlViewer.Demo/ViewModels/MainViewModel.cs` lines ~503-522
- size: inline `padding:14px 20px` on the inner table
- text: inline CSS `color:#ffffff; font-weight:700; text-transform:uppercase; letter-spacing:2px` on the text cell

Two viewer gaps make it render wrong:

1. `bgcolor` (and CSS `background-color`) on table/cell nodes is not painted — `LayoutNode.BackgroundColor` exists (`LayoutEngine.cs` ~547) but the renderer does not draw table backgrounds.
2. Link text keeps the default link colour instead of the inherited `color:#ffffff` from the wrapping cell (`HtmlStyle.MergeWith` does inherit `Color`, so the value is there — the link painting path overrides it).

## What to do

- Paint `BackgroundColor` of table and cell nodes in the renderer (block background pass, before children/text).
- Let link text use the inherited `TextColor` when the anchor itself sets no colour; keep the underline/link affordance decision separate from the colour.
- Verify in the demo app (maui-devflow MCP, port 10223): the three CTAs should show as black bars with white bold uppercase text.

## Where

- `src/Imapster.HtmlViewer/Rendering/HtmlViewer.cs` (background painting, link text colour)
- `src/Imapster.HtmlViewer/Layout/LayoutEngine.cs` (BackgroundColor already carried on LayoutNode)
- Demo reference HTML: `src/Imapster.HtmlViewer.Demo/ViewModels/MainViewModel.cs` (~503-522, ~540-565, ~636-665)
