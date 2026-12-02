using Bunit;
using CymruBlazor.Components.Layout;
using Microsoft.AspNetCore.Components;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Layout;

public sealed class CyActionLinkTests : TestContextBase
{
    [Fact]
    public void Should_Render_Anchor_With_Href_Label_And_Icon()
    {
        var cut = Render<CyActionLink>(p => p
            .Add(c => c.Href, "/find-pharmacy")
            .Add(c => c.Label, "Find a pharmacy"));

        var link = cut.Find("a.cy-action-link");
        link.GetAttribute("href").ShouldBe("/find-pharmacy");
        cut.Find(".cy-action-link__text").TextContent.Trim().ShouldBe("Find a pharmacy");
        cut.Find(".cy-action-link__icon svg.cy-icon").ShouldNotBeNull();
    }

    [Fact]
    public void Should_Support_ChildContent()
    {
        var cut = Render<CyActionLink>(p => p
            .Add(c => c.Href, "/book")
            .AddChildContent("Book a GP appointment"));

        cut.Find(".cy-action-link__text").TextContent.Trim().ShouldBe("Book a GP appointment");
    }

    [Fact]
    public void Should_Render_Button_And_Invoke_OnClick_When_Href_Is_Omitted()
    {
        var clicked = false;
        var cut = Render<CyActionLink>(p => p
            .Add(c => c.Label, "Start assessment")
            .Add(c => c.OnClick, EventCallback.Factory.Create(this, () => clicked = true)));

        var button = cut.Find("button.cy-action-link");
        button.GetAttribute("type").ShouldBe("button");
        button.Click();

        clicked.ShouldBeTrue();
    }

    [Fact]
    public void Should_Render_NewTab_Attributes_And_ScreenReader_Notice_When_OpenInNewTab_Is_True()
    {
        var cut = Render<CyActionLink>(p => p
            .Add(c => c.Href, "https://111.wales.nhs.uk")
            .Add(c => c.Label, "Visit NHS 111 Wales")
            .Add(c => c.OpenInNewTab, true));

        var link = cut.Find("a.cy-action-link");
        link.GetAttribute("target").ShouldBe("_blank");
        link.GetAttribute("rel").ShouldBe("noopener noreferrer");
        cut.Find(".u-sr-only").TextContent.ShouldContain("(opens in a new tab)");
    }

    [Fact]
    public void Should_Support_Welsh_Localisation_Via_CyActionLinkText()
    {
        var cut = Render<CyActionLink>(p => p
            .Add(c => c.Href, "https://111.wales.nhs.uk")
            .Add(c => c.Label, "Ymweld â GIG 111 Cymru")
            .Add(c => c.OpenInNewTab, true)
            .Add(c => c.Text, new CyActionLinkText { OpensInNewTab = "(yn agor mewn tab newydd)" }));

        cut.Find(".u-sr-only").TextContent.ShouldContain("(yn agor mewn tab newydd)");
    }

    [Fact]
    public void Should_Apply_Custom_Id_Class_Style_And_Attributes()
    {
        var cut = Render<CyActionLink>(p => p
            .Add(c => c.Id, "start-action")
            .Add(c => c.Class, "custom-action")
            .Add(c => c.Style, "margin-top: 1rem;")
            .Add(c => c.Href, "/start")
            .Add(c => c.Label, "Start now")
            .AddUnmatched("data-testid", "action-link"));

        var link = cut.Find("a.cy-action-link");
        link.Id.ShouldBe("start-action");
        link.ClassList.ShouldContain("custom-action");
        link.GetAttribute("style").ShouldNotBeNull().ShouldContain("margin-top: 1rem;");
        link.GetAttribute("data-testid").ShouldBe("action-link");
    }
}
