using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace AvaloniaDemo.Components.UI;

// Ready-made prompts as pills that wrap onto new lines, for an empty chat or above the input.
// Usage: <ui:PromptSuggestions Suggestions="{Binding Ideas}" Selected="OnIdea" />
public class PromptSuggestions : Decorator
{
    public static readonly StyledProperty<IEnumerable<string>?> SuggestionsProperty =
        AvaloniaProperty.Register<PromptSuggestions, IEnumerable<string>?>(nameof(Suggestions));

    private readonly WrapLayout _pills = new() { Spacing = 8, LineSpacing = 8 };

    static PromptSuggestions()
    {
        SuggestionsProperty.Changed.AddClassHandler<PromptSuggestions>((p, _) => p.Build());
        IsEnabledProperty.Changed.AddClassHandler<PromptSuggestions>((p, _) => p.Opacity = p.IsEnabled ? 1 : 0.5);
    }

    public IEnumerable<string>? Suggestions
    {
        get => GetValue(SuggestionsProperty);
        set => SetValue(SuggestionsProperty, value);
    }

    // A pill was pressed; the argument is its text.
    public event EventHandler<string>? Selected;

    public PromptSuggestions() => Child = _pills;

    private void Build()
    {
        _pills.Children.Clear();
        foreach (var suggestion in Suggestions ?? [])
            _pills.Children.Add(Pill(suggestion));
    }

    private ShellPressable Pill(string suggestion)
    {
        var label = new TextBlock { Text = suggestion, FontSize = 14, TextWrapping = TextWrapping.Wrap };
        label.Token(TextBlock.ForegroundProperty, ShellToken.Foreground);
        void Press() => Selected?.Invoke(this, suggestion);
        var pill = new ShellPressable
        {
            Activate = Press,
            Child = label,
            Padding = new Thickness(12, 6),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(16),
            Cursor = new Cursor(StandardCursorType.Hand)
        };
        pill.Token(Border.BackgroundProperty, ShellToken.Background);
        pill.Token(Border.BorderBrushProperty, ShellToken.Border);
        pill.PointerEntered += (_, _) => pill.Token(Border.BackgroundProperty, ShellToken.Accent);
        pill.PointerExited += (_, _) => pill.Token(Border.BackgroundProperty, ShellToken.Background);
        pill.Tapped += (_, _) => Press();
        pill.KeyDown += (_, e) =>
        {
            if (e.Key is not (Key.Enter or Key.Space)) return;
            Press();
            e.Handled = true;
        };
        ShellFocus.Ring(pill, pill);
        return pill;
    }
}
