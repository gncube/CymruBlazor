# Authoring Workflow Validation & Verified Gap Register (Phase 2)

**Branch:** `feature/authoring-workflow-validation`  
**Baseline:** `v2.6.0`  
**Validation Suite:** [`AuthoringWorkflowAcceptanceTests.cs`](../tests/CymruBlazor.Tests/Acceptance/AuthoringWorkflowAcceptanceTests.cs)

---

## 1. Validated Authoring Compositions

| Workflow | Shipped Components | Validation Result | Notes |
|---|---|---|---|
| **Test Profile Editor Layout** | `CyWorkspace`, `CyWorkspacePane` | **Validated** | Three-pane layout (`Sections` list, `Fill="true"` editor canvas, `Collapsible="true"` `Preview` pane) passes `ShouldHaveNoMarkupProblems()` and two-way `@bind-Collapsed`. Below `48rem` (`768px`) panes stack in source order. |
| **Question Ordering (Within & Cross-Section)** | `CySortableList<TItem>`, `CyDragHandle`, `SortableGroupRegistry` | **Validated** | `Group` enables cross-list movement via both pointer drag and accessible `Move to` menu alongside `Move up`/`Move down` buttons. `CyReorderEventArgs<TItem>` carries `SourceListId` and `TargetListId`. |
| **Rule Authoring (IF/AND/THEN)** | `CyRuleBuilder`, `CyRuleSummary`, `CyRuleValidator`, `CyRuleEdits` | **Validated** | Nested `All`/`Any` groups, keyboard + drag reordering, live plain-language summary, and advisory `ShowIssues` validation. Rule evaluation and THEN-action execution stay in the consumer domain layer. |
| **Governance Audit Timeline** | `CyTimeline`, `CyTimelineItem` | **Validated** | Audit records map cleanly to `Title`, `Actor`, `Time`, `DateTime`, `BadgeText`, `Colour`, and `Description` (diff summary). |
| **Terminology Multi-Select** | `CyMultiCombobox<TValue>`, `CyOption<TValue>` | **Validated (with minor candidate gaps)** | Async `ItemsProvider` with `CancellationToken` cancellation, `SelectedOptions` for chip labels, and accessible `"Remove {name}"` chip buttons work out of the box. |
| **Document & File-Answer Upload** | `CyFileUpload`, `CyFileUploadContext` | **Validated** | Supports `Accept`, `Multiple`, `MaxFiles`, `MaxFileSize`, `MaxTotalSize`, `Upload` callback, cancellation, and `role="alert"` rejections. Client checks remain advisory only. |
| **Question Bank & Test Profile Lists** | `CyDataTable<TItem>`, `CyDataRowAction<TItem>` | **Validated** | `ShowSearch`, `SelectionMode="CySelectionMode.Multiple"`, `SelectedItems`, and `RowActionItems` (`CyDropdownMenu`) cover list management without adding a separate table variant. |
| **Numeric Range Semantics** | `CyNumberInput<TValue>` | **Verified — No Change Needed** | Uses `type="text"` + `inputmode` + `Unit` (`aria-describedby`) + C# `Min`/`Max`/`Step` validation. Avoids `aria-valuemin`/`max`/`now` (which belong on range widgets, not text/number inputs). |
| **Authoring Toggle Ergonomics** | `CySwitch` | **Verified — No Change Needed** | Supports `@bind-Value`, `OnChange`, `Label`, `HintText`, `Disabled`, native `<button type="button" role="switch">` (`Space`/`Enter`), `aria-checked`, and 44x24px target size. |

---

## 2. Verified Gap Register (Phase 3 Candidates & Deferrals)

| ID | Candidate Area | Status | Evidence & Decision |
|---|---|---|---|
| **GAP-01** | `CyWorkspace` mobile pane switcher / persistence hooks | **Defer / Optional P2** | Current CSS stacking at `< 48rem` + `@bind-Collapsed` covers standard 3-pane authoring. Only add a mobile tab/pane-selector or persistence callback if user testing shows narrow-screen scrolling is excessive. Do **not** add `CySplitPane`. |
| **GAP-02** | Cross-group `CySortableList` movement | **Already Covered** | `CySortableList<TItem>.Group` + `SortableGroupRegistry` + `Move to` menu already supports cross-section movement. No new component or API change needed. |
| **GAP-03** | `CyMultiCombobox` rich option template / metadata / error state | **Resolved (`OptionTemplate`)** | Added `CyMultiCombobox<TValue>.OptionTemplate` (`RenderFragment<CyOption<TValue>>?`) in `feature/v2.7.0-authoring-enhancements` so coded-term UIs can render system/code metadata while keeping `CyOption<TValue>.Text` for chip labels and accessible announcements. Do **not** add `CyTagInput` or `CyMultiSelect<TValue>`. |
| **GAP-04** | Audit-event adapter (`CyAuditTrail`) | **Defer** | Direct mapping onto `CyTimelineItem` (or `CyTimeline.Items` + `ItemTemplate`) covers actor, timestamp, badge, and diff summary without a new `CyAuditTrail` component. |
| **GAP-05** | Graphical rule decision tree (`CyDecisionTree`) | **Defer** | `CyRuleBuilder` + `CyRuleSummary` covers authoring; defer graphical tree pending user-study evidence. |
| **GAP-06** | `CyNumberInput` `aria-valuemin/max/now` | **Rejected (By Design)** | Verified against WAI-ARIA: range attributes do not belong on `<input type="text">`. |
| **GAP-07** | `CySwitch` (`CyToggle` duplicate) | **Rejected (Already Covered)** | `CySwitch` already covers binding, `HintText`, `Space` activation, and `aria-checked`. |
