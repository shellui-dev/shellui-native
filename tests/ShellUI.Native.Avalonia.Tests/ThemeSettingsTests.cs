using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.VisualTree;
using AvaloniaDemo.Components.UI;
using Xunit;

namespace ShellUI.Native.Avalonia.Tests;

// ShellTheme.Radius and ShellTheme.Font reach every component.
public class ThemeSettingsTests
{
    private static Control[] Samples() => new Control[]
    {
        new Input(), new Select(), new Textarea(), new Card(), new DataTable(), new NumberInput(), new Checkbox(),
        new AvaloniaDemo.Components.UI.Button { Text = "Save" }, new Toggle { Text = "Bold" }, new EdgeMenuItem { Text = "Home" }
    };

    private static double[] Corners(double radius)
    {
        ShellTheme.Radius = radius;
        try
        {
            var panel = new StackPanel();
            panel.Children.AddRange(Samples());
            var window = Ui.Show(panel);
            return panel.GetVisualDescendants().OfType<Border>().Where(b => b.TemplatedParent is null).Select(b => b.CornerRadius.TopLeft).ToArray();
        }
        finally { ShellTheme.Radius = 8; }
    }

    [AvaloniaFact]
    public void Radius_0_makes_every_corner_square()
    {
        Assert.Contains(Corners(8), r => r > 0);
        Assert.All(Corners(0), r => Assert.Equal(0, r));
    }

    [AvaloniaFact]
    public void Checkbox_stays_square_enough_to_tell_from_a_radio()
    {
        ShellTheme.Radius = 24;
        try
        {
            var checkbox = new Checkbox();
            Ui.Show(checkbox);
            Assert.Equal(4, checkbox.GetVisualDescendants().OfType<Border>().Max(b => b.CornerRadius.TopLeft));
        }
        finally { ShellTheme.Radius = 8; }
    }

    [Fact]
    public void Radii_derive_from_the_one_setting()
    {
        try
        {
            Assert.Equal(new double[] { 4, 6, 8, 12 }, new[] { ShellTheme.RadiusSm, ShellTheme.RadiusMd, ShellTheme.RadiusLg, ShellTheme.RadiusXl });
            ShellTheme.Radius = 16;
            Assert.Equal(new double[] { 12, 14, 16, 20 }, new[] { ShellTheme.RadiusSm, ShellTheme.RadiusMd, ShellTheme.RadiusLg, ShellTheme.RadiusXl });
            ShellTheme.Radius = 2;
            Assert.Equal(new double[] { 0, 0, 2, 6 }, new[] { ShellTheme.RadiusSm, ShellTheme.RadiusMd, ShellTheme.RadiusLg, ShellTheme.RadiusXl });
        }
        finally { ShellTheme.Radius = 8; }
    }

    [AvaloniaFact]
    public void Font_reaches_components_plain_text_and_popups()
    {
        ShellTheme.Font = new FontFamily("Georgia");
        try
        {
            ShellTheme.Apply();
            var plain = new TextBlock { Text = "Plain" };
            var select = new Select { Width = 240, ItemsSource = new[] { "Kenya", "Norway" } };
            var window = Ui.Show(new StackPanel { Children = { plain, new Input { Text = "Ada" }, select } });
            select.SetOpen(true);
            Ui.Wait(150);
            var texts = window.GetVisualDescendants().OfType<TextBlock>().Where(t => t.Text is { Length: > 0 }).ToList();
            Assert.Contains(texts, t => t.Text == "Norway");
            Assert.All(texts, t => Assert.Equal("Georgia", t.FontFamily.Name));
        }
        finally
        {
            ShellTheme.Font = null;
            Application.Current!.Resources.Remove("ContentControlThemeFontFamily");
        }
    }
}
