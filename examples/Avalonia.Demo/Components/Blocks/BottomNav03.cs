using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

using AvaloniaDemo.Components.UI;

namespace AvaloniaDemo.Components.Blocks;

// bottom-nav-03 — an app shell with a floating tab bar over the page that slides away while
// the page scrolls down; only the active tab shows its label.
// Use it as a page's content (Content = new BottomNav03();), put your views in Pages, one per
// tab Value, and change the items to your own.
public class BottomNav03 : UserControl
{
    // One view per tab, keyed by the item's Value. Replace the placeholders with your pages.
    public Dictionary<string, Control> Pages { get; } = new()
    {
        ["home"] = Placeholder("Home"),
        ["inbox"] = Placeholder("Inbox"),
        ["messages"] = Placeholder("Messages"),
        ["profile"] = Placeholder("Profile"),
    };

    public BottomNav Nav { get; }

    private readonly ContentControl _page = new();

    public BottomNav03()
    {
        Nav = new BottomNav { Variant = BottomNavVariant.Floating, Labels = BottomNavLabels.Active, SelectedValue = "home" };
        Nav.Items.Add(new BottomNavItem { Value = "home", Icon = IconName.House, Text = "Home" });
        Nav.Items.Add(new BottomNavItem { Value = "inbox", Icon = IconName.Inbox, Text = "Inbox", Badge = "3" });
        Nav.Items.Add(new BottomNavItem { Value = "messages", Icon = IconName.MessageCircle, Text = "Messages", Dot = true });
        Nav.Items.Add(new BottomNavItem { Value = "profile", Icon = IconName.User, Text = "Profile" });
        Nav.SelectedValueChanged += (_, value) => Show(value);
        // The bar floats over the page, so the page can use the space it leaves when it hides.
        Content = new Grid { Children = { _page, Nav } };
        this.Token(BackgroundProperty, ShellToken.Background);
        Show(Nav.SelectedValue);
    }

    // Shows the page for a tab Value; call it after setting Nav.SelectedValue from code.
    public void Show(string? value)
    {
        _page.Content = value != null && Pages.TryGetValue(value, out var page) ? page : null;
        Nav.ScrollSource = _page.Content as ScrollViewer;
        Nav.IsHidden = false;
    }

    private static Control Placeholder(string title)
    {
        var heading = new TextBlock { Text = title, FontSize = 22, FontWeight = FontWeight.Bold };
        heading.Token(TextBlock.ForegroundProperty, ShellToken.Foreground);
        var stack = new StackPanel { Margin = new Thickness(16, 16, 16, 120), Spacing = 12, Children = { heading } };
        for (var i = 0; i < 12; i++)
            stack.Children.Add(new Border { Height = 56, CornerRadius = new CornerRadius(ShellTheme.RadiusXl) }.Token(Border.BackgroundProperty, ShellToken.Muted));
        return new ScrollViewer { Content = stack };
    }
}
