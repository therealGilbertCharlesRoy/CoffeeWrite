---
version: 1
name: Draftroom
description: A quiet, paper-like desktop workspace for screenwriters and story builders.
colors:
  primary: "#346350"
  on-primary: "#FFFFFF"
  primary-hover: "#3F6656"
  primary-tint: "#EBF3EE"
  secondary: "#5F588B"
  secondary-tint: "#F0EEF8"
  tertiary: "#8A4830"
  tertiary-tint: "#FAF0EB"
  dark-background: "#202427"
  dark-pane: "#272C29"
  dark-toolbar: "#2E3134"
  dark-surface: "#303539"
  dark-border: "#49504B"
  dark-text: "#EFF1F4"
  dark-text-secondary: "#C0C9C2"
  dark-primary: "#A0D1BA"
  dark-secondary: "#CEC5FF"
  dark-tertiary: "#FFB59C"
  script-paper: "#FFFFFF"
  script-ink: "#191C1F"
  background: "#F8F9FD"
  surface: "#FFFFFF"
  surface-subtle: "#F2F3F7"
  border: "#C0C9C2"
  text: "#191C1F"
  text-secondary: "#414944"
  text-muted: "#717974"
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

Draftroom is a writer's desk made from clean paper, index cards, and restrained studio tools. Its surfaces are flat and light, with fine borders, calm typography, and small color cues that make the story structure easy to scan without competing with the screenplay.

### Product context and register

- **Audience and primary job:** Screenwriters and other narrative writers drafting, structuring, and reviewing a script in a local-first desktop app.
- **Usage scene:** Long writing sessions on desktop, with the manuscript kept visually dominant and planning tools available at either side.
- **Register:** Quiet editorial utility. Controls stay compact and plain; scene and revision accents carry meaning.
- **Memorable signature:** A clear white screenplay page framed by a pale desk surface, with sage marking the active story state.
- **Restraint:** Avoid gradients, heavy shadows, decorative imagery, and dense chrome around the writing page.
- **Anti-references:** Generic glossy dashboards, dark high-contrast editor chrome, and oversized rounded cards; these add fatigue or pull attention away from the script.
- **Token ownership/runtime mapping:** `MainWindow.axaml` owns Avalonia light/dark theme resources and shared control styles. This file documents those values and intent; the runtime resources are canonical.

## Colors

Light mode uses a cool paper-white workspace (`background`, `surface`, `surface-subtle`) with a sage primary (`primary`) and fine green-gray borders (`border`). Lavender and blush tints identify secondary story information and revision context. Dark mode remaps the same semantic resources to charcoal surfaces and light sage/lavender accents. The screenplay sheet and its black Courier text remain paper-like in both modes.

## Typography

The interface follows Avalonia Fluent's platform sans-serif for legible controls and body copy. Georgia is used sparingly for project titles and editorial headings. Courier New remains on the screenplay editor and page previews so screenplay alignment stays stable across supported platforms. External fonts are not bundled.

## Layout

The desktop workspace has a story map, a dominant writing surface, and Story Tools. The writing surface receives the largest share of flexible width. Side panes remain independently collapsible and resizable. The top bar and formatting controls use compact rows; the manuscript is centered on a pale canvas with consistent page margins.

## Elevation & Depth

Hierarchy comes from flat surface changes and one-pixel outlines. Cards and tool panels have no ambient shadow. The white manuscript remains distinct from the pale workspace in both themes.

## Shapes

Controls use 4px corners, story cards use 6px corners, and the pane toggles are circular. Borders are thin and muted; active state uses a sage outline or tint rather than a glow.

## Components

### Foundational visual states

Shared button, input, tab, and card styles live in `MainWindow.axaml`. Hover and focus use the primary accent; selected tabs use the primary tint. Text remains selectable on the manuscript, whose fixed-width type and page geometry are product behavior.

### Buttons and actions

Ghost actions use a thin outline and quiet surface; primary actions use flat sage. Toolbar and tab actions retain their existing labels and commands.

### Navigation and data display

Scene beats, characters, relationships, and research stay in their current panes. Pastel accents indicate story grouping; the central screenplay stays neutral.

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
- **Do:** Use sage for active state and lavender or blush only for meaningful story context.
- **Don't:** Add shadows or gradients to create hierarchy.
- **Don't:** let application chrome use screenplay typography or screenplay formatting change with the UI theme.
