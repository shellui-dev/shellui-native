using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using AvaloniaDemo.Components.Blocks;
using AvaloniaDemo.Components.UI;
using Xunit;
using Button = AvaloniaDemo.Components.UI.Button;

namespace ShellUI.Native.Avalonia.Tests;

public class PageBlockTests
{
    [AvaloniaFact]
    public void Sign_in_reports_problems_then_submits()
    {
        var auth = new Auth01();
        var window = Ui.Show(auth);
        var requests = new List<Auth01Request>();
        auth.Submitted += (_, request) => requests.Add(request);

        Press(window, auth, "Sign in");
        Assert.Contains("Enter a valid email address.", Texts(auth));
        Assert.Contains("Enter your password.", Texts(auth));
        Assert.Empty(requests);
        Assert.Same(Field(auth, "Email"), Ui.Focused(window));

        Field(auth, "Email").Text = " ada@example.com ";
        Field(auth, "Password").Text = "x";
        Press(window, auth, "Sign in");
        Assert.Equal(new Auth01Request(Auth01Mode.SignIn, "", "ada@example.com", "x"), Assert.Single(requests));
        Assert.DoesNotContain("Enter your password.", Texts(auth));
    }

    [AvaloniaFact]
    public void The_links_switch_between_the_forms()
    {
        var auth = new Auth01();
        var window = Ui.Show(auth);
        Assert.DoesNotContain("Name", Texts(auth));
        Press(window, auth, "No account yet? Sign up");
        Assert.Equal(Auth01Mode.SignUp, auth.Mode);
        Assert.Contains("Name", Texts(auth));

        Field(auth, "Name").Text = "Ada";
        Field(auth, "Email").Text = "ada@example.com";
        Field(auth, "Password").Text = "short";
        Press(window, auth, "Create account");
        Assert.Contains("Use at least 8 characters.", Texts(auth));

        Press(window, auth, "Already have an account? Sign in");
        Assert.DoesNotContain("Use at least 8 characters.", Texts(auth));
        Press(window, auth, "Forgot your password?");
        Assert.Equal(Auth01Mode.ResetPassword, auth.Mode);
        Assert.DoesNotContain("Password", Texts(auth));
        Auth01Request? request = null;
        auth.Submitted += (_, r) => request = r;
        Press(window, auth, "Send the link");
        Assert.Equal("ada@example.com", request?.Email);
        auth.ShowMessage("Check your inbox.");
        Ui.Settle();
        Assert.Contains("Check your inbox.", Texts(auth));
    }

    [AvaloniaFact]
    public void Busy_blocks_a_second_submit()
    {
        var auth = new Auth01 { Mode = Auth01Mode.ResetPassword };
        var window = Ui.Show(auth);
        var count = 0;
        auth.Submitted += (_, _) => { count++; auth.IsBusy = true; };
        var email = Field(auth, "Email");
        email.Text = "ada@example.com";
        email.Focus();
        Ui.Press(window, Key.Enter);
        Ui.Press(window, Key.Enter);
        Assert.Equal(1, count);
    }

    [AvaloniaFact]
    public void Settings_save_a_checked_profile()
    {
        var page = new Settings01 { Profile = new("Ada", "nope", "Maths") };
        var window = Ui.Show(page, height: 1400);
        Settings01Profile? saved = null;
        page.ProfileSaved += (_, profile) => saved = profile;
        Press(window, page, "Save");
        Assert.Null(saved);
        Assert.Contains("Enter a valid email address.", Texts(page));

        page.Profile = page.Profile with { Email = "ada@example.com" };
        Press(window, page, "Save");
        Assert.Equal(new Settings01Profile("Ada", "ada@example.com", "Maths"), saved);
        Assert.Contains("Saved.", Texts(page));
    }

    [AvaloniaFact]
    public void Deleting_the_account_asks_first()
    {
        var page = new Settings01();
        var window = Ui.Show(page, height: 1400);
        var deleted = 0;
        page.DeleteConfirmed += (_, _) => deleted++;
        Press(window, page, "Delete account");
        Ui.Wait(300);
        Assert.Equal(0, deleted);
        var confirm = window.GetVisualDescendants().OfType<Button>().Last(b => b.IsEffectivelyVisible && b.Text == "Delete account");
        Ui.Click(window, confirm);
        Ui.Wait(300);
        Assert.Equal(1, deleted);
    }

    [AvaloniaFact]
    public void Not_found_offers_both_ways_out()
    {
        var page = new NotFound01 { Title = "Order not found" };
        var window = Ui.Show(page);
        var clicked = new List<string>();
        page.BackClicked += (_, _) => clicked.Add("back");
        page.HomeClicked += (_, _) => clicked.Add("home");
        Press(window, page, "Go back");
        Press(window, page, "Go home");
        Assert.Contains("Order not found", Texts(page));
        Assert.Equal(new[] { "back", "home" }, clicked);
    }

    private static void Press(Window window, Control root, string text)
    {
        Ui.Click(window, root.GetVisualDescendants().OfType<Button>().First(b => b.IsEffectivelyVisible && b.Text == text));
        Ui.Settle();
    }

    private static TextBox Field(Control root, string label) =>
        root.GetVisualDescendants().OfType<FormField>().Single(f => f.Label == label).GetVisualDescendants().OfType<TextBox>().First();

    private static List<string?> Texts(Control root) =>
        root.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(t => t.Text).ToList();
}
