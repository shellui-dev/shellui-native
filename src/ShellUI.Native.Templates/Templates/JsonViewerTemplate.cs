using ShellUI.Native.Core.Models;

namespace ShellUI.Native.Templates.Templates;

public static class JsonViewerTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "json-viewer",
        DisplayName = "JSON Viewer",
        Description = "JSON as a tree that opens and closes",
        Category = ComponentCategory.DataDisplay,
        FilePath = "JsonViewer.cs",
        Dependencies = new List<string> { "shell", "icon", "copy-button" },
        Tags = new List<string> { "json", "tree", "viewer", "debug" }
    };

    public static IReadOnlyDictionary<NativePlatform, string> Contents { get; } = new Dictionary<NativePlatform, string>
    {
        [NativePlatform.MAUI] = @"using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Maui.Controls.Shapes;

namespace YourProjectNamespace.Components.UI;

// JSON as a tree that opens and closes, colored by type, with a copy button for the indented text.
// Usage: <ui:JsonViewer Json=""{Binding Response}"" ExpandDepth=""2"" />
// For an object, pass JsonSerializer.Serialize(value).
public partial class JsonViewer : ContentView
{
    public static readonly BindableProperty JsonProperty =
        BindableProperty.Create(nameof(Json), typeof(string), typeof(JsonViewer), null,
            propertyChanged: (b, o, n) => ((JsonViewer)b).Load());

    // Levels open at first; deeper objects and arrays start closed.
    public static readonly BindableProperty ExpandDepthProperty =
        BindableProperty.Create(nameof(ExpandDepth), typeof(int), typeof(JsonViewer), 2,
            propertyChanged: (b, o, n) => ((JsonViewer)b).Load());

    public static readonly BindableProperty ShowCopyProperty =
        BindableProperty.Create(nameof(ShowCopy), typeof(bool), typeof(JsonViewer), true,
            propertyChanged: (b, o, n) => ((JsonViewer)b).UpdateCopy());

    public string? Json
    {
        get => (string?)GetValue(JsonProperty);
        set => SetValue(JsonProperty, value);
    }

    public int ExpandDepth
    {
        get => (int)GetValue(ExpandDepthProperty);
        set => SetValue(ExpandDepthProperty, value);
    }

    public bool ShowCopy
    {
        get => (bool)GetValue(ShowCopyProperty);
        set => SetValue(ShowCopyProperty, value);
    }

    // What is wrong with Json, or null when it could be read.
    public string? Error { get; private set; }

    private readonly ScrollView _scroll;
    private readonly CopyButton _copy;

    public JsonViewer()
    {
        _scroll = new ScrollView { Orientation = ScrollOrientation.Horizontal, Padding = new Thickness(12) };
        _copy = new CopyButton { HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Start, Margin = new Thickness(4) };
        var frame = new Border
        {
            Content = new Grid { Children = { _scroll, _copy } },
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = ShellTheme.RadiusLg }
        };
        frame.Token(BackgroundColorProperty, ShellToken.Background);
        frame.Token(Border.StrokeProperty, ShellToken.Border);
        Content = frame;
        Load();
    }

    private void Load()
    {
        Error = null;
        _scroll.Content = null;
        _copy.Text = string.Empty;
        if (!string.IsNullOrWhiteSpace(Json))
        {
            try
            {
                using var document = JsonDocument.Parse(Json);
                var root = document.RootElement.Clone();
                _copy.Text = JsonViewerNode.Indent(root);
                _scroll.Content = new JsonViewerNode(root, null, 0, ExpandDepth, last: true);
            }
            catch (JsonException ex)
            {
                Error = $""Invalid JSON: {ex.Message}"";
                var message = new Label { Text = Error, FontSize = 13, LineBreakMode = LineBreakMode.WordWrap };
                message.Token(Label.TextColorProperty, ShellToken.Destructive);
                _scroll.Content = message;
            }
        }
        UpdateCopy();
    }

    private void UpdateCopy() => _copy.IsVisible = ShowCopy && _copy.Text.Length > 0;
}

// One value of the tree; an object or array has a row that opens and closes it.
internal sealed partial class JsonViewerNode : VerticalStackLayout
{
    private readonly JsonElement _element;
    private readonly int _depth;
    private readonly int _expandDepth;
    private readonly string _comma;
    private readonly string? _name;
    private readonly Icon _chevron = new() { Name = IconName.ChevronRight, Size = 12, Token = ShellToken.MutedForeground };
    private readonly Label _row = Text();
    private readonly Grid _children = new() { IsVisible = false, Margin = new Thickness(5, 0, 0, 0), ColumnSpacing = 11, ColumnDefinitions = { new ColumnDefinition(1), new ColumnDefinition(GridLength.Star) } };
    private readonly Label _end = Text();
    private bool _open;

    public JsonViewerNode(JsonElement element, string? name, int depth, int expandDepth, bool last)
    {
        (_element, _name, _depth, _expandDepth, _comma) = (element, name, depth, expandDepth, last ? """" : "","");
        if (element.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array))
        {
            _row.Margin = new Thickness(16, 0, 0, 0);
            _row.FormattedText = Name();
            Add(_row.FormattedText, element.GetRawText(), ValueToken(element.ValueKind));
            Add(_row.FormattedText, _comma, ShellToken.MutedForeground);
            Children.Add(_row);
            return;
        }

        var header = new ContentView
        {
            Content = new HorizontalStackLayout { Spacing = 4, Children = { _chevron, _row } },
            BackgroundColor = Colors.Transparent,
            HorizontalOptions = LayoutOptions.Start
        };
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => { ShellFocus.FocusPressed(header); Toggle(); };
        header.GestureRecognizers.Add(tap);
        ShellFocus.MakeFocusable(header, Toggle, role: ShellRole.TreeItem, state: () => _open);

        var line = new BoxView { WidthRequest = 1 };
        line.Token(BoxView.ColorProperty, ShellToken.Border);
        _children.Add(line, 0, 0);
        _end.Margin = new Thickness(16, 0, 0, 0);
        _end.FormattedText = new FormattedString();
        Add(_end.FormattedText, Close + _comma, ShellToken.MutedForeground);
        Children.Add(header);
        Children.Add(_children);
        Children.Add(_end);
        SetOpen(depth < expandDepth);
    }

    private string Open => _element.ValueKind == JsonValueKind.Object ? ""{"" : ""["";
    private string Close => _element.ValueKind == JsonValueKind.Object ? ""}"" : ""]"";

    private void Toggle() => SetOpen(!_open);

    private void SetOpen(bool open)
    {
        _open = open;
        // Children are built the first time they show, so a large document opens quickly.
        if (open && _children.Children.Count == 1) _children.Add(BuildChildren(), 1, 0);
        _children.IsVisible = _end.IsVisible = open;
        _chevron.Rotation = open ? 90 : 0;
        _row.FormattedText = Name();
        Add(_row.FormattedText, open ? Open : $""{Open} {Summary(_element)} {Close}{_comma}"", ShellToken.MutedForeground);
    }

    private VerticalStackLayout BuildChildren()
    {
        var stack = new VerticalStackLayout();
        var items = Items(_element).ToList();
        for (var i = 0; i < items.Count; i++)
            stack.Children.Add(new JsonViewerNode(items[i].Value, items[i].Name, _depth + 1, _expandDepth, i == items.Count - 1));
        return stack;
    }

    private FormattedString Name()
    {
        var text = new FormattedString();
        if (_name == null) return text;
        Add(text, $""\""{_name}\"""", ShellToken.Info);
        Add(text, "": "", ShellToken.MutedForeground);
        return text;
    }

    private static Label Text() => new() { FontSize = 12, FontFamily = ShellTheme.MonoFont, LineHeight = 1.4, LineBreakMode = LineBreakMode.NoWrap, VerticalOptions = LayoutOptions.Center };

    private static void Add(FormattedString text, string part, ShellToken token)
    {
        if (part.Length == 0) return;
        var span = new Span { Text = part, FontFamily = ShellTheme.MonoFont, FontSize = 12 };
        text.Spans.Add(span);
        span.Token(Span.TextColorProperty, token);
    }

    private static IEnumerable<(string? Name, JsonElement Value)> Items(JsonElement element) =>
        element.ValueKind == JsonValueKind.Object
            ? element.EnumerateObject().Select(p => ((string?)p.Name, p.Value))
            : element.EnumerateArray().Select(e => ((string?)null, e));

    private static string Summary(JsonElement element)
    {
        var count = Items(element).Count();
        var unit = element.ValueKind == JsonValueKind.Object ? ""key"" : ""item"";
        return count == 1 ? $""1 {unit}"" : $""{count} {unit}s"";
    }

    private static ShellToken ValueToken(JsonValueKind kind) => kind switch
    {
        JsonValueKind.String => ShellToken.Success,
        JsonValueKind.Number => ShellToken.Warning,
        JsonValueKind.True or JsonValueKind.False => ShellToken.Foreground,
        _ => ShellToken.MutedForeground
    };

    public static string Indent(JsonElement element)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
            element.WriteTo(writer);
        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
",
        [NativePlatform.Avalonia] = @"using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace YourProjectNamespace.Components.UI;

// JSON as a tree that opens and closes, colored by type, with a copy button for the indented text.
// Usage: <ui:JsonViewer Json=""{Binding Response}"" ExpandDepth=""2"" />
// For an object, pass JsonSerializer.Serialize(value).
public class JsonViewer : Border
{
    public static readonly StyledProperty<string?> JsonProperty =
        AvaloniaProperty.Register<JsonViewer, string?>(nameof(Json));

    // Levels open at first; deeper objects and arrays start closed.
    public static readonly StyledProperty<int> ExpandDepthProperty =
        AvaloniaProperty.Register<JsonViewer, int>(nameof(ExpandDepth), 2);

    public static readonly StyledProperty<bool> ShowCopyProperty =
        AvaloniaProperty.Register<JsonViewer, bool>(nameof(ShowCopy), true);

    private readonly ScrollViewer _scroll;
    private readonly CopyButton _copy;

    static JsonViewer()
    {
        JsonProperty.Changed.AddClassHandler<JsonViewer>((viewer, _) => viewer.Load());
        ExpandDepthProperty.Changed.AddClassHandler<JsonViewer>((viewer, _) => viewer.Load());
        ShowCopyProperty.Changed.AddClassHandler<JsonViewer>((viewer, _) => viewer.UpdateCopy());
    }

    public string? Json
    {
        get => GetValue(JsonProperty);
        set => SetValue(JsonProperty, value);
    }

    public int ExpandDepth
    {
        get => GetValue(ExpandDepthProperty);
        set => SetValue(ExpandDepthProperty, value);
    }

    public bool ShowCopy
    {
        get => GetValue(ShowCopyProperty);
        set => SetValue(ShowCopyProperty, value);
    }

    // What is wrong with Json, or null when it could be read.
    public string? Error { get; private set; }

    public JsonViewer()
    {
        _scroll = new ScrollViewer { HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        _copy = new CopyButton { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(4) };
        Child = new Grid { Children = { _scroll, _copy } };
        ClipToBounds = true;
        BorderThickness = new Thickness(1);
        CornerRadius = new CornerRadius(ShellTheme.RadiusLg);
        this.Token(BackgroundProperty, ShellToken.Background);
        this.Token(BorderBrushProperty, ShellToken.Border);
        Load();
    }

    private void Load()
    {
        Error = null;
        _scroll.Content = null;
        _copy.Text = null;
        if (!string.IsNullOrWhiteSpace(Json))
        {
            try
            {
                using var document = JsonDocument.Parse(Json);
                var root = document.RootElement.Clone();
                _copy.Text = JsonViewerNode.Indent(root);
                _scroll.Content = new JsonViewerNode(root, null, 0, ExpandDepth, last: true) { Margin = new Thickness(12) };
            }
            catch (JsonException ex)
            {
                Error = $""Invalid JSON: {ex.Message}"";
                var message = new TextBlock { Text = Error, FontSize = 13, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(12) };
                message.Token(TextBlock.ForegroundProperty, ShellToken.Destructive);
                _scroll.Content = message;
            }
        }
        UpdateCopy();
    }

    private void UpdateCopy() => _copy.IsVisible = ShowCopy && !string.IsNullOrEmpty(_copy.Text);
}

// One value of the tree; an object or array has a row that opens and closes it.
internal sealed class JsonViewerNode : StackPanel
{
    private readonly JsonElement _element;
    private readonly int _depth;
    private readonly int _expandDepth;
    private readonly string _comma;
    private readonly string? _name;
    private readonly Icon _chevron = new() { Kind = IconName.ChevronRight, Size = 12, Token = ShellToken.MutedForeground, VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock _row = Text();
    private readonly Border _children = new() { IsVisible = false, Margin = new Thickness(5, 0, 0, 0), Padding = new Thickness(11, 0, 0, 0), BorderThickness = new Thickness(1, 0, 0, 0) };
    private readonly TextBlock _end = Text();
    private bool _open;

    public JsonViewerNode(JsonElement element, string? name, int depth, int expandDepth, bool last)
    {
        (_element, _name, _depth, _expandDepth, _comma) = (element, name, depth, expandDepth, last ? """" : "","");
        if (element.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array))
        {
            _row.Margin = new Thickness(16, 0, 0, 0);
            AddName();
            Add(_row, element.GetRawText(), ValueToken(element.ValueKind));
            Add(_row, _comma, ShellToken.MutedForeground);
            Children.Add(_row);
            return;
        }

        var header = new ShellPressable
        {
            Role = ShellRole.TreeItem,
            Activate = Toggle,
            State = () => _open,
            Child = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { _chevron, _row } },
            Background = Brushes.Transparent,
            CornerRadius = new CornerRadius(ShellTheme.RadiusSm),
            HorizontalAlignment = HorizontalAlignment.Left,
            Cursor = new Cursor(StandardCursorType.Hand)
        };
        header.Tapped += (_, _) => Toggle();
        header.KeyDown += (_, e) =>
        {
            // Right opens and Left closes, as in a tree view.
            var open = e.Key switch { Key.Enter or Key.Space => !_open, Key.Right => true, Key.Left => false, _ => (bool?)null };
            if (open is not { } value) return;
            SetOpen(value);
            e.Handled = true;
        };
        ShellFocus.Ring(header, header);

        _children.Token(Border.BorderBrushProperty, ShellToken.Border);
        _end.Margin = new Thickness(16, 0, 0, 0);
        Add(_end, Close + _comma, ShellToken.MutedForeground);
        Children.Add(header);
        Children.Add(_children);
        Children.Add(_end);
        SetOpen(depth < expandDepth);
    }

    private string Open => _element.ValueKind == JsonValueKind.Object ? ""{"" : ""["";
    private string Close => _element.ValueKind == JsonValueKind.Object ? ""}"" : ""]"";

    private void Toggle() => SetOpen(!_open);

    private void SetOpen(bool open)
    {
        _open = open;
        // Children are built the first time they show, so a large document opens quickly.
        if (open) _children.Child ??= BuildChildren();
        _children.IsVisible = _end.IsVisible = open;
        _chevron.RenderTransform = open ? new RotateTransform(90) : null;
        _row.Inlines!.Clear();
        AddName();
        Add(_row, open ? Open : $""{Open} {Summary(_element)} {Close}{_comma}"", ShellToken.MutedForeground);
    }

    private StackPanel BuildChildren()
    {
        var stack = new StackPanel();
        var items = Items(_element).ToList();
        for (var i = 0; i < items.Count; i++)
            stack.Children.Add(new JsonViewerNode(items[i].Value, items[i].Name, _depth + 1, _expandDepth, i == items.Count - 1));
        return stack;
    }

    private void AddName()
    {
        if (_name == null) return;
        Add(_row, $""\""{_name}\"""", ShellToken.Info);
        Add(_row, "": "", ShellToken.MutedForeground);
    }

    private static TextBlock Text() => new() { FontSize = 12, FontFamily = ShellTheme.MonoFont, LineHeight = 19, VerticalAlignment = VerticalAlignment.Center };

    private static void Add(TextBlock text, string part, ShellToken token)
    {
        if (part.Length == 0) return;
        var run = new Run(part);
        run.Token(TextElement.ForegroundProperty, token);
        text.Inlines!.Add(run);
    }

    private static IEnumerable<(string? Name, JsonElement Value)> Items(JsonElement element) =>
        element.ValueKind == JsonValueKind.Object
            ? element.EnumerateObject().Select(p => ((string?)p.Name, p.Value))
            : element.EnumerateArray().Select(e => ((string?)null, e));

    private static string Summary(JsonElement element)
    {
        var count = Items(element).Count();
        var unit = element.ValueKind == JsonValueKind.Object ? ""key"" : ""item"";
        return count == 1 ? $""1 {unit}"" : $""{count} {unit}s"";
    }

    private static ShellToken ValueToken(JsonValueKind kind) => kind switch
    {
        JsonValueKind.String => ShellToken.Success,
        JsonValueKind.Number => ShellToken.Warning,
        JsonValueKind.True or JsonValueKind.False => ShellToken.Foreground,
        _ => ShellToken.MutedForeground
    };

    public static string Indent(JsonElement element)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
            element.WriteTo(writer);
        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
"
    };
}
