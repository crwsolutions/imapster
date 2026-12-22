---
title: "Support CSS float:left in HtmlViewer layout so email CTA buttons size to their content"
kind: improvement
status: pending
created: 2026-12-22
summary: "The HtmlViewer ignores CSS float, so marketing-email CTA tables (style=\"float:left\") stretch to the full container width; in Outlook they shrink to the button content. Verified in the demo Adidas mail after the CTA rendering task."
---

## Why

After the CTA rendering fix (`bgcolor`, blockification), the three demo Adidas CTAs render as full-width black bars (640px) instead of compact buttons: the button table carries `style="float:left"` which the layout engine ignores, so it fills the container width. Outlook and browsers size the floated table to its content.

Evidence: demo app screenshot after the fix; probe layout shows the CTA table at w=640 (container width) with content only ~110px wide.

## What to do

Handle `float: left/right` for block nodes in LayoutEngine (LayoutBlockNode / ResolveInnerWidth): a floated block sizes to its content and sits at the line start/end, with following blocks flowing beside it (or at least not stretching to full width). At minimum, shrink a floated table to its content width so CTA buttons look like buttons.

## Where

- `src/Imapster.HtmlViewer/Layout/LayoutEngine.cs` (LayoutBlockNode, CalculateBlockChildXPosition)
- `src/Imapster.HtmlViewer/Parsing/HtmlParser.cs` (`float` property is not parsed into HtmlStyle)
- Demo reference: `src/Imapster.HtmlViewer.Demo/ViewModels/MainViewModel.cs` (~504, `style="float:left"` on the CTA table)
