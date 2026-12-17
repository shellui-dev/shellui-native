using MAUI.Demo.Components.UI;
using MAUI.Demo.Components.UI.Variants;
using Button = MAUI.Demo.Components.UI.Button;

namespace MAUI.Demo.Components.Blocks;

// not-found-01 — a page for a link or an item that no longer exists, with a way back.
// Use it as a page's content, or in place of the page that could not be shown.
public partial class NotFound01 : ContentView
{
    private readonly EmptyState _state = new()
    {
        Icon = IconName.Search,
        Title = "Page not found",
        Description = "The page you are looking for doesn't exist or has been moved.",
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
        var back = new Button { Text = "Go back", Icon = IconName.ArrowLeft, Variant = ButtonVariant.Outline };
        back.Clicked += (_, _) => BackClicked?.Invoke(this, EventArgs.Empty);
        var home = new Button { Text = "Go home" };
        home.Clicked += (_, _) => HomeClicked?.Invoke(this, EventArgs.Empty);
        _state.Actions.Add(back);
        _state.Actions.Add(home);
        Content = _state;
        this.Token(BackgroundColorProperty, ShellToken.Background);
    }
}
