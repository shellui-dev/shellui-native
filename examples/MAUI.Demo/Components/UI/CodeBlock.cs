using Microsoft.Maui.Controls.Shapes;

namespace MAUI.Demo.Components.UI;

// Block of code in a monospace font — rounded-lg border bg-muted — with the file name or language
// in a header and a copy button. Long lines scroll sideways, or wrap with Wrap.
// Usage: <ui:CodeBlock Filename="Program.cs" Code="{Binding Source}" />
public partial class CodeBlock : ContentView
{
    public static readonly BindableProperty CodeProperty =
        BindableProperty.Create(nameof(Code), typeof(string), typeof(CodeBlock), string.Empty,
            propertyChanged: (b, o, n) => ((CodeBlock)b).Update());

    // Shown in the header, for example "csharp".
    public static readonly BindableProperty LanguageProperty =
        BindableProperty.Create(nameof(Language), typeof(string), typeof(CodeBlock), null,
            propertyChanged: (b, o, n) => ((CodeBlock)b).Update());

    // Shown in the header instead of the language.
    public static readonly BindableProperty FilenameProperty =
        BindableProperty.Create(nameof(Filename), typeof(string), typeof(CodeBlock), null,
            propertyChanged: (b, o, n) => ((CodeBlock)b).Update());

    public static readonly BindableProperty ShowCopyProperty =
        BindableProperty.Create(nameof(ShowCopy), typeof(bool), typeof(CodeBlock), true,
            propertyChanged: (b, o, n) => ((CodeBlock)b).Update());

    // Wraps long lines instead of scrolling sideways.
    public static readonly BindableProperty WrapProperty =
        BindableProperty.Create(nameof(Wrap), typeof(bool), typeof(CodeBlock), false,
            propertyChanged: (b, o, n) => ((CodeBlock)b).Update());

    public string Code
    {
        get => (string)GetValue(CodeProperty);
        set => SetValue(CodeProperty, value);
    }

    public string? Language
    {
        get => (string?)GetValue(LanguageProperty);
        set => SetValue(LanguageProperty, value);
    }

    public string? Filename
    {
        get => (string?)GetValue(FilenameProperty);
        set => SetValue(FilenameProperty, value);
    }

    public bool ShowCopy
    {
        get => (bool)GetValue(ShowCopyProperty);
        set => SetValue(ShowCopyProperty, value);
    }

    public bool Wrap
    {
        get => (bool)GetValue(WrapProperty);
        set => SetValue(WrapProperty, value);
    }

    private readonly Label _title;
    private readonly BoxView _line;
    private readonly Label _code;
    private readonly ScrollView _scroll;
    private readonly CopyButton _copy;

    public CodeBlock()
    {
        _title = new Label { FontSize = 12, FontFamily = ShellTheme.MonoFont, Margin = new Thickness(12, 0), HeightRequest = 36, VerticalTextAlignment = TextAlignment.Center, LineBreakMode = LineBreakMode.TailTruncation };
        _title.Token(Label.TextColorProperty, ShellToken.MutedForeground);
        _line = new BoxView { HeightRequest = 1 };
        _line.Token(BoxView.ColorProperty, ShellToken.Border);
        _code = new Label { FontSize = 13, FontFamily = ShellTheme.MonoFont, LineHeight = 1.4 };
        _code.Token(Label.TextColorProperty, ShellToken.Foreground);
        _scroll = new ScrollView { Content = _code, Padding = new Thickness(12) };
        _copy = new CopyButton { HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Start };

        var grid = new Grid
        {
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto) },
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }
        };
        grid.Add(_title, 0, 0);
        grid.Add(_line, 0, 1);
        grid.SetColumnSpan(_line, 2);
        grid.Add(_scroll, 0, 2);
        grid.Add(_copy, 1, 0);
        var frame = new Border { Content = grid, StrokeThickness = 1, StrokeShape = new RoundRectangle { CornerRadius = ShellTheme.RadiusLg } };
        frame.Token(BackgroundColorProperty, ShellToken.Muted);
        frame.Token(Border.StrokeProperty, ShellToken.Border);
        Content = frame;
        Update();
    }

    private void Update()
    {
        var title = string.IsNullOrEmpty(Filename) ? Language : Filename;
        var hasHeader = !string.IsNullOrEmpty(title);
        _title.Text = title ?? string.Empty;
        _title.IsVisible = _line.IsVisible = hasHeader;
        _code.Text = Code ?? string.Empty;
        _code.LineBreakMode = Wrap ? LineBreakMode.WordWrap : LineBreakMode.NoWrap;
        _scroll.Orientation = Wrap ? ScrollOrientation.Neither : ScrollOrientation.Horizontal;
        _copy.Text = Code ?? string.Empty;
        _copy.IsVisible = ShowCopy;
        // Without a header the copy button sits beside the first line.
        Grid.SetRow(_copy, hasHeader ? 0 : 2);
        Grid.SetColumnSpan(_scroll, hasHeader || !ShowCopy ? 2 : 1);
    }
}
