using ShellUI.Native.Core.Models;

namespace ShellUI.Native.Templates.Templates;

public static class Settings01Template
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "settings-01",
        DisplayName = "Settings 01",
        Description = "Settings page with a profile form, theme, notification switches and account deletion",
        Category = ComponentCategory.Block,
        FilePath = "../Blocks/Settings01.cs",
        Dependencies = new List<string> { "shell", "button", "alert-dialog", "card", "form", "input", "switch", "textarea", "theme-toggle" },
        Tags = new List<string> { "block", "page", "settings", "profile" }
    };

    public static IReadOnlyDictionary<NativePlatform, string> Contents { get; } = new Dictionary<NativePlatform, string>
    {
        [NativePlatform.MAUI] = @"using YourProjectNamespace.Components.UI;
using YourProjectNamespace.Components.UI.Variants;
using Button = YourProjectNamespace.Components.UI.Button;
using Switch = YourProjectNamespace.Components.UI.Switch;

namespace YourProjectNamespace.Components.Blocks;

// settings-01 — a settings page: a profile form with checks, the theme and notification switches,
// and deleting the account after a confirmation.
// Use it as a page's content. Fill Profile with the user's own and handle ProfileSaved,
// PreferenceChanged and DeleteConfirmed.
public partial class Settings01 : ContentView
{
    private readonly Input _name = new();
    private readonly Input _email = new() { Keyboard = Keyboard.Email };
    private readonly Textarea _about = new() { MaxLength = 160 };
    private readonly FormField _nameField;
    private readonly FormField _emailField;
    private readonly Form _form = new() { Spacing = 16 };
    private readonly Label _status = new() { FontSize = 14, VerticalOptions = LayoutOptions.Center };
    private readonly AlertDialog _confirm = new()
    {
        Title = ""Delete your account?"",
        Description = ""Your account and all its data will be deleted. This can't be undone."",
        ConfirmText = ""Delete account"",
        ConfirmVariant = ButtonVariant.Destructive
    };

    public Settings01Profile Profile
    {
        get => new(_name.Text?.Trim() ?? string.Empty, _email.Text?.Trim() ?? string.Empty, _about.Text ?? string.Empty);
        set => (_name.Text, _email.Text, _about.Text) = (value.Name, value.Email, value.About);
    }

    public Switch ProductUpdates { get; } = new() { VerticalOptions = LayoutOptions.Center };
    public Switch SecurityAlerts { get; } = new() { IsToggled = true, VerticalOptions = LayoutOptions.Center };

    public event EventHandler<Settings01Profile>? ProfileSaved;

    // The user turned a switch; read ProductUpdates and SecurityAlerts.
    public event EventHandler? PreferenceChanged;

    public event EventHandler? DeleteConfirmed;

    public Settings01()
    {
        _nameField = new FormField { Label = ""Name"", Control = _name };
        _emailField = new FormField { Label = ""Email"", Control = _email };
        var save = new Button { Text = ""Save"" };
        save.Clicked += (_, _) => Save();
        _status.Token(Label.TextColorProperty, ShellToken.MutedForeground);
        foreach (View field in new View[]
        {
            _nameField, _emailField,
            new FormField { Label = ""About"", Description = ""Up to 160 characters."", Control = _about },
            new HorizontalStackLayout { Spacing = 12, Children = { save, _status } }
        })
            _form.Fields.Add(field);
        ProductUpdates.Toggled += (_, _) => PreferenceChanged?.Invoke(this, EventArgs.Empty);
        SecurityAlerts.Toggled += (_, _) => PreferenceChanged?.Invoke(this, EventArgs.Empty);
        var delete = new Button { Text = ""Delete account"", Variant = ButtonVariant.Destructive, HorizontalOptions = LayoutOptions.Start };
        delete.Clicked += (_, _) => _confirm.Open = true;
        _confirm.Confirmed += (_, _) => DeleteConfirmed?.Invoke(this, EventArgs.Empty);

        var title = Line(""Settings"", 24, ShellToken.Foreground, bold: true);
        var page = new VerticalStackLayout
        {
            Padding = new Thickness(16, 24),
            MaximumWidthRequest = 720,
            Spacing = 24,
            Children =
            {
                new VerticalStackLayout { Spacing = 4, Children = { title, Line(""Manage your profile and preferences."", 14, ShellToken.MutedForeground) } },
                Section(""Profile"", ""How other people see you."", _form),
                Section(""Preferences"", ""Changes are applied straight away."", new VerticalStackLayout
                {
                    Spacing = 20,
                    Children =
                    {
                        Row(""Theme"", ""Switch between light and dark."", new ThemeToggle()),
                        Row(""Product updates"", ""News about new features."", ProductUpdates),
                        Row(""Security alerts"", ""Emails about sign-ins from new devices."", SecurityAlerts)
                    }
                }),
                Section(""Delete account"", ""Deletes your account and all its data. This can't be undone."", delete)
            }
        };
        Content = new Grid { Children = { new ScrollView { Content = page }, _confirm } };
        this.Token(BackgroundColorProperty, ShellToken.Background);
    }

    private void Save()
    {
        var profile = Profile;
        Check(_nameField, _name, profile.Name.Length == 0 ? ""Enter your name."" : string.Empty);
        Check(_emailField, _email, profile.Email.IndexOf('@') > 0 ? string.Empty : ""Enter a valid email address."");
        _status.Text = _form.IsValid ? ""Saved."" : string.Empty;
        if (_form.IsValid) ProfileSaved?.Invoke(this, profile);
        else (_form.FirstInvalid?.Control as Input)?.Focus();
    }

    private static void Check(FormField field, Input input, string error)
    {
        field.Error = error;
        input.HasError = error.Length > 0;
    }

    private static Card Section(string title, string description, View body)
    {
        var content = new CardContent();
        content.Content = body;
        var card = new Card();
        card.CardContent.Add(new CardHeader { Title = title, Description = description });
        card.CardContent.Add(content);
        return card;
    }

    private static Grid Row(string title, string description, View control)
    {
        var row = new Grid { ColumnSpacing = 16, ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) } };
        row.Add(new VerticalStackLayout { Spacing = 2, Children = { Line(title, 14, ShellToken.Foreground, bold: true), Line(description, 14, ShellToken.MutedForeground) } }, 0, 0);
        row.Add(control, 1, 0);
        return row;
    }

    private static Label Line(string text, double size, ShellToken token, bool bold = false)
    {
        var line = new Label { Text = text, FontSize = size, LineBreakMode = LineBreakMode.WordWrap, FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None };
        line.Token(Label.TextColorProperty, token);
        return line;
    }
}

public record Settings01Profile(string Name, string Email, string About);
",
        [NativePlatform.Avalonia] = @"using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YourProjectNamespace.Components.UI;
using YourProjectNamespace.Components.UI.Variants;
using Button = YourProjectNamespace.Components.UI.Button;

namespace YourProjectNamespace.Components.Blocks;

// settings-01 — a settings page: a profile form with checks, the theme and notification switches,
// and deleting the account after a confirmation.
// Use it as a page's content. Fill Profile with the user's own and handle ProfileSaved,
// PreferenceChanged and DeleteConfirmed.
public class Settings01 : UserControl
{
    private readonly Input _name = new();
    private readonly Input _email = new();
    private readonly Textarea _about = new() { MaxLength = 160 };
    private readonly FormField _nameField;
    private readonly FormField _emailField;
    private readonly Form _form = new() { Spacing = 16 };
    private readonly TextBlock _status = new() { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
    private readonly AlertDialog _confirm = new()
    {
        Title = ""Delete your account?"",
        Description = ""Your account and all its data will be deleted. This can't be undone."",
        ConfirmText = ""Delete account"",
        ConfirmVariant = ButtonVariant.Destructive
    };

    public Settings01Profile Profile
    {
        get => new(_name.Text?.Trim() ?? string.Empty, _email.Text?.Trim() ?? string.Empty, _about.Text ?? string.Empty);
        set => (_name.Text, _email.Text, _about.Text) = (value.Name, value.Email, value.About);
    }

    public Switch ProductUpdates { get; } = new() { VerticalAlignment = VerticalAlignment.Center };
    public Switch SecurityAlerts { get; } = new() { IsToggled = true, VerticalAlignment = VerticalAlignment.Center };

    public event EventHandler<Settings01Profile>? ProfileSaved;

    // The user turned a switch; read ProductUpdates and SecurityAlerts.
    public event EventHandler? PreferenceChanged;

    public event EventHandler? DeleteConfirmed;

    public Settings01()
    {
        _nameField = new FormField { Label = ""Name"", Control = _name };
        _emailField = new FormField { Label = ""Email"", Control = _email };
        var save = new Button { Text = ""Save"" };
        save.Clicked += (_, _) => Save();
        _status.Token(TextBlock.ForegroundProperty, ShellToken.MutedForeground);
        foreach (Control field in new Control[]
        {
            _nameField, _emailField,
            new FormField { Label = ""About"", Description = ""Up to 160 characters."", Control = _about },
            new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, Children = { save, _status } }
        })
            _form.Fields.Add(field);
        ProductUpdates.Toggled += (_, _) => PreferenceChanged?.Invoke(this, EventArgs.Empty);
        SecurityAlerts.Toggled += (_, _) => PreferenceChanged?.Invoke(this, EventArgs.Empty);
        var delete = new Button { Text = ""Delete account"", Variant = ButtonVariant.Destructive, HorizontalAlignment = HorizontalAlignment.Left };
        delete.Clicked += (_, _) => _confirm.Open = true;
        _confirm.Confirmed += (_, _) => DeleteConfirmed?.Invoke(this, EventArgs.Empty);

        var title = Line(""Settings"", 24, ShellToken.Foreground, bold: true);
        var page = new StackPanel
        {
            Margin = new Thickness(16, 24),
            MaxWidth = 720,
            Spacing = 24,
            Children =
            {
                new StackPanel { Spacing = 4, Children = { title, Line(""Manage your profile and preferences."", 14, ShellToken.MutedForeground) } },
                Section(""Profile"", ""How other people see you."", _form),
                Section(""Preferences"", ""Changes are applied straight away."", new StackPanel
                {
                    Spacing = 20,
                    Children =
                    {
                        Row(""Theme"", ""Switch between light and dark."", new ThemeToggle()),
                        Row(""Product updates"", ""News about new features."", ProductUpdates),
                        Row(""Security alerts"", ""Emails about sign-ins from new devices."", SecurityAlerts)
                    }
                }),
                Section(""Delete account"", ""Deletes your account and all its data. This can't be undone."", delete)
            }
        };
        Content = new Grid { Children = { new ScrollViewer { Content = page }, _confirm } };
        this.Token(BackgroundProperty, ShellToken.Background);
    }

    private void Save()
    {
        var profile = Profile;
        Check(_nameField, _name, profile.Name.Length == 0 ? ""Enter your name."" : string.Empty);
        Check(_emailField, _email, profile.Email.IndexOf('@') > 0 ? string.Empty : ""Enter a valid email address."");
        _status.Text = _form.IsValid ? ""Saved."" : string.Empty;
        if (_form.IsValid) ProfileSaved?.Invoke(this, profile);
        else (_form.FirstInvalid?.Control as Input)?.Focus();
    }

    private static void Check(FormField field, Input input, string error)
    {
        field.Error = error;
        input.HasError = error.Length > 0;
    }

    private static Card Section(string title, string description, Control body)
    {
        var content = new CardContent();
        content.Child = body;
        var card = new Card();
        card.Items.Add(new CardHeader { Title = title, Description = description });
        card.Items.Add(content);
        return card;
    }

    private static Grid Row(string title, string description, Control control)
    {
        var row = new Grid { ColumnSpacing = 16, ColumnDefinitions = new ColumnDefinitions(""*,Auto"") };
        row.Children.Add(new StackPanel { Spacing = 2, Children = { Line(title, 14, ShellToken.Foreground, bold: true), Line(description, 14, ShellToken.MutedForeground) } });
        row.Children.Add(control);
        Grid.SetColumn(control, 1);
        return row;
    }

    private static TextBlock Line(string text, double size, ShellToken token, bool bold = false)
    {
        var line = new TextBlock { Text = text, FontSize = size, TextWrapping = TextWrapping.Wrap, FontWeight = bold ? FontWeight.SemiBold : FontWeight.Normal };
        line.Token(TextBlock.ForegroundProperty, token);
        return line;
    }
}

public record Settings01Profile(string Name, string Email, string About);
"
    };
}
