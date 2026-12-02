using Bunit;
using CymruBlazor.Components.Layout;
using CymruBlazor.Enums;
using CymruBlazor.Testing;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Layout;

public sealed class CyPopoverTests : TestContextBase
{
    public CyPopoverTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule("./_content/CymruBlazor/js/cymru-editing.js").Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void Should_Throw_When_Label_And_TriggerText_Are_Empty()
    {
        Should.Throw<InvalidOperationException>(() =>
            Render<CyPopover>(p => p.Add(c => c.ChildContent, builder => builder.AddContent(0, "Body"))));
    }

    [Fact]
    public void Should_Render_Closed_Trigger_By_Default()
    {
        var cut = Render<CyPopover>(p => p
            .Add(c => c.Label, "Column options")
            .Add(c => c.TriggerText, "Columns")
            .Add(c => c.ChildContent, builder => builder.AddContent(0, "Popover body")));

        var trigger = cut.Find("button.cy-popover__trigger");
        trigger.GetAttribute("aria-haspopup").ShouldBe("dialog");
        trigger.GetAttribute("aria-expanded").ShouldBe("false");
        trigger.GetAttribute("aria-controls").ShouldBeNull();
        trigger.TextContent.ShouldContain("Columns");

        cut.FindAll(".cy-popover__panel").Count.ShouldBe(0);
        cut.ShouldHaveNoMarkupProblems();
    }

    [Fact]
    public void Should_Open_And_Close_On_Trigger_Click_And_Bind_Open()
    {
        var openState = false;
        var cut = Render<CyPopover>(p => p
            .Add(c => c.Label, "Filter options")
            .Add(c => c.TriggerText, "Filter")
            .Add(c => c.Open, openState)
            .Add(c => c.OpenChanged, EventCallback.Factory.Create<bool>(this, v => openState = v))
            .Add(c => c.ChildContent, builder => builder.AddContent(0, "Filter content")));

        cut.Find("button.cy-popover__trigger").Click();

        openState.ShouldBeTrue();
        var trigger = cut.Find("button.cy-popover__trigger");
        trigger.GetAttribute("aria-expanded").ShouldBe("true");
        var panel = cut.Find(".cy-popover__panel");
        trigger.GetAttribute("aria-controls").ShouldBe(panel.GetAttribute("id"));
        panel.GetAttribute("role").ShouldBe("dialog");
        panel.GetAttribute("aria-modal").ShouldBe("false");
        panel.TextContent.ShouldContain("Filter content");
        cut.ShouldHaveNoMarkupProblems();

        cut.Find("button.cy-popover__trigger").Click();
        openState.ShouldBeFalse();
        cut.FindAll(".cy-popover__panel").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Close_On_Escape_Key()
    {
        var openState = true;
        var cut = Render<CyPopover>(p => p
            .Add(c => c.Label, "Options")
            .Add(c => c.Open, openState)
            .Add(c => c.OpenChanged, EventCallback.Factory.Create<bool>(this, v => openState = v))
            .Add(c => c.ChildContent, builder => builder.AddContent(0, "Body")));

        cut.Find(".cy-popover__panel").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        openState.ShouldBeFalse();
        cut.FindAll(".cy-popover__panel").Count.ShouldBe(0);
    }

    [Fact]
    public async Task Should_Close_On_Outside_Pointer()
    {
        var openState = true;
        var cut = Render<CyPopover>(p => p
            .Add(c => c.Label, "Options")
            .Add(c => c.Open, openState)
            .Add(c => c.OpenChanged, EventCallback.Factory.Create<bool>(this, v => openState = v))
            .Add(c => c.ChildContent, builder => builder.AddContent(0, "Body")));

        await cut.Instance.OnOutsidePointer();

        openState.ShouldBeFalse();
        cut.FindAll(".cy-popover__panel").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Respect_Disabled_State()
    {
        var cut = Render<CyPopover>(p => p
            .Add(c => c.Label, "Options")
            .Add(c => c.Disabled, true)
            .Add(c => c.ChildContent, builder => builder.AddContent(0, "Body")));

        var trigger = cut.Find("button.cy-popover__trigger");
        trigger.HasAttribute("disabled").ShouldBeTrue();
        trigger.Click();

        cut.FindAll(".cy-popover__panel").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Render_Title_And_Close_Button_With_Localised_Text()
    {
        var openState = true;
        var cut = Render<CyPopover>(p => p
            .Add(c => c.Label, "Dewisiadau")
            .Add(c => c.Title, "Colofnau gweladwy")
            .Add(c => c.ShowCloseButton, true)
            .Add(c => c.Text, new CyPopoverText { Close = "Cau" })
            .Add(c => c.Open, openState)
            .Add(c => c.OpenChanged, EventCallback.Factory.Create<bool>(this, v => openState = v))
            .Add(c => c.ChildContent, builder => builder.AddContent(0, "Cynnwys")));

        var panel = cut.Find(".cy-popover__panel");
        var title = cut.Find(".cy-popover__title");
        title.TextContent.ShouldContain("Colofnau gweladwy");
        panel.GetAttribute("aria-labelledby").ShouldBe(title.GetAttribute("id"));

        var closeBtn = cut.Find("button.cy-popover__close");
        closeBtn.GetAttribute("aria-label").ShouldBe("Cau");
        cut.ShouldHaveNoMarkupProblems();

        closeBtn.Click();
        openState.ShouldBeFalse();
        cut.FindAll(".cy-popover__panel").Count.ShouldBe(0);
    }

    [Theory]
    [InlineData(CyPopoverPlacement.BottomStart, "cy-popover__panel--bottom-start")]
    [InlineData(CyPopoverPlacement.BottomEnd, "cy-popover__panel--bottom-end")]
    [InlineData(CyPopoverPlacement.TopStart, "cy-popover__panel--top-start")]
    [InlineData(CyPopoverPlacement.TopEnd, "cy-popover__panel--top-end")]
    public void Should_Apply_Placement_Modifier_Class(CyPopoverPlacement placement, string expectedClass)
    {
        var cut = Render<CyPopover>(p => p
            .Add(c => c.Label, "Options")
            .Add(c => c.Open, true)
            .Add(c => c.Placement, placement)
            .Add(c => c.ChildContent, builder => builder.AddContent(0, "Body")));

        cut.Find(".cy-popover__panel").ClassList.ShouldContain(expectedClass);
    }
}
