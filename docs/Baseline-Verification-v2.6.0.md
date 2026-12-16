# CymruBlazor v2.6.0 — Phase 0 Baseline & API Verification

**Baseline Date:** 2026-12-16  
**Repository Baseline:** `main` (`v2.6.0`, `CHANGELOG.md` entry `2026-12-04`)  
**Package Metadata:**
- `PackageId`: `CymruBlazor`
- `Version`: `2.6.0` (`src/CymruBlazor/CymruBlazor.csproj`, `Directory.Packages.props` `CymruBlazorPackageVersion`)
- `AssemblyVersion` / `FileVersion`: `2.6.0.0`
- `TargetFramework`: `net10.0`
- Versioning policy: Stable 2.x, Semantic Versioning, tag-derived via MinVer (`vX.Y.Z`)

---

## 1. Historical Audit Corrections Verified Against Current Source

| Audit Claim (v1.4.0) | Current Source Status (v2.6.0) | Evidence |
|---|---|---|
| Typography missing desktop/mobile columns | **Addressed** | Demo typography docs include desktop/mobile token columns |
| `CyDialog.Size` unsupported enum endpoints | **Addressed** | `CyDialog` clamps unsupported `ComponentSize` endpoints |
| `CyTextArea` `ShowCharacterCount` without `MaxLength` | **Addressed** | `CyTextArea` validates `MaxLength` is supplied when `ShowCharacterCount` is enabled |
| `CyBrandLogo` Tailwind prototype classes | **Addressed** | `CyBrandLogo` uses CymruBlazor CSS classes/tokens |
| README stylesheet guidance | **Addressed** | `README.md` explicitly names `App.razor` and `wwwroot/index.html` |
| Icon-only `CyButton` composition | **Addressed** | `docs/CymruBlazor-Scaffold-Guide.md` demonstrates `CyButton` + `CyIcon` with `aria-label` |

---

## 2. Public Component & Namespace Inventory (v2.6.0)

| Namespace | Public Components |
|---|---|
| `CymruBlazor.Components.Accessibility` | `CyConfirmDialog`, `CyDialog`, `CyFocusTrap`, `CyLiveRegion`, `CyScreenReaderOnly` |
| `CymruBlazor.Components.Branding` | `CyBrandLogo`, `CyLanguageToggle` |
| `CymruBlazor.Components.Button` | `CyButton` |
| `CymruBlazor.Components.Content` | `CyAccordion`, `CyAccordionItem`, `CyAlert`, `CyAvatar`, `CyAvatarGroup`, `CyBadge`, `CyCard`, `CyCodeBlock`, `CyConfirmationPanel`, `CyDetails`, `CyDragHandle`, `CyEmptyState`, `CyIcon`, `CyInsetText`, `CySortableList<TItem>`, `CyStatCard`, `CySummaryList`, `CySummaryRow`, `CyTaskList`, `CyTimeline`, `CyTimelineItem`, `CyTooltip`, `CyTypography`, `CyWarningCallout` |
| `CymruBlazor.Components.Data` | `CyBarChart`, `CyDataTable<TItem>`, `CyPagination`, `CySparkline`, `CyTable`, `CyTreeNode`, `CyTreeView<TItem>` |
| `CymruBlazor.Components.Feedback` | `CyProgress`, `CySkeleton`, `CySpinner`, `CyToastContainer`, `CyUnsavedChanges` |
| `CymruBlazor.Components.Forms` | `CyCheckbox`, `CyCheckboxGroup<TValue>`, `CyCombobox<TValue>`, `CyDateInput`, `CyDatePicker`, `CyField`, `CyFileUpload`, `CyMultiCombobox<TValue>`, `CyNumberInput<TValue>`, `CyRadio<TValue>`, `CyRadioGroup<TValue>`, `CyRuleBuilder`, `CySegmentedControl<TValue>`, `CySelect<TValue>`, `CySwitch`, `CyTextArea`, `CyTextBox`, `CyValidationSummary` |
| `CymruBlazor.Components.Layout` | `CyActionLink`, `CyBackLink`, `CyBreadcrumb`, `CyBreadcrumbItem`, `CyCenter`, `CyCluster`, `CyCommandGroup`, `CyCommandItem`, `CyCommandPalette`, `CyContainer`, `CyDrawer`, `CyDropdownMenu`, `CyDropdownMenuDivider`, `CyDropdownMenuItem`, `CyDropdownMenuLabel`, `CyFooter`, `CyGrid`, `CyHeader`, `CyHeroBanner`, `CyMenu`, `CyMenuItem`, `CyNavigation`, `CyNavigationItem`, `CyNotificationBell`, `CyPage`, `CyPageHeader`, `CyPageSection`, `CyPopover`, `CySidebar`, `CySkipLink`, `CyStack`, `CyStepper`, `CyTabPanel`, `CyTabs`, `CyToolbar`, `CyUserNav`, `CyWorkspace`, `CyWorkspacePane` |
| `CymruBlazor.Components.Localisation` | `CyLocalizationProvider` |
| `CymruBlazor.Components.Theming` | `CyThemeProvider`, `CyThemeToggle` |

### Services (`AddCymruBlazor()`) and Assets

- **DI Services:** `CymruBlazorOptions`, `ICyDiagnostics`, `IComponentIdGenerator`, `IThemeService`, `ICyLocalizer`, `IPackageVersionService`, `IFocusManager` (`JsFocusManager`), `ILiveRegionRegistry`, `SortableGroupRegistry`, `CyConfirmService` / `ICyConfirmService`, `IToastService`, `IMediator`.
- **Stylesheet:** `_content/CymruBlazor/css/cymrublazor.css` (includes design tokens, CSS `@layer` rules, light/dark/high-contrast themes).
- **Scripts:** `_content/CymruBlazor/js/cymrublazor.js` (optional theme persistence and `prefers-color-scheme` sync). On-demand ES modules (`cymru-overlay.js`, `sortable-list.js`, etc.) are imported automatically by components.

---

## 3. Feature Matrix: Wishlist Scenarios vs. v2.6.0 APIs

| Wishlist Scenario | Existing Component(s) | Coverage Status | Notes & Concrete App Scenarios |
|---|---|---|---|
| Accessible on/off toggle | `CySwitch` | **Covered** | Native `<button type="button" role="switch">` with `aria-checked`, `aria-labelledby`, `Space`/`Enter` toggle, 44x24px target, `@bind-Value` + `OnChange`. Verify `HintText` / `Size` ergonomics in Phase 2/3. |
| Numeric input & range validation | `CyNumberInput<TValue>` | **Covered** | Supports `int`, `long`, `short`, `float`, `double`, `decimal` (and nullable), `Unit` suffix (`aria-describedby`), `Min`, `Max`, `Step`, `Culture`, `InputMode`, custom validation messages. Uses `type="text"` + `inputmode` intentionally for clinical safety. |
| Multi-select coded terms | `CyMultiCombobox<TValue>`, `CyCombobox<TValue>` | **Covered with composition** | Supports `Items`, async `ItemsProvider` with `CancellationToken` & debounce, `SelectedOptions` for chip labels, `MaxResults`, `CloseOnSelect`, `CyComboboxText` localisation. Phase 2 will validate whether rich option templates (code/system display), paging, or explicit error/loading slots are needed. |
| File upload & attachments | `CyFileUpload` | **Covered** | Supports `Accept`, `Multiple`, `MaxFileSize`, `MaxFiles`, `MaxTotalSize`, `Upload` (`CyFileUploadContext`), `AutoUpload`, `MaxParallel`, `OnFilesChanged`, `role="alert"` rejections, polite live announcements. Client checks are advisory; server validation/storage belongs to the app. |
| Rule editing (IF/AND/THEN) | `CyRuleBuilder` | **Covered with composition** | Nested `CyRuleGroup` editor (`All`/`Any`), `CyRuleField`, `CyRuleLimits`, `CyRuleSummary`, `CyRuleValidator`, `CyRuleEdits`, keyboard + pointer reorder. Does not evaluate or execute rules (consumer domain responsibility); THEN actions compose alongside the rule editor. |
| Governance / audit timeline | `CyTimeline`, `CyTimelineItem` | **Covered** | Semantic `<ol>`, `Title`, `TitleTemplate`, `Time`, `DateTime`, `Actor`, `Description`, `BadgeText`, `Colour`, `Icon`, `Actions`, `Items` + `ItemTemplate`. Phase 2 will validate mapping audit diff models. |
| Authoring workspace | `CyWorkspace`, `CyWorkspacePane` | **Covered** | Multi-pane flex layout (`Fill`, `Width`, `MinWidth`, `Collapsible`, `@bind-Collapsed`, `Actions`), stacks below `48rem` (`768px`). Phase 2 will validate narrow-screen collapse/selection ergonomics. |
| Reorderable authoring lists | `CySortableList<TItem>`, `CyDragHandle` | **Covered** | Supports `Group` for cross-list movement (`SortableGroupRegistry`), pointer drag (`sortable-list.js`), keyboard pick-up/move (`Space`/`Arrow`/`Home`/`End`/`Escape`), and `Move up`/`Move down`/`Move to` buttons (WCAG 2.5.7). |
| Data grids for Question Bank / Test Profiles | `CyDataTable<TItem>` | **Covered** | Supports `Items`/`ItemsProvider`, sorting, paging, multi-row `SelectionMode`, `RowActionItems` (`CyDropdownMenu`), `ShowColumnChooser`, search/filtering, `DetailTemplate`, `Responsive` cards. |
