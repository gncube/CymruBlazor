using Bunit;
using CymruBlazor.Components.Layout;
using Microsoft.JSInterop;
using Shouldly;
using Xunit;

namespace CymruBlazor.AccessibilityTests;

public sealed class CyCommandPaletteAccessibilityTests : AxeTestBase
{
    private static readonly IReadOnlyList<CyCommandPaletteItem> SampleItems =
    [
        new("patients", "Patients", Description: "View patient list", Group: "Navigation"),
        new("wards", "Wards", Description: "Manage ward beds", Group: "Navigation"),
        new("theme", "Toggle theme", Group: "Actions")
    ];

    public CyCommandPaletteAccessibilityTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule("./_content/CymruBlazor/js/cymru-overlay.js").Mode = JSRuntimeMode.Loose;
    }

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Open_Command_Palette_Should_Have_No_Violations(string theme)
    {
        var cut = Render<CyCommandPalette>(p => p
            .Add(c => c.Open, true)
            .Add(c => c.Items, SampleItems));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }
}
