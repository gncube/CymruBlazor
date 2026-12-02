using Bunit;
using CymruBlazor.Components.Layout;
using CymruBlazor.Testing;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Layout;

public sealed class CyDropdownMenuTests : TestContextBase
{
    public CyDropdownMenuTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule("./_content/CymruBlazor/js/cymru-editing.js").Mode = JSRuntimeMode.Loose;
    }

    private RenderFragment DefaultItems(Action? onEdit = null, Action? onDelete = null) => builder =>
    {
        builder.OpenComponent<CyDropdownMenuLabel>(0);
        builder.AddAttribute(1, "Text", "Record actions");
        builder.CloseComponent();

        builder.OpenComponent<CyDropdownMenuItem>(2);
        builder.AddAttribute(3, "Text", "Edit");
        builder.AddAttribute(4, "Icon", "edit");
        builder.AddAttribute(5, "OnClick", EventCallback.Factory.Create(this, () => onEdit?.Invoke()));
        builder.CloseComponent();

        builder.OpenComponent<CyDropdownMenuItem>(6);
        builder.AddAttribute(7, "Text", "Archive");
        builder.AddAttribute(8, "Disabled", true);
        builder.CloseComponent();

        builder.OpenComponent<CyDropdownMenuDivider>(9);
        builder.CloseComponent();

        builder.OpenComponent<CyDropdownMenuItem>(10);
        builder.AddAttribute(11, "Text", "Delete");
        builder.AddAttribute(12, "Destructive", true);
        builder.AddAttribute(13, "OnClick", EventCallback.Factory.Create(this, () => onDelete?.Invoke()));
        builder.CloseComponent();
    };

    [Fact]
    public void Should_Throw_When_Label_And_Text_Are_Empty()
    {
        Should.Throw<InvalidOperationException>(() =>
            Render<CyDropdownMenu>(p => p.Add(c => c.ChildContent, DefaultItems())));
    }

    [Fact]
    public void Should_Render_Closed_Menu_Button_By_Default()
    {
        var cut = Render<CyDropdownMenu>(p => p
            .Add(c => c.Label, "Patient actions")
            .Add(c => c.Text, "Actions")
            .Add(c => c.ChildContent, DefaultItems()));

        var trigger = cut.Find("button.cy-dropdown-menu__trigger");
        trigger.GetAttribute("aria-haspopup").ShouldBe("menu");
        trigger.GetAttribute("aria-expanded").ShouldBe("false");
        trigger.GetAttribute("aria-controls").ShouldBeNull();
        trigger.TextContent.ShouldContain("Actions");

        cut.FindAll("[role='menu']").Count.ShouldBe(0);
        cut.ShouldHaveNoMarkupProblems();
    }

    [Fact]
    public void Should_Open_Menu_And_Render_Items_Dividers_And_Labels()
    {
        var cut = Render<CyDropdownMenu>(p => p
            .Add(c => c.Label, "Patient actions")
            .Add(c => c.ChildContent, DefaultItems()));

        cut.Find("button.cy-dropdown-menu__trigger").Click();

        var menu = cut.Find("[role='menu']");
        cut.Find("button.cy-dropdown-menu__trigger").GetAttribute("aria-expanded").ShouldBe("true");
        cut.Find("button.cy-dropdown-menu__trigger").GetAttribute("aria-controls").ShouldBe(menu.GetAttribute("id"));

        cut.Find(".cy-dropdown-menu__label").TextContent.ShouldContain("Record actions");
        cut.FindAll("[role='separator']").Count.ShouldBe(1);

        var items = cut.FindAll("[role='menuitem']");
        items.Count.ShouldBe(3);
        items[0].GetAttribute("tabindex").ShouldBe("0");
        items[1].GetAttribute("aria-disabled").ShouldBe("true");
        items[2].ClassList.ShouldContain("cy-dropdown-menu__item--destructive");

        cut.ShouldHaveNoMarkupProblems();
    }

    [Fact]
    public void Should_Invoke_OnClick_And_Close_When_Enabled_Item_Clicked()
    {
        var edited = false;
        var cut = Render<CyDropdownMenu>(p => p
            .Add(c => c.Label, "Patient actions")
            .Add(c => c.Open, true)
            .Add(c => c.ChildContent, DefaultItems(onEdit: () => edited = true)));

        cut.FindAll("[role='menuitem']")[0].Click();

        edited.ShouldBeTrue();
        cut.FindAll("[role='menu']").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Not_Invoke_Or_Close_When_Disabled_Item_Clicked()
    {
        var cut = Render<CyDropdownMenu>(p => p
            .Add(c => c.Label, "Patient actions")
            .Add(c => c.Open, true)
            .Add(c => c.ChildContent, DefaultItems()));

        cut.FindAll("[role='menuitem']")[1].Click();

        cut.FindAll("[role='menu']").Count.ShouldBe(1);
    }

    [Fact]
    public void Should_Navigate_With_Arrow_Home_End_And_Close_On_Escape()
    {
        var cut = Render<CyDropdownMenu>(p => p
            .Add(c => c.Label, "Patient actions")
            .Add(c => c.Open, true)
            .Add(c => c.ChildContent, DefaultItems()));

        var list = cut.Find("[role='menu']");
        list.KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });

        // Skips disabled item (index 1) and lands on Delete (index 2)
        var items = cut.FindAll("[role='menuitem']");
        items[0].GetAttribute("tabindex").ShouldBe("-1");
        items[2].GetAttribute("tabindex").ShouldBe("0");

        list.KeyDown(new KeyboardEventArgs { Key = "Home" });
        items = cut.FindAll("[role='menuitem']");
        items[0].GetAttribute("tabindex").ShouldBe("0");

        list.KeyDown(new KeyboardEventArgs { Key = "End" });
        items = cut.FindAll("[role='menuitem']");
        items[2].GetAttribute("tabindex").ShouldBe("0");

        list.KeyDown(new KeyboardEventArgs { Key = "Escape" });
        cut.FindAll("[role='menu']").Count.ShouldBe(0);
    }

    [Fact]
    public async Task Should_Close_On_Outside_Pointer()
    {
        var cut = Render<CyDropdownMenu>(p => p
            .Add(c => c.Label, "Patient actions")
            .Add(c => c.Open, true)
            .Add(c => c.ChildContent, DefaultItems()));

        await cut.Instance.OnOutsidePointer();
        cut.FindAll("[role='menu']").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Render_Link_Item_When_Href_Provided()
    {
        var cut = Render<CyDropdownMenu>(p => p
            .Add(c => c.Label, "Navigation")
            .Add(c => c.Open, true)
            .Add(c => c.ChildContent, builder =>
            {
                builder.OpenComponent<CyDropdownMenuItem>(0);
                builder.AddAttribute(1, "Text", "View record");
                builder.AddAttribute(2, "Href", "/patients/123");
                builder.CloseComponent();
            }));

        var link = cut.Find("a[role='menuitem']");
        link.GetAttribute("href").ShouldBe("/patients/123");
        link.TextContent.ShouldContain("View record");
    }
}
