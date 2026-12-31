using ShellUI.Native.Core.Models;

namespace ShellUI.Native.Templates.Templates;

// Shell utility class template - provides helper methods for components
public static class ShellTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "shell",
        DisplayName = "Shell Utilities",
        Description = "Core utilities and theme tokens (light/dark palettes) for ShellUI Native components",
        Category = ComponentCategory.Utility,
        Dependencies = new List<string>(),
        FilePath = "Shell.cs",
        IsAvailable = false, // Auto-installed during init, not shown in list
        Tags = new List<string> { "utility", "core", "helper" }
    };

    public static IReadOnlyDictionary<NativePlatform, string> Contents { get; } = new Dictionary<NativePlatform, string>
    {
        [NativePlatform.MAUI] = @"namespace YourProjectNamespace.Components.UI;

// ShellUI Native core utilities. Installed by `shellui-native init`; every component depends on it.
public static class Shell
{
    // Combines multiple class names, filtering out null/empty values
    public static string Cn(params string?[] classes)
        => string.Join("" "", classes.Where(c => !string.IsNullOrWhiteSpace(c)));
}

// Design tokens mirroring ShellUI's CSS variables (--background, --primary, ...).
public enum ShellToken
{
    Background, Foreground,
    Card, CardForeground,
    Popover, PopoverForeground,
    Primary, PrimaryForeground,
    Secondary, SecondaryForeground,
    Muted, MutedForeground,
    Accent, AccentForeground,
    Destructive, DestructiveForeground,
    Success, SuccessForeground,
    Warning, WarningForeground,
    Info, InfoForeground,
    Border, Input, Ring,
    Overlay,
    Chart1, Chart2, Chart3, Chart4, Chart5
}

// Publishes the active palette as application resources (""ShellUIPrimary"" for the Color,
// ""ShellUIPrimaryBrush"" for the Brush). Components bind to them with SetDynamicResource, so
// switching theme or overriding a token repaints everything — the MAUI equivalent of swapping
// CSS variables. Your own XAML can use them too: TextColor=""{DynamicResource ShellUIMutedForeground}"".
//
// Customize before the first page loads (e.g. in App's constructor):
//   ShellTheme.Light[ShellToken.Primary] = Color.FromArgb(""#2563EB"");
//   ShellTheme.Apply();
public static class ShellTheme
{
    // Based on ShellUI's default neutral theme, softened from pure black/white for native text
    // rendering. Success/Warning/Info extend it (ShellUI has no semantic status colors).
    public static Dictionary<ShellToken, Color> Light { get; } = new()
    {
        [ShellToken.Background] = Color.FromArgb(""#FCFCFC""),
        [ShellToken.Foreground] = Color.FromArgb(""#0A0A0A""),
        [ShellToken.Card] = Color.FromArgb(""#FFFFFF""),
        [ShellToken.CardForeground] = Color.FromArgb(""#0A0A0A""),
        [ShellToken.Popover] = Color.FromArgb(""#FFFFFF""),
        [ShellToken.PopoverForeground] = Color.FromArgb(""#0A0A0A""),
        [ShellToken.Primary] = Color.FromArgb(""#171717""),
        [ShellToken.PrimaryForeground] = Color.FromArgb(""#FAFAFA""),
        [ShellToken.Secondary] = Color.FromArgb(""#F0F0F0""),
        [ShellToken.SecondaryForeground] = Color.FromArgb(""#171717""),
        [ShellToken.Muted] = Color.FromArgb(""#F5F5F5""),
        [ShellToken.MutedForeground] = Color.FromArgb(""#737373""),
        [ShellToken.Accent] = Color.FromArgb(""#F0F0F0""),
        [ShellToken.AccentForeground] = Color.FromArgb(""#171717""),
        [ShellToken.Destructive] = Color.FromArgb(""#E54B4F""),
        [ShellToken.DestructiveForeground] = Color.FromArgb(""#FFFFFF""),
        [ShellToken.Success] = Color.FromArgb(""#16A34A""),
        [ShellToken.SuccessForeground] = Color.FromArgb(""#FFFFFF""),
        [ShellToken.Warning] = Color.FromArgb(""#D97706""),
        [ShellToken.WarningForeground] = Color.FromArgb(""#FFFFFF""),
        [ShellToken.Info] = Color.FromArgb(""#2563EB""),
        [ShellToken.InfoForeground] = Color.FromArgb(""#FFFFFF""),
        [ShellToken.Border] = Color.FromArgb(""#E4E4E4""),
        [ShellToken.Input] = Color.FromArgb(""#E4E4E4""),
        [ShellToken.Ring] = Color.FromArgb(""#A3A3A3""),
        [ShellToken.Overlay] = Color.FromArgb(""#80000000""),
        [ShellToken.Chart1] = Color.FromArgb(""#FFAE04""),
        [ShellToken.Chart2] = Color.FromArgb(""#2D62EF""),
        [ShellToken.Chart3] = Color.FromArgb(""#A4A4A4""),
        [ShellToken.Chart4] = Color.FromArgb(""#E4E4E4""),
        [ShellToken.Chart5] = Color.FromArgb(""#747474""),
    };

    public static Dictionary<ShellToken, Color> Dark { get; } = new()
    {
        [ShellToken.Background] = Color.FromArgb(""#0A0A0A""),
        [ShellToken.Foreground] = Color.FromArgb(""#FAFAFA""),
        [ShellToken.Card] = Color.FromArgb(""#141414""),
        [ShellToken.CardForeground] = Color.FromArgb(""#FAFAFA""),
        [ShellToken.Popover] = Color.FromArgb(""#171717""),
        [ShellToken.PopoverForeground] = Color.FromArgb(""#FAFAFA""),
        [ShellToken.Primary] = Color.FromArgb(""#FAFAFA""),
        [ShellToken.PrimaryForeground] = Color.FromArgb(""#171717""),
        [ShellToken.Secondary] = Color.FromArgb(""#262626""),
        [ShellToken.SecondaryForeground] = Color.FromArgb(""#FAFAFA""),
        [ShellToken.Muted] = Color.FromArgb(""#262626""),
        [ShellToken.MutedForeground] = Color.FromArgb(""#A3A3A3""),
        [ShellToken.Accent] = Color.FromArgb(""#262626""),
        [ShellToken.AccentForeground] = Color.FromArgb(""#FAFAFA""),
        [ShellToken.Destructive] = Color.FromArgb(""#FF5B5B""),
        [ShellToken.DestructiveForeground] = Color.FromArgb(""#0A0A0A""),
        [ShellToken.Success] = Color.FromArgb(""#22C55E""),
        [ShellToken.SuccessForeground] = Color.FromArgb(""#0A0A0A""),
        [ShellToken.Warning] = Color.FromArgb(""#F59E0B""),
        [ShellToken.WarningForeground] = Color.FromArgb(""#0A0A0A""),
        [ShellToken.Info] = Color.FromArgb(""#3B82F6""),
        [ShellToken.InfoForeground] = Color.FromArgb(""#FFFFFF""),
        [ShellToken.Border] = Color.FromArgb(""#2A2A2A""),
        [ShellToken.Input] = Color.FromArgb(""#333333""),
        [ShellToken.Ring] = Color.FromArgb(""#737373""),
        [ShellToken.Overlay] = Color.FromArgb(""#B3000000""),
        [ShellToken.Chart1] = Color.FromArgb(""#FFAE04""),
        [ShellToken.Chart2] = Color.FromArgb(""#2671F4""),
        [ShellToken.Chart3] = Color.FromArgb(""#747474""),
        [ShellToken.Chart4] = Color.FromArgb(""#525252""),
        [ShellToken.Chart5] = Color.FromArgb(""#E4E4E4""),
    };

    // --radius: 0.5rem. Set it before the first page loads: the other radii derive from it, as
    // Tailwind's do, and 0 makes every corner square. Circles and pills stay round.
    public static float Radius { get; set; } = 8;

    public static float RadiusSm => RadiusFor(4);
    public static float RadiusMd => RadiusFor(6);
    public static float RadiusLg => RadiusFor(8);
    public static float RadiusXl => RadiusFor(12);

    // A corner that is `pixels` round at the default radius.
    public static float RadiusFor(float pixels) => Radius <= 0 ? 0 : Math.Max(0, Radius + pixels - 8);

    // Font for all text, ShellUI's and the app's own; null keeps the one the app has. Set it
    // before the first page loads, to a name registered with ConfigureFonts.
    public static string? Font { get; set; }

    // Font for code; set it before the first page loads to use your own.
    public static string MonoFont { get; set; } =
        OperatingSystem.IsWindows() ? ""Consolas"" : OperatingSystem.IsAndroid() ? ""monospace"" : ""Menlo"";

    // Opt-in: make Android's status and navigation bars follow the theme — transparent bars over
    // the edge-to-edge page, a Background-colored status strip drawn by the page layer (so
    // backdrops and panels cover it), and bar icons flipped with the theme. Set before
    // EnsureInitialized (e.g. in App's constructor).
    public static bool SyncSystemBars { get; set; }

    private static bool _initialized;
    private static int _published;

    // Raised after a palette is published. Resources cover colors and brushes; use this for
    // anything they can't reach (shadows, native-control tweaks).
    public static event EventHandler? ThemeChanged;

    public static bool IsDarkMode => Microsoft.Maui.Controls.Application.Current?.RequestedTheme == AppTheme.Dark;

    public static string ColorKey(ShellToken token) => $""ShellUI{token}"";
    public static string BrushKey(ShellToken token) => $""ShellUI{token}Brush"";

    // Current value of a token — for code that can't bind (e.g. building a Shadow).
    public static Color Get(ShellToken token) => (IsDarkMode ? Dark : Light)[token];

    public static void EnsureInitialized()
    {
        if (_initialized) return;
        var app = Microsoft.Maui.Controls.Application.Current;
        if (app is null) return;
        _initialized = true;
        ApplyFont(app);
        app.RequestedThemeChanged += (_, _) => Apply();
        // Set up each page's overlay layer as the page joins the app, before its views load, so
        // wrapping the content doesn't unload and load them again (a view that cancels its work
        // on Unloaded would lose its first load).
        app.DescendantAdded += (_, e) =>
        {
            if (e.Element is ContentPage { Content: not null } page) ShellPortal.GetLayer(page);
        };
        // A page whose content is set later gets its layer as it appears. Doing it on first use
        // instead would re-parent the page content under the user's finger (Android drops the
        // scroll position).
        // Android starts a new activity, with unthemed bars, when the app is reopened after Back.
        app.PageAppearing += (_, page) => page.Dispatcher.Dispatch(() =>
        {
            ShellPortal.GetLayer(page);
            if (SyncSystemBars) ApplySystemBars(retries: 0);
        });
        Apply();
    }

    // Re-publishes the active palette. Call after editing Light/Dark at runtime.
    public static void Apply()
    {
        var app = Microsoft.Maui.Controls.Application.Current;
        if (app is null) return;
        _published++;
        foreach (var (token, color) in IsDarkMode ? Dark : Light)
        {
            app.Resources[ColorKey(token)] = color;
            app.Resources[BrushKey(token)] = new SolidColorBrush(color);
        }
        if (SyncSystemBars) ApplySystemBars(retries: 10);
        ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    // On top of the app's own implicit styles, which keep everything but the font.
    private static void ApplyFont(Microsoft.Maui.Controls.Application app)
    {
        if (string.IsNullOrEmpty(Font)) return;
        foreach (var (type, property) in new[]
                 {
                     (typeof(Label), Label.FontFamilyProperty), (typeof(Entry), Entry.FontFamilyProperty),
                     (typeof(Editor), Editor.FontFamilyProperty)
                 })
        {
            var style = new Style(type) { Setters = { new Setter { Property = property, Value = Font } } };
            if (app.Resources.TryGetValue(type.FullName!, out var own) && own is Style basedOn) style.BasedOn = basedOn;
            app.Resources.Remove(type.FullName!);
            app.Resources.Add(style);
        }
    }

    private static void ApplySystemBars(int retries)
    {
#if ANDROID
        var window = Platform.CurrentActivity?.Window;
        if (window is null)
        {
            // No activity yet (theme applied from App's constructor): try again shortly.
            if (retries > 0)
                Microsoft.Maui.Controls.Application.Current?.Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(200), () => ApplySystemBars(retries - 1));
            return;
        }
#pragma warning disable CA1422 // Android 15+ draws edge-to-edge and ignores these; older versions need them.
        window.SetStatusBarColor(Android.Graphics.Color.Transparent);
        window.SetNavigationBarColor(Android.Graphics.Color.Transparent);
#pragma warning restore CA1422
        if (AndroidX.Core.View.WindowCompat.GetInsetsController(window, window.DecorView) is { } insets)
        {
            insets.AppearanceLightStatusBars = !IsDarkMode;
            insets.AppearanceLightNavigationBars = !IsDarkMode;
        }
#endif
    }

    public static void SetTheme(AppTheme theme)
    {
        if (Microsoft.Maui.Controls.Application.Current is not { } app) return;
        EnsureInitialized();
        var published = _published;
        app.UserAppTheme = theme;
        // Changing the theme publishes the palette through RequestedThemeChanged; do it here only
        // when nothing changed, so ThemeChanged is raised once either way.
        if (_published == published) Apply();
    }

    public static void ToggleTheme() => SetTheme(IsDarkMode ? AppTheme.Light : AppTheme.Dark);
}

public static class ShellThemeExtensions
{
    // Binds a Color or Brush property to a theme token. Returns the element for chaining.
    // Clears any local value first: a value set in code outranks a dynamic resource.
    public static T Token<T>(this T element, BindableProperty property, ShellToken token) where T : Element
    {
        ShellTheme.EnsureInitialized();
        var key = property.ReturnType == typeof(Brush) ? ShellTheme.BrushKey(token) : ShellTheme.ColorKey(token);
        element.ClearValue(property);
        element.SetDynamicResource(property, key);
        return element;
    }
}

// Native-control helpers. Form components wrap platform controls (Entry, Editor, DatePicker, ...)
// in a ShellUI Border; the platform control must not draw a second frame inside it.
public static class ShellPlatform
{
    public static void StripNativeChrome(View view, bool keepPadding = false)
    {
        view.HandlerChanged += (_, _) => Strip(view, keepPadding);
        Strip(view, keepPadding);
    }

    /* Android wraps a view (InputTransparent, Shadow, Clip) after its handler has applied the
       view's translation, scale and rotation to the view itself. Later changes move only the
       wrapper, so the inner view keeps the first values: an icon stuck at half size, an indicator
       offset by where it first was. Call once for a view that is moved, scaled or turned. */
    public static void KeepTransformsOnWrapper(View view)
    {
#if ANDROID
        view.HandlerChanged += (_, _) =>
        {
            if (view.Handler is not { ContainerView: not null, PlatformView: Android.Views.View inner } handler) return;
            inner.TranslationX = inner.TranslationY = 0;
            inner.ScaleX = inner.ScaleY = 1;
            inner.Rotation = inner.RotationX = inner.RotationY = 0;
            foreach (var property in Transforms) handler.UpdateValue(property);
        };
#endif
    }

#if ANDROID
    private static readonly string[] Transforms =
    [
        nameof(IView.TranslationX), nameof(IView.TranslationY), nameof(IView.Scale), nameof(IView.ScaleX), nameof(IView.ScaleY),
        nameof(IView.Rotation), nameof(IView.RotationX), nameof(IView.RotationY), nameof(IView.AnchorX), nameof(IView.AnchorY)
    ];
#endif

    private static void Strip(View view, bool keepPadding)
    {
#if WINDOWS
        if (view.Handler?.PlatformView is not Microsoft.UI.Xaml.Controls.Control control) return;
        // WinUI templates paint borders/backgrounds from theme resources per visual state
        // (focused, hover, ...), so local Background/BorderBrush alone is not enough. The
        // control's own dictionary can be shared/read-only, so it gets a fresh one. Cosmetic
        // only: never let a styling failure take the app down.
        try
        {
            // WinUI rejects one brush instance under several keys, so each entry gets its own.
            static Microsoft.UI.Xaml.Media.SolidColorBrush Transparent() => new(Microsoft.UI.Colors.Transparent);
            var zero = new Microsoft.UI.Xaml.Thickness(0);
            var resources = new Microsoft.UI.Xaml.ResourceDictionary();
            foreach (var prefix in new[] { ""TextControl"", ""CalendarDatePicker"", ""TimePickerButton"", ""ComboBox"" })
            {
                foreach (var state in new[] { """", ""PointerOver"", ""Pressed"", ""Focused"", ""Disabled"" })
                {
                    resources[$""{prefix}Background{state}""] = Transparent();
                    resources[$""{prefix}BorderBrush{state}""] = Transparent();
                }
            }
            resources[""TextControlBorderThemeThickness""] = zero;
            resources[""TextControlBorderThemeThicknessFocused""] = zero;
            resources[""CalendarDatePickerBorderThemeThickness""] = zero;
            resources[""TimePickerBorderThemeThickness""] = zero;
            resources[""TimePickerSpacerFill""] = Transparent();
            resources[""ComboBoxBorderThemeThickness""] = zero;
            control.Resources = resources;
            // MAUI keeps the text and placeholder colors in the dictionary that was replaced.
            view.Handler.UpdateValue(nameof(ITextStyle.TextColor));
            view.Handler.UpdateValue(nameof(IPlaceholder.PlaceholderColor));
            control.Background = Transparent();
            control.BorderBrush = Transparent();
            control.BorderThickness = zero;
            control.MinHeight = 0;
            if (!keepPadding) control.Padding = zero;
            control.UseSystemFocusVisuals = false;
            control.FocusVisualPrimaryThickness = zero;
            control.FocusVisualSecondaryThickness = zero;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($""ShellUI: could not strip native chrome: {ex.Message}"");
        }
#elif ANDROID
        // EditText (Entry, Editor, and the date/time pickers) draws a Material underline as its
        // background and adds its own padding.
        if (view.Handler?.PlatformView is Android.Widget.EditText edit)
        {
            edit.Background = null;
            if (!keepPadding) edit.SetPadding(0, 0, 0, 0);
        }
#elif IOS || MACCATALYST
        if (view.Handler?.PlatformView is UIKit.UITextField field)
        {
            field.BorderStyle = UIKit.UITextBorderStyle.None;
            field.BackgroundColor = UIKit.UIColor.Clear;
        }
        else if (view.Handler?.PlatformView is UIKit.UITextView text)
        {
            text.BackgroundColor = UIKit.UIColor.Clear;
            if (!keepPadding)
            {
                text.TextContainerInset = UIKit.UIEdgeInsets.Zero;
                text.TextContainer.LineFragmentPadding = 0;
            }
        }
#endif
    }

    // For a text field that only captures input while the component draws the text itself
    // (InputOtp): hides the platform caret and selection so nothing native shows through.
    public static void HideCaret(View view)
    {
        view.HandlerChanged += (_, _) => Hide(view);
        Hide(view);
    }

    private static void Hide(View view)
    {
#if WINDOWS
        // Opacity 0 still hit-tests in WinUI, so the field keeps taking taps and focus.
        if (view.Handler?.PlatformView is Microsoft.UI.Xaml.UIElement element) element.Opacity = 0;
#elif ANDROID
        if (view.Handler?.PlatformView is Android.Widget.EditText edit)
        {
            edit.SetCursorVisible(false);
            edit.SetHighlightColor(Android.Graphics.Color.Transparent);
            edit.LongClickable = false;
        }
#elif IOS || MACCATALYST
        if (view.Handler?.PlatformView is UIKit.UITextField field) field.TintColor = UIKit.UIColor.Clear;
#endif
    }
}

public static class ShellLayout
{
    // Runs `update` when the view's size changes; use it when the update itself changes a size or
    // margin. WinUI allows 250 layout steps in one pass, and a page that needs more crashes with a
    // LayoutCycleException. Every change made during the pass costs two (so does every Border that
    // gets its first size), so on Windows the update runs once, right after the pass.
    public static void OnResized(VisualElement view, Action update)
    {
#if WINDOWS
        var queued = false;
        view.SizeChanged += (_, _) =>
        {
            if (queued) return;
            queued = view.Dispatcher.Dispatch(() => { queued = false; update(); });
        };
#else
        view.SizeChanged += (_, _) => update();
#endif
    }
}

// Web-like focus for drawn controls. ShellUI buttons, checkboxes, tabs, ... are drawn views,
// not native controls, so by default they never take focus: the caret stays in the last text
// input, keys keep typing there, and WinUI scrolls back to that input on layout changes.
// MakeFocusable turns a control into a keyboard tab stop (Enter/Space activate it) and
// FocusPressed moves focus to the control the user pressed — which is already on screen.
// MakeFocusable also tells accessibility tools what the control is: on Windows it reports its
// role to UI Automation, so Narrator and UI tests can find and press it.
// What a pressable control is, for accessibility tools.
public enum ShellRole { Button, Link, CheckBox, Switch, ToggleButton, RadioButton, Tab, ComboBox, MenuItem, ListItem, TreeItem }

public static class ShellFocus
{
    private static WeakReference<VisualElement>? _active;

    // Text inputs register so non-Windows platforms can blur them on press.
    public static void Track(VisualElement input)
    {
        input.Focused += (_, _) => _active = new WeakReference<VisualElement>(input);
        input.Unfocused += (_, _) =>
        {
            if (_active != null && _active.TryGetTarget(out var current) && current == input)
                _active = null;
        };
    }

    // `when` is checked once the native view exists (e.g. skip if the content is already focusable).
    // `state` is the role's state: checked (CheckBox, Switch, ToggleButton), selected (RadioButton,
    // Tab, ListItem) or open (ComboBox, MenuItem, TreeItem).
    public static void MakeFocusable(View view, Action activate, Func<bool>? when = null,
        ShellRole role = ShellRole.Button, Func<bool>? state = null)
    {
#if WINDOWS
        ShellAutomation.Register(view, new ShellAutomationTarget(view, activate, when, role, state));
        view.HandlerChanged += (_, _) =>
        {
            if (view.Handler?.PlatformView is not Microsoft.UI.Xaml.UIElement element || element.IsTabStop) return;
            if (when != null && !when()) return;
            element.IsTabStop = view.IsEnabled;
            element.UseSystemFocusVisuals = true;
            element.KeyDown += (_, e) =>
            {
                // Not for keys typed in an input inside the control.
                if (!ReferenceEquals(e.OriginalSource, element)) return;
                if (view.IsEnabled && e.Key is Windows.System.VirtualKey.Enter or Windows.System.VirtualKey.Space)
                {
                    e.Handled = true;
                    activate();
                }
            };
        };
        // Tab skips a disabled control, as on the web.
        view.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(VisualElement.IsEnabled) && view.Handler?.PlatformView is Microsoft.UI.Xaml.UIElement element)
                element.IsTabStop = view.IsEnabled && when?.Invoke() != false;
        };
#endif
    }

    // Reports a role without adding a tab stop: for the many parts inside one control (a list's
    // options, a calendar's days). `view` has to be a ContentView or a Border.
    public static void SetRole(View view, ShellRole role, Action activate, Func<bool>? state = null)
    {
#if WINDOWS
        ShellAutomation.Register(view, new ShellAutomationTarget(view, activate, null, role, state));
#endif
    }

    public static void FocusPressed(View pressed)
    {
#if WINDOWS
        // Unfocus() on Windows hands focus to the next text input and scrolls to it, so only
        // move focus onto a control that can take it.
        if (pressed.Handler?.PlatformView is Microsoft.UI.Xaml.UIElement { IsTabStop: true } element)
            element.Focus(Microsoft.UI.Xaml.FocusState.Pointer);
#else
        BlurActiveInput();
#endif
    }

    public static void BlurActiveInput()
    {
        if (_active != null && _active.TryGetTarget(out var input) && input.IsFocused)
            input.Unfocus();
        _active = null;
    }
}

#if WINDOWS
internal sealed record ShellAutomationTarget(View View, Action Activate, Func<bool>? When, ShellRole Role, Func<bool>? State);

// UI Automation for drawn controls on Windows. A ContentView or Border is a plain panel there,
// which UI Automation reports as a group (or as its text) with nothing to press. Views registered
// through MakeFocusable get a panel whose automation peer reports their role and patterns; every
// other view keeps MAUI's own panel.
internal static class ShellAutomation
{
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<View, ShellAutomationTarget> Targets = new();
    private static bool _installed;

    public static void Register(View view, ShellAutomationTarget target)
    {
        Targets.AddOrUpdate(view, target);
        if (_installed) return;
        _installed = true;
        // Chained, so a factory the app set itself still runs for its views.
        var content = Microsoft.Maui.Handlers.ContentViewHandler.PlatformViewFactory;
        Microsoft.Maui.Handlers.ContentViewHandler.PlatformViewFactory = h =>
            Create(h.VirtualView, hitTestVisible: true) ?? content?.Invoke(h)!;
        var border = Microsoft.Maui.Handlers.BorderHandler.PlatformViewFactory;
        Microsoft.Maui.Handlers.BorderHandler.PlatformViewFactory = h =>
            Create(h.VirtualView, hitTestVisible: false) ?? border?.Invoke(h)!;
    }

    // The panel MAUI's ContentView and Border handlers create, with the peer added.
    private static Microsoft.Maui.Platform.ContentPanel? Create(object? virtualView, bool hitTestVisible)
    {
        if (virtualView is not View view || !Targets.TryGetValue(view, out var target)) return null;
        var panel = new ShellAutomationPanel(target) { CrossPlatformLayout = (ICrossPlatformLayout)view };
        if (hitTestVisible) panel.IsHitTestVisible = true;
        return panel;
    }
}

internal sealed class ShellAutomationPanel(ShellAutomationTarget target) : Microsoft.Maui.Platform.ContentPanel
{
    protected override Microsoft.UI.Xaml.Automation.Peers.AutomationPeer OnCreateAutomationPeer() =>
        target.When?.Invoke() == false ? base.OnCreateAutomationPeer() : new ShellAutomationPeer(this, target);
}

internal sealed class ShellAutomationPeer(ShellAutomationPanel owner, ShellAutomationTarget target)
    : Microsoft.UI.Xaml.Automation.Peers.FrameworkElementAutomationPeer(owner),
      Microsoft.UI.Xaml.Automation.Provider.IInvokeProvider,
      Microsoft.UI.Xaml.Automation.Provider.IToggleProvider,
      Microsoft.UI.Xaml.Automation.Provider.ISelectionItemProvider,
      Microsoft.UI.Xaml.Automation.Provider.IExpandCollapseProvider
{
    private bool State => target.State?.Invoke() ?? false;

    protected override Microsoft.UI.Xaml.Automation.Peers.AutomationControlType GetAutomationControlTypeCore() => target.Role switch
    {
        ShellRole.Link => Microsoft.UI.Xaml.Automation.Peers.AutomationControlType.Hyperlink,
        ShellRole.CheckBox => Microsoft.UI.Xaml.Automation.Peers.AutomationControlType.CheckBox,
        ShellRole.RadioButton => Microsoft.UI.Xaml.Automation.Peers.AutomationControlType.RadioButton,
        ShellRole.Tab => Microsoft.UI.Xaml.Automation.Peers.AutomationControlType.TabItem,
        ShellRole.ComboBox => Microsoft.UI.Xaml.Automation.Peers.AutomationControlType.ComboBox,
        ShellRole.MenuItem => Microsoft.UI.Xaml.Automation.Peers.AutomationControlType.MenuItem,
        ShellRole.ListItem => Microsoft.UI.Xaml.Automation.Peers.AutomationControlType.ListItem,
        ShellRole.TreeItem => Microsoft.UI.Xaml.Automation.Peers.AutomationControlType.TreeItem,
        _ => Microsoft.UI.Xaml.Automation.Peers.AutomationControlType.Button // Button, Switch, ToggleButton
    };

    protected override string GetClassNameCore() => target.View.GetType().Name;

    // The semantic description when one is set, else the descriptions and text inside.
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();
        if (!string.IsNullOrEmpty(name)) return name;
        var texts = new List<string>();
        CollectText(owner, texts);
        return string.Join("" "", texts);
    }

    // Stops at nested controls (a tree item's children): their text is their own name.
    private static void CollectText(Microsoft.UI.Xaml.DependencyObject element, List<string> texts)
    {
        for (var i = 0; i < Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(element); i++)
        {
            var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(element, i);
            if (child is ShellAutomationPanel or Microsoft.UI.Xaml.Controls.Control { IsTabStop: true } or Microsoft.UI.Xaml.UIElement { Visibility: Microsoft.UI.Xaml.Visibility.Collapsed }) continue;
            // A part with its own description (an icon-only button's inner border) names the control.
            if (Microsoft.UI.Xaml.Automation.AutomationProperties.GetName(child) is { Length: > 0 } described) { texts.Add(described); continue; }
            if (child is Microsoft.UI.Xaml.Controls.TextBlock { Text.Length: > 0 } text) texts.Add(text.Text);
            CollectText(child, texts);
        }
    }

    // The icon and label inside are part of this element, not read separately; nested controls
    // (a tree item's children, a button inside) stay reachable.
    protected override IList<Microsoft.UI.Xaml.Automation.Peers.AutomationPeer>? GetChildrenCore()
    {
        var peers = new List<Microsoft.UI.Xaml.Automation.Peers.AutomationPeer>();
        CollectControls(owner, peers);
        return peers.Count > 0 ? peers : null;
    }

    private static void CollectControls(Microsoft.UI.Xaml.DependencyObject element, List<Microsoft.UI.Xaml.Automation.Peers.AutomationPeer> peers)
    {
        for (var i = 0; i < Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(element); i++)
        {
            var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(element, i);
            if (child is Microsoft.UI.Xaml.UIElement { Visibility: Microsoft.UI.Xaml.Visibility.Collapsed }) continue;
            if (child is ShellAutomationPanel or Microsoft.UI.Xaml.Controls.Control { IsTabStop: true }
                && Microsoft.UI.Xaml.Automation.Peers.FrameworkElementAutomationPeer.CreatePeerForElement((Microsoft.UI.Xaml.UIElement)child) is { } peer)
                peers.Add(peer);
            else
                CollectControls(child, peers);
        }
    }

    protected override bool IsEnabledCore() => target.View.IsEnabled;
    protected override bool IsKeyboardFocusableCore() => owner.IsTabStop;
    protected override bool IsControlElementCore() => true;
    protected override bool IsContentElementCore() => true;

    protected override object GetPatternCore(Microsoft.UI.Xaml.Automation.Peers.PatternInterface pattern) => (pattern, target.Role) switch
    {
        (Microsoft.UI.Xaml.Automation.Peers.PatternInterface.Invoke, ShellRole.Button or ShellRole.Link or ShellRole.MenuItem or ShellRole.ListItem or ShellRole.TreeItem) => this,
        (Microsoft.UI.Xaml.Automation.Peers.PatternInterface.Toggle, ShellRole.CheckBox or ShellRole.Switch or ShellRole.ToggleButton) => this,
        (Microsoft.UI.Xaml.Automation.Peers.PatternInterface.SelectionItem, ShellRole.RadioButton or ShellRole.Tab) => this,
        (Microsoft.UI.Xaml.Automation.Peers.PatternInterface.SelectionItem, ShellRole.ListItem) when target.State != null => this,
        (Microsoft.UI.Xaml.Automation.Peers.PatternInterface.ExpandCollapse, ShellRole.ComboBox or ShellRole.MenuItem or ShellRole.TreeItem) when target.State != null => this,
        _ => base.GetPatternCore(pattern)
    };

    private void Activate()
    {
        if (!target.View.IsEnabled) throw new InvalidOperationException(""The control is disabled."");
        target.Activate();
    }

    public void Invoke() => Activate();

    public Microsoft.UI.Xaml.Automation.ToggleState ToggleState =>
        State ? Microsoft.UI.Xaml.Automation.ToggleState.On : Microsoft.UI.Xaml.Automation.ToggleState.Off;
    public void Toggle() => Activate();

    public bool IsSelected => State;
    public Microsoft.UI.Xaml.Automation.Provider.IRawElementProviderSimple? SelectionContainer => null;
    public void Select() { if (!State) Activate(); }
    public void AddToSelection() => Select();
    public void RemoveFromSelection() { }

    public Microsoft.UI.Xaml.Automation.ExpandCollapseState ExpandCollapseState =>
        State ? Microsoft.UI.Xaml.Automation.ExpandCollapseState.Expanded : Microsoft.UI.Xaml.Automation.ExpandCollapseState.Collapsed;
    public void Expand() { if (!State) Activate(); }
    public void Collapse() { if (State) Activate(); }
}
#endif

// Page-level layer for anything that must draw above the page: modal overlays, floating panels,
// tooltips, toasts — the MAUI take on a React portal. Set up as the page appears: the page content
// is wrapped in a Grid, once, and the layer is that Grid's last child. The layer itself never
// takes input; only what is placed in it does.
public static class ShellPortal
{
    private static readonly BindableProperty LayerProperty =
        BindableProperty.CreateAttached(""ShellPortalLayer"", typeof(Grid), typeof(ShellPortal), null);

    // Logical owner of a view that was moved into the layer (e.g. DialogContent -> its Dialog).
    // FindParentOfType follows it, so portalled content still finds its component.
    public static readonly BindableProperty OwnerProperty =
        BindableProperty.CreateAttached(""Owner"", typeof(Element), typeof(ShellPortal), null);

    public static Element? GetOwner(BindableObject view) => (Element?)view.GetValue(OwnerProperty);

    // Parent in the logical sense: the portal owner when there is one, else the visual parent.
    public static Element? LogicalParent(Element element) => GetOwner(element) ?? element.Parent;

    public static Grid? GetLayer(Element? element)
    {
        var page = FindPage(element);
        if (page is null) return null;
        if (page.GetValue(LayerProperty) is Grid existing) return existing;

        // Always wrapped, even a Grid root: the wrapper spans the window while the content keeps
        // its own safe-area insets, so the layer can reach under the system bars.
        var content = page.Content;
        var scroll = content as ScrollView;
        var (scrollX, scrollY) = (scroll?.ScrollX ?? 0, scroll?.ScrollY ?? 0);
        var root = new Grid { SafeAreaEdges = SafeAreaEdges.None };
        page.Content = root;
        if (content != null) root.Children.Add(content);
        // Re-parenting must not lose the scroll position if this runs after the page appeared.
        if (scroll != null && (scrollX > 0 || scrollY > 0))
            scroll.Dispatcher.Dispatch(() => _ = scroll.ScrollToAsync(scrollX, scrollY, false));

        // The layer covers the whole window (backdrops dim under the system bars); content placed
        // in it uses GetSafeInsets to stay clear of them.
        var layer = new Grid
        {
            ZIndex = 10000,
            InputTransparent = true,
            CascadeInputTransparent = false,
            SafeAreaEdges = SafeAreaEdges.None
        };
        root.Children.Add(layer);
        page.SetValue(LayerProperty, layer);
#if ANDROID
        if (ShellTheme.SyncSystemBars) AddStatusBarScrim(layer);
#endif
        return layer;
    }

#if ANDROID
    // With SyncSystemBars the system bars are transparent and the page draws under them. This
    // strip is the status bar's background: page content scrolls beneath it, while backdrops and
    // panels (added to the layer after it) cover it.
    private static void AddStatusBarScrim(Grid layer)
    {
        var scrim = new BoxView
        {
            BackgroundColor = Colors.Transparent,
            VerticalOptions = LayoutOptions.Start,
            HeightRequest = 0,
            InputTransparent = true
        };
        scrim.Token(BoxView.ColorProperty, ShellToken.Background);
        layer.Children.Add(scrim);
        void Fit() => scrim.HeightRequest = GetSafeInsets(layer).Top;
        layer.SizeChanged += (_, _) => Fit();
        layer.Loaded += (_, _) => Fit();
        Fit();
    }
#endif

    private static ContentPage? FindPage(Element? element)
    {
        for (var e = element; e != null; e = LogicalParent(e))
            if (e is ContentPage found) return found;

        // Not in a tree (e.g. Toast.Show from a view model): use the page on screen.
        var window = Microsoft.Maui.Controls.Application.Current?.Windows.FirstOrDefault();
        var page = window?.Navigation.ModalStack.LastOrDefault() ?? window?.Page;
        while (true)
        {
            switch (page)
            {
                case Microsoft.Maui.Controls.Shell shell: page = shell.CurrentPage; continue;
                case NavigationPage nav: page = nav.CurrentPage; continue;
                case FlyoutPage flyout: page = flyout.Detail; continue;
                case TabbedPage tabs: page = tabs.CurrentPage; continue;
            }
            break;
        }
        return page as ContentPage;
    }

    // Moves `view` into the layer above the page that contains `owner`. Returns false when there
    // is no page yet (caller should fall back to showing the view in place).
    public static bool Attach(Element owner, View view)
    {
        var layer = GetLayer(owner);
        if (layer is null) return false;
        if (view.Parent == layer) return true;
        Detach(view);
        view.SetValue(OwnerProperty, owner);
        view.BindingContext = owner.BindingContext;
        layer.Children.Add(view);
        return true;
    }

    public static void Detach(View view)
    {
        // Qualified: Blazor Hybrid apps have a <App>.Components.Layout namespace, which a bare Layout resolves to.
        if (view.Parent is Microsoft.Maui.Controls.Layout layout) layout.Children.Remove(view);
        else if (view.Parent is ContentView host && host.Content == view) host.Content = null;
    }

    // Opts overlay chrome out of MAUI's automatic safe-area padding: backdrops and panels run
    // under the system bars and pad their own content with GetSafeInsets instead.
    public static void EdgeToEdge(params View[] views)
    {
        foreach (var view in views)
        {
            switch (view)
            {
                case Microsoft.Maui.Controls.Layout layout: layout.SafeAreaEdges = SafeAreaEdges.None; break;
                case ScrollView scroll: scroll.SafeAreaEdges = SafeAreaEdges.None; break;
                case Border border: border.SafeAreaEdges = SafeAreaEdges.None; break;
                case ContentView content: content.SafeAreaEdges = SafeAreaEdges.None; break;
            }
        }
    }

    // How far the system bars / notch reach into `view`, in device-independent units. Zero on
    // an edge the view doesn't touch (e.g. the top of a page below a navigation bar).
    public static Thickness GetSafeInsets(VisualElement view)
    {
#if ANDROID
        if (view.Handler?.PlatformView is Android.Views.View native &&
            AndroidX.Core.View.ViewCompat.GetRootWindowInsets(native) is { } windowInsets)
        {
            var bars = windowInsets.GetInsets(AndroidX.Core.View.WindowInsetsCompat.Type.SystemBars() |
                                              AndroidX.Core.View.WindowInsetsCompat.Type.DisplayCutout());
            var density = native.Resources?.DisplayMetrics?.Density ?? 1f;
            if (bars != null)
            {
                var at = new int[2];
                native.GetLocationInWindow(at);
                var window = native.RootView;
                double right = bars.Right, bottom = bars.Bottom;
                if (window != null && native.Width > 0 && native.Height > 0)
                {
                    right = Math.Max(0, bars.Right - (window.Width - at[0] - native.Width));
                    bottom = Math.Max(0, bars.Bottom - (window.Height - at[1] - native.Height));
                }
                return new Thickness(
                    Math.Max(0, bars.Left - at[0]) / density,
                    Math.Max(0, bars.Top - at[1]) / density,
                    right / density,
                    bottom / density);
            }
        }
#elif IOS || MACCATALYST
        if (view.Handler?.PlatformView is UIKit.UIView { Window: { } window })
        {
            var i = window.SafeAreaInsets;
            return new Thickness(i.Left, i.Top, i.Right, i.Bottom);
        }
#endif
        return new Thickness(0);
    }

    // Top-left of `view` in the layer's coordinates. Asks the platform where both really are
    // (scrolling, transforms and safe areas included); falls back to walking the tree.
    public static Point GetPosition(VisualElement view, Grid layer)
    {
#if ANDROID
        if (view.Handler?.PlatformView is Android.Views.View nativeView && layer.Handler?.PlatformView is Android.Views.View nativeLayer)
        {
            var a = new int[2];
            var l = new int[2];
            nativeView.GetLocationInWindow(a);
            nativeLayer.GetLocationInWindow(l);
            var density = nativeView.Resources?.DisplayMetrics?.Density ?? 1f;
            return new Point((a[0] - l[0]) / density, (a[1] - l[1]) / density);
        }
#elif IOS || MACCATALYST
        if (view.Handler?.PlatformView is UIKit.UIView nativeView && layer.Handler?.PlatformView is UIKit.UIView nativeLayer)
        {
            var p = nativeView.ConvertPointToView(CoreGraphics.CGPoint.Empty, nativeLayer);
            return new Point(p.X, p.Y);
        }
#elif WINDOWS
        if (view.Handler?.PlatformView is Microsoft.UI.Xaml.UIElement nativeView && layer.Handler?.PlatformView is Microsoft.UI.Xaml.UIElement nativeLayer)
        {
            var p = nativeView.TransformToVisual(nativeLayer).TransformPoint(new Windows.Foundation.Point(0, 0));
            return new Point(p.X, p.Y);
        }
#endif
        double x = 0, y = 0;
        var root = layer.Parent;
        for (Element? e = view; e is VisualElement ve && e != root; e = e.Parent)
        {
            x += ve.X + ve.TranslationX;
            y += ve.Y + ve.TranslationY;
            if (ve.Parent is ScrollView scroll)
            {
                x -= scroll.ScrollX;
                y -= scroll.ScrollY;
            }
        }
        return new Point(x - layer.X, y - layer.Y);
    }

    // Floats `panel` next to `anchor` in the page layer. Returns a handle to close it, or null
    // when there is no page to float over.
    public static ShellPopupHandle? ShowPopup(View anchor, View panel, ShellPopupOptions? options = null)
    {
        options ??= new ShellPopupOptions();
        var layer = GetLayer(anchor);
        if (layer is null) return null;

        View? catcher = null;
        var handle = new ShellPopupHandle(panel, () => catcher);
        if (options.Modal)
        {
            // Transparent full-page catcher: a click outside the panel dismisses it.
            var surface = new Grid { BackgroundColor = Colors.Transparent };
            var tap = new TapGestureRecognizer();
            tap.Tapped += (_, _) => options.OnDismiss?.Invoke();
            surface.GestureRecognizers.Add(tap);
            catcher = surface;
            layer.Children.Add(surface);
            if (options.OnDismiss != null) ShellDismiss.Push(handle, options.OnDismiss);
        }

        Detach(panel);
        panel.SetValue(OwnerProperty, options.Owner ?? anchor);
        panel.BindingContext = (options.Owner ?? anchor).BindingContext;
        panel.HorizontalOptions = LayoutOptions.Start;
        panel.VerticalOptions = LayoutOptions.Start;
        // Start inside the safe area: a panel first laid out under the status bar gets padded
        // for it, and keeps that padding after it is moved into place.
        var inset = GetSafeInsets(layer);
        panel.Margin = new Thickness(inset.Left + 8, inset.Top + 8, 0, 0);
        panel.Opacity = 0;
        panel.IsVisible = true;
        if (options.MatchAnchorWidth) panel.WidthRequest = anchor.Width;
        layer.Children.Add(panel);

        _ = PlaceAsync(anchor, panel, layer, options, handle);
        return handle;
    }

    // Platforms disagree on what an unarranged view measures to (e.g. a ScrollView's height), so
    // wait for the real layout and position from the size the panel actually got.
    private static async Task PlaceAsync(View anchor, View panel, Grid layer, ShellPopupOptions options, ShellPopupHandle handle)
    {
        for (var i = 0; i < 30 && (panel.Width <= 0 || panel.Height <= 0); i++)
            await Task.Delay(16);
        if (handle.IsClosed) return;

        var size = new Size(panel.Width, panel.Height);
        var origin = GetPosition(anchor, layer);
        var anchorSize = new Size(anchor.Width, anchor.Height);
        if (options.AnchorPoint is { } point)
        {
            // Open at a point inside the anchor (context menus): a zero-size anchor there.
            origin = new Point(origin.X + point.X, origin.Y + point.Y);
            anchorSize = Size.Zero;
        }
        const double edge = 8;
        var safe = GetSafeInsets(layer);
        var minTop = safe.Top + edge;
        var maxBottom = layer.Height - safe.Bottom - edge;

        var x = options.Align switch
        {
            ShellPopupAlign.Center => origin.X + (anchorSize.Width - size.Width) / 2,
            ShellPopupAlign.End => origin.X + anchorSize.Width - size.Width,
            _ => origin.X
        };
        var below = origin.Y + anchorSize.Height + options.Offset;
        var above = origin.Y - size.Height - options.Offset;
        var fitsBelow = below + size.Height <= maxBottom;
        var fitsAbove = above >= minTop;
        var top = options.Placement == ShellPopupPlacement.Top
            ? (fitsAbove || !fitsBelow ? above : below)
            : (fitsBelow || !fitsAbove ? below : above);
        var placedAbove = top < origin.Y;

        x = Math.Max(safe.Left + edge, Math.Min(x, layer.Width - safe.Right - size.Width - edge));
        top = Math.Max(minTop, Math.Min(top, maxBottom - size.Height));
        panel.Margin = new Thickness(x, top, 0, 0);

        // Grow from the edge nearest the anchor.
        panel.AnchorY = placedAbove ? 1 : 0;
        panel.Scale = 0.95;
        await Task.WhenAll(panel.FadeToAsync(1, 120, Easing.CubicOut), panel.ScaleToAsync(1, 120, Easing.CubicOut));
    }
}

public enum ShellPopupPlacement { Bottom, Top }
public enum ShellPopupAlign { Start, Center, End }

public sealed class ShellPopupOptions
{
    public ShellPopupPlacement Placement { get; init; } = ShellPopupPlacement.Bottom;
    public ShellPopupAlign Align { get; init; } = ShellPopupAlign.Start;
    public double Offset { get; init; } = 4;
    public bool MatchAnchorWidth { get; init; }
    // Position inside the anchor to open at instead of its edge (e.g. where the user right-clicked).
    public Point? AnchorPoint { get; init; }
    // Modal popups get a click-outside catcher (menus, selects); tooltips and hover cards don't.
    public bool Modal { get; init; } = true;
    public Action? OnDismiss { get; init; }
    // Logical owner for FindParentOfType / BindingContext; defaults to the anchor.
    public Element? Owner { get; init; }
}

public sealed class ShellPopupHandle
{
    private readonly View _panel;
    private readonly Func<View?> _catcher;
    private bool _closed;

    internal bool IsClosed => _closed;

    internal ShellPopupHandle(View panel, Func<View?> catcher)
    {
        _panel = panel;
        _catcher = catcher;
    }

    public async Task CloseAsync()
    {
        if (_closed) return;
        _closed = true;
        ShellDismiss.Remove(this);
        if (_catcher() is { } catcher) ShellPortal.Detach(catcher);
        _panel.AbortAnimation(""FadeTo"");
        _panel.AbortAnimation(""ScaleTo"");
        await Task.WhenAll(_panel.FadeToAsync(0, 90, Easing.CubicIn), _panel.ScaleToAsync(0.95, 90, Easing.CubicIn));
        ShellPortal.Detach(_panel);
    }
}

// Open overlays and popups, newest last. Escape (Windows) and the Android back button close the
// top one; with nothing open the key keeps its normal behavior.
public static class ShellDismiss
{
    private static readonly List<(object Key, Action Close)> _open = new();

    public static void Push(object key, Action close)
    {
        _open.RemoveAll(entry => ReferenceEquals(entry.Key, key));
        _open.Add((key, close));
        Hook();
    }

    public static void Remove(object key)
    {
        _open.RemoveAll(entry => ReferenceEquals(entry.Key, key));
        Sync();
    }

    // Closes the most recently opened overlay. False when nothing is open.
    public static bool DismissTop()
    {
        if (_open.Count == 0) return false;
        var top = _open[^1];
        _open.RemoveAt(_open.Count - 1);
        Sync();
        top.Close();
        return true;
    }

#if WINDOWS
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Microsoft.UI.Xaml.UIElement, object> _hooked = new();

    private static void Hook()
    {
        if (Microsoft.Maui.Controls.Application.Current is not { } app) return;
        foreach (var window in app.Windows)
        {
            if (window.Handler?.PlatformView is not Microsoft.UI.Xaml.Window { Content: { } root }) continue;
            if (_hooked.TryGetValue(root, out _)) continue;
            _hooked.Add(root, new object());
            root.PreviewKeyDown += (_, e) =>
            {
                if (e.Key == Windows.System.VirtualKey.Escape && DismissTop()) e.Handled = true;
            };
        }
    }

    private static void Sync() { }
#elif ANDROID
    // Enabled only while something is open, so back still navigates otherwise.
    private sealed class BackCallback : AndroidX.Activity.OnBackPressedCallback
    {
        public BackCallback() : base(false) { }
        public override void HandleOnBackPressed() => DismissTop();
    }

    private static BackCallback? _back;
    private static WeakReference<Android.App.Activity>? _backActivity;

    private static void Hook()
    {
        if (Platform.CurrentActivity is AndroidX.Activity.ComponentActivity activity &&
            (_back is null || _backActivity is null || !_backActivity.TryGetTarget(out var hooked) || hooked != activity))
        {
            _back?.Remove();
            _back = new BackCallback();
            _backActivity = new WeakReference<Android.App.Activity>(activity);
            activity.OnBackPressedDispatcher.AddCallback(_back);
        }
        Sync();
    }

    private static void Sync()
    {
        if (_back != null) _back.Enabled = _open.Count > 0;
    }
#else
    private static void Hook() { }
    private static void Sync() { }
#endif
}

// Floating panels with a click-outside catcher (Dropdown, Popover, Select). Only one is open at
// a time: opening another closes the previous one.
public interface IShellPopup
{
    void Close();
}

public static class ShellPopups
{
    private static WeakReference<IShellPopup>? _open;

    public static void Opened(IShellPopup popup)
    {
        if (_open != null && _open.TryGetTarget(out var previous) && !ReferenceEquals(previous, popup))
            previous.Close();
        _open = new WeakReference<IShellPopup>(popup);
    }

    public static void Closed(IShellPopup popup)
    {
        if (_open != null && _open.TryGetTarget(out var current) && ReferenceEquals(current, popup))
            _open = null;
    }

    public static Shadow PanelShadow() => new()
    {
        Brush = new SolidColorBrush(Colors.Black),
        Offset = new Point(0, 4),
        Radius = 12,
        Opacity = 0.12f
    };
}

// Shared host for trigger + floating content (Dropdown, Popover, HoverCard). The trigger renders
// in place; the content child is held back and floated in the page layer while open.
public abstract class ShellPopoverHost : Grid, IShellPopup
{
    public static readonly BindableProperty IsOpenProperty =
        BindableProperty.Create(nameof(IsOpen), typeof(bool), typeof(ShellPopoverHost), false,
            propertyChanged: (b, o, n) => ((ShellPopoverHost)b).OnOpenChanged());

    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public event EventHandler<bool>? IsOpenChanged;

    private View? _content;
    private ShellPopupHandle? _handle;

    protected ShellPopoverHost()
    {
        HorizontalOptions = LayoutOptions.Start;
    }

    protected abstract bool IsContent(Element child);

    // Click-outside catcher + single-open behavior. Hover cards turn this off.
    protected virtual bool Modal => true;
    protected virtual ShellPopupPlacement Placement => ShellPopupPlacement.Bottom;
    protected virtual ShellPopupAlign Align => ShellPopupAlign.Start;
    protected virtual Point? AnchorPoint => null;
    protected virtual double Offset => 4;

    protected View? PopupContent => _content;

    protected override void OnChildAdded(Element child)
    {
        base.OnChildAdded(child);
        if (!IsContent(child) || child is not View view) return;
        _content = view;
        view.SetValue(ShellPortal.OwnerProperty, this);
        // Hold the content out of the tree until it is opened.
        Dispatcher.Dispatch(() => { if (view.Parent == this) Children.Remove(view); });
    }

    public void SetOpen(bool value) => IsOpen = value;
    public void Toggle() => IsOpen = !IsOpen;
    public void Close() => IsOpen = false;

    private void OnOpenChanged()
    {
        IsOpenChanged?.Invoke(this, IsOpen);
        if (IsOpen)
        {
            if (_content is null) return;
            if (Modal) ShellPopups.Opened(this);
            _handle = ShellPortal.ShowPopup(this, _content, new ShellPopupOptions
            {
                Placement = Placement,
                Align = Align,
                Offset = Offset,
                AnchorPoint = AnchorPoint,
                Modal = Modal,
                Owner = this,
                OnDismiss = Close
            });
        }
        else
        {
            if (Modal) ShellPopups.Closed(this);
            var handle = _handle;
            _handle = null;
            if (handle != null) _ = handle.CloseAsync();
        }
    }
}

// Content of a modal overlay (DialogContent, DrawerContent, SheetContent): animates itself in/out.
public interface IShellOverlayContent
{
    Task AnimateAsync(bool open);
}

// Shared host for Dialog / Drawer / Sheet / AlertDialog. Children: an optional *Trigger (rendered
// in place) and the *Content, which is held back and shown in the page layer while Open — so the
// host can be declared anywhere on the page, next to the button that opens it.
public abstract class ShellOverlayHost : Grid
{
    public static readonly BindableProperty OpenProperty =
        BindableProperty.Create(nameof(Open), typeof(bool), typeof(ShellOverlayHost), false,
            propertyChanged: (b, o, n) => ((ShellOverlayHost)b).OnOpenChanged());

    public bool Open
    {
        get => (bool)GetValue(OpenProperty);
        set => SetValue(OpenProperty, value);
    }

    public event EventHandler<bool>? OpenChanged;

    private View? _content;
    private int _triggers;
    private int _version;

    protected ShellOverlayHost()
    {
        // With no trigger the host is an empty, invisible placeholder that takes no space.
        IsVisible = false;
        HorizontalOptions = LayoutOptions.Start;
    }

    protected abstract bool IsTrigger(Element child);

    protected override void OnChildAdded(Element child)
    {
        base.OnChildAdded(child);
        if (IsTrigger(child))
        {
            _triggers++;
            IsVisible = true;
            return;
        }
        if (child is not View view) return;
        _content = view;
        view.SetValue(ShellPortal.OwnerProperty, this);
        Dispatcher.Dispatch(() => { if (view.Parent == this) Children.Remove(view); });
    }

    public void SetOpen(bool value) => Open = value;

    // What Escape / the Android back button does while this overlay is on top.
    protected virtual void Dismiss() => Open = false;

    private async void OnOpenChanged()
    {
        var version = ++_version;
        if (Open) ShellDismiss.Push(this, Dismiss);
        else ShellDismiss.Remove(this);
        OpenChanged?.Invoke(this, Open);
        if (_content is null) return;
        var animated = _content as IShellOverlayContent;
        if (Open)
        {
            if (!ShellPortal.Attach(this, _content)) return;
            if (animated != null) await animated.AnimateAsync(true);
        }
        else
        {
            if (animated != null) await animated.AnimateAsync(false);
            if (version == _version) ShellPortal.Detach(_content);
        }
    }

    // Waits until a freshly shown view has been laid out (its size is needed for slide-ins).
    public static async Task WaitForLayoutAsync(VisualElement view)
    {
        for (var i = 0; i < 20 && (view.Width <= 0 || view.Height <= 0); i++)
            await Task.Delay(16);
    }
}

// Implemented by compositional triggers (DialogTrigger, CollapsibleTrigger, ...). A ShellUI
// Button inside a trigger activates it when clicked — the button handles its own tap, so the
// trigger's gesture never sees it. This is the MAUI take on shadcn's `asChild`.
public interface IShellTrigger
{
    void Activate();
}

// Marks a control that is itself a keyboard tab stop (Button), so a trigger wrapping it
// doesn't add a second one.
public interface IShellFocusable { }

public abstract class ShellTriggerView : ContentView, IShellTrigger
{
    private long _lastActivation;

    protected ShellTriggerView()
    {
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => { ShellFocus.FocusPressed(this); Activate(); };
        GestureRecognizers.Add(tap);
        // Wrapping arbitrary content (a label, a row) — the trigger is the tab stop.
        ShellFocus.MakeFocusable(this, Activate, when: () => Content is not IShellFocusable);
    }

    public void Activate()
    {
        // A tap can reach us both through a child Button and our own gesture on platforms
        // that bubble taps. Collapse the pair into one activation.
        var now = Environment.TickCount64;
        if (now - _lastActivation < 250) return;
        _lastActivation = now;
        OnActivated();
    }

    protected abstract void OnActivated();

    // Called by interactive children (Button) after they handle a click.
    public static void ActivateAncestor(Element from)
    {
        for (var p = ShellPortal.LogicalParent(from); p != null; p = ShellPortal.LogicalParent(p))
        {
            if (p is IShellTrigger trigger)
            {
                trigger.Activate();
                return;
            }
        }
    }
}
",
        [NativePlatform.Avalonia] = @"using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Metadata;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace YourProjectNamespace.Components.UI;

// ShellUI Native core utilities. Installed by `shellui-native init`; every component depends on it.
public static class Shell
{
    // Joins class names, skipping null or empty ones.
    public static string Cn(params string?[] classes)
        => string.Join("" "", classes.Where(c => !string.IsNullOrWhiteSpace(c)));
}

// Design tokens mirroring ShellUI's CSS variables (--background, --primary, ...).
public enum ShellToken
{
    Background, Foreground,
    Card, CardForeground,
    Popover, PopoverForeground,
    Primary, PrimaryForeground,
    Secondary, SecondaryForeground,
    Muted, MutedForeground,
    Accent, AccentForeground,
    Destructive, DestructiveForeground,
    Success, SuccessForeground,
    Warning, WarningForeground,
    Info, InfoForeground,
    Border, Input, Ring,
    Overlay,
    Chart1, Chart2, Chart3, Chart4, Chart5
}

/* Publishes both palettes as theme dictionaries of the application resources (""ShellUIPrimary"" is
   the Color, ""ShellUIPrimaryBrush"" the Brush). Avalonia resolves the active variant's palette, so a
   theme switch repaints without re-publishing. Your own XAML can use them too:
   Foreground=""{DynamicResource ShellUIMutedForegroundBrush}"".
   Customize before the first window opens:
     ShellTheme.Light[ShellToken.Primary] = Color.Parse(""#2563EB"");
     ShellTheme.Apply(); */
public static class ShellTheme
{
    // Based on ShellUI's default neutral theme, softened from pure black/white for native text
    // rendering. Success/Warning/Info extend it (ShellUI has no semantic status colors).
    public static Dictionary<ShellToken, Color> Light { get; } = new()
    {
        [ShellToken.Background] = Color.Parse(""#FCFCFC""),
        [ShellToken.Foreground] = Color.Parse(""#0A0A0A""),
        [ShellToken.Card] = Color.Parse(""#FFFFFF""),
        [ShellToken.CardForeground] = Color.Parse(""#0A0A0A""),
        [ShellToken.Popover] = Color.Parse(""#FFFFFF""),
        [ShellToken.PopoverForeground] = Color.Parse(""#0A0A0A""),
        [ShellToken.Primary] = Color.Parse(""#171717""),
        [ShellToken.PrimaryForeground] = Color.Parse(""#FAFAFA""),
        [ShellToken.Secondary] = Color.Parse(""#F0F0F0""),
        [ShellToken.SecondaryForeground] = Color.Parse(""#171717""),
        [ShellToken.Muted] = Color.Parse(""#F5F5F5""),
        [ShellToken.MutedForeground] = Color.Parse(""#737373""),
        [ShellToken.Accent] = Color.Parse(""#F0F0F0""),
        [ShellToken.AccentForeground] = Color.Parse(""#171717""),
        [ShellToken.Destructive] = Color.Parse(""#E54B4F""),
        [ShellToken.DestructiveForeground] = Color.Parse(""#FFFFFF""),
        [ShellToken.Success] = Color.Parse(""#16A34A""),
        [ShellToken.SuccessForeground] = Color.Parse(""#FFFFFF""),
        [ShellToken.Warning] = Color.Parse(""#D97706""),
        [ShellToken.WarningForeground] = Color.Parse(""#FFFFFF""),
        [ShellToken.Info] = Color.Parse(""#2563EB""),
        [ShellToken.InfoForeground] = Color.Parse(""#FFFFFF""),
        [ShellToken.Border] = Color.Parse(""#E4E4E4""),
        [ShellToken.Input] = Color.Parse(""#E4E4E4""),
        [ShellToken.Ring] = Color.Parse(""#A3A3A3""),
        [ShellToken.Overlay] = Color.Parse(""#80000000""),
        [ShellToken.Chart1] = Color.Parse(""#FFAE04""),
        [ShellToken.Chart2] = Color.Parse(""#2D62EF""),
        [ShellToken.Chart3] = Color.Parse(""#A4A4A4""),
        [ShellToken.Chart4] = Color.Parse(""#E4E4E4""),
        [ShellToken.Chart5] = Color.Parse(""#747474""),
    };

    public static Dictionary<ShellToken, Color> Dark { get; } = new()
    {
        [ShellToken.Background] = Color.Parse(""#0A0A0A""),
        [ShellToken.Foreground] = Color.Parse(""#FAFAFA""),
        [ShellToken.Card] = Color.Parse(""#141414""),
        [ShellToken.CardForeground] = Color.Parse(""#FAFAFA""),
        [ShellToken.Popover] = Color.Parse(""#171717""),
        [ShellToken.PopoverForeground] = Color.Parse(""#FAFAFA""),
        [ShellToken.Primary] = Color.Parse(""#FAFAFA""),
        [ShellToken.PrimaryForeground] = Color.Parse(""#171717""),
        [ShellToken.Secondary] = Color.Parse(""#262626""),
        [ShellToken.SecondaryForeground] = Color.Parse(""#FAFAFA""),
        [ShellToken.Muted] = Color.Parse(""#262626""),
        [ShellToken.MutedForeground] = Color.Parse(""#A3A3A3""),
        [ShellToken.Accent] = Color.Parse(""#262626""),
        [ShellToken.AccentForeground] = Color.Parse(""#FAFAFA""),
        [ShellToken.Destructive] = Color.Parse(""#FF5B5B""),
        [ShellToken.DestructiveForeground] = Color.Parse(""#0A0A0A""),
        [ShellToken.Success] = Color.Parse(""#22C55E""),
        [ShellToken.SuccessForeground] = Color.Parse(""#0A0A0A""),
        [ShellToken.Warning] = Color.Parse(""#F59E0B""),
        [ShellToken.WarningForeground] = Color.Parse(""#0A0A0A""),
        [ShellToken.Info] = Color.Parse(""#3B82F6""),
        [ShellToken.InfoForeground] = Color.Parse(""#FFFFFF""),
        [ShellToken.Border] = Color.Parse(""#2A2A2A""),
        [ShellToken.Input] = Color.Parse(""#333333""),
        [ShellToken.Ring] = Color.Parse(""#737373""),
        [ShellToken.Overlay] = Color.Parse(""#B3000000""),
        [ShellToken.Chart1] = Color.Parse(""#FFAE04""),
        [ShellToken.Chart2] = Color.Parse(""#2671F4""),
        [ShellToken.Chart3] = Color.Parse(""#747474""),
        [ShellToken.Chart4] = Color.Parse(""#525252""),
        [ShellToken.Chart5] = Color.Parse(""#E4E4E4""),
    };

    // --radius: 0.5rem. Set it before the first window loads: the other radii derive from it, as
    // Tailwind's do, and 0 makes every corner square. Circles and pills stay round.
    public static double Radius { get; set; } = 8;

    public static double RadiusSm => RadiusFor(4);
    public static double RadiusMd => RadiusFor(6);
    public static double RadiusLg => RadiusFor(8);
    public static double RadiusXl => RadiusFor(12);

    // A corner that is `pixels` round at the default radius.
    public static double RadiusFor(double pixels) => Radius <= 0 ? 0 : Math.Max(0, Radius + pixels - 8);

    // Font for all text, ShellUI's and the app's own; null keeps the one the app has.
    public static FontFamily? Font { get; set; }

    // Font for code; set it before the first window loads to use your own.
    public static FontFamily MonoFont { get; set; } = new(""Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace"");

    // The app the palettes were published to. A new Application (e.g. one per headless test)
    // gets them too.
    private static Avalonia.Application? _initialized;

    // Raised when a palette is published or the theme variant changes, for anything resources
    // can't reach (e.g. a BoxShadow).
    public static event EventHandler? ThemeChanged;

    public static bool IsDarkMode => Avalonia.Application.Current?.ActualThemeVariant == ThemeVariant.Dark;

    public static string ColorKey(ShellToken token) => $""ShellUI{token}"";
    public static string BrushKey(ShellToken token) => $""ShellUI{token}Brush"";

    // Current value of a token, for code that can't bind.
    public static Color Get(ShellToken token) => (IsDarkMode ? Dark : Light)[token];

    // A token at an opacity, for glows and focus rings (Tailwind's ring/35).
    public static Color Get(ShellToken token, double opacity)
    {
        var color = Get(token);
        return new Color((byte)Math.Round(color.A * opacity), color.R, color.G, color.B);
    }

    // Black at an opacity, for drop shadows (shadow-sm is black at 5%).
    public static Color Shadow(double opacity) => new((byte)Math.Round(255 * opacity), 0, 0, 0);

    public static void EnsureInitialized()
    {
        var app = Avalonia.Application.Current;
        if (app is null || ReferenceEquals(app, _initialized)) return;
        _initialized = app;
        app.ActualThemeVariantChanged += (_, _) => ThemeChanged?.Invoke(null, EventArgs.Empty);
        Apply();
    }

    // Re-publishes both palettes and the font. Call after changing them at runtime.
    public static void Apply()
    {
        var app = Avalonia.Application.Current;
        if (app is null) return;
        app.Resources.ThemeDictionaries[ThemeVariant.Light] = Build(Light);
        app.Resources.ThemeDictionaries[ThemeVariant.Dark] = Build(Dark);
        // The key Avalonia's themes read for a window's font; everything in the window inherits it.
        if (Font is not null) app.Resources[""ContentControlThemeFontFamily""] = Font;
        ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    private static ResourceDictionary Build(Dictionary<ShellToken, Color> palette)
    {
        var dictionary = new ResourceDictionary();
        foreach (var (token, color) in palette)
        {
            dictionary[ColorKey(token)] = color;
            dictionary[BrushKey(token)] = new SolidColorBrush(color);
        }
        return dictionary;
    }

    // ThemeVariant.Default follows the OS setting.
    public static void SetTheme(ThemeVariant theme)
    {
        if (Avalonia.Application.Current is not { } app) return;
        EnsureInitialized();
        app.RequestedThemeVariant = theme;
    }

    public static void ToggleTheme() => SetTheme(IsDarkMode ? ThemeVariant.Light : ThemeVariant.Dark);
}

public static class ShellThemeExtensions
{
    // One binding per control and property. A resource binding outlives ClearValue and a later
    // SetValue, and would repaint the property on the next theme change, so it is disposed instead.
    private static readonly ConditionalWeakTable<StyledElement, Dictionary<AvaloniaProperty, IDisposable>> Bindings = new();

    // Binds a Color or Brush property to a theme token, replacing any earlier token binding.
    // Returns the control for chaining.
    public static T Token<T>(this T control, AvaloniaProperty property, ShellToken token) where T : StyledElement
    {
        ShellTheme.EnsureInitialized();
        control.ClearToken(property);
        var key = typeof(IBrush).IsAssignableFrom(property.PropertyType) ? ShellTheme.BrushKey(token) : ShellTheme.ColorKey(token);
        Bindings.GetOrCreateValue(control)[property] = control.Bind(property, control.GetResourceObservable(key));
        return control;
    }

    // Removes the token binding, so a plain value (e.g. Brushes.Transparent) can be set.
    public static T ClearToken<T>(this T control, AvaloniaProperty property) where T : StyledElement
    {
        if (Bindings.TryGetValue(control, out var bindings) && bindings.Remove(property, out var binding))
            binding.Dispose();
        return control;
    }
}

// What a pressable control is, for accessibility tools.
public enum ShellRole { Button, Link, CheckBox, Switch, ToggleButton, RadioButton, Tab, ComboBox, MenuItem, ListItem, TreeItem }

// Reports a drawn control to accessibility tools (UI Automation on Windows): its role, its name
// and what can be done with it, so Narrator and UI tests can find and press it. A component
// returns one from OnCreateAutomationPeer. `state` is the role's state: checked (CheckBox,
// Switch, ToggleButton), selected (RadioButton, Tab, ListItem) or open (ComboBox, MenuItem);
// `focus` is the part that takes keyboard focus when it isn't the control itself.
public class ShellAutomationPeer(Control owner, ShellRole role, Action activate, Func<bool>? state = null, Control? focus = null)
    : ControlAutomationPeer(owner), IInvokeProvider, IToggleProvider, ISelectionItemProvider, IExpandCollapseProvider
{
    private bool State => state?.Invoke() ?? false;

    // The ShellUI control that lists this one as a child (a tree item's parent item), so moving
    // up and across the tree matches the children handed out.
    private ShellAutomationPeer? _container;

    protected override AutomationControlType GetAutomationControlTypeCore() => role switch
    {
        ShellRole.Link => AutomationControlType.Hyperlink,
        ShellRole.CheckBox => AutomationControlType.CheckBox,
        ShellRole.RadioButton => AutomationControlType.RadioButton,
        ShellRole.Tab => AutomationControlType.TabItem,
        ShellRole.ComboBox => AutomationControlType.ComboBox,
        ShellRole.MenuItem => AutomationControlType.MenuItem,
        ShellRole.ListItem => AutomationControlType.ListItem,
        ShellRole.TreeItem => AutomationControlType.TreeItem,
        _ => AutomationControlType.Button // Button, Switch, ToggleButton
    };

    protected override string GetClassNameCore() => Owner.GetType().Name;

    // AutomationProperties.Name when set, else the names and text inside.
    protected override string? GetNameCore()
    {
        var name = base.GetNameCore();
        if (!string.IsNullOrEmpty(name)) return name;
        var texts = new List<string>();
        CollectText(Owner, texts);
        return string.Join("" "", texts);
    }

    // Stops at nested controls (a tree item's children): their text is their own name.
    private static void CollectText(Visual visual, List<string> texts)
    {
        foreach (var child in visual.GetVisualChildren())
        {
            if (!child.IsVisible) continue;
            if (child is Control control && HasShellPeer(control)) continue;
            if (child is Control { } part && AutomationProperties.GetName(part) is { Length: > 0 } described) { texts.Add(described); continue; }
            if (child is TextBlock text && TextOf(text) is { Length: > 0 } content) texts.Add(content);
            CollectText(child, texts);
        }
    }

    // Text is empty when the text is made of inlines (runs with their own color).
    private static string? TextOf(TextBlock text) => text.Inlines is { Count: > 0 } inlines ? inlines.Text : text.Text;

    private static bool HasShellPeer(Control control) => ControlAutomationPeer.CreatePeerForElement(control) is ShellAutomationPeer;

    // The icon and label inside are part of this element, not read separately; nested controls
    // (a tree item's children, a button inside) stay reachable.
    protected override IReadOnlyList<AutomationPeer> GetOrCreateChildrenCore()
    {
        var peers = new List<AutomationPeer>();
        CollectControls(Owner, peers);
        return peers;
    }

    private void CollectControls(Visual visual, List<AutomationPeer> peers)
    {
        foreach (var child in visual.GetVisualChildren())
        {
            if (!child.IsVisible) continue;
            if (child is Control control && ControlAutomationPeer.CreatePeerForElement(control) is ShellAutomationPeer peer)
            {
                peer._container = this;
                peers.Add(peer);
            }
            else if (child is TemplatedControl { Focusable: true } input) peers.Add(ControlAutomationPeer.CreatePeerForElement(input));
            else CollectControls(child, peers);
        }
    }

    protected override AutomationPeer? GetParentCore() => _container ?? base.GetParentCore();

    protected override bool IsKeyboardFocusableCore() => (focus ?? Owner).Focusable;
    protected override void SetFocusCore() => (focus ?? Owner).Focus();
    protected override bool IsControlElementCore() => true;
    protected override bool IsContentElementCore() => true;

    // Only the patterns that fit the role.
    protected override object? GetProviderCore(Type providerType)
    {
        var fits = role switch
        {
            ShellRole.Button or ShellRole.Link => providerType == typeof(IInvokeProvider),
            ShellRole.CheckBox or ShellRole.Switch or ShellRole.ToggleButton => providerType == typeof(IToggleProvider),
            ShellRole.RadioButton or ShellRole.Tab => providerType == typeof(ISelectionItemProvider),
            ShellRole.ComboBox => providerType == typeof(IExpandCollapseProvider) && state != null,
            ShellRole.MenuItem or ShellRole.TreeItem => providerType == typeof(IInvokeProvider)
                || (providerType == typeof(IExpandCollapseProvider) && state != null),
            ShellRole.ListItem => providerType == typeof(IInvokeProvider)
                || (providerType == typeof(ISelectionItemProvider) && state != null),
            _ => false
        };
        return fits ? this : null;
    }

    private void Activate()
    {
        if (!Owner.IsEnabled) throw new InvalidOperationException(""The control is disabled."");
        activate();
    }

    public void Invoke() => Activate();

    public ToggleState ToggleState => State ? ToggleState.On : ToggleState.Off;
    public void Toggle() => Activate();

    public bool IsSelected => State;
    public ISelectionProvider? SelectionContainer => null;
    public void Select() { if (!State) Activate(); }
    public void AddToSelection() => Select();
    public void RemoveFromSelection() { }

    public ExpandCollapseState ExpandCollapseState => State ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed;
    public bool ShowsMenu => role == ShellRole.MenuItem;
    public void Expand() { if (!State) Activate(); }
    public void Collapse() { if (State) Activate(); }
}

// A Border that reports itself to accessibility tools: for a pressable part built inside a
// component (a reveal button, a handle), where the component itself is not the thing pressed.
public class ShellPressable : Border
{
    public ShellRole Role { get; set; } = ShellRole.Button;
    public Action? Activate { get; set; }
    public Func<bool>? State { get; set; }

    protected override AutomationPeer OnCreateAutomationPeer() => new ShellAutomationPeer(this, Role, () => Activate?.Invoke(), State);
}

/* shadcn's focus-visible ring (ring-2 ring-ring ring-offset-2): a 2px Background gap, then a 2px
   Ring band. Shown for keyboard focus only, so a click doesn't leave a ring behind. Replaces
   Fluent's focus adorner. */
public static class ShellFocus
{
    private static readonly HashSet<Border> Shown = new();

    static ShellFocus() => ShellTheme.ThemeChanged += (_, _) =>
    {
        foreach (var border in Shown) Paint(border);
    };

    public static void Ring(Control control, Border target)
    {
        control.Focusable = true;
        control.FocusAdorner = null;
        control.GotFocus += (_, e) =>
        {
            if (e.NavigationMethod is not (NavigationMethod.Tab or NavigationMethod.Directional)) return;
            Shown.Add(target);
            Paint(target);
        };
        control.LostFocus += (_, _) =>
        {
            Shown.Remove(target);
            target.BoxShadow = default;
        };
    }

    private static void Paint(Border border) => border.BoxShadow = new BoxShadows(
        new BoxShadow { Spread = 2, Color = ShellTheme.Get(ShellToken.Background) },
        new[] { new BoxShadow { Spread = 4, Color = ShellTheme.Get(ShellToken.Ring) } });
}

// Fade + transform transitions for overlays opening and closing.
public static class ShellMotion
{
    // Jumps to the values without animating (the starting point of an entrance).
    public static void Set(Visual visual, double opacity, string transform)
    {
        visual.Transitions = null;
        visual.Opacity = opacity;
        visual.RenderTransform = TransformOperations.Parse(transform);
    }

    // Animates from the current values; completes when the transition has run.
    public static Task To(Visual visual, double opacity, string transform, int milliseconds, Easing easing)
    {
        var duration = TimeSpan.FromMilliseconds(milliseconds);
        visual.Transitions = new Transitions
        {
            new DoubleTransition { Property = Visual.OpacityProperty, Duration = duration, Easing = easing },
            new TransformOperationsTransition { Property = Visual.RenderTransformProperty, Duration = duration, Easing = easing }
        };
        visual.Opacity = opacity;
        visual.RenderTransform = TransformOperations.Parse(transform);
        return Task.Delay(duration);
    }

    // Waits until a freshly shown control has a size (slide-ins start one size away).
    public static async Task WaitForLayoutAsync(Control control)
    {
        for (var i = 0; i < 20 && (control.Bounds.Width <= 0 || control.Bounds.Height <= 0); i++)
            await Task.Delay(16);
    }
}

// Open overlays and popups, newest last. Escape closes the top one; with nothing open the key
// keeps its normal behavior.
public static class ShellDismiss
{
    private static readonly List<(object Key, Action Close)> Open = new();
    private static readonly ConditionalWeakTable<TopLevel, object> Hooked = new();

    public static void Push(object key, Action close, Visual from)
    {
        Open.RemoveAll(entry => ReferenceEquals(entry.Key, key));
        Open.Add((key, close));
        if (TopLevel.GetTopLevel(from) is not { } top || Hooked.TryGetValue(top, out _)) return;
        Hooked.Add(top, new object());
        // Tunnel, so Escape reaches us before a focused control (e.g. a TextBox) handles it.
        top.AddHandler(InputElement.KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Escape && DismissTop()) e.Handled = true;
        }, RoutingStrategies.Tunnel);
    }

    public static void Remove(object key) => Open.RemoveAll(entry => ReferenceEquals(entry.Key, key));

    // Closes the most recently opened overlay. False when nothing is open.
    public static bool DismissTop()
    {
        if (Open.Count == 0) return false;
        var top = Open[^1];
        Open.RemoveAt(Open.Count - 1);
        top.Close();
        return true;
    }
}

// Floating panels that close on a click outside (Dropdown, Popover). Only one is open at a time:
// opening another closes the previous one.
public interface IShellPopup
{
    void Close();
}

public static class ShellPopups
{
    private static WeakReference<IShellPopup>? _open;

    public static void Opened(IShellPopup popup)
    {
        if (_open != null && _open.TryGetTarget(out var previous) && !ReferenceEquals(previous, popup))
            previous.Close();
        _open = new WeakReference<IShellPopup>(popup);
    }

    public static void Closed(IShellPopup popup)
    {
        if (_open != null && _open.TryGetTarget(out var current) && ReferenceEquals(current, popup))
            _open = null;
    }

    // shadow-md
    public static BoxShadows PanelShadow() => new(new BoxShadow { OffsetY = 4, Blur = 12, Color = ShellTheme.Shadow(0.12) });
}

/* Base for a component with a trigger and floating content. XAML children go to Items: the
   content part is shown in a Popup in the window's overlay layer, everything else (the trigger)
   renders in place. The Popup keeps the content in the logical tree, so it inherits the theme
   and DataContext, and its parts find the component with FindParentOfType. */
public abstract class ShellFloatingHost : Border
{
    private readonly Panel _inline = new();
    protected readonly Popup Popup = new() { ShouldUseOverlayLayer = true };

    protected Control? FloatingContent { get; private set; }

    [Content]
    public Controls Items { get; } = new();

    protected ShellFloatingHost()
    {
        _inline.Children.Add(Popup);
        Child = _inline;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Top;
        Items.CollectionChanged += OnItemsChanged;
    }

    protected abstract bool IsContent(Control child);

    // A child the host places itself (AlertDialog's body) instead of rendering it in place.
    protected virtual bool ClaimsChild(Control child) => false;

    // Rebuilt from Items on every change; Clear reports no old items, so diffing isn't worth it.
    private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        Popup.Child = null;
        FloatingContent = null;
        _inline.Children.RemoveAll(_inline.Children.Where(c => c != Popup).ToList());
        foreach (var child in Items)
        {
            if (IsContent(child)) Popup.Child = FloatingContent = child;
            else if (!ClaimsChild(child)) _inline.Children.Insert(_inline.Children.Count - 1, child);
        }
    }
}

/* A panel floating under an anchor in the window's overlay layer (Dropdown, Popover, Select,
   DatePicker, TimePicker). A click outside or Escape closes it, and only one is open at a time.
   The owner puts Popup in its tree, so the panel inherits the owner's theme and DataContext. */
public sealed class ShellAnchoredPopup : IShellPopup
{
    private bool _open;

    public Popup Popup { get; }

    public bool IsOpen => _open;

    // Space between the anchor and the panel, on whichever side the panel opens.
    public double Gap { get; set; } = 4;

    // Raised when it closes for any reason: Close(), a click outside, Escape or another menu opening.
    public event EventHandler? Closed;

    public ShellAnchoredPopup(Control anchor, Popup? popup = null)
    {
        Popup = popup ?? new Popup { ShouldUseOverlayLayer = true };
        Popup.PlacementTarget = anchor;
        Popup.Placement = PlacementMode.BottomEdgeAlignedLeft;
        Popup.IsLightDismissEnabled = true;
        // The click that dismisses (even on the trigger) does nothing else, so it can't reopen.
        Popup.OverlayDismissEventPassThrough = false;
        Popup.Closed += (_, _) =>
        {
            if (_open) Finish();
        };
    }

    public async void Open()
    {
        if (_open || Popup.Child is not Control panel || Popup.PlacementTarget is not { } anchor) return;
        _open = true;
        ShellPopups.Opened(this);
        ShellDismiss.Push(this, Close, anchor);
        panel.RenderTransformOrigin = new RelativePoint(0.5, 0, RelativeUnit.Relative);
        ShellMotion.Set(panel, 0, ""scale(0.95)"");
        Popup.VerticalOffset = Gap;
        Popup.IsOpen = true;
        // Avalonia flips a panel that doesn't fit below to above the anchor but keeps the offset's
        // sign, which pushes it onto the anchor; mirror the offset once the flip is known.
        Dispatcher.UIThread.Post(() =>
        {
            if (_open && panel.TranslatePoint(default, anchor) is { Y: < 0 }) Popup.VerticalOffset = -Gap;
        }, DispatcherPriority.Loaded);
        await ShellMotion.To(panel, 1, ""scale(1)"", 120, new CubicEaseOut());
    }

    public async void Close()
    {
        if (!_open) return;
        Finish();
        if (Popup.Child is Control panel) await ShellMotion.To(panel, 0, ""scale(0.95)"", 90, new CubicEaseIn());
        if (!_open) Popup.IsOpen = false;
    }

    private void Finish()
    {
        _open = false;
        ShellPopups.Closed(this);
        ShellDismiss.Remove(this);
        Closed?.Invoke(this, EventArgs.Empty);
    }
}

// Shared host for trigger + floating panel (Dropdown, Popover). Clicking outside closes it.
public abstract class ShellPopoverHost : ShellFloatingHost
{
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<ShellPopoverHost, bool>(nameof(IsOpen), defaultBindingMode: BindingMode.TwoWay);

    private readonly ShellAnchoredPopup _anchored;

    static ShellPopoverHost()
    {
        IsOpenProperty.Changed.AddClassHandler<ShellPopoverHost>((h, _) => h.OnOpenChanged());
    }

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public event EventHandler<bool>? IsOpenChanged;

    protected ShellPopoverHost()
    {
        _anchored = new ShellAnchoredPopup(this, Popup);
        _anchored.Closed += (_, _) => IsOpen = false;
    }

    protected virtual PlacementMode Placement => PlacementMode.BottomEdgeAlignedLeft;
    protected virtual double Offset => 4;

    public void SetOpen(bool value) => IsOpen = value;
    public void Toggle() => IsOpen = !IsOpen;
    public void Close() => IsOpen = false;

    private void OnOpenChanged()
    {
        IsOpenChanged?.Invoke(this, IsOpen);
        if (!IsOpen)
        {
            _anchored.Close();
            return;
        }
        if (FloatingContent is null) return;
        Popup.Placement = Placement;
        _anchored.Gap = Offset;
        _anchored.Open();
    }
}

// Content of a modal overlay (DialogContent, DrawerContent, SheetContent): animates itself in and out.
public interface IShellOverlayContent
{
    Task AnimateAsync(bool open);
}

/* Shared host for Dialog / Drawer / Sheet. Children: an optional *Trigger (rendered in place) and
   the *Content, which covers the window while Open, so the host can sit next to the button that
   opens it. While open, keyboard focus stays inside the content (Tab cycles through it); on close
   it returns to the control that had it, usually the trigger. */
public abstract class ShellOverlayHost : ShellFloatingHost
{
    public static readonly StyledProperty<bool> OpenProperty =
        AvaloniaProperty.Register<ShellOverlayHost, bool>(nameof(Open), defaultBindingMode: BindingMode.TwoWay);

    private TopLevel? _top;
    private IInputElement? _returnFocus;
    private int _version;

    static ShellOverlayHost()
    {
        OpenProperty.Changed.AddClassHandler<ShellOverlayHost>((h, _) => h.OnOpenChanged());
    }

    public bool Open
    {
        get => GetValue(OpenProperty);
        set => SetValue(OpenProperty, value);
    }

    public event EventHandler<bool>? OpenChanged;

    protected ShellOverlayHost()
    {
        Popup.IsLightDismissEnabled = false;
        Popup.Placement = PlacementMode.Center;
    }

    protected override bool IsContent(Control child) => child is IShellOverlayContent;

    public void SetOpen(bool value) => Open = value;

    // What Escape does while this overlay is on top.
    protected virtual void Dismiss() => Open = false;

    private async void OnOpenChanged()
    {
        var version = ++_version;
        if (Open) ShellDismiss.Push(this, Dismiss, this);
        else ShellDismiss.Remove(this);
        OpenChanged?.Invoke(this, Open);
        if (FloatingContent is not { } content) return;

        if (Open)
        {
            if (TopLevel.GetTopLevel(this) is not { } top) return;
            if (_top is null)
            {
                _top = top;
                _top.SizeChanged += OnWindowSizeChanged;
            }
            Fit(content);
            Popup.PlacementTarget = top;
            _returnFocus = top.FocusManager?.GetFocusedElement();
            Popup.IsOpen = true;
            TrapFocus(content);
            if (content is IShellOverlayContent animated) await animated.AnimateAsync(true);
        }
        else
        {
            if (_returnFocus is InputElement previous && TopLevel.GetTopLevel(previous) != null) previous.Focus();
            _returnFocus = null;
            if (content is IShellOverlayContent animated) await animated.AnimateAsync(false);
            if (version != _version) return; // reopened while closing
            Popup.IsOpen = false;
            if (_top != null) _top.SizeChanged -= OnWindowSizeChanged;
            _top = null;
        }
    }

    // Tab and Shift+Tab wrap inside the content, and focus starts on its first tab stop (the
    // content itself when it has none), so nothing behind the backdrop can be reached.
    private static void TrapFocus(Control content)
    {
        KeyboardNavigation.SetTabNavigation(content, KeyboardNavigationMode.Cycle);
        var first = content.GetVisualDescendants().OfType<InputElement>().FirstOrDefault(e =>
            e.Focusable && e.IsEffectivelyEnabled && e.IsEffectivelyVisible && KeyboardNavigation.GetIsTabStop(e));
        if (first is null)
        {
            content.Focusable = true;
            content.FocusAdorner = null;
            first = content;
        }
        first.Focus();
    }

    private void OnWindowSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (FloatingContent is { } content) Fit(content);
    }

    // The content (backdrop + panel) covers the whole window.
    private void Fit(Control content)
    {
        if (_top is null) return;
        content.Width = _top.ClientSize.Width;
        content.Height = _top.ClientSize.Height;
    }
}

// Implemented by compositional triggers (DialogTrigger, DropdownTrigger, ...).
public interface IShellTrigger
{
    void Activate();
}

// Marks a control that is itself a tab stop (Button), so a trigger wrapping it doesn't add a second one.
public interface IShellFocusable { }

/* Wraps the control that opens a component: <ui:DialogTrigger><ui:Button Text=""Open"" /></ui:DialogTrigger>.
   A ShellUI Button inside handles its own click and then activates the trigger, the Avalonia
   take on shadcn's asChild; any other content activates it through the trigger itself. */
public abstract class ShellTriggerView : Border, IShellTrigger
{
    // A ShellUI Button inside reports itself; any other content makes the trigger the button.
    protected override AutomationPeer OnCreateAutomationPeer() =>
        Child is IShellFocusable ? base.OnCreateAutomationPeer() : new ShellAutomationPeer(this, ShellRole.Button, Activate);

    static ShellTriggerView()
    {
        ChildProperty.Changed.AddClassHandler<ShellTriggerView>((t, _) => t.Focusable = t.Child is not IShellFocusable);
    }

    protected ShellTriggerView()
    {
        Background = Brushes.Transparent;
        HorizontalAlignment = HorizontalAlignment.Left;
        Cursor = new Cursor(StandardCursorType.Hand);
        ShellFocus.Ring(this, this);
    }

    public void Activate() => OnActivated();

    protected abstract void OnActivated();

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (e.InitialPressMouseButton != MouseButton.Left || !new Rect(Bounds.Size).Contains(e.GetPosition(this))) return;
        Activate();
        e.Handled = true;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key is not (Key.Enter or Key.Space)) return;
        Activate();
        e.Handled = true;
    }

    // Called by interactive children (Button) after they handle a click.
    public static void ActivateAncestor(StyledElement from)
    {
        for (var p = from.Parent; p != null; p = p.Parent)
        {
            if (p is not IShellTrigger trigger) continue;
            trigger.Activate();
            return;
        }
    }
}

// Native-control helpers: Fluent draws its own chrome inside the controls a ShellUI Border wraps.
public static class ShellPlatform
{
    // Fluent's TextBox template takes its background and border brushes from these resources in
    // every state (hover, focus, disabled); overriding them on the TextBox clears that chrome.
    private static readonly string[] TextBoxBrushes =
    {
        ""TextControlBackground"", ""TextControlBackgroundPointerOver"", ""TextControlBackgroundFocused"", ""TextControlBackgroundDisabled"",
        ""TextControlBorderBrush"", ""TextControlBorderBrushPointerOver"", ""TextControlBorderBrushFocused"", ""TextControlBorderBrushDisabled"",
    };

    // Leaves the wrapping Border as the only frame, with text, caret and placeholder in the theme tokens.
    public static void StripNativeChrome(TextBox textBox)
    {
        foreach (var key in TextBoxBrushes)
            textBox.Resources[key] = Brushes.Transparent;
        textBox.Resources[""TextControlBorderThemeThickness""] = new Thickness(0);
        textBox.Resources[""TextControlBorderThemeThicknessFocused""] = new Thickness(0);
        textBox.Resources[""TextControlThemePadding""] = new Thickness(0);
        textBox.BorderThickness = new Thickness(0);
        textBox.Padding = new Thickness(0);
        textBox.MinHeight = 0;
        textBox.Token(TextBox.ForegroundProperty, ShellToken.Foreground)
            .Token(TextBox.CaretBrushProperty, ShellToken.Foreground)
            .Token(TextBox.PlaceholderForegroundProperty, ShellToken.MutedForeground);
    }
}
"
    };
}
