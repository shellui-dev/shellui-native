using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace AvaloniaDemo.Components.UI;

// Block of code in a monospace font — rounded-lg border bg-muted — with the file name or language
// in a header and a copy button. Long lines scroll sideways, or wrap with Wrap. The code can be selected.
// Usage: <ui:CodeBlock Filename="Program.cs" Code="{Binding Source}" />
public class CodeBlock : Border
{
    public static readonly StyledProperty<string?> CodeProperty =
        AvaloniaProperty.Register<CodeBlock, string?>(nameof(Code));

    // Shown in the header, for example "csharp".
    public static readonly StyledProperty<string?> LanguageProperty =
        AvaloniaProperty.Register<CodeBlock, string?>(nameof(Language));

    // Shown in the header instead of the language.
    public static readonly StyledProperty<string?> FilenameProperty =
        AvaloniaProperty.Register<CodeBlock, string?>(nameof(Filename));

    public static readonly StyledProperty<bool> ShowCopyProperty =
        AvaloniaProperty.Register<CodeBlock, bool>(nameof(ShowCopy), true);

    // Wraps long lines instead of scrolling sideways.
    public static readonly StyledProperty<bool> WrapProperty =
        AvaloniaProperty.Register<CodeBlock, bool>(nameof(Wrap));

    private readonly TextBlock _title;
    private readonly Border _line;
    private readonly SelectableTextBlock _code;
    private readonly ScrollViewer _scroll;
    private readonly CopyButton _copy;

    static CodeBlock()
    {
        foreach (var property in new AvaloniaProperty[] { CodeProperty, LanguageProperty, FilenameProperty, ShowCopyProperty, WrapProperty })
            property.Changed.AddClassHandler<CodeBlock>((block, _) => block.Update());
    }

    public string? Code
    {
        get => GetValue(CodeProperty);
        set => SetValue(CodeProperty, value);
    }

    public string? Language
    {
        get => GetValue(LanguageProperty);
        set => SetValue(LanguageProperty, value);
    }

    public string? Filename
    {
        get => GetValue(FilenameProperty);
        set => SetValue(FilenameProperty, value);
    }

    public bool ShowCopy
    {
        get => GetValue(ShowCopyProperty);
        set => SetValue(ShowCopyProperty, value);
    }

    public bool Wrap
    {
        get => GetValue(WrapProperty);
        set => SetValue(WrapProperty, value);
    }

    public CodeBlock()
    {
        _title = new TextBlock { FontSize = 12, FontFamily = ShellTheme.MonoFont, Margin = new Thickness(12, 0), VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
        _title.Token(TextBlock.ForegroundProperty, ShellToken.MutedForeground);
        _line = new Border { Height = 1 };
        _line.Token(BackgroundProperty, ShellToken.Border);
        _code = new SelectableTextBlock { FontSize = 13, FontFamily = ShellTheme.MonoFont, LineHeight = 20, Margin = new Thickness(12) };
        _code.Token(TextBlock.ForegroundProperty, ShellToken.Foreground);
        _scroll = new ScrollViewer { Content = _code, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled };
        _copy = new CopyButton { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top };

        Grid.SetRow(_line, 1);
        Grid.SetColumnSpan(_line, 2);
        Grid.SetRow(_scroll, 2);
        Grid.SetColumn(_copy, 1);
        Child = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,Auto,Auto"),
            ColumnDefinitions = new ColumnDefinitions("*,Auto"),
            Children = { _title, _line, _scroll, _copy }
        };
        ClipToBounds = true;
        BorderThickness = new Thickness(1);
        CornerRadius = new CornerRadius(ShellTheme.RadiusLg);
        this.Token(BackgroundProperty, ShellToken.Muted);
        this.Token(BorderBrushProperty, ShellToken.Border);
        Update();
    }

    private void Update()
    {
        var title = string.IsNullOrEmpty(Filename) ? Language : Filename;
        var hasHeader = !string.IsNullOrEmpty(title);
        _title.Text = title;
        _title.IsVisible = _line.IsVisible = hasHeader;
        _title.Height = 36;
        _title.LineHeight = 36;
        _code.Text = Code;
        _code.TextWrapping = Wrap ? TextWrapping.Wrap : TextWrapping.NoWrap;
        _scroll.HorizontalScrollBarVisibility = Wrap ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto;
        _copy.Text = Code;
        _copy.IsVisible = ShowCopy;
        // Without a header the copy button sits beside the first line.
        Grid.SetRow(_copy, hasHeader ? 0 : 2);
        Grid.SetColumnSpan(_scroll, hasHeader || !ShowCopy ? 2 : 1);
    }
}
