using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AvaloniaDemo.Components.UI;

// One tool or function call of a model: its name and state on one line, with the arguments and the
// result or error folded under it.
// Usage: <ui:ToolCall ToolName="search_orders" State="Done" Arguments="{Binding Json}" Result="{Binding Result}" />
// Any control inside shows below them.
public class ToolCall : Border
{
    public static readonly StyledProperty<string?> ToolNameProperty =
        AvaloniaProperty.Register<ToolCall, string?>(nameof(ToolName));

    public static readonly StyledProperty<ToolCallState> StateProperty =
        AvaloniaProperty.Register<ToolCall, ToolCallState>(nameof(State));

    public static readonly StyledProperty<string?> ArgumentsProperty =
        AvaloniaProperty.Register<ToolCall, string?>(nameof(Arguments));

    public static readonly StyledProperty<string?> ResultProperty =
        AvaloniaProperty.Register<ToolCall, string?>(nameof(Result));

    public static readonly StyledProperty<string?> ErrorProperty =
        AvaloniaProperty.Register<ToolCall, string?>(nameof(Error));

    public static readonly StyledProperty<Control?> BodyProperty =
        AvaloniaProperty.Register<ToolCall, Control?>(nameof(Body));

    public static readonly StyledProperty<bool> OpenProperty =
        AvaloniaProperty.Register<ToolCall, bool>(nameof(Open), defaultBindingMode: BindingMode.TwoWay);

    private readonly TextBlock _name = new() { FontSize = 13, FontFamily = ShellTheme.MonoFont, FontWeight = FontWeight.Medium, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly Spinner _spinner = new() { Size = SpinnerSize.Sm, Token = ShellToken.MutedForeground, VerticalAlignment = VerticalAlignment.Center };
    private readonly Badge _state = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly Icon _chevron = new() { Kind = IconName.ChevronDown, Size = 16, Token = ShellToken.MutedForeground, VerticalAlignment = VerticalAlignment.Center };
    private readonly CodeBlock _arguments = new() { Language = "Arguments" };
    private readonly CodeBlock _result = new() { Language = "Result" };
    private readonly SelectableTextBlock _error = new() { FontSize = 13, TextWrapping = TextWrapping.Wrap };
    private readonly Decorator _body = new();
    private readonly Border _content;

    static ToolCall()
    {
        foreach (var property in new AvaloniaProperty[] { ToolNameProperty, StateProperty, ArgumentsProperty, ResultProperty, ErrorProperty })
            property.Changed.AddClassHandler<ToolCall>((call, _) => call.Update());
        BodyProperty.Changed.AddClassHandler<ToolCall>((call, _) => call._body.Child = call.Body);
        OpenProperty.Changed.AddClassHandler<ToolCall>((call, _) => call.OnOpenChanged());
    }

    public string? ToolName
    {
        get => GetValue(ToolNameProperty);
        set => SetValue(ToolNameProperty, value);
    }

    public ToolCallState State
    {
        get => GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    public string? Arguments
    {
        get => GetValue(ArgumentsProperty);
        set => SetValue(ArgumentsProperty, value);
    }

    public string? Result
    {
        get => GetValue(ResultProperty);
        set => SetValue(ResultProperty, value);
    }

    public string? Error
    {
        get => GetValue(ErrorProperty);
        set => SetValue(ErrorProperty, value);
    }

    [Content]
    public Control? Body
    {
        get => GetValue(BodyProperty);
        set => SetValue(BodyProperty, value);
    }

    public bool Open
    {
        get => GetValue(OpenProperty);
        set => SetValue(OpenProperty, value);
    }

    // User input only: setting Open from code doesn't raise it.
    public event EventHandler<bool>? OpenChanged;

    public ToolCall()
    {
        _name.Token(TextBlock.ForegroundProperty, ShellToken.Foreground);
        _error.Token(TextBlock.ForegroundProperty, ShellToken.Destructive);

        Grid.SetColumn(_spinner, 1);
        Grid.SetColumn(_state, 2);
        Grid.SetColumn(_chevron, 3);
        var header = new ShellPressable
        {
            Activate = ToggleByUser,
            Child = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto,Auto"), ColumnSpacing = 8, Children = { _name, _spinner, _state, _chevron } },
            Height = 40,
            Padding = new Thickness(12, 0),
            Background = Brushes.Transparent,
            CornerRadius = new CornerRadius(ShellTheme.RadiusLg),
            Cursor = new Cursor(StandardCursorType.Hand)
        };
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
            Child = new StackPanel { Margin = new Thickness(12), Spacing = 12, Children = { _arguments, _result, _error, _body } }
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
        _name.Text = ToolName;
        _state.Text = State.ToString();
        _state.Variant = State switch
        {
            ToolCallState.Done => BadgeVariant.Success,
            ToolCallState.Error => BadgeVariant.Destructive,
            _ => BadgeVariant.Secondary
        };
        _spinner.IsVisible = _spinner.IsRunning = State == ToolCallState.Running;
        _arguments.Code = Arguments;
        _arguments.IsVisible = !string.IsNullOrEmpty(Arguments);
        _result.Code = Result;
        _result.IsVisible = !string.IsNullOrEmpty(Result);
        _error.Text = Error;
        _error.IsVisible = !string.IsNullOrEmpty(Error);
    }
}

// Where a tool call is.
public enum ToolCallState { Pending, Running, Done, Error }
