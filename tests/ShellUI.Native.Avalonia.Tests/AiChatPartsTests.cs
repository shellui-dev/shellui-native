using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using AvaloniaDemo.Components.UI;
using Xunit;
using Spinner = AvaloniaDemo.Components.UI.Spinner;

namespace ShellUI.Native.Avalonia.Tests;

public class AiChatPartsTests
{
    [AvaloniaFact]
    public void Reasoning_opens_while_streaming_and_folds_after()
    {
        var part = new Reasoning { Text = "First, look it up.", Width = 400 };
        Ui.Show(new StackPanel { Children = { part } });
        var byUser = 0;
        part.OpenChanged += (_, _) => byUser++;
        Assert.Contains("Reasoning", Texts(part));
        Assert.DoesNotContain("First, look it up.", Texts(part));

        part.IsStreaming = true;
        Ui.Wait(300);
        Assert.True(part.Open);
        Assert.Contains("Thinking…", Texts(part));
        Assert.Contains("First, look it up.", Texts(part));

        part.Duration = TimeSpan.FromSeconds(3.6);
        part.IsStreaming = false;
        Ui.Wait(300);
        Assert.False(part.Open);
        Assert.Contains("Thought for 4 seconds", Texts(part));
        Assert.DoesNotContain("First, look it up.", Texts(part));
        Assert.Equal(0, byUser);
    }

    [AvaloniaTheory]
    [InlineData(0.2, "Thought for 1 second")]
    [InlineData(75, "Thought for 75 seconds")]
    public void Reasoning_says_how_long(double seconds, string expected)
    {
        var part = new Reasoning { Duration = TimeSpan.FromSeconds(seconds) };
        Ui.Show(new StackPanel { Children = { part } });
        Assert.Contains(expected, Texts(part));
        part.Title = "Plan";
        Assert.Contains("Plan", Texts(part));
    }

    [AvaloniaFact]
    public void Headers_open_by_click_and_key()
    {
        var call = new ToolCall { ToolName = "search", Arguments = "{ \"q\": 1 }", Width = 400 };
        var window = Ui.Show(new StackPanel { Children = { call } });
        var opened = new List<bool>();
        call.OpenChanged += (_, open) => opened.Add(open);
        var header = call.GetVisualDescendants().OfType<ShellPressable>().First();
        Ui.Click(window, header);
        Ui.Wait(300);
        Assert.Contains("{ \"q\": 1 }", Texts(call));
        header.Focus();
        Ui.Press(window, Key.Enter);
        Ui.Wait(300);
        Assert.DoesNotContain("{ \"q\": 1 }", Texts(call));
        Assert.Equal(new[] { true, false }, opened);
    }

    [AvaloniaFact]
    public void Tool_call_shows_only_what_it_has()
    {
        var call = new ToolCall { ToolName = "send_email", State = ToolCallState.Running, Arguments = "{}", Open = true, Width = 400 };
        Ui.Show(new StackPanel { Children = { call } });
        Assert.Contains("Running", Texts(call));
        Assert.True(call.GetVisualDescendants().OfType<Spinner>().Single().IsVisible);
        Assert.Contains("Arguments", Texts(call));
        Assert.DoesNotContain("Result", Texts(call));

        call.State = ToolCallState.Error;
        call.Error = "No answer.";
        Ui.Settle();
        Assert.Contains("Error", Texts(call));
        Assert.Contains("No answer.", Texts(call));
        Assert.False(call.GetVisualDescendants().OfType<Spinner>().Single().IsVisible);
    }

    [AvaloniaFact]
    public void Suggestions_report_the_pressed_pill()
    {
        var pills = new PromptSuggestions { Suggestions = new[] { "One", "Two", "Three" }, Width = 400 };
        var window = Ui.Show(new StackPanel { Children = { pills } });
        var picked = new List<string>();
        pills.Selected += (_, text) => picked.Add(text);
        var buttons = pills.GetVisualDescendants().OfType<ShellPressable>().ToList();
        Assert.Equal(3, buttons.Count);
        Ui.Click(window, buttons[1]);
        buttons[2].Focus();
        Ui.Press(window, Key.Space);
        Assert.Equal(new[] { "Two", "Three" }, picked);

        pills.Suggestions = new[] { "Four" };
        Assert.Single(pills.GetVisualDescendants().OfType<ShellPressable>());
    }

    private static List<string?> Texts(Control root) =>
        root.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(t => t.Text).ToList();
}
