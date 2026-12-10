using Microsoft.Maui.Controls.Shapes;

namespace MAUI.Demo.Components.UI;

// Ready-made prompts as pills that wrap onto new lines, for an empty chat or above the input.
// Usage: <ui:PromptSuggestions Suggestions="{Binding Ideas}" Selected="OnIdea" />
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
