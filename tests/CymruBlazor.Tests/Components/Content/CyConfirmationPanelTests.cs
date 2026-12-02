using Bunit;
using CymruBlazor.Components.Content;
using CymruBlazor.Enums;
using Microsoft.AspNetCore.Components;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Content;

public sealed class CyConfirmationPanelTests : TestContextBase
{
    [Fact]
    public void Should_Render_Success_Panel_With_Heading_Reference_And_Body()
    {
        var cut = Render<CyConfirmationPanel>(p => p
            .Add(c => c.Heading, "Application complete")
            .Add(c => c.Reference, "HDJ2123F")
            .AddChildContent("<p>We have sent you a confirmation email.</p>"));

        var panel = cut.Find(".cy-confirmation-panel");
        panel.ClassList.ShouldContain("cy-confirmation-panel--success");
        panel.GetAttribute("role").ShouldBe("status");

        var heading = cut.Find("h1.cy-confirmation-panel__title");
        heading.TextContent.Trim().ShouldBe("Application complete");

        var body = cut.Find(".cy-confirmation-panel__body");
        body.TextContent.ShouldContain("Your reference number");
        body.TextContent.ShouldContain("HDJ2123F");
        body.InnerHtml.ShouldContain("<p>We have sent you a confirmation email.</p>");
    }

    [Fact]
    public void Should_Support_Configurable_HeadingLevel_And_HeadingTemplate()
    {
        var cut = Render<CyConfirmationPanel>(p => p
            .Add(c => c.HeadingLevel, 2)
            .Add(c => c.HeadingTemplate, (RenderFragment)(b =>
            {
                b.OpenElement(0, "span");
                b.AddContent(1, "Referral submitted");
                b.CloseElement();
            })));

        var heading = cut.Find("h2.cy-confirmation-panel__title");
        heading.InnerHtml.ShouldContain("<span>Referral submitted</span>");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void Should_Throw_When_HeadingLevel_Is_Out_Of_Range(int level)
    {
        Should.Throw<InvalidOperationException>(() =>
            Render<CyConfirmationPanel>(p => p
                .Add(c => c.Heading, "Done")
                .Add(c => c.HeadingLevel, level)));
    }

    [Theory]
    [InlineData(ComponentColour.Primary, "cy-confirmation-panel--primary")]
    [InlineData(ComponentColour.Info, "cy-confirmation-panel--info")]
    [InlineData(ComponentColour.Warning, "cy-confirmation-panel--warning")]
    [InlineData(ComponentColour.Danger, "cy-confirmation-panel--danger")]
    public void Should_Apply_Colour_Variant_Modifier(ComponentColour colour, string expectedClass)
    {
        var cut = Render<CyConfirmationPanel>(p => p
            .Add(c => c.Heading, "Status")
            .Add(c => c.Colour, colour));

        cut.Find(".cy-confirmation-panel").ClassList.ShouldContain(expectedClass);
    }

    [Fact]
    public void Should_Support_Welsh_Localisation_Via_CyConfirmationPanelText()
    {
        var cut = Render<CyConfirmationPanel>(p => p
            .Add(c => c.Heading, "Cais wedi'i gwblhau")
            .Add(c => c.Reference, "CYM-9042")
            .Add(c => c.Text, new CyConfirmationPanelText { ReferenceLabel = "Eich cyfeirnod" }));

        var body = cut.Find(".cy-confirmation-panel__body");
        body.TextContent.ShouldContain("Eich cyfeirnod");
        body.TextContent.ShouldContain("CYM-9042");
    }

    [Fact]
    public void Should_Apply_Custom_Id_Class_Style_Role_And_Attributes()
    {
        var cut = Render<CyConfirmationPanel>(p => p
            .Add(c => c.Id, "confirm-panel")
            .Add(c => c.Class, "custom-panel")
            .Add(c => c.Style, "margin-top: 2rem;")
            .Add(c => c.Role, "region")
            .Add(c => c.Title, "Booking confirmed")
            .AddUnmatched("data-testid", "confirmation-panel"));

        var panel = cut.Find(".cy-confirmation-panel");
        panel.Id.ShouldBe("confirm-panel");
        panel.ClassList.ShouldContain("custom-panel");
        panel.GetAttribute("style").ShouldNotBeNull().ShouldContain("margin-top: 2rem;");
        panel.GetAttribute("role").ShouldBe("region");
        panel.GetAttribute("data-testid").ShouldBe("confirmation-panel");
        cut.Find("h1.cy-confirmation-panel__title").TextContent.Trim().ShouldBe("Booking confirmed");
    }
}
