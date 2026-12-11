using System.Text.RegularExpressions;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Layout;

/// <summary>
/// bUnit cannot evaluate the CSS cascade, so the horizontal stepper's
/// non-overlapping connector layout is guarded with a static scan of
/// <c>flow.css</c>.
/// </summary>
public sealed class CyStepperCssTests
{
    [Fact]
    public void Horizontal_Item_Should_Be_A_Flex_Track_With_Content_Sized_Step()
    {
        var item = ReadRule(@"\.cy-stepper__item");
        item.ShouldContain("display: flex");
        item.ShouldContain("align-items: flex-start");

        var step = ReadRule(@"\.cy-stepper__step");
        step.ShouldContain("display: inline-flex");
        step.ShouldContain("flex: 0 1 auto");
        step.ShouldContain("max-inline-size: 100%");
        step.ShouldNotMatch(@"(?<![a-z-])inline-size:\s*100%");
    }

    [Fact]
    public void Horizontal_Connector_Should_Grow_Between_Steps_Without_Absolute_Overlap()
    {
        var connector = ReadRule(@"\.cy-stepper__item:not\(:last-child\)::after");
        connector.ShouldContain("flex: 1 1");
        connector.ShouldContain("background-color: var(--cymru-color-border)");
        connector.ShouldNotContain("position: absolute");

        var complete = ReadRule(@"\.cy-stepper__item--complete:not\(:last-child\)::after");
        complete.ShouldContain("background-color: var(--cymru-color-primary)");
    }

    [Fact]
    public void Vertical_Stepper_Should_Keep_Absolute_Vertical_Connector()
    {
        var item = ReadRule(@"\.cy-stepper--vertical \.cy-stepper__item");
        item.ShouldContain("display: block");

        var connector = ReadRule(@"\.cy-stepper--vertical \.cy-stepper__item:not\(:last-child\)::after");
        connector.ShouldContain("position: absolute");
        connector.ShouldContain("margin: 0");
    }

    [Fact]
    public void Narrow_Viewports_Should_Collapse_Horizontal_List_To_Summary()
    {
        var css = File.ReadAllText(FlowCssPath());

        css.ShouldContain("@media (max-width: 40rem)");
        css.ShouldContain(".cy-stepper--horizontal .cy-stepper__summary");
        css.ShouldContain(".cy-stepper--horizontal .cy-stepper__list");
    }

    private static string ReadRule(string escapedSelector)
    {
        var match = Regex.Match(
            File.ReadAllText(FlowCssPath()),
            @"(?m)^" + escapedSelector + @"\s*\{([^}]*)\}");

        match.Success.ShouldBeTrue($"Rule '{escapedSelector}' not found in flow.css");

        return match.Groups[1].Value;
    }

    private static string FlowCssPath() =>
        Path.Combine(FindRepositoryRoot(), "src", "CymruBlazor", "wwwroot", "css", "components", "flow.css");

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
