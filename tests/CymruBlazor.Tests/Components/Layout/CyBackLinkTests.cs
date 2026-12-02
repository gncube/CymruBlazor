using Bunit;
using CymruBlazor.Components.Layout;
using Microsoft.AspNetCore.Components;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Layout;

public sealed class CyBackLinkTests : TestContextBase
{
    [Fact]
    public void Should_Render_Anchor_With_Href_Default_Label_And_Icon()
    {
        var cut = Render<CyBackLink>(p => p
            .Add(c => c.Href, "/previous-step"));

        var link = cut.Find("a.cy-back-link");
        link.GetAttribute("href").ShouldBe("/previous-step");
        link.TextContent.Trim().ShouldBe("Back");
        cut.Find("svg.cy-icon").ShouldNotBeNull();
    }

    [Fact]
    public void Should_Render_Custom_Label_And_ChildContent_Precedence()
    {
        var cut = Render<CyBackLink>(p => p
            .Add(c => c.Href, "/home")
            .Add(c => c.Label, "Back to search")
            .AddChildContent("<strong>Return to dashboard</strong>"));

        var link = cut.Find("a.cy-back-link");
        link.InnerHtml.ShouldContain("<strong>Return to dashboard</strong>");
        link.TextContent.ShouldNotContain("Back to search");
    }

    [Fact]
    public void Should_Render_Button_And_Invoke_OnClick_When_Href_Is_Omitted()
    {
        var clicked = false;
        var cut = Render<CyBackLink>(p => p
            .Add(c => c.Label, "Go back")
            .Add(c => c.OnClick, EventCallback.Factory.Create(this, () => clicked = true)));

        var button = cut.Find("button.cy-back-link");
        button.GetAttribute("type").ShouldBe("button");
        button.TextContent.Trim().ShouldBe("Go back");

        button.Click();
        clicked.ShouldBeTrue();
    }

    [Fact]
    public void Should_Support_Welsh_Localisation_Via_CyBackLinkText()
    {
        var cut = Render<CyBackLink>(p => p
            .Add(c => c.Href, "/cy/home")
            .Add(c => c.Text, new CyBackLinkText { DefaultLabel = "Yn ôl" }));

        cut.Find("a.cy-back-link").TextContent.Trim().ShouldBe("Yn ôl");
    }

    [Fact]
    public void Should_Apply_Custom_Id_Class_Style_And_Attributes()
    {
        var cut = Render<CyBackLink>(p => p
            .Add(c => c.Id, "back-nav")
            .Add(c => c.Class, "custom-back")
            .Add(c => c.Style, "margin-bottom: 1rem;")
            .Add(c => c.Href, "/start")
            .AddUnmatched("data-testid", "back-link"));

        var link = cut.Find("a.cy-back-link");
        link.Id.ShouldBe("back-nav");
        link.ClassList.ShouldContain("custom-back");
        link.GetAttribute("style").ShouldNotBeNull().ShouldContain("margin-bottom: 1rem;");
        link.GetAttribute("data-testid").ShouldBe("back-link");
    }
}
