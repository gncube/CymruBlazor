using Bunit;
using CymruBlazor.Components.Layout;
using Microsoft.AspNetCore.Components;
using Shouldly;
using Xunit;

namespace CymruBlazor.AccessibilityTests;

public sealed class CyDropdownMenuAccessibilityTests : AxeTestBase
{
    private const string ModulePath = "./_content/CymruBlazor/js/cymru-editing.js";

    public CyDropdownMenuAccessibilityTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule(ModulePath).Mode = JSRuntimeMode.Loose;
    }

    private static RenderFragment MenuContent => builder =>
    {
        builder.OpenComponent<CyDropdownMenuLabel>(0);
        builder.AddAttribute(1, "Text", "Patient actions");
        builder.CloseComponent();

        builder.OpenComponent<CyDropdownMenuItem>(2);
        builder.AddAttribute(3, "Text", "Edit details");
        builder.AddAttribute(4, "Icon", "edit");
        builder.CloseComponent();

        builder.OpenComponent<CyDropdownMenuDivider>(5);
        builder.CloseComponent();

        builder.OpenComponent<CyDropdownMenuItem>(6);
        builder.AddAttribute(7, "Text", "Delete record");
        builder.AddAttribute(8, "Destructive", true);
        builder.CloseComponent();
    };

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Should_Have_No_Violations_When_Closed(string theme)
    {
        var cut = Render<CyDropdownMenu>(p => p
            .Add(c => c.Label, "Patient actions")
            .Add(c => c.Text, "Actions")
            .Add(c => c.ChildContent, MenuContent));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Should_Have_No_Violations_When_Open(string theme)
    {
        var cut = Render<CyDropdownMenu>(p => p
            .Add(c => c.Label, "Patient actions")
            .Add(c => c.Text, "Actions")
            .Add(c => c.Open, true)
            .Add(c => c.ChildContent, MenuContent));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }
}
