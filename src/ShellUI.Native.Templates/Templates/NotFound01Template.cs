using ShellUI.Native.Core.Models;

namespace ShellUI.Native.Templates.Templates;

public static class NotFound01Template
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "not-found-01",
        DisplayName = "Not Found 01",
        Description = "Page for a link or an item that no longer exists",
        Category = ComponentCategory.Block,
        FilePath = "../Blocks/NotFound01.cs",
        Dependencies = new List<string> { "shell", "icon", "button", "empty-state" },
        Tags = new List<string> { "block", "page", "not-found", "404" }
    };

    public static IReadOnlyDictionary<NativePlatform, string> Contents { get; } = new Dictionary<NativePlatform, string>
    {
        [NativePlatform.MAUI] = @"using YourProjectNamespace.Components.UI;
using YourProjectNamespace.Components.UI.Variants;
using Button = YourProjectNamespace.Components.UI.Button;

namespace YourProjectNamespace.Components.Blocks;

// not-found-01 — a page for a link or an item that no longer exists, with a way back.
// Use it as a page's content, or in place of the page that could not be shown.
public partial class NotFound01 : ContentView
{
    private readonly EmptyState _state = new()
    {
        Icon = IconName.Search,
        Title = ""Page not found"",
        Description = ""The page you are looking for doesn't exist or has been moved."",
        HorizontalOptions = LayoutOptions.Center,
        VerticalOptions = LayoutOptions.Center
    };

    public string Title
    {
        get => _state.Title;
        set => _state.Title = value;
    }

    public string Description
    {
        get => _state.Description;
        set => _state.Description = value;
    }

    public event EventHandler? BackClicked;
    public event EventHandler? HomeClicked;

    public NotFound01()
    {
        var back = new Button { Text = ""Go back"", Icon = IconName.ArrowLeft, Variant = ButtonVariant.Outline };
        back.Clicked += (_, _) => BackClicked?.Invoke(this, EventArgs.Empty);
        var home = new Button { Text = ""Go home"" };
        home.Clicked += (_, _) => HomeClicked?.Invoke(this, EventArgs.Empty);
        _state.Actions.Add(back);
        _state.Actions.Add(home);
        Content = _state;
        this.Token(BackgroundColorProperty, ShellToken.Background);
    }
}
",
        [NativePlatform.Avalonia] = @"using System;
using Avalonia.Controls;
using Avalonia.Layout;
using YourProjectNamespace.Components.UI;
using YourProjectNamespace.Components.UI.Variants;
using Button = YourProjectNamespace.Components.UI.Button;

namespace YourProjectNamespace.Components.Blocks;

// not-found-01 — a page for a link or an item that no longer exists, with a way back.
// Use it as a page's content, or in place of the page that could not be shown.
public class NotFound01 : UserControl
{
    private readonly EmptyState _state = new()
    {
        Icon = IconName.Search,
        Title = ""Page not found"",
        Description = ""The page you are looking for doesn't exist or has been moved."",
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center
    };

    public string Title
    {
        get => _state.Title ?? string.Empty;
        set => _state.Title = value;
    }

    public string Description
    {
        get => _state.Description ?? string.Empty;
        set => _state.Description = value;
    }

    public event EventHandler? BackClicked;
    public event EventHandler? HomeClicked;

    public NotFound01()
    {
        var back = new Button { Text = ""Go back"", Icon = IconName.ArrowLeft, Variant = ButtonVariant.Outline };
        back.Clicked += (_, _) => BackClicked?.Invoke(this, EventArgs.Empty);
        var home = new Button { Text = ""Go home"" };
        home.Clicked += (_, _) => HomeClicked?.Invoke(this, EventArgs.Empty);
        _state.Actions.Add(back);
        _state.Actions.Add(home);
        Content = _state;
        this.Token(BackgroundProperty, ShellToken.Background);
    }
}
"
    };
}
