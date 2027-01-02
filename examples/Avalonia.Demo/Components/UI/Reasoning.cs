using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AvaloniaDemo.Components.UI;

// A model's thinking, folded under one line: open while it streams, closed when the answer starts.
// Usage: <ui:Reasoning Text="{Binding Thoughts}" IsStreaming="{Binding IsThinking}" Duration="{Binding ThinkingTime}" />
// Any control inside shows below the text.
public class Reasoning : Border
{
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<Reasoning, string?>(nameof(Text));

    public static readonly StyledProperty<Control?> BodyProperty =
        AvaloniaProperty.Register<Reasoning, Control?>(nameof(Body));

    // Opens the text when it turns on and closes it when it turns off.
    public static readonly StyledProperty<bool> IsStreamingProperty =
        AvaloniaProperty.Register<Reasoning, bool>(nameof(IsStreaming));

    // How long the model thought, shown once streaming ends.
    public static readonly StyledProperty<TimeSpan?> DurationProperty =
        AvaloniaProperty.Register<Reasoning, TimeSpan?>(nameof(Duration));

    // Replaces "Thinking…" and "Thought for …".
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<Reasoning, string?>(nameof(Title));

    public static readonly StyledProperty<bool> OpenProperty =
        AvaloniaProperty.Register<Reasoning, bool>(nameof(Open), defaultBindingMode: BindingMode.TwoWay);

    private readonly Spinner _spinner = new() { Size = SpinnerSize.Sm, Token = ShellToken.MutedForeground, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
    private readonly TextBlock _title = new() { FontSize = 14, FontWeight = FontWeight.Medium, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly Icon _chevron = new() { Kind = IconName.ChevronDown, Size = 16, Token = ShellToken.MutedForeground, VerticalAlignment = VerticalAlignment.Center };
    private readonly SelectableTextBlock _text = new() { FontSize = 14, LineHeight = 21, TextWrapping = TextWrapping.Wrap };
    private readonly Decorator _body = new();
    private readonly Border _content;

    static Reasoning()
    {
        TextProperty.Changed.AddClassHandler<Reasoning>((r, _) => r.Update());
        DurationProperty.Changed.AddClassHandler<Reasoning>((r, _) => r.Update());
        TitleProperty.Changed.AddClassHandler<Reasoning>((r, _) => r.Update());
        BodyProperty.Changed.AddClassHandler<Reasoning>((r, _) => r._body.Child = r.Body);
        OpenProperty.Changed.AddClassHandler<Reasoning>((r, _) => r.OnOpenChanged());
        IsStreamingProperty.Changed.AddClassHandler<Reasoning>((r, _) =>
        {
            r.Update();
            r.SetCurrentValue(OpenProperty, r.IsStreaming);
        });
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    [Content]
    public Control? Body
    {
        get => GetValue(BodyProperty);
        set => SetValue(BodyProperty, value);
    }

    public bool IsStreaming
    {
        get => GetValue(IsStreamingProperty);
        set => SetValue(IsStreamingProperty, value);
    }

    public TimeSpan? Duration
    {
        get => GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public bool Open
    {
        get => GetValue(OpenProperty);
        set => SetValue(OpenProperty, value);
    }

    // User input only: setting Open or IsStreaming from code doesn't raise it.
    public event EventHandler<bool>? OpenChanged;

    public Reasoning()
    {
        _title.Token(TextBlock.ForegroundProperty, ShellToken.MutedForeground);
        _text.Token(TextBlock.ForegroundProperty, ShellToken.MutedForeground);

        Grid.SetColumn(_title, 1);
        Grid.SetColumn(_chevron, 2);
        var header = new ShellPressable
        {
            Activate = ToggleByUser,
            Child = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), Children = { _spinner, _title, _chevron } },
            Height = 40,
            Padding = new Thickness(12, 0),
            Background = Brushes.Transparent,
            CornerRadius = new CornerRadius(ShellTheme.RadiusLg),
            Cursor = new Cursor(StandardCursorType.Hand)
        };
        header.PointerEntered += (_, _) => _title.Token(TextBlock.ForegroundProperty, ShellToken.Foreground);
        header.PointerExited += (_, _) => _title.Token(TextBlock.ForegroundProperty, ShellToken.MutedForeground);
        header.Tapped += (_, _) => ToggleByUser();
        header.KeyDown += (_, e) =>
        {
            if (e.Key is not (Key.Enter or Key.Space)) return;
            ToggleByUser();
            e.Handled = true;
        };
        ShellFocus.Ring(header, header);

        _content = new Border
        {
            IsVisible = false,
            ClipToBounds = true,
            BorderThickness = new Thickness(0, 1, 0, 0),
            Child = new StackPanel { Margin = new Thickness(12, 8, 12, 12), Spacing = 8, Children = { _text, _body } }
        };
        _content.Token(BorderBrushProperty, ShellToken.Border);

        Child = new StackPanel { Children = { header, _content } };
        BorderThickness = new Thickness(1);
        CornerRadius = new CornerRadius(ShellTheme.RadiusLg);
        this.Token(BackgroundProperty, ShellToken.Background);
        this.Token(BorderBrushProperty, ShellToken.Border);
        Update();
    }

    private void ToggleByUser()
    {
        SetCurrentValue(OpenProperty, !Open);
        OpenChanged?.Invoke(this, Open);
    }

    private void OnOpenChanged()
    {
        _chevron.RenderTransform = Open ? new RotateTransform(180) : null;
        if (IsLoaded) _ = _content.AnimateExpandAsync(Open);
        else _content.SetExpanded(Open);
    }

    private void Update()
    {
        _title.Text = !string.IsNullOrEmpty(Title) ? Title
            : IsStreaming ? "Thinking…"
            : Duration is { } duration ? $"Thought for {Seconds(duration)}"
            : "Reasoning";
        _spinner.IsVisible = _spinner.IsRunning = IsStreaming;
        _text.Text = Text;
        _text.IsVisible = !string.IsNullOrEmpty(Text);
    }

    private static string Seconds(TimeSpan duration)
    {
        var seconds = Math.Max(1, (int)Math.Round(duration.TotalSeconds));
        return seconds == 1 ? "1 second" : $"{seconds} seconds";
    }
}
