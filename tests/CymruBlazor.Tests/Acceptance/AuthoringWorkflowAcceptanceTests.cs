using System.Globalization;
using Bunit;
using CymruBlazor.Components.Content;
using CymruBlazor.Components.Data;
using CymruBlazor.Components.Forms;
using CymruBlazor.Components.Layout;
using CymruBlazor.Enums;
using CymruBlazor.Testing;
using Microsoft.AspNetCore.Components;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Acceptance;

/// <summary>
/// ATDD acceptance tests for Phase 2 authoring workflows using shipped v2.6.0 components.
/// </summary>
public sealed class AuthoringWorkflowAcceptanceTests : CymruTestContext
{
    private sealed record QuestionItem(string Id, string Title, string Section);

    private sealed record AuditRecord(
        string Id,
        string EventLabel,
        string Actor,
        DateTimeOffset Timestamp,
        string Action,
        string DiffSummary);

    private sealed record ProfileRow(string Id, string Name, string Status);

    [Fact]
    public void TestProfile_Workspace_Supports_List_Canvas_And_Collapsible_Preview_Panes()
    {
        var inspectorCollapsed = false;

        var cut = Render<CyWorkspace>(ws => ws
            .Add(p => p.Style, "--cy-workspace-height: 70vh")
            .AddChildContent(builder =>
            {
                builder.OpenComponent<CyWorkspacePane>(0);
                builder.AddAttribute(1, nameof(CyWorkspacePane.Title), "Sections");
                builder.AddAttribute(2, nameof(CyWorkspacePane.Width), "16rem");
                builder.AddAttribute(3, nameof(CyWorkspacePane.Collapsible), true);
                builder.AddAttribute(4, nameof(CyWorkspacePane.ChildContent), (RenderFragment)(b => b.AddContent(0, "Section list")));
                builder.CloseComponent();

                builder.OpenComponent<CyWorkspacePane>(10);
                builder.AddAttribute(11, nameof(CyWorkspacePane.Title), "Question Editor");
                builder.AddAttribute(12, nameof(CyWorkspacePane.Fill), true);
                builder.AddAttribute(13, nameof(CyWorkspacePane.ChildContent), (RenderFragment)(b => b.AddContent(0, "Editor canvas")));
                builder.CloseComponent();

                builder.OpenComponent<CyWorkspacePane>(20);
                builder.AddAttribute(21, nameof(CyWorkspacePane.Title), "Preview");
                builder.AddAttribute(22, nameof(CyWorkspacePane.Width), "18rem");
                builder.AddAttribute(23, nameof(CyWorkspacePane.Collapsible), true);
                builder.AddAttribute(24, nameof(CyWorkspacePane.Collapsed), inspectorCollapsed);
                builder.AddAttribute(25, nameof(CyWorkspacePane.CollapsedChanged), EventCallback.Factory.Create<bool>(this, v => inspectorCollapsed = v));
                builder.AddAttribute(26, nameof(CyWorkspacePane.ChildContent), (RenderFragment)(b => b.AddContent(0, "Live preview")));
                builder.CloseComponent();
            }));

        cut.ShouldHaveNoMarkupProblems();
        var panes = cut.FindAll("section.cy-workspace-pane");
        panes.Count.ShouldBe(3);

        var collapsePreviewBtn = cut.Find("button[aria-label='Collapse Preview']");
        collapsePreviewBtn.Click();
        inspectorCollapsed.ShouldBeTrue();
    }

    [Fact]
    public void QuestionOrdering_SortableList_Supports_Accessible_Move_And_CrossGroup_Movement()
    {
        var sectionA = new List<QuestionItem>
        {
            new("q1", "Patient consent", "A"),
            new("q2", "Sample type", "A")
        };
        var sectionB = new List<QuestionItem>
        {
            new("q3", "Phenotype terms", "B")
        };

        CyReorderEventArgs<QuestionItem>? lastReorder = null;

        var cutA = Render<CySortableList<QuestionItem>>(p => p
            .Add(x => x.Id, "section-a")
            .Add(x => x.Group, "profile-questions")
            .Add(x => x.Label, "Section A questions")
            .Add(x => x.Items, sectionA)
            .Add(x => x.KeySelector, q => q.Id)
            .Add(x => x.ItemLabelSelector, q => q.Title)
            .Add(x => x.ItemTemplate, q => builder => builder.AddContent(0, q.Title))
            .Add(x => x.OnReorder, EventCallback.Factory.Create<CyReorderEventArgs<QuestionItem>>(this, args => lastReorder = args)));

        var cutB = Render<CySortableList<QuestionItem>>(p => p
            .Add(x => x.Id, "section-b")
            .Add(x => x.Group, "profile-questions")
            .Add(x => x.Label, "Section B questions")
            .Add(x => x.Items, sectionB)
            .Add(x => x.KeySelector, q => q.Id)
            .Add(x => x.ItemLabelSelector, q => q.Title)
            .Add(x => x.ItemTemplate, q => builder => builder.AddContent(0, q.Title)));

        cutA.ShouldHaveNoMarkupProblems();
        cutB.ShouldHaveNoMarkupProblems();

        // Accessible Move Down button on first item
        cutA.Find("button[data-cy-action='down']").Click();
        lastReorder.ShouldNotBeNull();
        lastReorder.OldIndex.ShouldBe(0);
        lastReorder.NewIndex.ShouldBe(1);

        // Cross-group "Move to" menu is rendered when peer list shares the same Group
        cutA.Render();
        cutA.Find("button[aria-label='Move Patient consent to another list']").ShouldNotBeNull();
    }

    [Fact]
    public void RuleAuthoring_CyRuleBuilder_Edits_Conditions_And_Produces_Summary_Without_Executing_Rules()
    {
        var fields = new[]
        {
            new CyRuleField { Key = "age", Label = "Patient age", Type = CyRuleFieldType.Number },
            new CyRuleField { Key = "consent", Label = "Consent recorded", Type = CyRuleFieldType.Boolean }
        };
        var rule = new CyRuleGroup();

        var cut = Render<CyRuleBuilder>(p => p
            .Add(x => x.Label, "Eligibility rule")
            .Add(x => x.Fields, fields)
            .Add(x => x.Value, rule)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<CyRuleGroup>(this, updated => rule = updated)));

        cut.ShouldHaveNoMarkupProblems();
        cut.Find("fieldset").ShouldNotBeNull();

        var summary = CyRuleSummary.Describe(rule, fields, null, CultureInfo.InvariantCulture);
        summary.ShouldNotBeNull();
    }

    [Fact]
    public void AuditTimeline_Projects_Actor_Timestamp_Label_And_Diff_Summary()
    {
        var entries = new[]
        {
            new AuditRecord("1", "Published profile", "Dr. Gwen Evans", new DateTimeOffset(2026, 12, 1, 10, 30, 0, TimeSpan.Zero), "Published", "Status: Draft -> Active"),
            new AuditRecord("2", "Updated eligibility rule", "Aled Jones", new DateTimeOffset(2026, 12, 2, 14, 15, 0, TimeSpan.Zero), "Edited", "Added age >= 18 condition")
        };

        var cut = Render<CyTimeline>(tl => tl
            .Add(p => p.Label, "Profile audit history")
            .AddChildContent(builder =>
            {
                var seq = 0;
                foreach (var entry in entries)
                {
                    builder.OpenComponent<CyTimelineItem>(seq++);
                    builder.AddAttribute(seq++, nameof(CyTimelineItem.Title), entry.EventLabel);
                    builder.AddAttribute(seq++, nameof(CyTimelineItem.Actor), entry.Actor);
                    builder.AddAttribute(seq++, nameof(CyTimelineItem.Time), entry.Timestamp.ToString("HH:mm, dd MMM yyyy", CultureInfo.InvariantCulture));
                    builder.AddAttribute(seq++, nameof(CyTimelineItem.DateTime), entry.Timestamp);
                    builder.AddAttribute(seq++, nameof(CyTimelineItem.BadgeText), entry.Action);
                    builder.AddAttribute(seq++, nameof(CyTimelineItem.Description), entry.DiffSummary);
                    builder.CloseComponent();
                }
            }));

        cut.ShouldHaveNoMarkupProblems();
        var items = cut.FindAll("ol.cy-timeline > li.cy-timeline__item");
        items.Count.ShouldBe(2);
        cut.Markup.ShouldContain("Dr. Gwen Evans");
        cut.Markup.ShouldContain("Status: Draft -&gt; Active");
    }

    [Fact]
    public void TerminologySelection_MultiCombobox_Renders_Selected_Chips_With_Remove_Buttons()
    {
        IEnumerable<string> selected = ["HP:0001250"];
        var selectedOptions = new[] { new CyOption<string>("HP:0001250", "Seizure (HP:0001250)") };

        var cut = Render<CyMultiCombobox<string>>(p => p
            .Add(x => x.Label, "HPO phenotypes")
            .Add(x => x.Value, selected)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<IEnumerable<string>>(this, v => selected = v))
            .Add(x => x.ValueExpression, () => selected)
            .Add(x => x.SelectedOptions, selectedOptions)
            .Add(x => x.ItemsProvider, (_, _) => Task.FromResult<IReadOnlyList<CyOption<string>>>(selectedOptions)));

        cut.ShouldHaveNoMarkupProblems();
        var removeBtn = cut.Find("button[aria-label='Remove Seizure (HP:0001250)']");
        removeBtn.Click();
        selected.ShouldBeEmpty();
    }

    [Fact]
    public void TerminologySelection_MultiCombobox_Supports_OptionTemplate_For_Coded_Metadata()
    {
        IEnumerable<string> selected = [];
        var items = new[]
        {
            new CyOption<string>("HP:0001250", "Seizure"),
            new CyOption<string>("HP:0001263", "Global developmental delay")
        };

        var cut = Render<CyMultiCombobox<string>>(p => p
            .Add(x => x.Label, "HPO phenotypes")
            .Add(x => x.Value, selected)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<IEnumerable<string>>(this, v => selected = v))
            .Add(x => x.ValueExpression, () => selected)
            .Add(x => x.Items, items)
            .Add(x => x.OptionTemplate, (CyOption<string> opt) => builder =>
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "data-code", opt.Value);
                builder.AddContent(2, $"{opt.Text} [{opt.Value}]");
                builder.CloseElement();
            }));

        cut.Find("input[role='combobox']").Input("Seizure");
        cut.ShouldHaveNoMarkupProblems();
        cut.Find("[role='option'] span[data-code='HP:0001250']").TextContent.ShouldBe("Seizure [HP:0001250]");
    }

    [Fact]
    public void DocumentUpload_CyFileUpload_Exposes_Accessible_Limits_And_Accepts_Upload_Callback()
    {
        var cut = Render<CyFileUpload>(p => p
            .Add(x => x.Label, "Supporting clinical documents")
            .Add(x => x.HintText, "PDF or PNG, up to 5 MB each.")
            .Add(x => x.Accept, ".pdf,image/png")
            .Add(x => x.Multiple, true)
            .Add(x => x.MaxFiles, 5)
            .Add(x => x.MaxFileSize, 5L * 1024 * 1024)
            .Add(x => x.Upload, _ => Task.FromResult(CyUploadResult.Success())));

        cut.ShouldHaveNoMarkupProblems();
        var input = cut.Find("input[type='file']");
        input.GetAttribute("accept").ShouldBe(".pdf,image/png");
        input.HasAttribute("multiple").ShouldBeTrue();
    }

    [Fact]
    public void QuestionBank_DataTable_Supports_Search_MultiSelect_And_RowActions()
    {
        var rows = new[]
        {
            new ProfileRow("p1", "BRCA1/2 Panel", "Active"),
            new ProfileRow("p2", "Cardiomyopathy Panel", "Draft")
        };
        IReadOnlyList<ProfileRow> selected = [];
        var columns = new CyDataColumn<ProfileRow>[]
        {
            new() { Header = "Profile", Value = r => r.Name, Sortable = true, RowHeader = true },
            new() { Header = "Status", Value = r => r.Status, Sortable = true }
        };
        var actions = new CyDataRowAction<ProfileRow>[]
        {
            new("Edit", OnClick: _ => Task.CompletedTask)
        };

        var cut = Render<CyDataTable<ProfileRow>>(p => p
            .Add(x => x.Caption, "Test Profiles")
            .Add(x => x.Columns, columns)
            .Add(x => x.Items, rows)
            .Add(x => x.KeySelector, r => r.Id)
            .Add(x => x.ShowSearch, true)
            .Add(x => x.SelectionMode, CyDataSelectionMode.Multiple)
            .Add(x => x.RowLabel, r => r.Name)
            .Add(x => x.SelectedItems, selected)
            .Add(x => x.SelectedItemsChanged, EventCallback.Factory.Create<IReadOnlyList<ProfileRow>>(this, s => selected = s))
            .Add(x => x.RowActionItems, _ => actions));

        cut.ShouldHaveNoMarkupProblems();
        cut.FindAll("tbody tr").Count.ShouldBe(2);
        cut.Find("input[type='search']").ShouldNotBeNull();
    }

    [Fact]
    public void NumericRange_CyNumberInput_Uses_Text_InputMode_Unit_Description_And_No_AriaValueNow()
    {
        decimal? dosage = 25m;
        var cut = Render<CyNumberInput<decimal?>>(p => p
            .Add(x => x.Label, "Dosage")
            .Add(x => x.Unit, "mg")
            .Add(x => x.Min, 1m)
            .Add(x => x.Max, 100m)
            .Add(x => x.Step, 0.5m)
            .Add(x => x.Value, dosage)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<decimal?>(this, v => dosage = v))
            .Add(x => x.ValueExpression, () => dosage));

        cut.ShouldHaveNoMarkupProblems();
        var input = cut.Find("input");
        input.GetAttribute("type").ShouldBe("text");
        input.GetAttribute("inputmode").ShouldBe("decimal");
        input.HasAttribute("aria-valuenow").ShouldBeFalse();
        input.GetAttribute("aria-describedby").ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public void AuthoringToggle_CySwitch_Supports_HintText_ValueBinding_And_AriaChecked()
    {
        var required = false;
        var cut = Render<CySwitch>(p => p
            .Add(x => x.Label, "Required question")
            .Add(x => x.HintText, "Clinicians must answer before submitting.")
            .Add(x => x.Value, required)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, v => required = v))
            .Add(x => x.ValueExpression, () => required));

        cut.ShouldHaveNoMarkupProblems();
        var button = cut.Find("button[role='switch']");
        button.GetAttribute("aria-checked").ShouldBe("false");
        button.Click();
        required.ShouldBeTrue();
        button.GetAttribute("aria-checked").ShouldBe("true");
    }
}
