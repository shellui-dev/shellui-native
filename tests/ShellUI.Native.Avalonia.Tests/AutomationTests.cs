using System;
using System.Linq;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AvaloniaDemo.Components.UI;
using Xunit;
using Button = AvaloniaDemo.Components.UI.Button;
using Slider = AvaloniaDemo.Components.UI.Slider;
using TreeView = AvaloniaDemo.Components.UI.TreeView;
using TreeViewItem = AvaloniaDemo.Components.UI.TreeViewItem;

namespace ShellUI.Native.Avalonia.Tests;

// What accessibility tools (UI Automation on Windows, Narrator) see: each drawn control reports
// its role and name, and offers the patterns that press, toggle, select or open it.
public class AutomationTests
{
    private static AutomationPeer Peer(Control control) => ControlAutomationPeer.CreatePeerForElement(control);

    [AvaloniaFact]
    public void Button_is_an_invokable_button_named_by_its_text()
    {
        var button = new Button { Text = "Save", Icon = IconName.Check };
        Ui.Show(button);
        var clicks = 0;
        button.Clicked += (_, _) => clicks++;

        var peer = Peer(button);
        Assert.Equal(AutomationControlType.Button, peer.GetAutomationControlType());
        Assert.Equal("Save", peer.GetName());
        Assert.True(peer.IsKeyboardFocusable());
        Assert.Null(peer.GetProvider<IToggleProvider>());
        Assert.Empty(peer.GetChildren());

        peer.GetProvider<IInvokeProvider>()!.Invoke();
        Assert.Equal(1, clicks);
    }

    [AvaloniaFact]
    public void Disabled_button_refuses_invoke()
    {
        var button = new Button { Text = "Save", IsEnabled = false };
        Ui.Show(button);
        var clicks = 0;
        button.Clicked += (_, _) => clicks++;

        var peer = Peer(button);
        Assert.False(peer.IsEnabled());
        Assert.Throws<InvalidOperationException>(() => peer.GetProvider<IInvokeProvider>()!.Invoke());
        Assert.Equal(0, clicks);
    }

    [AvaloniaFact]
    public void Automation_name_wins_over_the_text()
    {
        var button = new Button { Icon = IconName.Settings, Size = AvaloniaDemo.Components.UI.Variants.ButtonSize.Icon };
        global::Avalonia.Automation.AutomationProperties.SetName(button, "Settings");
        Ui.Show(button);
        Assert.Equal("Settings", Peer(button).GetName());
    }

    [AvaloniaFact]
    public void Checkbox_toggles_and_reports_its_state()
    {
        var checkbox = new Checkbox { Label = "Accept terms" };
        Ui.Show(checkbox);
        var changed = 0;
        checkbox.CheckedChanged += (_, _) => changed++;

        var peer = Peer(checkbox);
        Assert.Equal(AutomationControlType.CheckBox, peer.GetAutomationControlType());
        Assert.Equal("Accept terms", peer.GetName());
        var toggle = peer.GetProvider<IToggleProvider>()!;
        Assert.Equal(ToggleState.Off, toggle.ToggleState);
        toggle.Toggle();
        Assert.True(checkbox.IsChecked);
        Assert.Equal(ToggleState.On, toggle.ToggleState);
        Assert.Equal(1, changed);
        Assert.Null(peer.GetProvider<IInvokeProvider>());
    }

    [AvaloniaFact]
    public void Switch_and_toggle_are_toggle_buttons()
    {
        var sw = new Switch { Label = "Wi-Fi" };
        var toggle = new Toggle { Text = "Bold" };
        Ui.Show(new StackPanel { Children = { sw, toggle } });

        Assert.Equal(AutomationControlType.Button, Peer(sw).GetAutomationControlType());
        Peer(sw).GetProvider<IToggleProvider>()!.Toggle();
        Assert.True(sw.IsToggled);
        Peer(toggle).GetProvider<IToggleProvider>()!.Toggle();
        Assert.True(toggle.IsPressed);
    }

    [AvaloniaFact]
    public void Select_expands_and_collapses()
    {
        var select = new Select { Width = 240, Placeholder = "Country", ItemsSource = new[] { "Kenya", "Norway" } };
        Ui.Show(select);
        var peer = Peer(select);
        Assert.Equal(AutomationControlType.ComboBox, peer.GetAutomationControlType());
        var expand = peer.GetProvider<IExpandCollapseProvider>()!;

        expand.Expand();
        Ui.Settle();
        Assert.True(select.IsOpen);
        Assert.Equal(global::Avalonia.Automation.ExpandCollapseState.Expanded, expand.ExpandCollapseState);
        expand.Collapse();
        Ui.Settle();
        Assert.False(select.IsOpen);
    }

    [AvaloniaFact]
    public void Tabs_are_selectable_tab_items()
    {
        var a = new TabsTrigger { Value = "a", Text = "Account" };
        var b = new TabsTrigger { Value = "b", Text = "Password" };
        var list = new TabsList();
        list.Items.Add(a);
        list.Items.Add(b);
        var tabs = new Tabs { Value = "a", Children = { list } };
        Ui.Show(tabs);

        var peer = Peer(b);
        Assert.Equal(AutomationControlType.TabItem, peer.GetAutomationControlType());
        Assert.Equal("Password", peer.GetName());
        var item = peer.GetProvider<ISelectionItemProvider>()!;
        Assert.False(item.IsSelected);
        item.Select();
        Ui.Settle();
        Assert.Equal("b", tabs.Value);
        Assert.True(item.IsSelected);
    }

    [AvaloniaFact]
    public void Sidebar_items_are_list_items_that_invoke_and_report_selection()
    {
        var home = new SidebarItem { Text = "Home", Value = "home", Icon = IconName.House };
        var inbox = new SidebarItem { Text = "Inbox", Value = "inbox", Icon = IconName.Inbox };
        var group = new SidebarGroup();
        group.Items.Add(home);
        group.Items.Add(inbox);
        var sidebar = new Sidebar { SelectedValue = "home" };
        sidebar.Groups.Add(group);
        Ui.Show(sidebar);

        var peer = Peer(inbox);
        Assert.Equal(AutomationControlType.ListItem, peer.GetAutomationControlType());
        Assert.Equal("Inbox", peer.GetName());
        Assert.False(peer.GetProvider<ISelectionItemProvider>()!.IsSelected);
        peer.GetProvider<IInvokeProvider>()!.Invoke();
        Ui.Settle();
        Assert.Equal("inbox", sidebar.SelectedValue);
        Assert.True(peer.GetProvider<ISelectionItemProvider>()!.IsSelected);
    }

    [AvaloniaFact]
    public void Tree_items_are_named_by_their_row_and_hold_their_children()
    {
        var file = new TreeViewItem { Text = "Button.cs", Icon = IconName.File };
        var folder = new TreeViewItem { Text = "Components", Icon = IconName.Folder, IsExpanded = true };
        folder.Items.Add(file);
        var tree = new TreeView { Width = 300 };
        tree.Items.Add(folder);
        Ui.Show(tree);

        var peer = Peer(folder);
        Assert.Equal(AutomationControlType.TreeItem, peer.GetAutomationControlType());
        Assert.Equal("Components", peer.GetName());
        Assert.True(peer.IsKeyboardFocusable());
        Assert.Equal(new[] { "Button.cs" }, peer.GetChildren().Select(c => c.GetName()).ToArray());
        Assert.Same(peer, peer.GetChildren()[0].GetParent());

        peer.GetProvider<IInvokeProvider>()!.Invoke();
        Ui.Settle();
        Assert.False(folder.IsExpanded);
    }

    [AvaloniaFact]
    public void Password_reveal_button_is_an_invokable_button()
    {
        var input = new Input { Text = "secret", Variant = InputVariant.Password, Width = 300 };
        Ui.Show(input);
        var reveal = input.GetVisualDescendantsOfType<ShellPressable>().Single();
        var peer = Peer(reveal);
        Assert.Equal(AutomationControlType.Button, peer.GetAutomationControlType());
        Assert.Equal("Show password", peer.GetName());

        peer.GetProvider<IInvokeProvider>()!.Invoke();
        Assert.Equal("Hide password", peer.GetName());
    }

    [AvaloniaFact]
    public void Slider_value_can_be_read_and_set()
    {
        var slider = new Slider { Minimum = 0, Maximum = 100, Step = 1, Value = 40, Width = 300 };
        Ui.Show(slider);
        var changed = 0;
        slider.ValueChanged += (_, _) => changed++;
        var peer = Peer(slider);
        Assert.Equal(AutomationControlType.Slider, peer.GetAutomationControlType());
        var range = peer.GetProvider<IRangeValueProvider>()!;
        Assert.Equal(40, range.Value);
        range.SetValue(75);
        Assert.Equal(75, slider.Value);
        Assert.Equal(1, changed);
    }

    [AvaloniaFact]
    public void Links_are_hyperlinks()
    {
        var card = new LinkCard { Title = "Documentation", Description = "Guides" };
        Ui.Show(card);
        var peer = Peer(card);
        Assert.Equal(AutomationControlType.Hyperlink, peer.GetAutomationControlType());
        Assert.Equal("Documentation", peer.GetName());
        Assert.NotNull(peer.GetProvider<IInvokeProvider>());
    }
}

internal static class VisualExtensions
{
    public static System.Collections.Generic.IEnumerable<T> GetVisualDescendantsOfType<T>(this global::Avalonia.Visual visual) =>
        global::Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(visual).OfType<T>();
}
