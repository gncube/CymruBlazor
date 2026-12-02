using System.Linq.Expressions;
using Bunit;
using CymruBlazor.Components.Forms;
using Shouldly;
using Xunit;

namespace CymruBlazor.AccessibilityTests;

public sealed class CyDatePickerAccessibilityTests : AxeTestBase
{
    private const string ModulePath = "./_content/CymruBlazor/js/cymru-editing.js";

    public CyDatePickerAccessibilityTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule(ModulePath).Mode = JSRuntimeMode.Loose;
    }

    private sealed class Model
    {
        public DateOnly? Date { get; set; } = new DateOnly(2026, 6, 15);
    }

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Should_Have_No_Violations_When_Closed(string theme)
    {
        var model = new Model();
        Expression<Func<DateOnly?>> expr = () => model.Date;

        var cut = Render<CyDatePicker>(p => p
            .Add(c => c.Label, "Appointment date")
            .Add(c => c.HintText, "Use DD/MM/YYYY format")
            .Add(c => c.Value, model.Date)
            .Add(c => c.ValueExpression, expr));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Should_Have_No_Violations_When_Calendar_Open(string theme)
    {
        var model = new Model();
        Expression<Func<DateOnly?>> expr = () => model.Date;

        var cut = Render<CyDatePicker>(p => p
            .Add(c => c.Label, "Appointment date")
            .Add(c => c.Value, model.Date)
            .Add(c => c.ValueExpression, expr));

        cut.Find("button.cy-date-picker__toggle").Click();

        var result = await ScanMarkupAsync(cut.Markup, theme: theme);
        result.Violations.ShouldBeEmpty();
    }
}
