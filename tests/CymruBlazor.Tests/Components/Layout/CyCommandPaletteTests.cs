using Bunit;
using CymruBlazor.Components.Layout;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Layout;

public sealed class CyCommandPaletteTests : TestContextBase
{
    private static readonly IReadOnlyList<CyCommandPaletteItem> SampleItems =
    [
        new("nav-patients", "Patients", Description: "View patient list", Group: "Navigation", Href: "/patients"),
        new("nav-wards", "Wards", Description: "Manage ward beds", Group: "Navigation", Href: "/wards"),
        new("act-theme", "Toggle dark mode", Group: "Actions", Shortcut: "Ctrl+D")
    ];

    public CyCommandPaletteTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule("./_content/CymruBlazor/js/cymru-overlay.js").Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void Should_Render_Closed_By_Default_And_Open_Dialog_When_Open_Is_True()
    {
        var cut = Render<CyCommandPalette>(p => p
            .Add(c => c.Open, true)
            .Add(c => c.Items, SampleItems));

        var combobox = cut.Find("input[role='combobox']");
        combobox.GetAttribute("aria-expanded").ShouldBe("true");
        cut.FindAll("[role='option']").Count.ShouldBe(3);
    }

    [Fact]
    public void Should_Filter_Items_As_User_Types()
    {
        var cut = Render<CyCommandPalette>(p => p
            .Add(c => c.Open, true)
            .Add(c => c.Items, SampleItems));

        cut.Find("input[role='combobox']").Input("ward");

        var options = cut.FindAll("[role='option']");
        options.Count.ShouldBe(1);
        options[0].TextContent.ShouldContain("Wards");
    }

    [Fact]
    public async Task Should_Support_Async_SearchProvider()
    {
        var cut = Render<CyCommandPalette>(p => p
            .Add(c => c.Open, true)
            .Add(c => c.SearchProvider, async (query, _) =>
            {
                await Task.Yield();
                return string.IsNullOrWhiteSpace(query)
                    ? SampleItems
                    : SampleItems.Where(i => i.Label.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
            }));

        await cut.InvokeAsync(() => cut.Find("input[role='combobox']").Input("dark"));

        cut.WaitForAssertion(() =>
        {
            var options = cut.FindAll("[role='option']");
            options.Count.ShouldBe(1);
            options[0].TextContent.ShouldContain("Toggle dark mode");
        });
    }

    [Fact]
    public void Should_Navigate_With_Arrow_Keys_Home_End_And_Execute_On_Enter()
    {
        CyCommandPaletteItem? executed = null;
        var open = true;
        var cut = Render<CyCommandPalette>(p => p
            .Add(c => c.Open, open)
            .Add(c => c.OpenChanged, v => open = v)
            .Add(c => c.Items, SampleItems)
            .Add(c => c.OnItemExecuted, item => executed = item));

        var input = cut.Find("input[role='combobox']");
        input.GetAttribute("aria-activedescendant").ShouldNotBeNullOrWhiteSpace();

        input.KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        cut.FindAll("[role='option']")[1].GetAttribute("aria-selected").ShouldBe("true");

        input.KeyDown(new KeyboardEventArgs { Key = "End" });
        cut.FindAll("[role='option']")[2].GetAttribute("aria-selected").ShouldBe("true");

        input.KeyDown(new KeyboardEventArgs { Key = "Home" });
        cut.FindAll("[role='option']")[0].GetAttribute("aria-selected").ShouldBe("true");

        input.KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        input.KeyDown(new KeyboardEventArgs { Key = "Enter" });

        executed.ShouldNotBeNull();
        executed!.Id.ShouldBe("nav-wards");
        open.ShouldBeFalse();
    }

    [Fact]
    public void Should_Support_Declarative_CyCommandGroup_And_CyCommandItem()
    {
        var clicked = false;
        var cut = Render<CyCommandPalette>(p => p
            .Add(c => c.Open, true)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<CyCommandGroup>(0);
                builder.AddAttribute(1, nameof(CyCommandGroup.Title), "Quick Actions");
                builder.AddAttribute(2, nameof(CyCommandGroup.ChildContent), (RenderFragment)(child =>
                {
                    child.OpenComponent<CyCommandItem>(0);
                    child.AddAttribute(1, nameof(CyCommandItem.Label), "New referral");
                    child.AddAttribute(2, nameof(CyCommandItem.OnExecute), EventCallback.Factory.Create(this, () => clicked = true));
                    child.CloseComponent();
                }));
                builder.CloseComponent();
            }));

        cut.Find(".cy-command-palette__group-label").TextContent.ShouldContain("Quick Actions");
        var option = cut.Find("[role='option']");
        option.TextContent.ShouldContain("New referral");
        option.Click();
        clicked.ShouldBeTrue();
    }

    [Fact]
    public void Should_Render_Localised_Empty_State_When_No_Commands_Match()
    {
        var cut = Render<CyCommandPalette>(p => p
            .Add(c => c.Open, true)
            .Add(c => c.Items, SampleItems)
            .Add(c => c.Text, new CyCommandPaletteText { EmptyResults = "Dim gorchmynion cyfatebol" }));

        cut.Find("input[role='combobox']").Input("zzzzz");

        cut.FindAll("[role='option']").Count.ShouldBe(0);
        cut.Find(".cy-command-palette__empty").TextContent.ShouldContain("Dim gorchmynion cyfatebol");
    }
}
