# Implementation plan: sticky headers for `CyTable` and `CyDataTable`

## Goal

Let a table keep its column header visible while its rows scroll vertically. Make the capability available to both table components, preserve the existing `CyDataTable` behavior, and keep the rendered markup as a semantic HTML table.

## Current design and why both components are useful

- **`CyTable` is the low-level semantic primitive.** Callers provide their own `<thead>`, `<tbody>`, rows, cells, and header scopes. It provides the required accessible caption, table styling, optional wrapping, and (by default) a keyboard-focusable horizontal scroll region. It does not impose a data model or interaction pattern.
- **`CyDataTable` is the higher-level data component.** It accepts typed items and column definitions and supplies sorting, filtering/search, paging, selection, expandable rows, loading states, and responsive presentation. It composes `CyTable`, so consumers get those behaviors without hand-authoring the table structure.
- **The separation supports different needs and complexity.** A static or custom table can stay lightweight and fully controlled by the caller; a data-heavy table can opt into built-in behavior. Both share the same semantic markup and base styling, and improvements to the primitive can benefit the composed component.

The commit history supports this distinction: `a7f9fbe` introduced `CyTable` as a styled semantic primitive; `3571298` later introduced `CyDataTable` with typed data and interactions. Subsequent data-table commits (`3feefea`, `00dd521`) expanded its features while retaining `CyTable` composition.

## Current sticky behavior

`CyDataTable` already exposes `MaxHeight`. When set, it applies `cy-data-table--sticky`; `data-table.css` gives the nested `.cy-table__scroll` a maximum block size and vertical scrolling, then sticks `thead th` at the top. `CyTable` itself has no height or sticky-header option, so callers using the semantic primitive cannot use the same behavior without custom CSS. The existing vertical overflow is applied to the scroll container that already handles horizontal overflow and keyboard access.

## Recommended API and implementation

1. **Promote the scroll-height option to `CyTable`.** Add an optional `MaxHeight` string parameter, validated with the existing `CssLength.Require` convention. A null value keeps current behavior. Document that it caps the scroll region and enables vertical scrolling with a sticky header, and that it requires the default `ScrollContainer="true"` to create the scroll region.
2. **Keep the sticky CSS with the primitive.** Add a `cy-table--sticky` modifier when `MaxHeight` is set. Set the scroll wrapper's `max-block-size` from a scoped CSS custom property and `overflow-y: auto`; keep `overflow-x: auto`. Style `.cy-table--sticky thead th` with `position: sticky`, logical top inset, an appropriate stacking order, and an opaque theme surface background. Use the existing design tokens. Ensure the header continues to align with columns and remains legible in light, dark, and high-contrast themes.
3. **Delegate from `CyDataTable`.** Keep `CyDataTable.MaxHeight` and its public contract for compatibility, but pass it to the nested `CyTable`. Remove the data-table-only sticky class and duplicated sticky CSS after confirming equivalent behavior. Keep the data-table-specific busy styles intact.
4. **Document the interaction with responsive mode.** `CyDataTable` can switch to stacked cards on narrow viewports. Confirm the header is sticky only where a table header is rendered and does not interfere with card mode. If `MaxHeight` stays enabled in card mode, ensure the card list scrolls naturally and avoid applying sticky-header styling to a nonexistent/hidden header.
5. **Update both component demos.** Add a long-row example or a height control to the `CyTable` page and show `MaxHeight` on the `CyDataTable` page. Include generated code/API notes describing the scroll container, the default-off behavior, and an example value such as `24rem`.

## Verification

- Add component tests for `CyTable`: no modifier or vertical max-height when `MaxHeight` is unset; modifier, style value, and sticky header CSS hook when set; invalid CSS lengths rejected; `ScrollContainer="false"` behavior documented and handled consistently.
- Retain and adapt `CyDataTable` tests that assert `MaxHeight` produces a constrained scroll region and a sticky header. Add a composition assertion that the value reaches `CyTable`.
- Check both demo pages at desktop and narrow widths, including the responsive `CyDataTable` example, and confirm there is no horizontal header/body misalignment.
- Run the focused component tests and the solution build after implementation.

## Acceptance criteria

- A caller can enable sticky headers on `CyTable` with one optional height setting; the default remains unchanged.
- `CyDataTable` keeps its existing `MaxHeight` API and visual behavior.
- The sticky header works within the keyboard-accessible scroll region and preserves native table semantics and header scopes.
- Both demos explain and show the feature, with no layout regression in responsive mode or themed surfaces.
