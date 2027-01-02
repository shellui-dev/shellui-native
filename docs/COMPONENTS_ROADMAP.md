# ShellUI Native Components Roadmap

Prioritized list of components to create for ShellUI Native, aligned with [ShellUI Components](https://github.com/shellui/shell-ui) patterns. All components should follow **compositional patterns** using Dependencies (parent + sub-components) instead of monolithic ChildContent.

Last revised: **2027-01-02** (`0.2.0-beta.2`).

**Status at a glance:** P0–P7 ✅ done · `0.2.0-beta.2`: 90 families, 134 CLI targets, each for MAUI and Avalonia (`0.2.0-beta.1` had 81 / 112; added since: bottom-nav, edge-menu, masked-input, code-block, json-viewer, qr-code, reasoning, tool-call, prompt-suggestions, the sheet parts and 9 blocks. `0.1.0-alpha.2` had 63 / 94; added in beta.1: button-group, input-group, menubar, command, navigation-menu, data-table, chat, form, image-viewer, prev-next-nav and the charts).

---

## Form Sizing Contract

Every single-line form control renders at **40px** high (matches shadcn `h-10` / default `ButtonSize.Default`). Multi-line controls use `MinimumHeightRequest`. Horizontal padding is 12px; vertical padding is 0 when `HeightRequest` is fixed (the fixed height owns the vertical rhythm), 8px when it isn't.

| Component | Height | Padding | Notes |
|-----------|--------|---------|-------|
| `Button` (Default) | 40 (from `ButtonStyle.Height`) | `(16, 0)` | Sm=36 `(12,0)`, Lg=44 `(32,0)`, Icon=40×40. Sizes to content (`HorizontalOptions=Start`) |
| `Input` | 40 | `(12, 0)` | Native `Entry` frame stripped (`ShellPlatform.StripNativeChrome`) — one border only |
| `Select` | 40 | `(12, 0)` | Custom-drawn trigger + floating list (rows 32) since 2026-09-27 |
| `DatePicker` | 40 | `(12, 0)` | Custom-drawn trigger + floating `Calendar` (32px day cells) since 2026-10-02 |
| `TimePicker` | 40 | `(12, 0)` | Custom-drawn trigger + floating hour / minute / AM-PM columns (32px cells) since 2026-10-04 |
| `Textarea` | `MinimumHeightRequest=80` | `(12, 8)` | Multi-line — grows with content |
| `TabsList` | 40 | `(4)` | Triggers fill the remaining 32 |
| `Checkbox` / `RadioGroupItem` | 16×16 | — | Icon-shaped, not a field (shadcn h-4 w-4) |
| `Switch` | 44×24 track, 20 thumb | inset 2 | Thumb travels exactly `44 - 2*2 - 20 = 20` |

**Rule for new form controls:** if it visually sits in a form row next to `Input`, it MUST be 40px tall. If it's a compositional container that hosts its own field (e.g. `Combobox`, `InputOTP`), the inner field carries the 40. Don't rely on platform default heights — MAUI's `Entry` / `Picker` defaults vary wildly across Android / iOS / Windows. When wrapping a platform control in a ShellUI `Border`, call `ShellPlatform.StripNativeChrome` so it doesn't draw a second frame inside ours.

**Menu / list rows** (`DropdownItem`, `Select` items) are 32 tall with `Padding = (8, 0)` inside a panel with 4px padding — shadcn's `px-2 py-1.5` rows.

**Row labels** that sit in a fixed-height row set both `VerticalOptions = Center` and `VerticalTextAlignment = Center`; without the latter a label that gets stretched to the row height draws its text at the top.

**Icon-shaped controls** keep their exact pixel dimensions — those numbers are the design, not a fill. Their outer row is the hit target.

---

## Design Token Contract

Since 2026-09-27 colors live in one place: `ShellTheme` in the `shell` template (`Shell.cs`). It
holds a `Light` and a `Dark` palette keyed by `ShellToken` (ShellUI's CSS variables:
`Background`, `Foreground`, `Card`, `Popover`, `Primary`, `Secondary`, `Muted`, `Accent`,
`Destructive`, `Border`, `Input`, `Ring`, plus `Success` / `Warning` / `Info` / `Overlay`), and
publishes the active palette as app resources (`ShellUIPrimary` Color + `ShellUIPrimaryBrush`
Brush, …) that it swaps on theme change. Values follow ShellUI's default neutral theme.

Components bind with `element.Token(property, ShellToken.X)` (a `SetDynamicResource` wrapper), so a
theme switch or a runtime override repaints everything. The `init` XAML
(`StyleTemplates.ThemeResourceDictionary`) mirrors the same palettes for design-time use.

**Rules:**
- Never write a hex color in a component template — `TemplateContentTests.MAUI_components_use_theme_tokens_not_hardcoded_colors` fails the build. Shadows may use `Colors.Black` with an opacity.
- Need a new role? Add it to `ShellToken`, both palettes and `StyleTemplates` (checked by `StyleTemplatesTests`), then use it.
- Avalonia (Phase 2) maps the same keys to `{DynamicResource ShellUIPrimary}` in its own dictionaries.

---

## Contributor Workflow: demo first, templates generated

Components are written and run as normal C# in `examples/MAUI.Demo/Components/UI/`, then copied
into the CLI templates by a script — the demo always tests exactly what `shellui-native add` installs.

1. Edit or add `examples/MAUI.Demo/Components/UI/<Name>.cs` and exercise it in `MainPage.xaml`.
2. New component? Add it to `NEW` in `scripts/sync-templates.py` (registry key, display name, category, tags).
3. `python scripts/sync-templates.py` — rewrites each `<Name>Template.cs` content string (namespace
   placeholder restored, quotes escaped) and recomputes `shell` / `icon` / `element-extensions` / `button`
   dependencies from the code. Running it twice writes nothing.
4. Register new templates in `ComponentRegistry`, then `dotnet test`.

Icons: `python scripts/generate-icons.py` regenerates `Icon.cs` from the ShellIcons catalog
(`../../icons/shell-icons`); edit its `ICONS` list to change the curated set.

---

## Architectural Pattern: Dependencies over ChildComponent

**ShellUI Blazor approach:** Parent components use `CascadingValue` to provide themselves; child components use `[CascadingParameter]` to consume the parent. This enables:

- **Compositional API**: `Dialog` + `DialogTrigger` + `DialogContent` instead of a single `Dialog` with internal slots
- **Flexible layout**: Children can be placed anywhere in the tree
- **State sharing**: Parent holds state (Open, Value); Trigger/Content react to it

**ShellUI Native (MAUI) equivalent:** Use `Dependencies` in `ComponentMetadata` so `shellui-native add dialog` auto-installs `dialog-trigger`, `dialog-content`, etc. Children find parent via visual tree: `this.FindParentOfType<Dialog>()` or similar.

### Pattern Structure (from ShellUI)

| Parent | Sub-components (Dependencies) | Usage |
|--------|------------------------------|-------|
| Dialog | DialogTrigger, DialogContent, DialogHeader, DialogFooter, DialogTitle, DialogDescription, DialogClose | Modal overlay |
| Drawer | DrawerTrigger, DrawerContent | Slide-out panel |
| Sheet | SheetTrigger, SheetContent | Bottom/top sheet |
| Dropdown | DropdownTrigger, DropdownContent, DropdownItem | Dropdown menu |
| Popover | PopoverTrigger, PopoverContent | Popover overlay |
| Tabs | TabsList, TabsTrigger, TabsContent | Tabbed navigation |
| Accordion | AccordionItem, AccordionTrigger, AccordionContent | Expandable sections |
| Collapsible | CollapsibleTrigger, CollapsibleContent | Expand/collapse |
| Select | SelectTrigger, SelectContent, SelectItem | Select dropdown |
| HoverCard | HoverCardTrigger, HoverCardContent | Hover popover |
| ContextMenu | ContextMenuTrigger, ContextMenuContent, ContextMenuOption | Context menu |
| Card | CardHeader, CardContent, CardFooter | *(Already implemented)* |

---

## Priority Tiers

### P0 — Critical (Core UX) ✅ Mostly done
| Component | Status | Dependencies | ShellUI Ref |
|----------|--------|--------------|-------------|
| shell | ✅ Done | — | Shell |
| button | ✅ Done | button-variants | Button |
| button-variants | ✅ Done | — | ButtonVariants |
| input | ✅ Done (height fix 2026-08-29) | — | Input |
| label | ✅ Done | — | Label |
| checkbox | ✅ Done | — | Checkbox |
| switch | ✅ Done | — | Switch |
| card | ✅ Done | card-header, card-content, card-footer | Card |
| card-header | ✅ Done | — | CardHeader |
| card-content | ✅ Done | — | CardContent |
| card-footer | ✅ Done | — | CardFooter |
| separator | ✅ Done | — | Separator |
| badge | ✅ Done | — | Badge |
| progress | ✅ Done | — | Progress |
| alert | ✅ Done | — | Alert |

---

### P1 — High (Modal / Overlay patterns) ✅ Done
*Compositional: Parent + Trigger + Content. Needed for most app flows.*

| Component | Status | Dependencies | ShellUI Ref | Notes |
|-----------|--------|--------------|-------------|-------|
| **dialog** | ✅ Done | dialog-trigger, dialog-content, dialog-header, dialog-footer, dialog-title, dialog-description, dialog-close | Dialog | Modal overlay, center screen |
| **drawer** | ✅ Done | drawer-trigger, drawer-content | Drawer | Slide-out from side (Bottom/Left/Right/Top) |
| **sheet** | ✅ Done | sheet-trigger, sheet-content | Sheet | Similar to Drawer, bottom sheet variant |
| **dropdown** | ✅ Done | dropdown-trigger, dropdown-content, dropdown-item | Dropdown | Menu dropdown. Item hit target raised to 40px 2026-08-29 |
| **popover** | ✅ Done | popover-trigger, popover-content | Popover | Floating content popover |

---

### P2 — High (Form completeness) ✅ Done
*Essential form controls for full form coverage.*

| Component | Status | Dependencies | ShellUI Ref | Notes |
|-----------|--------|--------------|-------------|-------|
| **textarea** | ✅ Done | — | Textarea | Multi-line text input |
| **select** | ✅ Done | — | Select | Custom-drawn trigger + floating list at the 40px baseline (native `Picker` dropped 2026-09-27) |
| **slider** | ✅ Done | — | Slider | Range input |
| **radio-group** | ✅ Done | radio-group-item | RadioGroup | Radio button group. Item checked-border fixed 2026-08-29 |
| **date-picker** | ✅ Done | calendar | DatePicker | Custom trigger + floating `calendar` (2026-10-02) |
| **time-picker** | ✅ Done | — | TimePicker | Custom trigger + hour / minute / AM-PM columns (2026-10-04) |

---

### P3 — Medium (Navigation & Layout) ✅ Done — merged in PR #3
*See [DEVELOPMENT_PLAN.md § Phase 1c](./DEVELOPMENT_PLAN.md) for scope, order, and exit criteria.*

| Component | Priority | Dependencies | ShellUI Ref | Notes |
|-----------|----------|--------------|-------------|-------|
| **collapsible** ✅ | P3.1 (build first — primitive) | collapsible-trigger, collapsible-content, element-extensions | Collapsible | Single expand/collapse — the `IsOpen` + animation primitive `accordion-item` composes on top of. |
| **accordion** ✅ | P3.2 | accordion-item, accordion-trigger, accordion-content, element-extensions | Accordion | Multiple sections. `Type=Single` (radio-style) or `Multiple`. |
| **tabs** ✅ | P3.3 | tabs-list, tabs-trigger, tabs-content, element-extensions | Tabs | Tab bar + one visible panel. Trigger MUST render at the 40px baseline (row-level control). |
| **breadcrumb** ✅ | P3.4 | breadcrumb-item | Breadcrumb | Nav trail with separator between items. |
| **skeleton** ✅ | P3.5 | — | Skeleton | Animated grey block, sized by parent — use for perceived-perf on lists. |
| **scroll-area** ✅ | P3.6 | — | ScrollArea | `ScrollView` wrapper. Cross-platform scrollbar styling is thin — consider whether this is worth the wrapper vs documenting native `ScrollView`. |

---

### P4 — Medium (Feedback & Overlays) ✅ Done
| Component | Priority | Dependencies | ShellUI Ref | Notes |
|-----------|----------|--------------|-------------|-------|
| **tooltip** ✅ | P4.1 | shell | Tooltip | Done 2026-10-02 (floats in the page layer) |
| **toast** ✅ | P4.2 | shell, icon, button | Sonner | Done 2026-09-27 — `Toaster` host + static `Toast.Show/Success/Error/...` |
| **spinner** ✅ | P4.3 | shell, icon | Loading | Done 2026-09-27 as `spinner` (Loading's spinner variant) |
| **alert-dialog** ✅ | P4.4 | shell, element-extensions, button | AlertDialog | Done 2026-09-27 — `ShowAsync()` returns the choice |
| **hover-card** ✅ | P4.5 | shell, hover-card-trigger, hover-card-content | HoverCard | Done 2026-10-02 |

---

### P5 — Lower (Data Display) ✅ Done
| Component | Priority | Dependencies | ShellUI Ref | Notes |
|-----------|----------|--------------|-------------|-------|
| **avatar** ✅ | P5.1 | shell, icon | Avatar | Done 2026-09-27 |
| **table** ✅ | P5.2 | shell | Table | Done 2026-10-05 — one template (Table, TableHeader, TableRow, TableHead, TableCell); hover, selection, caption, sideways scroll |
| **empty-state** ✅ | P5.3 | shell, icon | EmptyState | Done 2026-10-04 — icon tile, title, description, action row, optional dashed border |
| **callout** ✅ | P5.4 | shell, icon | Callout | Done 2026-10-04 — Info / Warning / Danger / Tip / Default, tinted background |
| **pagination** ✅ | P5.5 | shell, icon | Pagination | Done 2026-10-04 — previous/next, sibling window, ellipses |
| **toggle** ✅ | — | shell, icon | Toggle | Done 2026-10-04 — pressed-state button (Default / Outline) |

---

### P6 — Lower (Advanced) ✅
| Component | Priority | Dependencies | ShellUI Ref | Notes |
|-----------|----------|--------------|-------------|-------|
| **context-menu** ✅ | P6.1 | shell, icon, element-extensions | ContextMenu | Done 2026-10-05 — one template; opens at the pointer on right-click, under the trigger on long-press |
| **carousel** ✅ | P6.2 | shell, icon | Carousel | Done 2026-10-05 — one template; swipe, arrows, dots, loop, auto-play |
| **stepper** ✅ | P6.3 | shell, icon, button | Stepper | Done 2026-10-05 — one template (Stepper + StepperStep) with built-in navigation |
| **resizable** ✅ | P6.4 | shell | Resizable | Done 2026-10-11 — one template (Resizable + ResizablePanel); drag the divider, nests for both directions |
| **navbar** ✅ | P6.5 | shell, icon, element-extensions | Navbar | Done 2026-10-11 — one template (Navbar + NavbarItem); links collapse into a menu under the bar |
| **sidebar** ✅ | P6.6 | shell, icon, element-extensions | Sidebar | Done 2026-10-11 — one template (Sidebar, SidebarGroup, SidebarItem); collapses to an icon rail |

---

### P7 — Optional (Charts, Pickers, etc.)
| Component | Priority | Notes |
|-----------|----------|-------|
| **chart** ✅ | P7 | Done 2026-10-13, MAUI and Avalonia — drawn natively with no library: bar, line, area, pie / donut, radar and radial charts on a shared `chart` core (axes, legend, tooltip, animation), colored from five new theme tokens |
| combobox ✅ | P7 | Done 2026-10-04 — Select with a filter field, Enter picks the first match |
| **file-upload** ✅ | P7 | Done 2026-10-11, MAUI and Avalonia — drop zone, platform file picker, list of picked files |
| input-otp ✅ | P7 | Done 2026-10-04 — slots over one hidden field (paste / autofill / numeric keyboard) |
| **date-range-picker** ✅ | P7 | Done 2026-10-11, MAUI and Avalonia — one calendar, start then end; `Calendar` gained `RangeStart` / `RangeEnd` |
| toggle-group ✅ | — | Done 2026-10-05 — single or multiple selection, Default / Outline |
| number-input ✅ | — | Done 2026-10-05 — − / + buttons, min / max clamp, decimal value |
| tag-input ✅ | — | Done 2026-10-05 — chips with remove, Enter / comma / semicolon to commit |
| kbd ✅ | — | Done 2026-10-05 |
| stat-card ✅ | — | Done 2026-10-05 — title, value, trend pill, description, icon |
| timeline ✅ | — | Done 2026-10-05 — dot or icon markers joined by a line |
| multi-select ✅ | — | Done 2026-10-05 — searchable, chips in the trigger, panel stays open while picking |
| tree-view ✅ | — | Done 2026-10-05 — nested items, expand / collapse, selection |
| copy-button ✅ | P7 | Done 2026-10-05 — clipboard copy with a check confirmation |
| link-card ✅ | — | Done 2026-10-05 — tappable card that can open a URL |
| aspect-ratio ✅ | — | Done 2026-10-05 |
| wrap-layout ✅ | — | Done 2026-10-05 — wrapping layout used by tag-input and the demo's button rows |
| theme-toggle ✅ | P7 | Done — `ThemeToggle` component |
| **blocks** ✅ | — | Done 2026-10-16, MAUI and Avalonia — numbered presets like ShellUI's `dashboard-01`, installed to `Components/Blocks`: `bottom-nav-01`…`05`, `edge-menu-01` |
| **edge-menu** ✅ | — | Done 2026-10-16, MAUI and Avalonia — native only: a handle on a screen edge slides out a rail of tool tiles; Default / Solid, left or right, optional dimming |
| **bottom-nav** ✅ | — | Done 2026-10-16, MAUI and Avalonia — native only (ShellUI for Blazor has none): Default, Pill, Floating, Lifted and Expanding styles, badges and dots, a raised action button, avatar items, hide on scroll, the safe area under the bar |
| **Slots and states** ✅ | — | Done 2026-10-18, MAUI and Avalonia — `DataTableColumn.Cell` (views in cells), `ButtonSize.Inline`, `SheetHeader` / `SheetTitle` / `SheetDescription` / `SheetFooter`, `CardHeader.Action` and title-line items, `StatCard.ValueTone` / `IsLoading` / `Size` and a wrapping value row, `Variant="Password"` (show / hide button) on input and input-group, `Receipt` / `ListChecks` / `CalendarClock` / `KeyRound` icons, theme tokens on spans, and (MAUI) the page layer set up before a page's views load |
| **Hybrid theme sync** ✅ | [#29](https://github.com/shellui-dev/shellui-native/issues/29) | Done — [BLAZOR_HYBRID.md](./BLAZOR_HYBRID.md) has a component that keeps `ShellTheme` and the Blazor theme on the same side, and how to carry your own colors over |
| **page blocks** ✅ | — | Done, MAUI and Avalonia — `auth-01`, `settings-01` and `not-found-01`, named like the ShellUI ones |
| **reasoning · tool-call · prompt-suggestions** ✅ | — | Done, MAUI and Avalonia — the parts of an AI chat, to use with `chat` |
| **masked-input · code-block · json-viewer** ✅ | — | Done, MAUI and Avalonia — ports of the ShellUI components. `ShellTheme.MonoFont` sets the font for code |
| **qr-code** ✅ | — | Done, MAUI and Avalonia — drawn as shapes from the QRCoder package; the first component with a NuGet dependency, which `add` and `update` reference in the project |
| **Corners and font** ✅ | — | Done, MAUI and Avalonia — `ShellTheme.Radius` and `ShellTheme.Font` restyle every component, as `--radius` and `--font-sans` do on the web |
| **Accessibility** ✅ | — | Done, MAUI (Windows) and Avalonia — pressable components, and the options, days and buttons inside them, report their role, name and state to UI Automation (Narrator, UI tests) and can be invoked, toggled, selected or opened; `ShellRole` for your own controls |

---

## Existing Components: Alignment Checklist

Components that should be reviewed for consistency with the compositional pattern:

| Component | Current | Target | Action |
|-----------|---------|--------|--------|
| **Card** | ✅ Uses Dependencies (card-header, card-content, card-footer) | Keep | Card uses [ContentProperty("Children")] so XAML `<Card><CardHeader/><CardContent/><CardFooter/></Card>` works. Sub-components are layout slots (compositional). |
| **Button** | ✅ Uses Dependencies (button-variants) | Keep | Single component + variants; no Trigger/Content pattern. Correct. |
| **Alert** | No sub-components | Keep | Standalone feedback; no composition needed. |

**No breaking changes needed** for current components. New components (Dialog, Drawer, etc.) will follow the Trigger/Content pattern from the start.

---

## Implementation Notes

### Parent-finding in MAUI
For Trigger/Content components to talk to their parent:
```csharp
// Extension method (add to shared utilities)
public static T? FindParentOfType<T>(this Element element) where T : Element
{
    var parent = element.Parent;
    while (parent != null)
    {
        if (parent is T match) return match;
        parent = parent.Parent;
    }
    return null;
}
```

### DRY / SOLID
- **Single template per component** — one `.cs` file per logical component
- **Shared enums/variants** — `ButtonVariants`, `AlertVariant`, etc. in `Variants/` folder
- **Design tokens** — bind colors with `.Token(property, ShellToken.X)`; never hardcode a hex (see Design Token Contract)
- **Composition over configuration** — prefer Trigger+Content over `IsModal`/`RenderMode` flags
- **Minimal surface** — only expose properties that map to real use cases

### Clean API (per ShellUI)
```xml
<!-- Good: compositional -->
<ui:Dialog IsOpen="{Binding IsOpen}" OpenChanged="OnOpenChanged">
    <ui:DialogTrigger>
        <ui:Button Text="Open" />
    </ui:DialogTrigger>
    <ui:DialogContent>
        <ui:DialogHeader>
            <ui:DialogTitle Text="Title" />
        </ui:DialogHeader>
        <Label Text="Body content" />
        <ui:DialogFooter>
            <ui:Button Text="Close" Clicked="Close" />
        </ui:DialogFooter>
    </ui:DialogContent>
</ui:Dialog>
```

---

## Order of Implementation

**Shipped in `0.1.0-alpha.1`** (see [DEVELOPMENT_PLAN.md](./DEVELOPMENT_PLAN.md) and
[RELEASE_NOTES.md](./RELEASE_NOTES.md)): P0–P5, P6 context-menu / carousel / stepper, and the
P7 items marked ✅ above — 58 families, 89 CLI targets, MAUI only.

**Shipped in `0.1.0-alpha.2`:** Phase 2 (an Avalonia version of every component), then
resizable, navbar, sidebar, date-range-picker and file-upload on both platforms — 63 families,
94 CLI targets. From here on a component lands on both platforms together.

**After `0.1.0-alpha.2`, from ShellUI's Blazor set** (both platforms): button-group ✅,
input-group ✅ and menubar ✅ (2026-10-11), then command ✅ (with a command palette) and
navigation-menu ✅, then data-table ✅ (client-side filter, sort, selection and pages;
2026-10-12), then chat ✅ and form ✅, then image-viewer ✅ and prev-next-nav ✅ (2026-10-13;
73 families, 104 CLI targets), then the charts ✅ (bar, line, area, pie / donut, radar,
radial; 80 families, 111 CLI targets).

**Backlog:** moving icons to the ShellIcons packages, now that the CLI can add NuGet packages.
Not in the native data-table yet: row actions and server-side paging.
