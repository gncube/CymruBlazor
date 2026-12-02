using Bunit;
using CymruBlazor.Components.Content;
using Shouldly;
using Xunit;

namespace CymruBlazor.AccessibilityTests;

public sealed class CyTaskListAccessibilityTests : AxeTestBase
{
    private static IReadOnlyList<CyTaskItem> SampleTasks() =>
    [
        new("Patient details") { Href = "/tasks/patient", Status = CyTaskStatus.Completed },
        new("Medical history") { Href = "/tasks/history", Hint = "Conditions and allergies", Status = CyTaskStatus.InProgress },
        new("Consent") { Href = "/tasks/consent", Status = CyTaskStatus.NotStarted },
        new("Submit referral") { Status = CyTaskStatus.CannotStartYet },
        new("Insurance check") { Href = "/tasks/insurance", Status = CyTaskStatus.Error }
    ];

    [Fact]
    public async Task Should_Have_No_Violations()
    {
        var result = await ScanComponentAsync<CyTaskList>(p => p
            .Add(c => c.AriaLabel, "Referral tasks")
            .Add(c => c.Items, SampleTasks()));

        result.Violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Should_Have_No_Violations_In_Dark_And_High_Contrast_Themes(string theme)
    {
        var cut = Render<CyTaskList>(p => p
            .Add(c => c.AriaLabel, "Referral tasks")
            .Add(c => c.Items, SampleTasks()));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }
}
