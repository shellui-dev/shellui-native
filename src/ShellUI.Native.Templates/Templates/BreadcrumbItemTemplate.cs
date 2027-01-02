using ShellUI.Native.Core.Models;

namespace ShellUI.Native.Templates.Templates;

public static class BreadcrumbItemTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "breadcrumb-item",
        DisplayName = "Breadcrumb Item",
        Description = "One crumb in a Breadcrumb - text + tap event. Renders its own trailing separator (hidden on the last item)",
        Category = ComponentCategory.Navigation,
        FilePath = "BreadcrumbItem.cs",
        Dependencies = new List<string> { "shell", "icon" },
        Tags = new List<string> { "navigation", "breadcrumb", "item" }
    };

    public static IReadOnlyDictionary<NativePlatform, string> Contents { get; } = new Dictionary<NativePlatform, string>
    {
        [NativePlatform.MAUI] = @"namespace YourProjectNamespace.Components.UI;

// Breadcrumb link — text-sm text-muted-foreground hover:text-foreground; the current page is
// text-foreground and not clickable. A chevron separator follows every item but the last.
public partial class BreadcrumbItem : ContentView
{
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(BreadcrumbItem), string.Empty,
            propertyChanged: (b, o, n) => ((BreadcrumbItem)b).UpdateVisualState());

    public static readonly BindableProperty IsCurrentProperty =
        BindableProperty.Create(nameof(IsCurrent), typeof(bool), typeof(BreadcrumbItem), false,
            propertyChanged: (b, o, n) => ((BreadcrumbItem)b).UpdateVisualState());

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public bool IsCurrent
    {
        get => (bool)GetValue(IsCurrentProperty);
        set => SetValue(IsCurrentProperty, value);
    }

    public event EventHandler? Clicked;

    private readonly Label _text;
    private readonly Icon _separator;
    private bool _hovered;

    public BreadcrumbItem()
    {
        _text = new Label { FontSize = 14, VerticalOptions = LayoutOptions.Center, VerticalTextAlignment = TextAlignment.Center };
        _separator = new Icon
        {
            Name = IconName.ChevronRight,
            Size = 14,
            Token = ShellToken.MutedForeground,
            Margin = new Thickness(6, 0)
        };
        Content = new HorizontalStackLayout { Spacing = 0, Children = { _text, _separator } };

        var pointer = new PointerGestureRecognizer();
        pointer.PointerEntered += (_, _) => { _hovered = true; UpdateVisualState(); };
        pointer.PointerExited += (_, _) => { _hovered = false; UpdateVisualState(); };
        _text.GestureRecognizers.Add(pointer);

        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => { if (IsCurrent) return; ShellFocus.FocusPressed(this); Clicked?.Invoke(this, EventArgs.Empty); };
        _text.GestureRecognizers.Add(tap);
        ShellFocus.MakeFocusable(this, () => { if (!IsCurrent) Clicked?.Invoke(this, EventArgs.Empty); }, when: () => !IsCurrent, role: ShellRole.Link);

        UpdateVisualState();
    }

    public void SetSeparatorVisible(bool visible) => _separator.IsVisible = visible;

    private void UpdateVisualState()
    {
        _text.Text = Text ?? string.Empty;
        _text.Token(Label.TextColorProperty,
            IsCurrent || _hovered ? ShellToken.Foreground : ShellToken.MutedForeground);
    }
}
",
        [NativePlatform.Avalonia] = @"using System;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace YourProjectNamespace.Components.UI;

// Breadcrumb link — text-sm text-muted-foreground hover:text-foreground; the current page is
// text-foreground and not clickable. A chevron separator follows every item but the last.
public class BreadcrumbItem : Border
{
    protected override AutomationPeer OnCreateAutomationPeer() => new ShellAutomationPeer(this, ShellRole.Link, () => { if (!IsCurrent) Clicked?.Invoke(this, EventArgs.Empty); });

    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<BreadcrumbItem, string?>(nameof(Text));

    public static readonly StyledProperty<bool> IsCurrentProperty =
        AvaloniaProperty.Register<BreadcrumbItem, bool>(nameof(IsCurrent));

    private readonly Border _link;
    private readonly TextBlock _text;
    private readonly Icon _separator;
    private bool _hovered;

    static BreadcrumbItem()
    {
        TextProperty.Changed.AddClassHandler<BreadcrumbItem>((i, _) => i.UpdateVisualState());
        IsCurrentProperty.Changed.AddClassHandler<BreadcrumbItem>((i, _) => i.UpdateVisualState());
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public bool IsCurrent
    {
        get => GetValue(IsCurrentProperty);
        set => SetValue(IsCurrentProperty, value);
    }

    public event EventHandler? Clicked;

    public BreadcrumbItem()
    {
        _text = new TextBlock { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
        // Takes the hover, click and focus ring, so the separator stays inert.
        _link = new Border { Child = _text, CornerRadius = new CornerRadius(ShellTheme.RadiusSm), Background = Brushes.Transparent };
        _link.PointerEntered += (_, _) => { _hovered = true; UpdateVisualState(); };
        _link.PointerExited += (_, _) => { _hovered = false; UpdateVisualState(); };
        _link.PointerReleased += (_, e) =>
        {
            if (e.InitialPressMouseButton != MouseButton.Left || IsCurrent) return;
            Clicked?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
        };

        _separator = new Icon { Kind = IconName.ChevronRight, Size = 14, Token = ShellToken.MutedForeground, Margin = new Thickness(6, 0), VerticalAlignment = VerticalAlignment.Center };
        Child = new StackPanel { Orientation = Orientation.Horizontal, Children = { _link, _separator } };
        ShellFocus.Ring(this, _link);
        UpdateVisualState();
    }

    public void SetSeparatorVisible(bool visible) => _separator.IsVisible = visible;

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key is not (Key.Enter or Key.Space) || IsCurrent) return;
        Clicked?.Invoke(this, EventArgs.Empty);
        e.Handled = true;
    }

    private void UpdateVisualState()
    {
        _text.Text = Text ?? string.Empty;
        _text.Token(TextBlock.ForegroundProperty, IsCurrent || _hovered ? ShellToken.Foreground : ShellToken.MutedForeground);
        // The current page is a label, not a link: no tab stop and no hand cursor.
        Focusable = !IsCurrent;
        _link.Cursor = IsCurrent ? Cursor.Default : new Cursor(StandardCursorType.Hand);
    }
}
"
    };
}
