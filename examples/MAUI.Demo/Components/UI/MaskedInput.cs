using System.Text;
using Microsoft.Maui.Controls.Shapes;

namespace MAUI.Demo.Components.UI;

// Text field that formats what is typed to a mask: # is a digit, a is a letter, * is either, and a
// backslash makes the next character literal. Looks like Input.
// Usage: <ui:MaskedInput Mask="+27 ## ### ####" Value="{Binding Phone}" />
public partial class MaskedInput : ContentView
{
    public static readonly BindableProperty MaskProperty =
        BindableProperty.Create(nameof(Mask), typeof(string), typeof(MaskedInput), string.Empty,
            propertyChanged: (b, o, n) => ((MaskedInput)b).OnMaskChanged());

    public static readonly BindableProperty ValueProperty =
        BindableProperty.Create(nameof(Value), typeof(string), typeof(MaskedInput), string.Empty, BindingMode.TwoWay,
            propertyChanged: (b, o, n) => ((MaskedInput)b).OnValueChanged());

    // Value holds only the characters typed into the mask, for example "821234567".
    public static readonly BindableProperty UnmaskedProperty =
        BindableProperty.Create(nameof(Unmasked), typeof(bool), typeof(MaskedInput), false,
            propertyChanged: (b, o, n) => ((MaskedInput)b).Publish());

    // The mask with _ for each character when not set.
    public static readonly BindableProperty PlaceholderProperty =
        BindableProperty.Create(nameof(Placeholder), typeof(string), typeof(MaskedInput), null,
            propertyChanged: (b, o, n) => ((MaskedInput)b).UpdatePlaceholder());

    public static readonly BindableProperty HasErrorProperty =
        BindableProperty.Create(nameof(HasError), typeof(bool), typeof(MaskedInput), false,
            propertyChanged: (b, o, n) => ((MaskedInput)b).UpdateVisualState());

    public static readonly BindableProperty IsReadOnlyProperty =
        BindableProperty.Create(nameof(IsReadOnly), typeof(bool), typeof(MaskedInput), false,
            propertyChanged: (b, o, n) => ((MaskedInput)b)._entry.IsReadOnly = (bool)n);

    public string Mask
    {
        get => (string)GetValue(MaskProperty);
        set => SetValue(MaskProperty, value);
    }

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public bool Unmasked
    {
        get => (bool)GetValue(UnmaskedProperty);
        set => SetValue(UnmaskedProperty, value);
    }

    public string? Placeholder
    {
        get => (string?)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public bool HasError
    {
        get => (bool)GetValue(HasErrorProperty);
        set => SetValue(HasErrorProperty, value);
    }

    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    // The text as shown, with the mask's own characters.
    public string FormattedText => _text;

    // True once every character of the mask is filled in.
    public bool IsComplete => _mask.IsComplete(_text);

    // User input only: setting Value from code or a binding doesn't raise it.
    public event EventHandler<string>? ValueChanged;

    private readonly Entry _entry;
    private readonly Border _border;
    private InputMask _mask = new(string.Empty);
    private string _text = string.Empty;
    private bool _writing;
    private bool _isFocused;

    public MaskedInput()
    {
        _entry = new Entry
        {
            FontSize = 14,
            BackgroundColor = Colors.Transparent,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Fill,
            ClearButtonVisibility = ClearButtonVisibility.Never,
            IsTextPredictionEnabled = false,
            IsSpellCheckEnabled = false
        };
        _entry.Token(Entry.TextColorProperty, ShellToken.Foreground);
        _entry.Token(Entry.PlaceholderColorProperty, ShellToken.MutedForeground);
        ShellPlatform.StripNativeChrome(_entry);
        ShellFocus.Track(_entry);
        _entry.TextChanged += (_, e) => OnTyped(e.NewTextValue ?? string.Empty);
        _entry.Focused += (_, _) => { _isFocused = true; UpdateVisualState(); };
        _entry.Unfocused += (_, _) => { _isFocused = false; UpdateVisualState(); };

        _border = new Border
        {
            Content = _entry,
            Padding = new Thickness(12, 0),
            HeightRequest = 40,
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = ShellTheme.RadiusMd },
            BackgroundColor = Colors.Transparent
        };
        // Tapping the padding focuses the entry too.
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => _entry.Focus();
        _border.GestureRecognizers.Add(tap);
        Content = _border;
        UpdateVisualState();
    }

    private void OnMaskChanged()
    {
        // The new mask gets what was typed, not the old mask's own characters.
        var typed = _mask.Unmask(_text);
        _mask = new InputMask(Mask);
        _entry.Keyboard = _mask.IsNumeric ? Keyboard.Numeric : Keyboard.Text;
        UpdatePlaceholder();
        Write(typed.Length > 0 ? _mask.Format(typed, raw: true) : _mask.Format(Value, raw: Unmasked));
        if (_text.Length > 0) Publish();
    }

    private void OnValueChanged()
    {
        // Keeps a separator that was typed but isn't in an unmasked Value. XAML may set Value before Mask.
        if (_writing || string.IsNullOrEmpty(Mask) || (Value ?? string.Empty) == ToValue()) return;
        Write(_mask.Format(Value, raw: Unmasked));
    }

    private string ToValue() => Unmasked ? _mask.Unmask(_text) : _text;

    private void Publish()
    {
        if (string.IsNullOrEmpty(Mask)) return;
        _writing = true;
        Value = ToValue();
        _writing = false;
    }

    private void Write(string text)
    {
        _text = text;
        _writing = true;
        _entry.Text = text;
        _writing = false;
    }

    private void OnTyped(string typed)
    {
        if (_writing || typed == _text || string.IsNullOrEmpty(Mask)) return;
        var (text, caret) = _mask.Edit(_text, typed);
        var value = ToValue();
        _text = text;
        if (typed != text) Write(text);
        // The platform moves the caret after this event, so ours goes in afterwards.
        Dispatcher.Dispatch(() => { if (_entry.Text == text) _entry.CursorPosition = caret; });
        Publish();
        if (Value != value) ValueChanged?.Invoke(this, Value);
    }

    private void UpdatePlaceholder() => _entry.Placeholder = Placeholder ?? _mask.Placeholder;

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == IsEnabledProperty.PropertyName) Opacity = IsEnabled ? 1.0 : 0.5;
    }

    private void UpdateVisualState()
    {
        _border.Token(Border.StrokeProperty, HasError ? ShellToken.Destructive : _isFocused ? ShellToken.Ring : ShellToken.Input);
        // Always set, only transparent at rest: adding a shadow on Android takes focus from the field.
        _border.Shadow = new Shadow
        {
            Brush = new SolidColorBrush(ShellTheme.Get(HasError ? ShellToken.Destructive : ShellToken.Ring)),
            Offset = new Point(0, 0),
            Radius = 6,
            Opacity = _isFocused || HasError ? 0.35f : 0f
        };
    }

    public new void Focus() => _entry.Focus();
    public new void Unfocus() => _entry.Unfocus();
}

// Fits text to a mask. A mask is digits (#), letters (a), either (*) and literal characters; a
// backslash makes the next character literal.
internal sealed class InputMask
{
    // One per character of the formatted text: a literal, or a slot for what is typed.
    private readonly record struct Token(char Literal, char? Slot);

    private readonly List<Token> _tokens = new();

    public InputMask(string? mask)
    {
        mask ??= string.Empty;
        for (var i = 0; i < mask.Length; i++)
        {
            if (mask[i] == '\\' && i + 1 < mask.Length) _tokens.Add(new Token(mask[++i], null));
            else if (mask[i] is '#' or 'a' or '*') _tokens.Add(new Token(default, mask[i]));
            else _tokens.Add(new Token(mask[i], null));
        }
    }

    public bool IsNumeric => _tokens.All(t => t.Slot is null or '#');

    // The mask with _ for each character to type.
    public string Placeholder => string.Concat(_tokens.Select(t => t.Slot is null ? t.Literal : '_'));

    public bool IsComplete(string text) => _tokens.Count > 0 && text.Length == _tokens.Count;

    // Only the characters in slots, without the mask's literals.
    public string Unmask(string text) => string.Concat(text.Take(_tokens.Count).Where((_, i) => _tokens[i].Slot is not null));

    // Text that is already without literals (`raw`) keeps a digit that equals one in the mask.
    // Literals are added when the character after them is typed, so they can be deleted again.
    public string Format(string? text, bool raw = false)
    {
        text ??= string.Empty;
        var result = new StringBuilder();
        var literals = new StringBuilder();
        var matched = raw ? -1 : 0;
        var next = 0;
        foreach (var token in _tokens)
        {
            if (token.Slot is not { } slot)
            {
                if (matched == literals.Length && next < text.Length && text[next] == token.Literal)
                {
                    matched++;
                    next++;
                }
                literals.Append(token.Literal);
                continue;
            }
            while (next < text.Length && !Accepts(slot, text[next])) next++;
            if (next == text.Length) return result.Append(literals, 0, Math.Max(matched, 0)).ToString();
            result.Append(literals).Append(text[next++]);
            literals.Clear();
            matched = raw ? -1 : 0;
        }
        return result.Append(literals).ToString();
    }

    // Formats an edit and says where the caret goes: after the character just typed, or where one was removed.
    public (string Text, int Caret) Edit(string before, string after)
    {
        var start = 0;
        while (start < before.Length && start < after.Length && before[start] == after[start]) start++;
        var tail = 0;
        while (tail < before.Length - start && tail < after.Length - start && before[^(tail + 1)] == after[^(tail + 1)]) tail++;
        var formatted = Format(after);
        var caret = tail == 0 ? formatted.Length : Format(after[..(after.Length - tail)]).Length;
        return (formatted, Math.Min(caret, formatted.Length));
    }

    private static bool Accepts(char slot, char c) => slot switch
    {
        '#' => char.IsAsciiDigit(c),
        'a' => char.IsLetter(c),
        _ => char.IsLetter(c) || char.IsAsciiDigit(c)
    };
}
