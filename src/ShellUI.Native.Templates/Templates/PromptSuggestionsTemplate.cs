using ShellUI.Native.Core.Models;

namespace ShellUI.Native.Templates.Templates;

public static class PromptSuggestionsTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "prompt-suggestions",
        DisplayName = "Prompt Suggestions",
        Description = "Ready-made prompts as pills",
        Category = ComponentCategory.Navigation,
        FilePath = "PromptSuggestions.cs",
        Dependencies = new List<string> { "shell", "wrap-layout" },
        Tags = new List<string> { "ai", "chat", "prompt", "suggestions" }
    };

    public static IReadOnlyDictionary<NativePlatform, string> Contents { get; } = new Dictionary<NativePlatform, string>
    {
        [NativePlatform.MAUI] = @"using Microsoft.Maui.Controls.Shapes;

namespace YourProjectNamespace.Components.UI;

// Ready-made prompts as pills that wrap onto new lines, for an empty chat or above the input.
// Usage: <ui:PromptSuggestions Suggestions=""{Binding Ideas}"" Selected=""OnIdea"" />
public partial class PromptSuggestions : ContentView
{
    public static readonly BindableProperty SuggestionsProperty =
        BindableProperty.Create(nameof(Suggestions), typeof(IEnumerable<string>), typeof(PromptSuggestions), null,
            propertyChanged: (b, o, n) => ((PromptSuggestions)b).Build());

    public IEnumerable<string>? Suggestions
    {
        get => (IEnumerable<string>?)GetValue(SuggestionsProperty);
        set => SetValue(SuggestionsProperty, value);
    }

    // A pill was pressed; the argument is its text.
    public event EventHandler<string>? Selected;

    private readonly WrapLayout _pills = new() { Spacing = 8, LineSpacing = 8 };

    public PromptSuggestions() => Content = _pills;

    private void Build()
    {
        _pills.Children.Clear();
        foreach (var suggestion in Suggestions ?? [])
            _pills.Children.Add(Pill(suggestion));
    }

    private Border Pill(string suggestion)
    {
        var label = new Label { Text = suggestion, FontSize = 14, LineBreakMode = LineBreakMode.WordWrap, VerticalOptions = LayoutOptions.Center };
        label.Token(Label.TextColorProperty, ShellToken.Foreground);
        var pill = new Border
        {
            Content = label,
            Padding = new Thickness(12, 6),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = 16 }
        };
        pill.Token(BackgroundColorProperty, ShellToken.Background);
        pill.Token(Border.StrokeProperty, ShellToken.Border);

        void Press()
        {
            if (IsEnabled) Selected?.Invoke(this, suggestion);
        }

        var pointer = new PointerGestureRecognizer();
        pointer.PointerEntered += (_, _) => pill.Token(BackgroundColorProperty, ShellToken.Accent);
        pointer.PointerExited += (_, _) => pill.Token(BackgroundColorProperty, ShellToken.Background);
        pill.GestureRecognizers.Add(pointer);
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => { ShellFocus.FocusPressed(pill); Press(); };
        pill.GestureRecognizers.Add(tap);
        ShellFocus.MakeFocusable(pill, Press);
        return pill;
    }

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == IsEnabledProperty.PropertyName) Opacity = IsEnabled ? 1.0 : 0.5;
    }
}
",
        [NativePlatform.Avalonia] = @"using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace YourProjectNamespace.Components.UI;

// Ready-made prompts as pills that wrap onto new lines, for an empty chat or above the input.
// Usage: <ui:PromptSuggestions Suggestions=""{Binding Ideas}"" Selected=""OnIdea"" />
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
"
    };
}
