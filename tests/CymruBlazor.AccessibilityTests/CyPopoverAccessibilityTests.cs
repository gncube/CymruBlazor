using Bunit;
using CymruBlazor.Components.Layout;
using Microsoft.AspNetCore.Components;
using Shouldly;
using Xunit;

namespace CymruBlazor.AccessibilityTests;

public sealed class CyPopoverAccessibilityTests : AxeTestBase
{
    private const string ModulePath = "./_content/CymruBlazor/js/cymru-editing.js";

    public CyPopoverAccessibilityTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule(ModulePath).Mode = JSRuntimeMode.Loose;
    }

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Should_Have_No_Violations_When_Closed(string theme)
    {
        var cut = Render<CyPopover>(p => p
            .Add(c => c.Label, "Column options")
            .Add(c => c.TriggerText, "Columns")
            .Add(c => c.ChildContent, (RenderFragment)(b => b.AddContent(0, "Options"))));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Should_Have_No_Violations_When_Open(string theme)
    {
        var cut = Render<CyPopover>(p => p
            .Add(c => c.Label, "Column options")
            .Add(c => c.TriggerText, "Columns")
            .Add(c => c.Title, "Visible columns")
            .Add(c => c.ShowCloseButton, true)
            .Add(c => c.Open, true)
            .Add(c => c.ChildContent, (RenderFragment)(b =>
            {
                b.OpenElement(0, "p");
                b.AddContent(1, "Select columns to display in the table.");
                b.CloseElement();
            })));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }
}
