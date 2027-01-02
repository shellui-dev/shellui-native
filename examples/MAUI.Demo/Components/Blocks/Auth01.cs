using MAUI.Demo.Components.UI;
using MAUI.Demo.Components.UI.Variants;
using Button = MAUI.Demo.Components.UI.Button;

namespace MAUI.Demo.Components.Blocks;

// auth-01 — sign in, create an account and reset a password: one centered card on a muted
// background that switches between the three forms.
// Use it as a page's content. Submitted passes the checked fields: call your server there, set
// IsBusy while it runs, and show what it says with ShowError or ShowMessage.
public partial class Auth01 : ContentView
{
    private readonly CardHeader _header = new();
    private readonly Input _name = new() { Placeholder = "Ada Lovelace" };
    private readonly Input _email = new() { Placeholder = "you@example.com", Keyboard = Keyboard.Email };
    private readonly Input _password = new() { Variant = InputVariant.Password };
    private readonly FormField _nameField;
    private readonly FormField _emailField;
    private readonly FormField _passwordField;
    private readonly Label _message = new() { FontSize = 14, IsVisible = false, LineBreakMode = LineBreakMode.WordWrap };
    private readonly Form _form = new() { Spacing = 16 };
    private readonly Button _submit = new() { HorizontalOptions = LayoutOptions.Fill };
    private readonly Button _forgot = new() { Text = "Forgot your password?", Variant = ButtonVariant.Link, HorizontalOptions = LayoutOptions.End };
    private readonly Button _switch = new() { Variant = ButtonVariant.Link, HorizontalOptions = LayoutOptions.Center };
    private Auth01Mode _mode;

    // Which of the three forms shows.
    public Auth01Mode Mode
    {
        get => _mode;
        set
        {
            _mode = value;
            _form.ClearErrors();
            _name.HasError = _email.HasError = _password.HasError = false;
            _password.Text = string.Empty;
            _message.IsVisible = false;
            Update();
        }
    }

    // Shows a spinner in the button and blocks a second press.
    public bool IsBusy
    {
        get => _submit.IsLoading;
        set => _submit.IsLoading = value;
    }

    // The fields are filled in and look right.
    public event EventHandler<Auth01Request>? Submitted;

    public Auth01()
    {
        _nameField = new FormField { Label = "Name", Control = _name };
        _emailField = new FormField { Label = "Email", Control = _email };
        _passwordField = new FormField { Label = "Password", Control = _password };
        _name.Completed += (_, _) => _email.Focus();
        _email.Completed += (_, _) => { if (Mode == Auth01Mode.ResetPassword) Submit(); else _password.Focus(); };
        _password.Completed += (_, _) => Submit();
        _submit.Clicked += (_, _) => Submit();
        _forgot.Clicked += (_, _) => Mode = Auth01Mode.ResetPassword;
        _switch.Clicked += (_, _) => Mode = Mode == Auth01Mode.SignIn ? Auth01Mode.SignUp : Auth01Mode.SignIn;
        foreach (View field in new View[] { _nameField, _emailField, _passwordField, _forgot, _message, _submit, _switch })
            _form.Fields.Add(field);

        var content = new CardContent();
        content.Content = _form;
        var card = new Card { MaximumWidthRequest = 400, VerticalOptions = LayoutOptions.Center };
        card.CardContent.Add(_header);
        card.CardContent.Add(content);
        Content = new ScrollView { Content = new Grid { Padding = new Thickness(16, 32), Children = { card } } };
        this.Token(BackgroundColorProperty, ShellToken.Muted);
        Update();
    }

    // For what the server says, such as "Wrong email or password.".
    public void ShowError(string message) => Show(message, ShellToken.Destructive);

    public void ShowMessage(string message) => Show(message, ShellToken.MutedForeground);

    private void Show(string message, ShellToken token)
    {
        _message.Text = message;
        _message.Token(Label.TextColorProperty, token);
        _message.IsVisible = true;
    }

    private void Submit()
    {
        if (IsBusy) return;
        var name = _name.Text?.Trim() ?? string.Empty;
        var email = _email.Text?.Trim() ?? string.Empty;
        var password = _password.Text ?? string.Empty;
        _message.IsVisible = false;
        Check(_nameField, _name, Mode == Auth01Mode.SignUp && name.Length == 0 ? "Enter your name." : string.Empty);
        Check(_emailField, _email, LooksLikeEmail(email) ? string.Empty : "Enter a valid email address.");
        Check(_passwordField, _password, Mode switch
        {
            Auth01Mode.SignIn when password.Length == 0 => "Enter your password.",
            Auth01Mode.SignUp when password.Length < 8 => "Use at least 8 characters.",
            _ => string.Empty
        });
        if (_form.IsValid) Submitted?.Invoke(this, new Auth01Request(Mode, name, email, password));
        else (_form.FirstInvalid?.Control as Input)?.Focus();
    }

    private static void Check(FormField field, Input input, string error)
    {
        field.Error = error;
        input.HasError = error.Length > 0;
    }

    private static bool LooksLikeEmail(string email)
    {
        var at = email.IndexOf('@');
        return at > 0 && at < email.Length - 1 && !email.Contains(' ');
    }

    private void Update()
    {
        (_header.Title, _header.Description, _submit.Text, _switch.Text) = Mode switch
        {
            Auth01Mode.SignUp => ("Create an account", "Enter your details to get started.", "Create account", "Already have an account? Sign in"),
            Auth01Mode.ResetPassword => ("Reset your password", "We will email you a link to choose a new one.", "Send the link", "Back to sign in"),
            _ => ("Welcome back", "Sign in to your account.", "Sign in", "No account yet? Sign up")
        };
        _nameField.IsVisible = Mode == Auth01Mode.SignUp;
        _passwordField.IsVisible = Mode != Auth01Mode.ResetPassword;
        _forgot.IsVisible = Mode == Auth01Mode.SignIn;
    }
}

public enum Auth01Mode { SignIn, SignUp, ResetPassword }

// Name is empty unless Mode is SignUp, and Password is empty when it is ResetPassword.
public record Auth01Request(Auth01Mode Mode, string Name, string Email, string Password);
