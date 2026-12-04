namespace CymruBlazor.Demo.SharedComponents;

/// <summary>
/// The single, ordered source of truth for every documentation page in the
/// demo, matching <c>DemoSidebar</c>'s order exactly. Drives prev/next page
/// navigation (<see cref="DemoPageNav"/>) so the two never drift apart.
/// Follows the 10-step developer journey: Getting Started -> Foundations ->
/// Branding -> Layout -> Navigation -> Forms -> Content -> Data -> Feedback -> Accessibility.
/// </summary>
public static class DemoNavigationIndex
{
    public sealed record Entry(string Category, string Title, string Href, string Description = "", IReadOnlyList<string>? Aliases = null)
    {
        /// <summary>
        /// App-relative path without a leading slash, safe for base-href subfolder deployments.
        /// </summary>
        public string RelativeHref => Href.TrimStart('/');
    }

    public static readonly IReadOnlyList<Entry> Pages =
    [
        // 1. Getting Started
        new("Getting Started", "Overview", "/getting-started",
            "What CymruBlazor is, its design principles, and requirements."),
        new("Getting Started", "Installation", "/installation",
            "NuGet package, stylesheet, theme script, and service registration."),
        new("Getting Started", "Recipes", "/recipes",
            "Complete working pages: list, editor, wizard and workspace, plus a layout cookbook and a localisation example."),
        new("Getting Started", "List page", "/recipes/list",
            "A page header with an action above a sortable, paged table."),
        new("Getting Started", "Editor page", "/recipes/editor",
            "A form page with a toolbar and a guard against losing unsaved changes."),
        new("Getting Started", "Wizard", "/recipes/wizard",
            "A multi-step task that ends in a check-your-answers summary."),
        new("Getting Started", "Tool workspace", "/recipes/workspace",
            "Palette, canvas and inspector side by side for tool-style pages."),
        new("Getting Started", "Layout cookbook", "/recipes/layout-cookbook",
            "Which layout primitive to use for an action row, form row, card grid and page width."),
        new("Getting Started", "Localisation example", "/recipes/localisation",
            "Your own strings beside the library's, in English and Welsh."),

        // 2. Foundations
        new("Foundations", "Overview", "/foundations",
            "Core design tokens, theme provider, typography, localisation, and focus primitives."),
        new("Foundations", "Design Tokens", "/foundations/tokens",
            "Colour, spacing, and typography tokens sourced from the DHCW design system.",
            Aliases: ["/design-tokens"]),
        new("Foundations", "Theme Provider", "/foundations/theme-provider",
            "Applies the active theme app-wide and enables runtime theme switching."),
        new("Foundations", "Theme Toggle", "/foundations/theme-toggle",
            "An accessible button control to switch between light, dark, and high-contrast themes."),
        new("Foundations", "Typography", "/foundations/typography",
            "The NHS Wales type scale, via CyTypography."),
        new("Foundations", "Localisation", "/foundations/localisation",
            "Translate every built-in string (English/Cymraeg) with parameter overrides and one AppStrings service."),
        new("Foundations", "Focus Trap", "/foundations/focus-trap",
            "Keeps keyboard focus inside a region, wraps Tab, and returns focus afterwards.",
            Aliases: ["/accessibility/focus-trap"]),

        // 3. Branding
        new("Branding", "Overview", "/branding",
            "NHS Wales and DHCW brand identity, marks, and bilingual conventions."),
        new("Branding", "Brand Logo", "/branding/brand-logo",
            "The CymruBlazor/product logo mark and wordmark."),
        new("Branding", "Language Toggle", "/branding/language-toggle",
            "Switches the active display language between Welsh and English."),

        // 4. Layout
        new("Layout", "Overview", "/layouts",
            "Layout components and primitives that compose to build any NHS Wales page structure."),
        new("Layout", "Container", "/layouts/container",
            "Constrains content to a maximum readable width."),
        new("Layout", "Stack", "/layouts/stack",
            "Flexbox-based directional layout primitive."),
        new("Layout", "Grid", "/layouts/grid",
            "CSS grid layout with configurable columns and gap."),
        new("Layout", "Cluster", "/layouts/cluster",
            "Wraps inline items with consistent spacing and alignment."),
        new("Layout", "Sidebar", "/layouts/sidebar",
            "A two-column layout with a fixed-width side panel."),
        new("Layout", "Center", "/layouts/center",
            "Horizontally centers content with an optional max width."),
        new("Layout", "Hero Banner", "/layouts/hero-banner",
            "A prominent page-top hero banner with title, subtitle, and action controls."),
        new("Layout", "Workspace", "/layouts/workspace",
            "A multi-pane layout for tool-style pages: palette, canvas and inspector."),
        new("Layout", "Drawer", "/layouts/drawer",
            "A panel that slides in from an edge for editing in context."),
        new("Layout", "Menu", "/layouts/menu",
            "An overflow menu button for per-row actions, with roving tabindex."),
        new("Layout", "Dropdown Menu", "/layouts/dropdown-menu",
            "A WAI-ARIA menu button with action items, section labels, dividers, and destructive styling."),
        new("Layout", "Popover", "/layouts/popover",
            "An interactive, non-modal disclosure overlay anchored to a trigger button."),
        new("Layout", "Command Palette", "/layouts/command-palette",
            "Modal command palette (Ctrl+K / Cmd+K) with combobox filtering and keyboard navigation."),
        new("Layout", "Toolbar", "/layouts/toolbar",
            "A grouped set of actions with a single tab stop and arrow-key navigation."),
        new("Layout", "Page", "/layouts/page",
            "A page width policy, spaced page sections, and page header eyebrow and badges."),

        // 5. Navigation
        new("Navigation", "Overview", "/navigation",
            "Wayfinding and structural navigation components designed for NHS Wales services."),
        new("Navigation", "Breadcrumb", "/navigation/breadcrumb",
            "A breadcrumb trail showing the current page's location in the site hierarchy."),
        new("Navigation", "Header", "/navigation/header",
            "The page-level header chrome bar: brand, primary content, and trailing actions."),
        new("Navigation", "Navigation", "/navigation/navigation",
            "Top-level site navigation with a responsive mobile toggle."),
        new("Navigation", "Page Header", "/navigation/page-header",
            "A page-level heading region: title, subtitle, breadcrumb, and actions."),
        new("Navigation", "Skip Link", "/navigation/skip-link",
            "A visually-hidden-until-focused link that jumps to the main content."),
        new("Navigation", "Back Link", "/navigation/back-link",
            "NHS Design System back link for returning to the previous step in a service journey."),
        new("Navigation", "Action Link", "/navigation/action-link",
            "NHS Design System action link to signpost the start of a digital service or key next action."),
        new("Navigation", "Footer", "/navigation/footer",
            "Site footer with optional link groups, copyright, and version display."),
        new("Navigation", "Tabs", "/navigation/tabs",
            "A set of tabs, each showing one child CyTabPanel at a time."),
        new("Navigation", "Stepper", "/navigation/stepper",
            "Progress through a multi-step journey, horizontally or vertically."),
        new("Navigation", "Notification Bell", "/navigation/notification-bell",
            "A bell button with an unread count for the application header."),

        // 6. Forms
        new("Forms", "Overview", "/forms",
            "Labelled, validation-aware controls for collecting user input built on EditForm."),
        new("Forms", "Button", "/forms/button",
            "Trigger actions and submit forms."),
        new("Forms", "TextBox", "/forms/textbox",
            "A labelled single-line text input with hint and validation support."),
        new("Forms", "Number Input", "/forms/number-input",
            "A number field with a unit, range and step."),
        new("Forms", "Select", "/forms/select",
            "A labelled dropdown selection field."),
        new("Forms", "Checkbox", "/forms/checkbox",
            "A single labelled checkbox field."),
        new("Forms", "Checkbox Group", "/forms/checkbox-group",
            "A fieldset of multiple selectable options."),
        new("Forms", "Radio Group", "/forms/radio-group",
            "A fieldset of mutually exclusive options."),
        new("Forms", "Text Area", "/forms/textarea",
            "A multi-line text field with an optional live character count."),
        new("Forms", "Date Input", "/forms/date-input",
            "A three-field day/month/year date input."),
        new("Forms", "Date Picker", "/forms/date-picker",
            "A calendar date picker combining a formatted input with an accessible popup calendar grid."),
        new("Forms", "Validation Summary", "/forms/validation-summary",
            "A titled summary of an EditForm's current validation errors."),
        new("Forms", "Field", "/forms/field",
            "Label, hint and error around any control, with no EditForm needed."),
        new("Forms", "Switch", "/forms/switch",
            "An on/off control for a setting that takes effect immediately."),
        new("Forms", "Segmented Control", "/forms/segmented-control",
            "A joined set of mutually exclusive choices, such as a view switch."),
        new("Forms", "Combobox", "/forms/combobox",
            "A searchable list of suggestions for choosing one item (CyCombobox) or several (CyMultiCombobox), in memory or from an async source."),
        new("Forms", "Rule Builder", "/forms/rule-builder",
            "Build a rule from conditions and nested all/any groups, with keyboard-only controls, limits and a plain-language summary."),
        new("Forms", "File Upload", "/forms/file-upload",
            "Choose and upload files, with advisory limits, progress, retry and cancel; the upload itself is your callback."),

        // 7. Content
        new("Content", "Overview", "/content",
            "Presentational components for displaying information, cards, and icons."),
        new("Content", "Alert", "/content/alert",
            "An inline status/alert banner."),
        new("Content", "Card", "/content/card",
            "A content container with optional header, footer, and whole-card link."),
        new("Content", "Icon", "/content/icons",
            "The built-in icon set and how to render them."),
        new("Content", "Tooltip", "/content/tooltip",
            "A plain-text hint on hover and focus, dismissible with Escape (WCAG 1.4.13)."),
        new("Content", "Badge", "/content/badge",
            "A small label for categorisation, status, or metadata - also covers the removable tag/chip use case."),
        new("Content", "Accordion", "/content/accordion",
            "A vertically stacked set of expand/collapse sections."),
        new("Content", "Details", "/content/details",
            "An expandable details disclosure component following the NHS Design System pattern."),
        new("Content", "Inset Text", "/content/inset-text",
            "NHS content emphasis callout with distinctive border styling and screen reader assistance."),
        new("Content", "Warning Callout", "/content/warning-callout",
            "NHS warning callout for critical clinical alerts, instructions, and safety advice."),
        new("Content", "Confirmation Panel", "/content/confirmation-panel",
            "NHS / GOV.UK confirmation banner for completed transactions, bookings, and referrals."),
        new("Content", "Task List", "/content/task-list",
            "NHS / GOV.UK task list pattern for multi-step services and clinical workflows."),
        new("Content", "Code Block", "/content/code-block",
            "A labelled, read-only code sample with a copy-to-clipboard button."),
        new("Content", "Sortable List", "/content/sortable-list",
            "A reorderable list with pointer, keyboard and button alternatives."),
        new("Content", "Empty State", "/content/empty-state",
            "A placeholder for an empty list, canvas or search result, with a way forward."),
        new("Content", "Summary List", "/content/summary-list",
            "A check-your-answers list: key, value and change link."),
        new("Content", "Stat Card", "/content/stat-card",
            "A key figure with a unit, a trend and a short description."),
        new("Content", "Avatar", "/content/avatar",
            "A person as a photo or initials, alone or in an overlapping group."),
        new("Content", "Timeline", "/content/timeline",
            "Chronological events, clinical histories, audit trails, and process milestones."),

        // 8. Data
        new("Data", "Overview", "/data",
            "Components for presenting, scanning, and paginating tabular datasets."),
        new("Data", "Table", "/data/table",
            "A styled semantic table, with a required caption and a keyboard-accessible scroll container."),
        new("Data", "Pagination", "/data/pagination",
            "Page navigation for a result set too large to show at once, with boundary/sibling ellipsis truncation."),
        new("Data", "Data Table", "/data/data-table",
            "A table with sorting, row selection and paging, from memory or an async provider, composed from CyTable."),
        new("Data", "Charts", "/data/charts",
            "Pure Blazor SVG sparklines (CySparkline) and bar charts (CyBarChart) with accessible data tables."),
        new("Data", "Tree View", "/data/tree-view",
            "WAI-ARIA tree view with roving tabindex, lazy loading, and single/multiple selection."),

        // 9. Feedback
        new("Feedback", "Overview", "/feedback",
            "Status, progress, and notification components that communicate asynchronous activity."),
        new("Feedback", "Dialog", "/feedback/dialog",
            "A modal dialog on the native dialog element: inert background, Escape, focus return.",
            Aliases: ["/accessibility/dialog"]),
        new("Feedback", "Toast Service", "/feedback/toast-service",
            "Accessible toast notifications, shown from anywhere - a component, a service, or the Mediator pipeline."),
        new("Feedback", "Progress", "/feedback/progress",
            "A progress indicator built on the native <progress> element - determinate and indeterminate."),
        new("Feedback", "Spinner", "/feedback/spinner",
            "An indeterminate loading indicator with its own accessible name."),
        new("Feedback", "Skeleton", "/feedback/skeleton",
            "A placeholder shown while content loads: text, block or circle."),
        new("Feedback", "Confirm Dialog", "/feedback/confirm-dialog",
            "Ask for confirmation from code with ICyConfirmService.ConfirmAsync."),
        new("Feedback", "Unsaved Changes", "/feedback/unsaved-changes",
            "Warn before leaving with unsaved work, and show a Saving / Saved indicator."),

        // 10. Accessibility
        new("Accessibility", "Overview", "/accessibility",
            "Non-visual and assistive-technology-focused building blocks and principles."),
        new("Accessibility", "Live Region", "/accessibility/live-region",
            "Announces dynamic content changes to screen readers."),
        new("Accessibility", "Screen Reader Only", "/accessibility/screen-reader-only",
            "Hides content visually while keeping it available to screen readers.")
    ];

    public static int IndexOf(string relativePath)
    {
        var normalized = "/" + relativePath.Trim('/');

        for (var i = 0; i < Pages.Count; i++)
        {
            var page = Pages[i];
            if (string.Equals(page.Href, normalized, StringComparison.OrdinalIgnoreCase) ||
                (page.Aliases is not null && page.Aliases.Any(a => string.Equals(a, normalized, StringComparison.OrdinalIgnoreCase))))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// Simple client-side text search: title/category matches rank above
    /// description-only matches, ties broken by the page's natural order.
    /// No fuzzy matching - deliberately simple for a ~30-page site where a
    /// dependency-free substring search is plenty.
    /// </summary>
    public static IReadOnlyList<Entry> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return [];
        }

        var trimmed = query.Trim();

        return Pages
            .Select((entry, position) => (entry, position, rank: Rank(entry, trimmed)))
            .Where(x => x.rank > 0)
            .OrderByDescending(x => x.rank)
            .ThenBy(x => x.position)
            .Select(x => x.entry)
            .ToList();
    }

    private static readonly Dictionary<string, string> WelshCategoryAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Getting Started"] = "Dechrau Arni",
        ["Foundations"] = "Seiliau",
        ["Branding"] = "Brandio",
        ["Layout"] = "Cynllun",
        ["Navigation"] = "Llywio",
        ["Forms"] = "Ffurflenni",
        ["Content"] = "Cynnwys",
        ["Data"] = "Data",
        ["Feedback"] = "Adborth",
        ["Accessibility"] = "Hygyrchedd"
    };

    private static int Rank(Entry entry, string query)
    {
        if (entry.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
        {
            return 3;
        }

        if (entry.Category.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            (WelshCategoryAliases.TryGetValue(entry.Category, out var welshCat) && welshCat.Contains(query, StringComparison.OrdinalIgnoreCase)))
        {
            return 2;
        }

        if (entry.Description.Contains(query, StringComparison.OrdinalIgnoreCase))
        {
            return 1;
        }

        return 0;
    }
}

