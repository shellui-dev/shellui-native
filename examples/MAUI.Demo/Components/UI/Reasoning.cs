using Microsoft.Maui.Controls.Shapes;

namespace MAUI.Demo.Components.UI;

// A model's thinking, folded under one line: open while it streams, closed when the answer starts.
// Usage: <ui:Reasoning Text="{Binding Thoughts}" IsStreaming="{Binding IsThinking}" Duration="{Binding ThinkingTime}" />
// Any view inside shows below the text.
[ContentProperty(nameof(Body))]
public partial class Reasoning : ContentView
{
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(Reasoning), null,
            propertyChanged: (b, o, n) => ((Reasoning)b).Update());

    public static readonly BindableProperty BodyProperty =
        BindableProperty.Create(nameof(Body), typeof(View), typeof(Reasoning), null,
            propertyChanged: (b, o, n) => ((Reasoning)b)._body.Content = (View?)n);

    // Opens the text when it turns on and closes it when it turns off.
    public static readonly BindableProperty IsStreamingProperty =
        BindableProperty.Create(nameof(IsStreaming), typeof(bool), typeof(Reasoning), false,
            propertyChanged: (b, o, n) => { ((Reasoning)b).Update(); ((Reasoning)b).Open = (bool)n; });

    // How long the model thought, shown once streaming ends.
    public static readonly BindableProperty DurationProperty =
        BindableProperty.Create(nameof(Duration), typeof(TimeSpan?), typeof(Reasoning), null,
            propertyChanged: (b, o, n) => ((Reasoning)b).Update());

    // Replaces "Thinking…" and "Thought for …".
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(Reasoning), null,
            propertyChanged: (b, o, n) => ((Reasoning)b).Update());

    public static readonly BindableProperty OpenProperty =
        BindableProperty.Create(nameof(Open), typeof(bool), typeof(Reasoning), false, BindingMode.TwoWay,
            propertyChanged: (b, o, n) => ((Reasoning)b).OnOpenChanged());

    public string? Text
    {
        get => (string?)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public View? Body
    {
        get => (View?)GetValue(BodyProperty);
        set => SetValue(BodyProperty, value);
    }

    public bool IsStreaming
    {
        get => (bool)GetValue(IsStreamingProperty);
        set => SetValue(IsStreamingProperty, value);
    }

    public TimeSpan? Duration
    {
        get => (TimeSpan?)GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public bool Open
    {
        get => (bool)GetValue(OpenProperty);
        set => SetValue(OpenProperty, value);
    }

    // User input only: setting Open or IsStreaming from code doesn't raise it.
    public event EventHandler<bool>? OpenChanged;

    private readonly Spinner _spinner = new() { Size = SpinnerSize.Sm, Token = ShellToken.MutedForeground, VerticalOptions = LayoutOptions.Center, Margin = new Thickness(0, 0, 8, 0) };
    private readonly Label _title = new() { FontSize = 14, FontAttributes = FontAttributes.Bold, VerticalOptions = LayoutOptions.Center, LineBreakMode = LineBreakMode.TailTruncation };
    private readonly Icon _chevron = new() { Name = IconName.ChevronDown, Size = 16, Token = ShellToken.MutedForeground };
    private readonly Label _text = new() { FontSize = 14, LineHeight = 1.4, LineBreakMode = LineBreakMode.WordWrap };
    private readonly ContentView _body = new();
    private readonly VerticalStackLayout _content;

    public Reasoning()
    {
        _title.Token(Label.TextColorProperty, ShellToken.MutedForeground);
        _text.Token(Label.TextColorProperty, ShellToken.MutedForeground);

        var header = new Grid
        {
            Padding = new Thickness(12, 0),
            HeightRequest = 40,
            BackgroundColor = Colors.Transparent,
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }
        };
        header.Add(_spinner, 0, 0);
        header.Add(_title, 1, 0);
        header.Add(_chevron, 2, 0);
        var pointer = new PointerGestureRecognizer();
        pointer.PointerEntered += (_, _) => _title.Token(Label.TextColorProperty, ShellToken.Foreground);
        pointer.PointerExited += (_, _) => _title.Token(Label.TextColorProperty, ShellToken.MutedForeground);
        header.GestureRecognizers.Add(pointer);
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => { ShellFocus.FocusPressed(header); ToggleByUser(); };
        header.GestureRecognizers.Add(tap);
        ShellFocus.MakeFocusable(header, ToggleByUser);

        var line = new BoxView { HeightRequest = 1 };
        line.Token(BoxView.ColorProperty, ShellToken.Border);
        _content = new VerticalStackLayout
        {
            IsVisible = false,
            IsClippedToBounds = true,
            Children = { line, new VerticalStackLayout { Padding = new Thickness(12, 8, 12, 12), Spacing = 8, Children = { _text, _body } } }
        };

        var frame = new Border
        {
            Content = new VerticalStackLayout { Children = { header, _content } },
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = ShellTheme.RadiusLg }
        };
        frame.Token(BackgroundColorProperty, ShellToken.Background);
        frame.Token(Border.StrokeProperty, ShellToken.Border);
        Content = frame;
        Update();
    }

    private void ToggleByUser()
    {
        Open = !Open;
        OpenChanged?.Invoke(this, Open);
    }

    private void OnOpenChanged()
    {
        if (IsLoaded)
        {
            _ = _chevron.RotateToAsync(Open ? 180 : 0, 200, Easing.CubicOut);
            _ = _content.AnimateExpandAsync(Open);
            return;
        }
        _chevron.Rotation = Open ? 180 : 0;
        _content.IsVisible = Open;
    }

    private void Update()
    {
        _title.Text = !string.IsNullOrEmpty(Title) ? Title
            : IsStreaming ? "Thinking…"
            : Duration is { } duration ? $"Thought for {Seconds(duration)}"
            : "Reasoning";
        _spinner.IsVisible = _spinner.IsRunning = IsStreaming;
        _text.Text = Text ?? string.Empty;
        _text.IsVisible = !string.IsNullOrEmpty(Text);
    }

    private static string Seconds(TimeSpan duration)
    {
        var seconds = Math.Max(1, (int)Math.Round(duration.TotalSeconds));
        return seconds == 1 ? "1 second" : $"{seconds} seconds";
    }
}
