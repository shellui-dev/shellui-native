using Microsoft.Maui.Controls.Shapes;

namespace MAUI.Demo.Components.UI;

// One tool or function call of a model: its name and state on one line, with the arguments and the
// result or error folded under it.
// Usage: <ui:ToolCall ToolName="search_orders" State="Done" Arguments="{Binding Json}" Result="{Binding Result}" />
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
    private readonly CodeBlock _arguments = new() { Language = "Arguments" };
    private readonly CodeBlock _result = new() { Language = "Result" };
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
