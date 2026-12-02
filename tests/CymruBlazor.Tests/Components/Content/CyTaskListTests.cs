using Bunit;
using CymruBlazor.Components.Content;
using Microsoft.AspNetCore.Components;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Content;

public sealed class CyTaskListTests : TestContextBase
{
    private static IReadOnlyList<CyTaskItem> SampleTasks() =>
    [
        new("Patient details") { Href = "/tasks/patient", Status = CyTaskStatus.Completed },
        new("Medical history") { Href = "/tasks/history", Hint = "Conditions and allergies", Status = CyTaskStatus.InProgress },
        new("Consent") { Href = "/tasks/consent", Status = CyTaskStatus.NotStarted },
        new("Submit referral") { Href = "/tasks/submit", Status = CyTaskStatus.CannotStartYet },
        new("Insurance check") { Href = "/tasks/insurance", Status = CyTaskStatus.Error }
    ];

    [Fact]
    public void Should_Render_List_With_Items_Links_Hints_And_Statuses()
    {
        var cut = Render<CyTaskList>(p => p
            .Add(c => c.Items, SampleTasks()));

        var list = cut.Find("ul.cy-task-list");
        list.ShouldNotBeNull();

        var items = cut.FindAll("li.cy-task-list__item");
        items.Count.ShouldBe(5);

        // Completed item is a link with Completed status
        var firstLink = items[0].QuerySelector("a.cy-task-list__link");
        firstLink.ShouldNotBeNull();
        firstLink.GetAttribute("href").ShouldBe("/tasks/patient");
        items[0].QuerySelector(".cy-task-list__status")!.TextContent.Trim().ShouldBe("Completed");

        // InProgress item has hint and aria-describedby referencing hint and status
        var secondLink = items[1].QuerySelector("a.cy-task-list__link");
        secondLink.ShouldNotBeNull();
        var hint = items[1].QuerySelector(".cy-task-list__hint");
        hint.ShouldNotBeNull();
        hint.TextContent.Trim().ShouldBe("Conditions and allergies");
        var describedBy = secondLink.GetAttribute("aria-describedby");
        describedBy.ShouldNotBeNullOrWhiteSpace();
        describedBy.ShouldContain(hint.Id!);
        describedBy.ShouldContain(items[1].QuerySelector(".cy-task-list__status")!.Id!);
        items[1].QuerySelector(".cy-task-list__status")!.TextContent.Trim().ShouldBe("In progress");

        // NotStarted -> Incomplete
        items[2].QuerySelector(".cy-task-list__status")!.TextContent.Trim().ShouldBe("Incomplete");

        // CannotStartYet -> non-interactive text even when Href is provided
        items[3].QuerySelector("a").ShouldBeNull();
        items[3].QuerySelector("button").ShouldBeNull();
        items[3].QuerySelector(".cy-task-list__name")!.TextContent.Trim().ShouldBe("Submit referral");
        items[3].QuerySelector(".cy-task-list__status")!.TextContent.Trim().ShouldBe("Cannot start yet");

        // Error -> There is a problem
        items[4].QuerySelector(".cy-task-list__status")!.TextContent.Trim().ShouldBe("There is a problem");
    }

    [Fact]
    public void Should_Render_Buttons_And_Invoke_OnItemClick_When_Href_Is_Null()
    {
        CyTaskItem? clickedItem = null;
        var tasks = new List<CyTaskItem>
        {
            new("Verify identity") { Status = CyTaskStatus.NotStarted }
        };

        var cut = Render<CyTaskList>(p => p
            .Add(c => c.Items, tasks)
            .Add(c => c.OnItemClick, EventCallback.Factory.Create<CyTaskItem>(this, item => clickedItem = item)));

        var button = cut.Find("button.cy-task-list__link");
        button.Click();

        clickedItem.ShouldNotBeNull();
        clickedItem.Title.ShouldBe("Verify identity");
    }

    [Fact]
    public void Should_Support_ShowNumbers_As_Ordered_List()
    {
        var cut = Render<CyTaskList>(p => p
            .Add(c => c.Items, SampleTasks())
            .Add(c => c.ShowNumbers, true));

        cut.Find("ol.cy-task-list").ShouldNotBeNull();
    }

    [Fact]
    public void Should_Support_Welsh_Localisation_And_Custom_StatusText()
    {
        var tasks = new List<CyTaskItem>
        {
            new("Manylion claf") { Href = "/1", Status = CyTaskStatus.Completed },
            new("Cydsyniad") { Href = "/2", Status = CyTaskStatus.NotStarted },
            new("Cwblhau") { Href = "/3", Status = CyTaskStatus.NotStarted, StatusText = "Ar aros" }
        };

        var cut = Render<CyTaskList>(p => p
            .Add(c => c.Items, tasks)
            .Add(c => c.Text, new CyTaskListText
            {
                Completed = "Wedi'i gwblhau",
                NotStarted = "Heb ei gwblhau"
            }));

        var statuses = cut.FindAll(".cy-task-list__status");
        statuses[0].TextContent.Trim().ShouldBe("Wedi'i gwblhau");
        statuses[1].TextContent.Trim().ShouldBe("Heb ei gwblhau");
        statuses[2].TextContent.Trim().ShouldBe("Ar aros");
    }

    [Fact]
    public void Should_Apply_Custom_Id_Class_Style_AriaLabel_And_Attributes()
    {
        var cut = Render<CyTaskList>(p => p
            .Add(c => c.Id, "referral-tasks")
            .Add(c => c.Class, "custom-task-list")
            .Add(c => c.Style, "max-width: 40rem;")
            .Add(c => c.AriaLabel, "Referral tasks")
            .Add(c => c.Items, SampleTasks())
            .AddUnmatched("data-testid", "task-list"));

        var list = cut.Find("ul.cy-task-list");
        list.Id.ShouldBe("referral-tasks");
        list.ClassList.ShouldContain("custom-task-list");
        list.GetAttribute("style").ShouldNotBeNull().ShouldContain("max-width: 40rem;");
        list.GetAttribute("aria-label").ShouldBe("Referral tasks");
        list.GetAttribute("data-testid").ShouldBe("task-list");
    }
}
