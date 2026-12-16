# CymruBlazor Documentation and Feature Implementation Plan

**Status:** Proposed, based on repository state at v2.6.0 (2026-12-16)  
**Inputs:** `GenomicsHandbook/docs/CymruBlazor-Documentation-Audit.md` and `GenomicsHandbook/docs/CymruBlazor-Missing-Components.md`  
**Scope:** Reconcile the two source documents against this checkout, then prioritize documentation work and remaining component opportunities.

The attached documents are inputs, not instructions. Their statements describe different snapshots: the documentation audit targets v1.4.0, and the missing-components list describes an application using v2.6.0. This plan uses the current CymruBlazor checkout and its `CHANGELOG.md` as the implementation baseline. It does not assume that every wishlist entry is still missing.

## 1. Current-state reconciliation

The repository changelog identifies v2.6.0 (2026-12-04) as the latest release. The README says the package is stable 2.x and targets .NET 10. The scaffold guide is behind at v2.1.0. The older v1.4.0 audit is therefore useful as a list of historical documentation defects, but its version and several component-gap claims are stale.

### Already implemented in this checkout

| Wishlist capability | Existing implementation | Plan treatment |
|---|---|---|
| Accessible on/off toggle | `CySwitch` | Improve examples and verify the current API supports authoring scenarios. |
| Numeric input | `CyNumberInput<TValue>` | Document as the editor for numeric answers and validation. |
| Multi-select coded terms | `CyCombobox<TValue>`, `CyMultiCombobox<TValue>` | Document selection, async search and localization behavior; investigate domain-specific adapters only if needed. |
| File upload | `CyFileUpload` | Document usage and validation limits for associated documents and questionnaire attachments. |
| Rule editing | `CyRuleBuilder` | Document it as a rule editor; do not imply it evaluates clinical rules or generates execution logic. |
| Governance timeline | `CyTimeline`, `CyTimelineItem` | Document composition for audit entries. |
| Authoring workspace | `CyWorkspace`, `CyWorkspacePane` | Assess against the persistent editor preview use case before proposing new layout primitives. |
| Reorderable authoring lists | `CySortableList<TItem>`, `CyDragHandle` | Document its accessible pointer/keyboard alternatives and assess cross-section movement. |
| Data grids | `CyDataTable<TItem>` | Use for tabular authoring lists and confirm features before adding table variants. |
| Existing v1.4 form/overlay work | `CyRadioGroup`, `CyRadio`, `CyTextArea`, `CyDateInput`, `CyDialog`, `CyTooltip`, `IToastService` | Retain as core scaffold-guide examples and API catalogue entries. |

### Audit findings already addressed

The following proposed fixes are present in the current code or documentation history: typography documentation has desktop/mobile columns; `CyDialog.Size` clamps unsupported enum endpoints; `CyTextArea` validates that `MaxLength` is supplied with `ShowCharacterCount`; `CyBrandLogo` no longer uses Tailwind prototype classes; README stylesheet guidance names `App.razor` and `wwwroot/index.html`; and the scaffold guide demonstrates `CyButton` composed with `CyIcon` for icon-only actions. Confirm these remain accurate as part of documentation work, but do not reimplement them without evidence of regression.

## 2. Goals and non-goals

### Goals

1. Make the scaffold guide describe the currently released package and current component inventory.
2. Turn the audit's scattered consumer guidance into practical, copyable recipes for modern Blazor applications.
3. Directly address Test Profile, Question Bank, and Questionnaire authoring needs using existing components first.
4. Define a small, evidence-based set of potential component enhancements where existing APIs do not cover the need.
5. Preserve the library's accessibility, localization, design-token, package compatibility, and release practices.

### Non-goals

- Repeating the already shipped v1.4-to-v2.6 component roadmap.
- Building GenomicsHandbook application features inside the component library.
- Making clinical rule execution, terminology validation, document storage, or authorization policy library responsibilities.
- Adding a second component whose behavior is already adequately provided by an existing component.

## 3. Delivery phases

### Phase 0 — Baseline and API verification

**Purpose:** Establish an accurate, reviewable scope before changing documentation or APIs.

Tasks:

- Record the current package version from `CHANGELOG.md` and package metadata; synchronize the scaffold guide's status/version examples with the repository's current stable release policy.
- Inventory public component parameters, required services, namespaces, localization models, and any JS/CSS assets for components named in both source documents.
- Compare the wishlist scenarios against `CyWorkspace`, `CySortableList`, `CyRuleBuilder`, `CyMultiCombobox`, `CyTimeline`, `CyFileUpload`, and `CyDataTable` APIs.
- Mark each proposed gap as **covered**, **covered with composition**, **partial**, or **unmet**. Record concrete app scenarios for all partial/unmet items.
- Confirm historical audit corrections against current source before carrying them forward.

**Exit criteria:** A checked feature matrix and no proposed duplicate component without a documented API gap.

### Phase 1 — Documentation corrections and adoption recipes

**Priority:** P0, documentation-only, additive.

Tasks:

- Update `docs/CymruBlazor-Scaffold-Guide.md` from v2.1.0 to the current stable release represented in the repository.
- Expand namespace and component tables to include current public components, particularly `CymruBlazor.Components.Feedback`, `CyDataTable<TItem>`, advanced forms, layout/workspace, and timeline components.
- Add a modern Blazor Web App setup recipe covering interactive render modes and prerendering boundaries. Explain that components needing browser interop become interactive and that hosts and layouts have distinct responsibilities.
- Add a correct application shell recipe: `CyThemeProvider`, skip link first, header/navigation, `<main id="main-content" tabindex="-1">` containing `@Body`, and root toast/live-region placement.
- Add a theme persistence and initial-render guidance section, clearly distinguishing server prerendering from browser-side persisted preference application.
- Add a WCAG consumer-layout checklist for skip-link order, main landmark, live region, dialog/tooltip keyboard interactions, focus return, and minimum target sizing.
- Add a localization recipe using consumer-owned English/Welsh resources or service values to populate component text parameters, with links to the existing localization provider/localizer approach.
- Add recipes for a clinical form, review summary, authoring workspace, rule authoring, timeline, searchable terminology, and document upload, reusing existing components.
- Explain that `CyFileUpload` client validation is advisory and server-side validation/storage remains the consuming application's responsibility.
- Align README and scaffold guide release links, target framework, stylesheet path, package/CPM example, and current NuGet version policy.

**Deliverables:** Updated scaffold guide and README; recipes in `docs/Recipes.md` or a linked authoring-focused guide; API references that match public code.

**Acceptance criteria:** All snippets compile conceptually against current APIs; no stale preview versions, legacy `_Host.cshtml` setup, or v1.4-only inventory remains; bilingual guidance matches current localization mechanisms.

### Phase 2 — Authoring workflow validation and composition guidance

**Priority:** P1, use-case validation before API expansion.

Tasks:

- Validate a Test Profile editor layout using `CyWorkspace` panes for form/list/inspector or preview, including narrow-screen collapse behavior.
- Validate question ordering using `CySortableList`; establish whether reordering across sections is supported and whether the accessible move controls cover the workflow.
- Validate `CyRuleBuilder` for the requested IF/AND/THEN actions. Keep evaluation and execution of rules in the consumer domain layer.
- Validate a timeline projection from audit records, including actor, timestamp, event label, and concise diff summary.
- Validate terminology selection using `CyMultiCombobox` with async search and selected chips; identify whether richer result content, code/system metadata, or remote paging is missing.
- Validate upload usage for both one/many associated documents and questionnaire file-answer fields, including progress, rejection, cancellation, and server validation boundaries.
- Validate `CyDataTable` for filter/search, selected rows and row actions in Question Bank and Test Profile lists.
- Capture concrete friction and gaps with minimal reproductions, screenshots/markup where useful, and accessibility implications.

**Deliverable:** An authoring composition guide plus a verified gap register linked to source API and use cases.

**Acceptance criteria:** Each listed authoring scenario is either demonstrated with shipped components or backed by a narrow, reproducible missing capability.

### Phase 3 — Focused component/API enhancements

**Priority:** P2, schedule only after Phase 2 proves a gap.

#### 3.1 `CyWorkspace` enhancements (candidate)

Consider persistence hooks and explicit mobile pane selection only if the editor composition test shows current collapse behavior is insufficient. Prefer additive parameters/callbacks and validated CSS lengths. Do not introduce `CySplitPane` as a parallel abstraction if `CyWorkspace` already covers the interaction.

#### 3.2 Cross-group sortable movement (candidate)

If Test Profile questions must move between sections and `CySortableList` cannot represent this safely, extend the existing sortable contract with source/target group identifiers and an explicit move operation. Preserve pointer, keyboard, single-pointer non-drag alternatives, cancellation, and live-region announcements. Avoid a second `CySortableList`-like component.

#### 3.3 Terminology multi-select (candidate)

Extend `CyMultiCombobox` only for proven needs such as rich option templates, terminology system/code display, result paging, or explicit loading/error states. Keep async search cancellation and selected-value identity stable. Avoid adding `CyTagInput`/`CyMultiSelect<TValue>` if the existing component already meets the workflow.

#### 3.4 Audit-event adapter (candidate)

If consumer audit models cannot be mapped cleanly onto `CyTimelineItem`, consider a lightweight documented adapter or template example before adding `CyAuditTrail`. Keep persistence, authorization, and diff generation outside the component.

#### 3.5 Rule visualization (defer)

Start with `CyRuleBuilder` and its plain-language summary. Only consider a graphical decision-tree visualization if a user study demonstrates that nested rule groups are not understandable in the current interface. A diagram would need keyboard navigation, textual equivalent, accessible branch/action labels, and no color-only meaning.

#### 3.6 Numeric range accessibility (verify, then fix if needed)

Review `CyNumberInput<TValue>` rendered semantics against its actual input element. `aria-valuemin/max/now` are generally range-widget attributes; for a native number input, prefer native `min`, `max`, `step` plus valid label, hint, and validation semantics. Do not add ARIA range attributes solely because the source wishlist requested them.

#### 3.7 `CySwitch` authoring ergonomics (verify)

Confirm `CySwitch` supports the requested value binding, label, description/hint, size, Space activation, and accessible checked state. If a gap exists, add it to `CySwitch` rather than introducing `CyToggle`.

**Per-feature delivery gates:** public API proposal; accessibility and Welsh localization review; token-only styling; bUnit/component contract coverage; browser/axe coverage where DOM interaction changes; demo page and recipe; additive package compatibility check; changelog entry.

### Phase 4 — Release and maintenance

- Group approved additive enhancements into a minor release according to the repository's existing versioning and release process.
- Update package version references, release notes, migration guidance if applicable, demo/API catalogue, and adoption examples together.
- Track unresolved requests and rejected duplicates in the gap register so they are reconsidered against future API changes.

## 4. Priority summary

| Priority | Work | Rationale |
|---|---|---|
| P0 | Bring scaffold guide and recipes to current v2.6-era APIs; add SSR/interactive, localization, shell, and accessibility guidance | Directly fixes known adoption/documentation drift with low API risk. |
| P1 | Validate authoring compositions with existing components and record exact gaps | Avoids redundant components while serving the stated application workflows. |
| P2 | Extend existing workspace, sortable list, combobox, timeline, or switch APIs for proven gaps | Focused API additions are easier to maintain and adopt. |
| Defer | New `CySplitPane`, `CyTagInput`/`CyMultiSelect`, `CyDecisionTree`, `CyAuditTrail` components | Current library offers close equivalents; wait for evidence that composition is insufficient. |

## 5. Risks and decisions

- **Version drift:** This plan is anchored to the checkout's v2.6.0 changelog. Regenerate the version fact from repository metadata when implementation starts.
- **Snapshot mismatch:** The audit's v1.4.0 statements must not be treated as descriptions of the present library.
- **Application versus library ownership:** Clinical terminology semantics, rule execution, audit authorization, uploads/storage, and profile/question domain models stay with the consuming application.
- **Accessibility regression:** Interactive authoring controls require keyboard and pointer alternatives, screen-reader announcements, focus management, reduced-motion support, and high-contrast checks.
- **Localization burden:** Any built-in user-facing string introduced by a new capability needs a consumer override path and Welsh demo coverage.
- **API duplication:** Prefer extending an existing component over adding a synonym or parallel component where the underlying interaction is the same.

## 6. Source evidence

- `CHANGELOG.md`: v2.6.0 release and historical feature delivery, including `CySwitch`, `CyNumberInput<TValue>`, `CyFileUpload`, `CyRuleBuilder`, `CyTimeline`, `CyWorkspace`, `CySortableList<TItem>`, `CyCombobox`/`CyMultiCombobox`, and `CyDataTable<TItem>`.
- `README.md`: stable 2.x status, .NET 10 target and current hosting stylesheet guidance.
- `docs/CymruBlazor-Scaffold-Guide.md`: current guide structure and stale v2.1.0 version statement.
- `docs/IMPLEMENTATION-PLAN.md`: historical implementation decisions and shipped phase tracking.
- Component source and CSS under `src/CymruBlazor/Components` and `src/CymruBlazor/wwwroot/css`.

