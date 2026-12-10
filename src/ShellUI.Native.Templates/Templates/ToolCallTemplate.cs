using ShellUI.Native.Core.Models;

namespace ShellUI.Native.Templates.Templates;

public static class ToolCallTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "tool-call",
        DisplayName = "Tool Call",
        Description = "A model's tool call with its state, arguments and result",
        Category = ComponentCategory.DataDisplay,
        FilePath = "ToolCall.cs",
        Dependencies = new List<string> { "shell", "icon", "element-extensions", "code-block", "badge", "spinner" },
        Tags = new List<string> { "ai", "chat", "tool", "function" }
    };

    public static IReadOnlyDictionary<NativePlatform, string> Contents { get; } = new Dictionary<NativePlatform, string>
    {
        [NativePlatform.MAUI] = @"using Microsoft.Maui.Controls.Shapes;

namespace YourProjectNamespace.Components.UI;

// One tool or function call of a model: its name and state on one line, with the arguments and the
// result or error folded under it.
// Usage: <ui:ToolCall ToolName=""search_orders"" State=""Done"" Arguments=""{Binding Json}"" Result=""{Binding Result}"" />
// Any view inside shows below them.
[ContentProperty(nameof(Body))]
public partial class ToolCall : ContentView
{
    public static readonly BindableProperty ToolNameProperty =
        BindableProperty.Create(nameof(ToolName), typeof(string), typeof(ToolCall), string.Empty,
            propertyChanged: (b, o, n) => ((ToolCall)b).Update());

    public static readonly BindableProperty StateProperty =
        BindableProperty.Create(nameof(State), typeof(ToolCallState), typeof(ToolCall), ToolCallState.Pending,
            propertyChanged: (b, o, n) => ((ToolCall)b).Update());

    public static readonly BindableProperty ArgumentsProperty =
        BindableProperty.Create(nameof(Arguments), typeof(string), typeof(ToolCall), null,
            propertyChanged: (b, o, n) => ((ToolCall)b).Update());

    public static readonly BindableProperty ResultProperty =
        BindableProperty.Create(nameof(Result), typeof(string), typeof(ToolCall), null,
            propertyChanged: (b, o, n) => ((ToolCall)b).Update());

    public static readonly BindableProperty ErrorProperty =
        BindableProperty.Create(nameof(Error), typeof(string), typeof(ToolCall), null,
            propertyChanged: (b, o, n) => ((ToolCall)b).Update());

    public static readonly BindableProperty BodyProperty =
        BindableProperty.Create(nameof(Body), typeof(View), typeof(ToolCall), null,
            propertyChanged: (b, o, n) => ((ToolCall)b)._body.Content = (View?)n);

    public static readonly BindableProperty OpenProperty =
        BindableProperty.Create(nameof(Open), typeof(bool), typeof(ToolCall), false, BindingMode.TwoWay,
            propertyChanged: (b, o, n) => ((ToolCall)b).OnOpenChanged());

    public string ToolName
    {
        get => (string)GetValue(ToolNameProperty);
        set => SetValue(ToolNameProperty, value);
    }

    public ToolCallState State
    {
        get => (ToolCallState)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    public string? Arguments
    {
        get => (string?)GetValue(ArgumentsProperty);
        set => SetValue(ArgumentsProperty, value);
    }

    public string? Result
    {
        get => (string?)GetValue(ResultProperty);
        set => SetValue(ResultProperty, value);
    }

    public string? Error
    {
        get => (string?)GetValue(ErrorProperty);
        set => SetValue(ErrorProperty, value);
    }

    public View? Body
    {
        get => (View?)GetValue(BodyProperty);
        set => SetValue(BodyProperty, value);
    }

    public bool Open
    {
        get => (bool)GetValue(OpenProperty);
        set => SetValue(OpenProperty, value);
    }

    // User input only: setting Open from code doesn't raise it.
    public event EventHandler<bool>? OpenChanged;

    private readonly Label _name = new() { FontSize = 13, FontFamily = ShellTheme.MonoFont, FontAttributes = FontAttributes.Bold, VerticalOptions = LayoutOptions.Center, LineBreakMode = LineBreakMode.TailTruncation };
    private readonly Spinner _spinner = new() { Size = SpinnerSize.Sm, Token = ShellToken.MutedForeground, VerticalOptions = LayoutOptions.Center };
    private readonly Badge _state = new();
    private readonly Icon _chevron = new() { Name = IconName.ChevronDown, Size = 16, Token = ShellToken.MutedForeground };
    private readonly CodeBlock _arguments = new() { Language = ""Arguments"" };
    private readonly CodeBlock _result = new() { Language = ""Result"" };
    private readonly Label _error = new() { FontSize = 13, LineBreakMode = LineBreakMode.WordWrap };
    private readonly ContentView _body = new();
    private readonly VerticalStackLayout _content;

    public ToolCall()
    {
        _name.Token(Label.TextColorProperty, ShellToken.Foreground);
        _error.Token(Label.TextColorProperty, ShellToken.Destructive);

        var header = new Grid
        {
            Padding = new Thickness(12, 0),
            HeightRequest = 40,
            ColumnSpacing = 8,
            BackgroundColor = Colors.Transparent,
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto) }
        };
        header.Add(_name, 0, 0);
        header.Add(_spinner, 1, 0);
        header.Add(_state, 2, 0);
        header.Add(_chevron, 3, 0);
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
            Children = { line, new VerticalStackLayout { Padding = new Thickness(12), Spacing = 12, Children = { _arguments, _result, _error, _body } } }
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
        _name.Text = ToolName ?? string.Empty;
        _state.Text = State.ToString();
        _state.Variant = State switch
        {
            ToolCallState.Done => BadgeVariant.Success,
            ToolCallState.Error => BadgeVariant.Destructive,
            _ => BadgeVariant.Secondary
        };
        _spinner.IsVisible = _spinner.IsRunning = State == ToolCallState.Running;
        _arguments.Code = Arguments ?? string.Empty;
        _arguments.IsVisible = !string.IsNullOrEmpty(Arguments);
        _result.Code = Result ?? string.Empty;
        _result.IsVisible = !string.IsNullOrEmpty(Result);
        _error.Text = Error ?? string.Empty;
        _error.IsVisible = !string.IsNullOrEmpty(Error);
    }
}

// Where a tool call is.
public enum ToolCallState { Pending, Running, Done, Error }
",
        [NativePlatform.Avalonia] = @"using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Metadata;

namespace YourProjectNamespace.Components.UI;

// One tool or function call of a model: its name and state on one line, with the arguments and the
// result or error folded under it.
// Usage: <ui:ToolCall ToolName=""search_orders"" State=""Done"" Arguments=""{Binding Json}"" Result=""{Binding Result}"" />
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
    private readonly CodeBlock _arguments = new() { Language = ""Arguments"" };
    private readonly CodeBlock _result = new() { Language = ""Result"" };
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
            Child = new Grid { ColumnDefinitions = new ColumnDefinitions(""*,Auto,Auto,Auto""), ColumnSpacing = 8, Children = { _name, _spinner, _state, _chevron } },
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
"
    };
}
