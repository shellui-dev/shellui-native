using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using AvaloniaDemo.Components.UI;
using Xunit;
using Calendar = AvaloniaDemo.Components.UI.Calendar;
using Carousel = AvaloniaDemo.Components.UI.Carousel;

namespace ShellUI.Native.Avalonia.Tests;

// The pressable parts inside components (options, days, sort headers, close buttons) report a role
// too, so a screen reader or a UI test can press them.
public class PartRoleTests
{
    private static AutomationPeer Peer(Control control) => ControlAutomationPeer.CreatePeerForElement(control);

    private static IEnumerable<ShellPressable> Parts(Visual root) => root.GetVisualDescendants().OfType<ShellPressable>();

    private static ShellPressable Part(Visual root, string name) => Parts(root).Single(p => Peer(p).GetName() == name);

    private static void Invoke(Control part)
    {
        Peer(part).GetProvider<IInvokeProvider>()!.Invoke();
        Ui.Settle();
    }

    public static IEnumerable<object[]> Cases() => new (string, Func<Control>)[]
    {
        ("Calendar", () => new Calendar()),
        ("Carousel", () => new Carousel { Slides = { new Border(), new Border() } }),
        ("DataTable", () => new DataTable { ItemsSource = new[] { "b", "a" }, Columns = { new DataTableColumn { Header = "Name", Value = x => x } } }),
        ("DateRangePicker", () => new DateRangePicker { StartDate = new DateTime(2027, 1, 4), EndDate = new DateTime(2027, 1, 8) }),
        ("MultiSelect", () => new MultiSelect { ItemsSource = new[] { "One", "Two" }, Values = new[] { "One" } }),
        ("NumberInput", () => new NumberInput { Value = 3 }),
        ("Pagination", () => new Pagination { TotalPages = 9, Page = 4 }),
        ("Card", () => new Card { IsPressable = true }),
        ("TagInput", () => new TagInput { Tags = new[] { "One" } })
    }.Select(c => new object[] { c.Item1, c.Item2 });

    // A hand cursor says "press me", so whatever shows one has to say so to a screen reader.
    [AvaloniaTheory]
    [MemberData(nameof(Cases))]
    public void Everything_with_a_hand_cursor_has_a_role(string name, Func<Control> create)
    {
        var window = Ui.Show(create());
        var pressable = window.GetVisualDescendants().OfType<Control>().Where(c => c.Cursor?.ToString() == "Hand")
            // A row takes pointer taps only: an app puts a button or a link in a cell for the keyboard.
            .Where(c => c is not TableRow && !c.GetVisualAncestors().OfType<TableRow>().Any()).ToList();
        Assert.True(pressable.Count > 0, name);
        Assert.All(pressable, c =>
        {
            Assert.True(Peer(c) is ShellAutomationPeer || c.GetVisualAncestors().OfType<Control>().Any(a => Peer(a) is ShellAutomationPeer), $"{name}: {c.GetType().Name}");
        });
    }

    [AvaloniaFact]
    public void Calendar_days_are_named_by_their_date_and_report_the_selection()
    {
        var calendar = new Calendar { SelectedDate = new DateTime(2027, 1, 15), MaximumDate = new DateTime(2027, 1, 20) };
        var window = Ui.Show(calendar);
        string Name(int day) => new DateTime(2027, 1, day).ToString("D", CultureInfo.CurrentCulture);

        Assert.True(Peer(Part(window, Name(15))).GetProvider<ISelectionItemProvider>()!.IsSelected);
        Invoke(Part(window, Name(12)));
        Assert.Equal(new DateTime(2027, 1, 12), calendar.SelectedDate);
        Assert.False(Peer(Part(window, Name(15))).GetProvider<ISelectionItemProvider>()!.IsSelected);

        // Past the maximum: still read out, but as disabled.
        Assert.False(Peer(Part(window, Name(21))).IsEnabled());
        Invoke(Part(window, "Next month"));
        Assert.Equal(2, calendar.DisplayMonth.Month);
    }

    [AvaloniaFact]
    public void Select_options_report_and_change_the_selection()
    {
        var select = new Select { Width = 240, ItemsSource = new[] { "Kenya", "Norway" }, SelectedIndex = 0 };
        var window = Ui.Show(select);
        select.SetOpen(true);
        Ui.Wait(200);
        Assert.True(Peer(Part(window, "Kenya")).GetProvider<ISelectionItemProvider>()!.IsSelected);
        Invoke(Part(window, "Norway"));
        Assert.Equal(1, select.SelectedIndex);
        Assert.False(select.IsOpen);
    }

    [AvaloniaFact]
    public void Pagination_ends_are_disabled_and_pages_can_be_pressed()
    {
        var pagination = new Pagination { TotalPages = 5, Page = 1 };
        var window = Ui.Show(pagination);
        Assert.False(Peer(Part(window, "Go to previous page")).IsEnabled());
        Invoke(Part(window, "Go to page 2"));
        Assert.Equal(2, pagination.Page);
        Assert.True(Peer(Part(window, "Go to previous page")).IsEnabled());
    }

    [AvaloniaFact]
    public void Sort_header_sorts()
    {
        var table = new DataTable { ItemsSource = new[] { "b", "a" }, Columns = { new DataTableColumn { Header = "Name", Value = x => x } } };
        var window = Ui.Show(table);
        Invoke(Part(window, "Sort by Name"));
        var texts = window.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).Where(t => t is "a" or "b").ToArray();
        Assert.Equal(new[] { "a", "b" }, texts);
    }

    [AvaloniaFact]
    public void Number_steps_and_tag_remove_buttons_can_be_pressed()
    {
        var number = new NumberInput { Value = 3 };
        var tags = new TagInput { Tags = new[] { "One", "Two" } };
        var window = Ui.Show(new StackPanel { Children = { number, tags } });
        Invoke(Part(window, "Increase"));
        Assert.Equal(4, number.Value);
        Invoke(Part(window, "Remove One"));
        Assert.Equal(new[] { "Two" }, tags.Tags!.ToArray());
    }

    [AvaloniaFact]
    public void Steps_are_tabs_and_later_ones_are_disabled()
    {
        var stepper = new Stepper { Steps = { new StepperStep { Title = "Account" }, new StepperStep { Title = "Plan" } } };
        var window = Ui.Show(stepper);
        Assert.Equal(AutomationControlType.TabItem, Peer(Part(window, "Account")).GetAutomationControlType());
        Assert.False(Peer(Part(window, "Plan")).IsEnabled());
        stepper.Next();
        Ui.Settle();
        Assert.True(Peer(Part(window, "Plan")).GetProvider<ISelectionItemProvider>()!.IsSelected);
        Peer(Part(window, "Account")).GetProvider<ISelectionItemProvider>()!.Select();
        Assert.Equal(0, stepper.CurrentStep);
    }

    [AvaloniaFact]
    public void Pressable_card_takes_the_keyboard_but_not_from_an_input_inside()
    {
        var input = new TextBox();
        var card = new Card { IsPressable = true, Items = { new TextBlock { Text = "Plan" }, input } };
        var window = Ui.Show(card);
        var clicks = 0;
        card.Clicked += (_, _) => clicks++;

        Assert.Equal("Plan", Peer(card).GetName());
        Assert.Contains(Peer(card).GetChildren(), p => p is TextBoxAutomationPeer);
        input.Focus();
        Ui.Press(window, Key.Space);
        Assert.Equal(0, clicks);
        card.Focus(NavigationMethod.Tab);
        Ui.Press(window, Key.Enter);
        Assert.Equal(1, clicks);
        Assert.False(new Card().Focusable);
    }
}
