using System.Collections.Generic;
using System.Linq;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using AvaloniaDemo.Components.UI;
using Xunit;

namespace ShellUI.Native.Avalonia.Tests;

public class CodeAndJsonTests
{
    private const string Json = """{"id":7,"tags":["a","b"],"owner":{"name":"Zoë","address":{"city":"Harare"}},"none":null}""";

    [AvaloniaFact]
    public void Code_block_shows_the_filename_before_the_language_and_copies_the_code()
    {
        var block = new CodeBlock { Code = "var x = 1;", Language = "csharp", Width = 300 };
        Ui.Show(new StackPanel { Children = { block } });
        Assert.Contains("csharp", Texts(block));
        Assert.Equal("var x = 1;", block.GetVisualDescendants().OfType<CopyButton>().Single().Text);
        block.Filename = "Program.cs";
        Ui.Settle();
        Assert.Contains("Program.cs", Texts(block));
        Assert.DoesNotContain("csharp", Texts(block));
    }

    [AvaloniaFact]
    public void Long_code_scrolls_inside_the_block()
    {
        var block = new CodeBlock { Code = new string('x', 400), Width = 300 };
        Ui.Show(new StackPanel { Children = { block } });
        var scroll = block.GetVisualDescendants().OfType<ScrollViewer>().First();
        Assert.Equal(300, block.Bounds.Width);
        Assert.True(scroll.Extent.Width > scroll.Viewport.Width);
        var oneLine = block.Bounds.Height;
        block.Wrap = true;
        Ui.Settle();
        Assert.True(block.Bounds.Height > oneLine);
    }

    [AvaloniaFact]
    public void Json_opens_to_the_depth_and_by_click()
    {
        var viewer = new JsonViewer { Json = Json, Width = 500 };
        var window = Ui.Show(new StackPanel { Children = { viewer } });
        Assert.Null(viewer.Error);
        var closed = Row(viewer, "\"address\": { 1 key }");
        Assert.DoesNotContain(Rows(viewer), r => r.Contains("Harare"));

        Ui.Click(window, closed);
        Ui.Settle();
        Assert.Contains("\"city\": \"Harare\"", Rows(viewer));
        Assert.Contains("\"none\": null", Rows(viewer));
        Assert.Contains("\"id\": 7,", Rows(viewer));
        Assert.Contains("],", Rows(viewer));
    }

    [AvaloniaFact]
    public void Json_rows_are_tree_items_that_expand()
    {
        var viewer = new JsonViewer { Json = Json, ExpandDepth = 0, Width = 500 };
        Ui.Show(new StackPanel { Children = { viewer } });
        var row = viewer.GetVisualDescendants().OfType<ShellPressable>().Single();
        var peer = ControlAutomationPeer.CreatePeerForElement(row);
        Assert.Equal(AutomationControlType.TreeItem, peer.GetAutomationControlType());
        Assert.Equal("{ 4 keys }", peer.GetName());
        var expand = (IExpandCollapseProvider)peer;
        expand.Expand();
        Ui.Settle();
        Assert.True(viewer.GetVisualDescendants().OfType<ShellPressable>().Count() > 1);
    }

    [AvaloniaFact]
    public void Json_copies_indented_text_and_reports_bad_text()
    {
        var viewer = new JsonViewer { Json = Json, Width = 500 };
        Ui.Show(new StackPanel { Children = { viewer } });
        var copy = viewer.GetVisualDescendants().OfType<CopyButton>().Single();
        Assert.Contains("\"name\": \"Zoë\"", copy.Text);
        Assert.Contains("\n", copy.Text);

        viewer.Json = "{ nope";
        Ui.Settle();
        Assert.StartsWith("Invalid JSON", viewer.Error);
        Assert.False(copy.IsVisible);
        viewer.Json = null;
        Assert.Null(viewer.Error);
    }

    private static IEnumerable<string> Texts(Control root) =>
        root.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(Content);

    private static string Content(TextBlock text) => text.Inlines is { Count: > 0 } inlines ? inlines.Text ?? "" : text.Text ?? "";

    private static List<string> Rows(JsonViewer viewer) => Texts(viewer).ToList();

    private static TextBlock Row(JsonViewer viewer, string text) =>
        viewer.GetVisualDescendants().OfType<TextBlock>().Single(t => t.IsEffectivelyVisible && Content(t) == text);
}
