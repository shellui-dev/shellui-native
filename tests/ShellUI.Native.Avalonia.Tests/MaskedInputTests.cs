using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using AvaloniaDemo.Components.UI;
using Xunit;

namespace ShellUI.Native.Avalonia.Tests;

public class MaskedInputTests
{
    [Theory]
    [InlineData("+27 ## ### ####", "821234567", "+27 82 123 4567")]
    [InlineData("+27 ## ### ####", "+27 82 123 4567", "+27 82 123 4567")]
    [InlineData("+27 ## ### ####", "82", "+27 82")]
    [InlineData("##/##/####", "28122026", "28/12/2026")]
    [InlineData("##/##/####", "28/", "28/")]
    [InlineData("##/##/####", "2x8", "28")]
    [InlineData("aa-####", "ab12345", "ab-1234")]
    [InlineData("**-**", "a1b2", "a1-b2")]
    [InlineData("\\#-##", "12", "#-12")]
    [InlineData("##", "", "")]
    public void Formats_text(string mask, string text, string expected) =>
        Assert.Equal(expected, new InputMask(mask).Format(text));

    // Every state reached by typing one character at a time formats to itself.
    [Theory]
    [InlineData("+27 ## ### ####", "821234567")]
    [InlineData("(###) ###-####", "2175550100")]
    [InlineData("####-##", "202612")]
    public void Typing_ends_in_the_formatted_text(string mask, string typed)
    {
        var input = new InputMask(mask);
        var text = "";
        foreach (var c in typed)
        {
            text = input.Edit(text, text + c).Text;
            Assert.Equal(text, input.Format(text));
        }
        Assert.Equal(typed, input.Unmask(text));
        Assert.True(input.IsComplete(text));
    }

    [AvaloniaFact]
    public void Typing_formats_publishes_and_reports_user_input_only()
    {
        var (window, input, box) = Show("+27 ## ### ####", unmasked: true);
        var values = new List<string>();
        input.ValueChanged += (_, v) => values.Add(v);

        Type(window, box, "821");
        Assert.Equal("+27 82 1", box.Text);
        Assert.Equal("821", input.Value);
        Assert.Equal(new[] { "8", "82", "821" }, values);
        Assert.False(input.IsComplete);

        input.Value = "821234567";
        Assert.Equal("+27 82 123 4567", box.Text);
        Assert.True(input.IsComplete);
        Assert.Equal(3, values.Count);
    }

    [AvaloniaFact]
    public void Backspace_passes_the_masks_own_characters()
    {
        var (window, input, box) = Show("##/##/####");
        Type(window, box, "2812");
        Assert.Equal("28/12", box.Text);
        for (var i = 0; i < 2; i++) Backspace(window);
        Assert.Equal("28/", box.Text);
        Backspace(window);
        Assert.Equal("28", box.Text);
        Backspace(window);
        Assert.Equal("2", input.Value);
    }

    [AvaloniaFact]
    public void The_caret_stays_where_the_edit_was()
    {
        var (window, _, box) = Show("####-####");
        Type(window, box, "12345678");
        Assert.Equal(9, box.CaretIndex);
        box.CaretIndex = 2;
        Backspace(window);
        Assert.Equal("1345-678", box.Text);
        Assert.Equal(1, box.CaretIndex);
        window.KeyTextInput("2");
        Ui.Settle();
        Assert.Equal("1234-5678", box.Text);
        Assert.Equal(2, box.CaretIndex);
    }

    [AvaloniaFact]
    public void A_new_mask_keeps_what_was_typed()
    {
        var (window, input, box) = Show("##/##/####");
        Type(window, box, "28122026");
        input.Mask = "##.##.####";
        Assert.Equal("28.12.2026", box.Text);
        Assert.Equal("28.12.2026", input.Value);
    }

    [AvaloniaFact]
    public void Value_can_be_set_before_the_mask()
    {
        var input = new MaskedInput { Value = "28122026", Mask = "##/##/####" };
        Assert.Equal("28/12/2026", input.FormattedText);
        Assert.Equal("28/12/2026", input.Value);
    }

    private static (Window, MaskedInput, TextBox) Show(string mask, bool unmasked = false)
    {
        var input = new MaskedInput { Mask = mask, Unmasked = unmasked, Width = 260 };
        var window = Ui.Show(new StackPanel { Children = { input } });
        var box = input.GetVisualDescendants().OfType<TextBox>().Single();
        Ui.Click(window, box);
        return (window, input, box);
    }

    private static void Type(Window window, TextBox box, string text)
    {
        Assert.True(box.IsFocused);
        foreach (var c in text)
        {
            window.KeyTextInput(c.ToString());
            Ui.Settle();
        }
    }

    private static void Backspace(Window window)
    {
        window.KeyPressQwerty(PhysicalKey.Backspace, RawInputModifiers.None);
        Ui.Settle();
    }
}
