---
version: 1
name: Draftroom
description: A focused desktop writing workspace with paper-like, charcoal, and cyberpunk themes.
colors:
  light-primary: "#1557A0"
  light-secondary: "#8338EC"
  light-tertiary: "#9E004A"
  light-muted-text: "#5C6572"
  dark-background: "#09090B"
  dark-primary: "#A78BFA"
  dark-secondary: "#34D399"
  cyberpunk-light-background: "#FAF6ED"
  cyberpunk-light-primary: "#1557A0"
  cyberpunk-light-muted-text: "#5C6572"
  cyberpunk-dark-background: "#0B0916"
  cyberpunk-dark-primary: "#00F5D4"
  cyberpunk-dark-secondary: "#F72585"
  cyberpunk-dark-tertiary: "#FF9E00"
  archive-background: "#E4DED0"
  archive-paper: "#F0EBE1"
  archive-primary: "#23457E"
  archive-ink: "#18233A"
typography:
  interface:
    fontFamily: "Avalonia Fluent platform sans-serif"
  editorial:
    fontFamily: "Georgia"
  screenplay:
    fontFamily: "Courier New"
rounded:
  sm: "0.25rem"
  DEFAULT: "0.375rem"
  lg: "0.5rem"
  full: "9999px"
spacing:
  control-gap: "0.5rem"
  panel-padding: "1rem"
  workspace-gutter: "1.25rem"
---

# Draftroom Design System

## Overview

### Creative North Star

Draftroom keeps the manuscript readable while giving writers a choice of visual atmosphere. The Light and Dark themes stay restrained; Cyberpunk Dark adds vivid neon accents, and Cyberpunk Light pairs its warm paper background with saturated blue, violet, and magenta accents.

### Product context and register

- **Audience and primary job:** Screenwriters and other narrative writers drafting, structuring, and reviewing a script in a local-first desktop app.
- **Usage scene:** Long writing sessions on desktop, with the manuscript kept visually dominant and planning tools available at either side.
- **Register:** Quiet editorial utility. Controls stay compact and plain; scene and revision accents carry meaning.
- **Memorable signature:** A centered screenplay surface framed by collapsible story and research panes; active story state follows the selected theme.
- **Restraint:** Avoid gradients, heavy shadows, decorative imagery, and dense chrome around the writing page.
- **Anti-references:** Generic glossy dashboards, dark high-contrast editor chrome, and oversized rounded cards; these add fatigue or pull attention away from the script.
- **Token ownership/runtime mapping:** `MainWindow.axaml` owns Avalonia light/dark theme resources and shared control styles. This file documents those values and intent; the runtime resources are canonical.

## Colors

`MainWindow.axaml` is the source of truth for five runtime palettes: Archive, Light, Dark, Cyberpunk Light, and Cyberpunk Dark. Archive uses warm cream work surfaces, a slightly lighter screenplay sheet, navy ink, and restrained blue rules. Light uses a cool blue-gray workspace with blue, violet, and magenta accents. Dark uses charcoal surfaces with lavender and green accents. Cyberpunk Light uses warm paper surfaces with high-contrast blue, violet, and magenta accents. Cyberpunk Dark uses deep violet-black surfaces with teal, pink, and amber accents. Muted foregrounds in both light themes meet readable contrast on their paper surfaces. Beat-card colors keep five semantic identities and remap their names and shades when the theme changes.

## Typography

The interface follows Avalonia Fluent's platform sans-serif for legible controls and body copy. Georgia is used sparingly for project titles and editorial headings. Courier New remains on the screenplay editor and page previews so screenplay alignment stays stable across supported platforms. External fonts are not bundled.

## Layout

The desktop workspace has a beat board, a dominant writing surface, and Story Tools. The writing surface receives the largest share of flexible width. Side panes remain independently collapsible and resizable, and the window can be resized down to a 900 by 600 logical-pixel minimum. The screenplay page keeps its standard proportions and can scroll horizontally when a compact window leaves insufficient space.

## Elevation & Depth

Hierarchy comes from surface changes and fine outlines. The manuscript remains distinct from the surrounding workspace in each theme; the cyberpunk themes use stronger accent outlines as part of their visual identity.

## Shapes

Controls use compact corners, story cards use rounded rectangles, and pane toggles are circular. Active states use the current theme’s primary accent and tint.

## Components

### Foundational visual states

Shared button, input, tab, and card styles live in `MainWindow.axaml`. Story Tools use exclusive, keyboard-readable radio tabs. Hover and focus use the primary accent; selected tabs expose their checked state and use the primary tint. Text remains selectable on the manuscript, whose fixed-width type and page geometry are product behavior.

### Buttons and actions

Ghost actions use a thin outline and quiet surface; primary actions follow the active palette. Toolbar and tab actions retain clear labels and their existing commands.

### Navigation and data display

Scene beats, characters, relationships, and research stay in their current panes. Beat-card color identities adapt to the selected theme. The central screenplay stays visually calm and readable.

### Forms and overlays

Inputs use a white or theme surface, thin border, and compact padding. Existing dialogs and recovery flows retain their current behavior.

### Iconography

Existing text glyphs and Unicode symbols are retained; icon-only actions keep tooltips.

### Motion

No decorative motion. Pane changes are immediate so the writing layout remains predictable.

### Content and data visualization

Interface labels use plain language. Screenplay content remains monospaced; status and metadata use the interface font and muted colors.

## Do's and Don'ts

- **Do:** Keep the script page the strongest, quietest surface in the workspace.
- **Do:** Keep text contrast readable in all light themes and preserve semantic beat colors across theme changes.
- **Don't:** Add shadows or gradients to create hierarchy.
- **Don't:** let application chrome use screenplay typography or screenplay formatting change with the UI theme.
