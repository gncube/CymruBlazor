using CymruBlazor.Components.Data;
using CymruBlazor.Enums;
using Shouldly;
using Xunit;

namespace CymruBlazor.AccessibilityTests;

public sealed class CyTreeViewAccessibilityTests : AxeTestBase
{
    private sealed record Item(string Id, string Name, IReadOnlyList<Item>? Children = null);

    private static readonly string[] DefaultExpanded = ["dhcw"];

    private static readonly IReadOnlyList<Item> SampleItems =
    [
        new("dhcw", "DHCW",
        [
            new("wcp", "Welsh Clinical Portal"),
            new("wncr", "Welsh Nursing Care Record")
        ]),
        new("phw", "Public Health Wales")
    ];

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Single_Select_Tree_Should_Have_No_Violations(string theme)
    {
        var cut = Render<CyTreeView<Item>>(p => p
            .Add(c => c.Items, SampleItems)
            .Add(c => c.KeySelector, i => i.Id)
            .Add(c => c.TextSelector, i => i.Name)
            .Add(c => c.ChildrenSelector, i => i.Children)
            .Add(c => c.ExpandedKeys, DefaultExpanded)
            .Add(c => c.Label, "NHS Wales systems"));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Multi_Select_Tree_Should_Have_No_Violations(string theme)
    {
        var cut = Render<CyTreeView<Item>>(p => p
            .Add(c => c.Items, SampleItems)
            .Add(c => c.KeySelector, i => i.Id)
            .Add(c => c.TextSelector, i => i.Name)
            .Add(c => c.ChildrenSelector, i => i.Children)
            .Add(c => c.SelectionMode, CyTreeSelectionMode.Multiple)
            .Add(c => c.ExpandedKeys, DefaultExpanded)
            .Add(c => c.Label, "NHS Wales systems"));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }
}
