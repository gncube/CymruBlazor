using Bunit;
using CymruBlazor.Components.Data;
using CymruBlazor.Testing;
using Microsoft.AspNetCore.Components;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Data;

public sealed class CyDataTableColumnChooserAndRowActionsTests : TestContextBase
{
    private sealed record Patient(int Id, string Name, string Ward, string Status);

    private static readonly string[] ExpectedVisibleColumns = ["name", "status"];
    private static readonly string[] ExpectedHeaders = ["Name", "Status"];

    private static readonly IReadOnlyList<Patient> SamplePatients =
    [
        new(1, "Alys Evans", "Cardiology", "Active"),
        new(2, "Bryn Davies", "Neurology", "Discharged")
    ];

    private static IReadOnlyList<CyDataColumn<Patient>> SampleColumns =>
    [
        new() { Header = "Name", Key = "name", Value = p => p.Name, Hideable = false },
        new() { Header = "Ward", Key = "ward", Value = p => p.Ward },
        new() { Header = "Status", Key = "status", Value = p => p.Status }
    ];

    public CyDataTableColumnChooserAndRowActionsTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule("./_content/CymruBlazor/js/cymru-editing.js").Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void Should_Not_Render_Column_Chooser_By_Default()
    {
        var cut = Render<CyDataTable<Patient>>(p => p
            .Add(c => c.Caption, "Patients")
            .Add(c => c.Items, SamplePatients)
            .Add(c => c.Columns, SampleColumns));

        cut.FindAll(".cy-data-table__column-chooser").Count.ShouldBe(0);
        cut.FindAll("thead th").Count.ShouldBe(3);
    }

    [Fact]
    public void Should_Toggle_Column_Visibility_Via_Column_Chooser()
    {
        IReadOnlyList<string>? visibleColumns = null;
        var cut = Render<CyDataTable<Patient>>(p => p
            .Add(c => c.Caption, "Patients")
            .Add(c => c.Items, SamplePatients)
            .Add(c => c.Columns, SampleColumns)
            .Add(c => c.ShowColumnChooser, true)
            .Add(c => c.VisibleColumnsChanged, EventCallback.Factory.Create<IReadOnlyList<string>>(this, v => visibleColumns = v)));

        // Open column chooser popover
        cut.Find(".cy-data-table__column-chooser button.cy-popover__trigger").Click();

        var checkboxes = cut.FindAll(".cy-data-table__column-chooser-item input[type='checkbox']");
        checkboxes.Count.ShouldBe(3);

        // Name has Hideable = false -> disabled
        checkboxes[0].HasAttribute("disabled").ShouldBeTrue();
        checkboxes[1].HasAttribute("disabled").ShouldBeFalse();

        // Uncheck Ward
        checkboxes[1].Change(false);

        visibleColumns.ShouldNotBeNull();
        visibleColumns.ShouldBe(ExpectedVisibleColumns);

        var headers = cut.FindAll("thead th").Select(th => th.TextContent.Trim()).ToList();
        headers.ShouldBe(ExpectedHeaders);
        cut.Find("[role='status']").TextContent.ShouldContain("2 of 3 columns visible.");

        // Unchecking Status too -> Status is last hideable? Actually Name is still visible (total 2), so Status can be hidden, leaving only Name
        checkboxes = cut.FindAll(".cy-data-table__column-chooser-item input[type='checkbox']");
        checkboxes[2].Change(false);
        cut.FindAll("thead th").Count.ShouldBe(1);

        // Click "Show all"
        cut.Find("button.cy-data-table__column-chooser-reset").Click();
        cut.FindAll("thead th").Count.ShouldBe(3);
        cut.ShouldHaveNoMarkupProblems();
    }

    [Fact]
    public void Should_Respect_Initial_Column_Visible_False()
    {
        var cols = new List<CyDataColumn<Patient>>
        {
            new() { Header = "Name", Key = "name", Value = p => p.Name },
            new() { Header = "Ward", Key = "ward", Value = p => p.Ward, Visible = false },
            new() { Header = "Status", Key = "status", Value = p => p.Status }
        };

        var cut = Render<CyDataTable<Patient>>(p => p
            .Add(c => c.Caption, "Patients")
            .Add(c => c.Items, SamplePatients)
            .Add(c => c.Columns, cols)
            .Add(c => c.ShowColumnChooser, true));

        var headers = cut.FindAll("thead th").Select(th => th.TextContent.Trim()).ToList();
        headers.ShouldBe(ExpectedHeaders);
    }

    [Fact]
    public void Should_Disable_Last_Remaining_Visible_Column_Checkbox()
    {
        var cols = new List<CyDataColumn<Patient>>
        {
            new() { Header = "Name", Key = "name", Value = p => p.Name },
            new() { Header = "Ward", Key = "ward", Value = p => p.Ward, Visible = false }
        };

        var cut = Render<CyDataTable<Patient>>(p => p
            .Add(c => c.Caption, "Patients")
            .Add(c => c.Items, SamplePatients)
            .Add(c => c.Columns, cols)
            .Add(c => c.ShowColumnChooser, true));

        cut.Find(".cy-data-table__column-chooser button.cy-popover__trigger").Click();

        var checkboxes = cut.FindAll(".cy-data-table__column-chooser-item input[type='checkbox']");
        checkboxes[0].HasAttribute("disabled").ShouldBeTrue();
        checkboxes[1].HasAttribute("disabled").ShouldBeFalse();
    }

    [Fact]
    public void Should_Render_RowActionItems_As_DropdownMenu_And_Invoke_Callback()
    {
        Patient? actedOn = null;
        var cut = Render<CyDataTable<Patient>>(p => p
            .Add(c => c.Caption, "Patients")
            .Add(c => c.Items, SamplePatients)
            .Add(c => c.Columns, SampleColumns)
            .Add(c => c.RowLabel, pt => pt.Name)
            .Add(c => c.RowActionItems, pt =>
            [
                new CyDataRowAction<Patient>("View", Icon: "eye", Href: $"/patients/{pt.Id}"),
                new CyDataRowAction<Patient>("Discharge", Icon: "check", Disabled: pt.Status == "Discharged", OnClick: p2 => { actedOn = p2; return Task.CompletedTask; })
            ]));

        var actionTriggers = cut.FindAll(".cy-data-table__actions-cell button.cy-dropdown-menu__trigger");
        actionTriggers.Count.ShouldBe(2);
        actionTriggers[0].GetAttribute("aria-label").ShouldBe("Actions for Alys Evans");

        // Open first row's menu
        actionTriggers[0].Click();
        var menuItems = cut.FindAll(".cy-data-table__actions-cell [role='menuitem']");
        menuItems.Count.ShouldBe(2);
        menuItems[0].GetAttribute("href").ShouldBe("/patients/1");

        // Click Discharge on Alys Evans
        menuItems[1].Click();
        actedOn.ShouldBe(SamplePatients[0]);

        // Open second row's menu (Bryn Davies is Discharged -> Disabled)
        actionTriggers = cut.FindAll(".cy-data-table__actions-cell button.cy-dropdown-menu__trigger");
        actionTriggers[1].Click();
        var secondMenuItems = cut.FindAll(".cy-data-table__actions-cell [role='menuitem']");
        secondMenuItems[1].GetAttribute("aria-disabled").ShouldBe("true");
        cut.ShouldHaveNoMarkupProblems();
    }
}
