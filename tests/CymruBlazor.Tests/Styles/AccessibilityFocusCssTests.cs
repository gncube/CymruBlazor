using System.Text.RegularExpressions;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Styles;

/// <summary>
/// Static guards for programmatic focus ring suppression in CymruBlazor CSS.
/// Non-interactive headings and main landmarks focused programmatically (e.g.
/// via Blazor <c>&lt;FocusOnNavigate&gt;</c> or skip links) must not display
/// a visual focus ring, while interactive controls and roving-tabindex widgets
/// must keep their visible <c>:focus-visible</c> indicators.
/// </summary>
public sealed partial class AccessibilityFocusCssTests
{
    private const string ProgrammaticTargetSelector =
        ":is(h1, h2, h3, h4, h5, h6, main, [role=\"main\"])[tabindex=\"-1\"]";

    [GeneratedRegex(@"(?m)^\s*\[tabindex=""-1""\]:focus")]
    private static partial Regex BareTabindexFocusRule();

    [Fact]
    public void Programmatic_Heading_And_Main_Focus_Targets_Should_Suppress_Visual_Focus_Ring()
    {
        var css = File.ReadAllText(Path.Combine(
            FindRepositoryRoot(), "src", "CymruBlazor", "wwwroot", "css", "base", "accessibility.css"));

        var rulePattern = Regex.Escape(ProgrammaticTargetSelector) +
                          @":focus,\s*" +
                          Regex.Escape(ProgrammaticTargetSelector) +
                          @":focus-visible\s*\{([^}]*)\}";

        var match = Regex.Match(css, rulePattern);
        match.Success.ShouldBeTrue(
            "accessibility.css must suppress focus rings on non-interactive heading and main programmatic focus targets.");

        var body = match.Groups[1].Value;
        body.ShouldContain("outline: none;");
        body.ShouldContain("box-shadow: none;");
    }

    [Fact]
    public void Global_Focus_Visible_Ring_Should_Remain_Active_For_Interactive_Elements_And_Roving_Tabindex_Widgets()
    {
        var css = File.ReadAllText(Path.Combine(
            FindRepositoryRoot(), "src", "CymruBlazor", "wwwroot", "css", "base", "accessibility.css"));

        var globalFocusVisible = Regex.Match(css, @"(?m)^:focus-visible\s*\{([^}]*)\}");
        globalFocusVisible.Success.ShouldBeTrue("Global :focus-visible rule must remain defined in accessibility.css.");

        var body = globalFocusVisible.Groups[1].Value;
        body.ShouldContain("outline: var(--cymru-border-width-focus) solid var(--cymru-color-focus);");
        body.ShouldContain("box-shadow: 0 0 0 2px var(--cymru-color-focus-outline);");

        BareTabindexFocusRule().IsMatch(css).ShouldBeFalse(
            "Do not suppress bare [tabindex=\"-1\"]:focus globally because roving-tabindex widgets rely on visible focus rings.");
    }

    [Fact]
    public void Mobile_Open_Sidebar_Programmatic_Focus_Should_Clear_Both_Outline_And_Box_Shadow()
    {
        var css = File.ReadAllText(Path.Combine(
            FindRepositoryRoot(), "src", "CymruBlazor", "wwwroot", "css", "layout", "grid.css"));

        var match = Regex.Match(
            css,
            @"\.cy-sidebar--mobile-open:focus,\s*\.cy-sidebar--mobile-open:focus-visible\s*\{([^}]*)\}");

        match.Success.ShouldBeTrue(
            "grid.css must clear focus styles for both .cy-sidebar--mobile-open:focus and .cy-sidebar--mobile-open:focus-visible.");

        var body = match.Groups[1].Value;
        body.ShouldContain("outline: none;");
        body.ShouldContain("box-shadow: none;");
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "CymruBlazor.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName
            ?? throw new InvalidOperationException(
                $"Could not locate the repository root (CymruBlazor.slnx) above '{AppContext.BaseDirectory}'.");
    }
}
