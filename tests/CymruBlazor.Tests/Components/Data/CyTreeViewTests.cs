using Bunit;
using CymruBlazor.Components.Data;
using CymruBlazor.Enums;
using Microsoft.AspNetCore.Components.Web;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Data;

public sealed class CyTreeViewTests : TestContextBase
{
    public CyTreeViewTests()
    {
        JSInterop.SetupModule("./_content/CymruBlazor/js/cymru-overlay.js").Mode = JSRuntimeMode.Loose;
    }

    public sealed record OrgNode(string Id, string Name, IReadOnlyList<OrgNode>? Children = null, bool HasLazyChildren = false);

    private static readonly IReadOnlyList<OrgNode> SampleTree =
    [
        new("dhcw", "DHCW",
        [
            new("clinical", "Clinical Systems",
            [
                new("wcp", "Welsh Clinical Portal"),
                new("wnis", "Welsh Nursing Care Record")
            ]),
            new("infra", "Infrastructure")
        ]),
        new("phw", "Public Health Wales")
    ];

    [Fact]
    public void Should_Render_Wai_Aria_Tree_With_Roving_Tabindex()
    {
        var cut = Render<CyTreeView<OrgNode>>(p => p
            .Add(c => c.Items, SampleTree)
            .Add(c => c.KeySelector, n => n.Id)
            .Add(c => c.TextSelector, n => n.Name)
            .Add(c => c.ChildrenSelector, n => n.Children)
            .Add(c => c.Label, "NHS Wales organisations"));

        var tree = cut.Find("[role='tree']");
        tree.GetAttribute("aria-label").ShouldBe("NHS Wales organisations");

        var items = cut.FindAll("[role='treeitem']");
        items.Count.ShouldBe(2);
        items[0].GetAttribute("tabindex").ShouldBe("0");
        items[0].GetAttribute("aria-expanded").ShouldBe("false");
        items[1].GetAttribute("tabindex").ShouldBe("-1");
        items[1].HasAttribute("aria-expanded").ShouldBeFalse();
    }

    [Fact]
    public void Should_Support_Declarative_CyTreeNode_Children()
    {
        var cut = Render<CyTreeView<string>>(p => p
            .Add(c => c.Label, "Declarative tree")
            .AddChildContent(builder =>
            {
                builder.OpenComponent<CyTreeNode>(0);
                builder.AddAttribute(1, nameof(CyTreeNode.Key), "root");
                builder.AddAttribute(2, nameof(CyTreeNode.Text), "Root Node");
                builder.AddAttribute(3, nameof(CyTreeNode.ChildContent), (Microsoft.AspNetCore.Components.RenderFragment)(child =>
                {
                    child.OpenComponent<CyTreeNode>(0);
                    child.AddAttribute(1, nameof(CyTreeNode.Key), "leaf");
                    child.AddAttribute(2, nameof(CyTreeNode.Text), "Leaf Node");
                    child.CloseComponent();
                }));
                builder.CloseComponent();
            }));

        var rootItem = cut.Find("[role='treeitem']");
        rootItem.GetAttribute("aria-expanded").ShouldBe("false");
        rootItem.TextContent.ShouldContain("Root Node");

        cut.Find(".cy-tree__toggle").Click();
        rootItem = cut.FindAll("[role='treeitem']")[0];
        rootItem.GetAttribute("aria-expanded").ShouldBe("true");
        cut.FindAll("[role='treeitem']").Count.ShouldBe(2);
        cut.FindAll("[role='treeitem']")[1].TextContent.ShouldContain("Leaf Node");
    }

    [Fact]
    public void Should_Navigate_With_Arrow_Keys_Home_And_End()
    {
        var cut = Render<CyTreeView<OrgNode>>(p => p
            .Add(c => c.Items, SampleTree)
            .Add(c => c.KeySelector, n => n.Id)
            .Add(c => c.TextSelector, n => n.Name)
            .Add(c => c.ChildrenSelector, n => n.Children));

        // ArrowRight on collapsed first node expands it
        cut.FindAll("[role='treeitem']")[0].KeyDown(new KeyboardEventArgs { Key = "ArrowRight" });
        cut.FindAll("[role='treeitem']")[0].GetAttribute("aria-expanded").ShouldBe("true");

        // ArrowRight on expanded node moves focus to first child ("clinical")
        cut.FindAll("[role='treeitem']")[0].KeyDown(new KeyboardEventArgs { Key = "ArrowRight" });
        cut.FindAll("[role='treeitem']")[1].GetAttribute("tabindex").ShouldBe("0");
        cut.FindAll("[role='treeitem']")[0].GetAttribute("tabindex").ShouldBe("-1");

        // ArrowDown moves to "infra"
        cut.FindAll("[role='treeitem']")[1].KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        cut.FindAll("[role='treeitem']")[2].GetAttribute("tabindex").ShouldBe("0");

        // End moves to last visible node ("phw")
        cut.FindAll("[role='treeitem']")[2].KeyDown(new KeyboardEventArgs { Key = "End" });
        cut.FindAll("[role='treeitem']")[3].GetAttribute("tabindex").ShouldBe("0");

        // Home moves back to first node ("dhcw")
        cut.FindAll("[role='treeitem']")[3].KeyDown(new KeyboardEventArgs { Key = "Home" });
        cut.FindAll("[role='treeitem']")[0].GetAttribute("tabindex").ShouldBe("0");

        // ArrowLeft on expanded "dhcw" collapses it
        cut.FindAll("[role='treeitem']")[0].KeyDown(new KeyboardEventArgs { Key = "ArrowLeft" });
        cut.FindAll("[role='treeitem']")[0].GetAttribute("aria-expanded").ShouldBe("false");
        cut.FindAll("[role='treeitem']").Count.ShouldBe(2);
    }

    [Fact]
    public void Should_Select_Single_Item_On_Enter_Or_Click()
    {
        OrgNode? selected = null;
        var cut = Render<CyTreeView<OrgNode>>(p => p
            .Add(c => c.Items, SampleTree)
            .Add(c => c.KeySelector, n => n.Id)
            .Add(c => c.TextSelector, n => n.Name)
            .Add(c => c.ChildrenSelector, n => n.Children)
            .Add(c => c.SelectionMode, CyTreeSelectionMode.Single)
            .Add(c => c.SelectedItemChanged, item => selected = item));

        var items = cut.FindAll("[role='treeitem']");
        items[1].KeyDown(new KeyboardEventArgs { Key = "Enter" });

        selected.ShouldNotBeNull();
        selected!.Id.ShouldBe("phw");
        cut.FindAll("[role='treeitem']")[1].GetAttribute("aria-selected").ShouldBe("true");
    }

    [Fact]
    public void Should_Toggle_Multiple_Selection_With_Aria_Checked()
    {
        IReadOnlyList<OrgNode> selected = [];
        var cut = Render<CyTreeView<OrgNode>>(p => p
            .Add(c => c.Items, SampleTree)
            .Add(c => c.KeySelector, n => n.Id)
            .Add(c => c.TextSelector, n => n.Name)
            .Add(c => c.ChildrenSelector, n => n.Children)
            .Add(c => c.SelectionMode, CyTreeSelectionMode.Multiple)
            .Add(c => c.SelectedItemsChanged, items => selected = items));

        var tree = cut.Find("[role='tree']");
        tree.GetAttribute("aria-multiselectable").ShouldBe("true");

        var items = cut.FindAll("[role='treeitem']");
        items[0].GetAttribute("aria-checked").ShouldBe("false");
        items[1].GetAttribute("aria-checked").ShouldBe("false");

        cut.FindAll("[role='treeitem']")[0].KeyDown(new KeyboardEventArgs { Key = " " });
        cut.FindAll("[role='treeitem']")[1].KeyDown(new KeyboardEventArgs { Key = "Enter" });

        selected.Count.ShouldBe(2);
        cut.FindAll("[role='treeitem']")[0].GetAttribute("aria-checked").ShouldBe("true");
        cut.FindAll("[role='treeitem']")[1].GetAttribute("aria-checked").ShouldBe("true");

        // Toggle first off
        cut.FindAll("[role='treeitem']")[0].KeyDown(new KeyboardEventArgs { Key = " " });
        selected.Count.ShouldBe(1);
        cut.FindAll("[role='treeitem']")[0].GetAttribute("aria-checked").ShouldBe("false");
    }

    [Fact]
    public async Task Should_Lazy_Load_Children_When_Expanded()
    {
        var lazyItems = new List<OrgNode>
        {
            new("lazy-root", "Lazy Root", HasLazyChildren: true)
        };

        var cut = Render<CyTreeView<OrgNode>>(p => p
            .Add(c => c.Items, lazyItems)
            .Add(c => c.KeySelector, n => n.Id)
            .Add(c => c.TextSelector, n => n.Name)
            .Add(c => c.HasChildrenSelector, n => n.HasLazyChildren)
            .Add(c => c.OnLoadChildren, async _ =>
            {
                await Task.Yield();
                return new[] { new OrgNode("lazy-child", "Loaded Child") };
            }));

        await cut.Find(".cy-tree__toggle").ClickAsync(new());

        cut.WaitForAssertion(() =>
        {
            var items = cut.FindAll("[role='treeitem']");
            items.Count.ShouldBe(2);
            items[1].TextContent.ShouldContain("Loaded Child");
        }, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Should_Support_Welsh_Localisation_Via_Text_Parameter()
    {
        var cut = Render<CyTreeView<OrgNode>>(p => p
            .Add(c => c.Items, Array.Empty<OrgNode>())
            .Add(c => c.Text, new CyTreeViewText
            {
                TreeLabel = "Golwg coeden",
                EmptyText = "Dim eitemau"
            }));

        var tree = cut.Find(".cy-tree--empty");
        tree.GetAttribute("aria-label").ShouldBe("Golwg coeden");
        tree.TextContent.ShouldContain("Dim eitemau");
    }
}
