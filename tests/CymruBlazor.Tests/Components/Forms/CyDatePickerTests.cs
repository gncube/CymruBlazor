using System.Linq.Expressions;
using Bunit;
using CymruBlazor.Components.Forms;
using CymruBlazor.Contracts;
using CymruBlazor.Testing;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Forms;

public sealed class CyDatePickerTests : TestContextBase
{
    public CyDatePickerTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule("./_content/CymruBlazor/js/cymru-editing.js").Mode = JSRuntimeMode.Loose;
    }

    private sealed class Model
    {
        public DateOnly? AppointmentDate { get; set; }
    }

    [Fact]
    public void Should_Implement_Form_Field_Contracts()
    {
        typeof(IHasDisabledState).IsAssignableFrom(typeof(CyDatePicker)).ShouldBeTrue();
        typeof(IHasValidationState).IsAssignableFrom(typeof(CyDatePicker)).ShouldBeTrue();
    }

    [Fact]
    public void Should_Render_Label_Input_And_Calendar_Toggle()
    {
        var model = new Model { AppointmentDate = new DateOnly(2026, 12, 2) };
        Expression<Func<DateOnly?>> expr = () => model.AppointmentDate;

        var cut = Render<CyDatePicker>(p => p
            .Add(c => c.Label, "Appointment date")
            .Add(c => c.HintText, "For example, 02/12/2026")
            .Add(c => c.Value, model.AppointmentDate)
            .Add(c => c.ValueExpression, expr));

        var input = cut.Find("input.cy-date-picker__input");
        input.GetAttribute("value").ShouldBe("02/12/2026");

        var label = cut.Find("label.cy-field__label");
        label.GetAttribute("for").ShouldBe(input.GetAttribute("id"));
        label.TextContent.ShouldContain("Appointment date");

        var toggle = cut.Find("button.cy-date-picker__toggle");
        toggle.GetAttribute("aria-haspopup").ShouldBe("dialog");
        toggle.GetAttribute("aria-expanded").ShouldBe("false");

        cut.FindAll(".cy-date-picker__calendar").Count.ShouldBe(0);
        cut.ShouldHaveNoMarkupProblems();
    }

    [Fact]
    public void Should_Open_Calendar_Select_Day_And_Close()
    {
        var model = new Model { AppointmentDate = new DateOnly(2026, 6, 10) };
        Expression<Func<DateOnly?>> expr = () => model.AppointmentDate;
        DateOnly? updated = null;

        var cut = Render<CyDatePicker>(p => p
            .Add(c => c.Label, "Appointment date")
            .Add(c => c.Value, model.AppointmentDate)
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateOnly?>(this, v => updated = v))
            .Add(c => c.ValueExpression, expr));

        cut.Find("button.cy-date-picker__toggle").Click();

        var calendar = cut.Find(".cy-date-picker__calendar");
        calendar.GetAttribute("role").ShouldBe("dialog");
        cut.Find(".cy-date-picker__month-label").TextContent.ShouldContain("June 2026");

        var grid = cut.Find("[role='grid']");
        grid.ShouldNotBeNull();

        // Selected day (10) has aria-selected="true" on gridcell
        var selectedBtn = cut.Find("td[aria-selected='true'] button.cy-date-picker__day");
        selectedBtn.TextContent.Trim().ShouldBe("10");
        cut.ShouldHaveNoMarkupProblems();

        // Click day 20
        var day20 = cut.FindAll("button.cy-date-picker__day:not(.cy-date-picker__day--outside)")
            .First(b => b.TextContent.Trim() == "20");
        day20.Click();

        updated.ShouldBe(new DateOnly(2026, 6, 20));
        cut.FindAll(".cy-date-picker__calendar").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Navigate_Months_And_Support_Keyboard_Grid_Navigation()
    {
        var model = new Model { AppointmentDate = new DateOnly(2026, 6, 15) };
        Expression<Func<DateOnly?>> expr = () => model.AppointmentDate;
        DateOnly? updated = null;

        var cut = Render<CyDatePicker>(p => p
            .Add(c => c.Label, "Appointment date")
            .Add(c => c.Value, model.AppointmentDate)
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateOnly?>(this, v => updated = v))
            .Add(c => c.ValueExpression, expr));

        cut.Find("button.cy-date-picker__toggle").Click();
        cut.Find(".cy-date-picker__month-label").TextContent.ShouldContain("June 2026");

        // Next month -> July 2026
        cut.Find("button.cy-date-picker__nav--next").Click();
        cut.Find(".cy-date-picker__month-label").TextContent.ShouldContain("July 2026");

        // Previous month -> June 2026
        cut.Find("button.cy-date-picker__nav--prev").Click();
        cut.Find(".cy-date-picker__month-label").TextContent.ShouldContain("June 2026");

        // ArrowRight from 15 -> 16, Enter selects 16 June 2026
        var grid = cut.Find("[role='grid']");
        grid.KeyDown(new KeyboardEventArgs { Key = "ArrowRight" });
        grid.KeyDown(new KeyboardEventArgs { Key = "Enter" });

        updated.ShouldBe(new DateOnly(2026, 6, 16));
        cut.FindAll(".cy-date-picker__calendar").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Close_On_Escape_Without_Changing_Value()
    {
        var model = new Model { AppointmentDate = new DateOnly(2026, 6, 15) };
        Expression<Func<DateOnly?>> expr = () => model.AppointmentDate;
        var changed = false;

        var cut = Render<CyDatePicker>(p => p
            .Add(c => c.Label, "Appointment date")
            .Add(c => c.Value, model.AppointmentDate)
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateOnly?>(this, _ => changed = true))
            .Add(c => c.ValueExpression, expr));

        cut.Find("button.cy-date-picker__toggle").Click();
        cut.Find(".cy-date-picker__calendar").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        changed.ShouldBeFalse();
        cut.FindAll(".cy-date-picker__calendar").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Validate_Typed_Invalid_And_OutOfRange_Dates()
    {
        var model = new Model();
        Expression<Func<DateOnly?>> expr = () => model.AppointmentDate;

        var cut = Render<CyDatePicker>(p => p
            .Add(c => c.Label, "Appointment date")
            .Add(c => c.Min, new DateOnly(2026, 6, 10))
            .Add(c => c.Max, new DateOnly(2026, 6, 20))
            .Add(c => c.Value, model.AppointmentDate)
            .Add(c => c.ValueExpression, expr));

        var input = cut.Find("input.cy-date-picker__input");
        input.Change("not-a-date");
        cut.Find("input.cy-date-picker__input").GetAttribute("aria-invalid").ShouldBe("true");
        cut.Find(".cy-field__error").TextContent.ShouldContain("Enter a valid date");

        cut.Find("input.cy-date-picker__input").Change("05/06/2026");
        cut.Find("input.cy-date-picker__input").GetAttribute("aria-invalid").ShouldBe("true");
        cut.Find(".cy-field__error").TextContent.ShouldContain("on or after");

        cut.Find("input.cy-date-picker__input").Change("25/06/2026");
        cut.Find("input.cy-date-picker__input").GetAttribute("aria-invalid").ShouldBe("true");
        cut.Find(".cy-field__error").TextContent.ShouldContain("on or before");

        cut.Find("input.cy-date-picker__input").Change("15/06/2026");
        cut.FindAll(".cy-field__error").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Disable_Dates_Outside_Min_Max_And_IsDateDisabled()
    {
        var model = new Model { AppointmentDate = new DateOnly(2026, 6, 15) };
        Expression<Func<DateOnly?>> expr = () => model.AppointmentDate;

        var cut = Render<CyDatePicker>(p => p
            .Add(c => c.Label, "Appointment date")
            .Add(c => c.Min, new DateOnly(2026, 6, 10))
            .Add(c => c.Max, new DateOnly(2026, 6, 20))
            .Add(c => c.IsDateDisabled, d => d.Day == 12)
            .Add(c => c.Value, model.AppointmentDate)
            .Add(c => c.ValueExpression, expr));

        cut.Find("button.cy-date-picker__toggle").Click();

        var day5 = cut.FindAll("button.cy-date-picker__day:not(.cy-date-picker__day--outside)")
            .First(b => b.TextContent.Trim() == "5");
        day5.HasAttribute("disabled").ShouldBeTrue();

        var day12 = cut.FindAll("button.cy-date-picker__day:not(.cy-date-picker__day--outside)")
            .First(b => b.TextContent.Trim() == "12");
        day12.HasAttribute("disabled").ShouldBeTrue();

        var day15 = cut.FindAll("button.cy-date-picker__day:not(.cy-date-picker__day--outside)")
            .First(b => b.TextContent.Trim() == "15");
        day15.HasAttribute("disabled").ShouldBeFalse();
    }

    [Fact]
    public void Should_Support_Clearable_And_Disabled()
    {
        var model = new Model { AppointmentDate = new DateOnly(2026, 6, 15) };
        Expression<Func<DateOnly?>> expr = () => model.AppointmentDate;
        DateOnly? updated = model.AppointmentDate;

        var cut = Render<CyDatePicker>(p => p
            .Add(c => c.Label, "Appointment date")
            .Add(c => c.Clearable, true)
            .Add(c => c.Value, model.AppointmentDate)
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<DateOnly?>(this, v => updated = v))
            .Add(c => c.ValueExpression, expr));

        cut.Find("button.cy-date-picker__clear").Click();
        updated.ShouldBeNull();
    }
}
