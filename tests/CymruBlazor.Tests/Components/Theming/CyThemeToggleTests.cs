using Bunit;
using CymruBlazor.Components.Theming;
using CymruBlazor.Services;
using CymruBlazor.Themes;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Theming;

public sealed class CyThemeToggleTests : TestContextBase
{
    public CyThemeToggleTests()
    {
        Services.AddSingleton<IThemeService>(new ThemeService());
    }
    [Fact]
    public void Should_Render_Button_And_Toggle_Between_Light_And_Dark()
    {
        var themeService = Services.GetRequiredService<IThemeService>();
        ThemeMode? callbackMode = null;

        var cut = Render<CyThemeToggle>(p => p
            .Add(c => c.OnThemeChanged, EventCallback.Factory.Create<ThemeMode>(this, mode => callbackMode = mode)));

        var button = cut.Find("button.cy-theme-toggle");
        button.GetAttribute("type").ShouldBe("button");
        button.GetAttribute("aria-label").ShouldNotBeNullOrWhiteSpace();
        button.TextContent.ShouldContain("Dark");

        button.Click();

        themeService.CurrentTheme.Mode.ShouldBe(ThemeMode.Dark);
        callbackMode.ShouldBe(ThemeMode.Dark);
        cut.Find("button.cy-theme-toggle").TextContent.ShouldContain("Light");

        cut.Find("button.cy-theme-toggle").Click();
        themeService.CurrentTheme.Mode.ShouldBe(ThemeMode.Light);
        callbackMode.ShouldBe(ThemeMode.Light);
    }

    [Fact]
    public void Should_Cycle_Light_Dark_HighContrast_When_IncludeHighContrast_Is_True()
    {
        var themeService = Services.GetRequiredService<IThemeService>();

        var cut = Render<CyThemeToggle>(p => p
            .Add(c => c.IncludeHighContrast, true));

        var button = cut.Find("button.cy-theme-toggle");

        button.Click();
        themeService.CurrentTheme.Mode.ShouldBe(ThemeMode.Dark);

        cut.Find("button.cy-theme-toggle").Click();
        themeService.CurrentTheme.Mode.ShouldBe(ThemeMode.HighContrast);

        cut.Find("button.cy-theme-toggle").Click();
        themeService.CurrentTheme.Mode.ShouldBe(ThemeMode.Light);
    }

    [Fact]
    public async Task Should_Update_When_ThemeService_Changes_Externally()
    {
        var themeService = Services.GetRequiredService<IThemeService>();
        var cut = Render<CyThemeToggle>();

        await cut.InvokeAsync(async () => await themeService.SetThemeAsync(ThemeMode.Dark));

        cut.Find("button.cy-theme-toggle").TextContent.ShouldContain("Light");
    }

    [Fact]
    public void Should_Support_IconOnly_HideIcon_Disabled_And_Custom_AriaLabel()
    {
        var cut = Render<CyThemeToggle>(p => p
            .Add(c => c.ShowLabel, false)
            .Add(c => c.Disabled, true)
            .Add(c => c.AriaLabel, "Toggle colour theme"));

        var button = cut.Find("button.cy-theme-toggle");
        button.HasAttribute("disabled").ShouldBeTrue();
        button.GetAttribute("aria-label").ShouldBe("Toggle colour theme");
        button.QuerySelector(".cy-theme-toggle__label").ShouldBeNull();
        cut.Find("svg.cy-icon").ShouldNotBeNull();

        var noIconCut = Render<CyThemeToggle>(p => p
            .Add(c => c.ShowIcon, false));
        noIconCut.FindAll("svg.cy-icon").ShouldBeEmpty();
    }

    [Fact]
    public void Should_Support_Welsh_Localisation_Via_CyThemeToggleText()
    {
        var cut = Render<CyThemeToggle>(p => p
            .Add(c => c.Text, new CyThemeToggleText
            {
                DarkLabel = "Modd tywyll",
                SwitchToDarkAriaLabel = "Newid i'r modd tywyll"
            }));

        var button = cut.Find("button.cy-theme-toggle");
        button.TextContent.ShouldContain("Modd tywyll");
        button.GetAttribute("aria-label").ShouldBe("Newid i'r modd tywyll");
    }

    [Fact]
    public void Should_Apply_Custom_Id_Class_Style_And_Attributes()
    {
        var cut = Render<CyThemeToggle>(p => p
            .Add(c => c.Id, "header-theme-toggle")
            .Add(c => c.Class, "custom-toggle")
            .Add(c => c.Style, "margin-left: auto;")
            .AddUnmatched("data-testid", "theme-toggle"));

        var button = cut.Find("button.cy-theme-toggle");
        button.Id.ShouldBe("header-theme-toggle");
        button.ClassList.ShouldContain("custom-toggle");
        button.GetAttribute("style").ShouldNotBeNull().ShouldContain("margin-left: auto;");
        button.GetAttribute("data-testid").ShouldBe("theme-toggle");
    }
}
