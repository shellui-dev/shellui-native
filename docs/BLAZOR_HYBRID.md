# Blazor MAUI Hybrid Guide

How to use [ShellUI](https://shellui.dev/) libraries in Blazor Hybrid applications.

## Understanding Hybrid Architecture

A Blazor Hybrid app has two distinct rendering contexts:

```
┌──────────────────────────────────────────────────────┐
│                  MAUI Application                    │
│  ┌────────────────────────────────────────────────┐  │
│  │              Native MAUI Layer                 │  │
│  │  • Native navigation (Shell, tabs, flyout)     │  │  ← ShellUI Native
│  │  • Native dialogs, alerts, action sheets       │  │
│  │  • Platform-specific UI outside WebView        │  │
│  │                                                │  │
│  │  ┌────────────────────────────────────────┐    │  │
│  │  │           BlazorWebView                │    │  │
│  │  │  ┌──────────────────────────────────┐  │    │  │
│  │  │  │      Blazor Components           │  │    │  │  ← ShellUI (Blazor)
│  │  │  │  • HTML/CSS/Razor rendering      │  │    │  │
│  │  │  │  • Tailwind CSS styling          │  │    │  │
│  │  │  │  • Web-based UI inside WebView   │  │    │  │
│  │  │  └──────────────────────────────────┘  │    │  │
│  │  └────────────────────────────────────────┘    │  │
│  └────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────┘
```

## Which Library to Use?

### Use [ShellUI (Blazor)](https://shellui.dev/) When:
- Building UI inside the `BlazorWebView`
- Working with Razor components
- Need Tailwind CSS styling
- Building the main content of your hybrid app

### Use ShellUI Native When:
- Building native MAUI UI outside the WebView
- Need native navigation (Shell, NavigationPage)
- Want truly native dialogs and alerts
- Building platform-specific features

## Installation

### Option 1: Blazor-Heavy Hybrid (Most Common)
If your app is primarily Blazor with minimal native UI:

```bash
# Just install ShellUI Blazor (https://github.com/shellui-dev/shellui)
dotnet tool install -g ShellUI.CLI
cd YourHybridApp
shellui init --yes
shellui add button input card
```

### Option 2: Both Libraries
If you need both Blazor and native components:

```bash
# Install ShellUI Blazor (for BlazorWebView content)
dotnet tool install -g ShellUI.CLI
shellui init --yes
shellui add button input card

# Install ShellUI Native (for native MAUI controls)
dotnet tool install -g ShellUI.Native.CLI --prerelease
shellui-native init --yes
shellui-native add button dialog
```

Run `shellui init` first. Both libraries have a `Button` (and many other components with the same
names), so they can't share a folder and namespace: when `shellui-native init` finds `shellui.json`,
it puts the native components in `Components/Native/`, namespace `YourApp.Components.Native`, and
leaves `Components/UI/` to ShellUI Blazor.

If ShellUI Native was set up first, run `shellui-native init --force` after `shellui init`, reinstall
your native components with `shellui-native add <names> --force`, and delete the old native `.cs`
files from `Components/UI/`. The folder is the `ComponentsPath` setting in `shellui-native.json`;
the namespace follows it.

## File Structure

With both libraries installed:

```
YourHybridApp/
├── Components/
│   ├── UI/                      # ShellUI Blazor (YourApp.Components.UI)
│   │   ├── Button.razor
│   │   └── ...
│   ├── Native/                  # ShellUI Native (YourApp.Components.Native)
│   │   ├── Button.cs
│   │   ├── Variants/
│   │   │   └── ButtonVariants.cs
│   │   └── Shell.cs
│   ├── Layout/                  # Your Blazor layout (MainLayout.razor)
│   └── Pages/                   # Your Blazor pages
│       └── Home.razor
├── wwwroot/
│   ├── app.css                  # Tailwind output
│   └── input.css                # Tailwind input
├── shellui.json                 # Blazor config
├── shellui-native.json          # Native config
└── MainPage.xaml                # Contains BlazorWebView
```

## Example: Hybrid App with Both

### MainPage.xaml (Native MAUI)
```xml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:components="clr-namespace:YourApp.Components"
             xmlns:ui="clr-namespace:YourApp.Components.Native"
             x:Class="YourApp.MainPage">
    <Grid RowDefinitions="Auto,*">
        <!-- Native header -->
        <ui:Button Grid.Row="0" Text="Native Button" />
        
        <!-- Blazor content -->
        <BlazorWebView Grid.Row="1" HostPage="wwwroot/index.html">
            <BlazorWebView.RootComponents>
                <RootComponent Selector="#app" ComponentType="{x:Type components:Routes}" />
            </BlazorWebView.RootComponents>
        </BlazorWebView>
    </Grid>
</ContentPage>
```

### Home.razor (Blazor inside WebView)
```razor
@using YourApp.Components.UI

<div class="p-4">
    <!-- This uses ShellUI Blazor components -->
    <Button>Blazor Button</Button>
    
    <Card>
        <CardHeader>
            <CardTitle>Welcome</CardTitle>
        </CardHeader>
        <CardContent>
            <Input Placeholder="Enter text" />
        </CardContent>
    </Card>
</div>
```

## One Theme for Both Halves

`ShellTheme` (native) and the `dark` class on `<html>` (Blazor) don't know about each other, so a
theme toggle on one side leaves the other behind. This component keeps them together, whichever side
changes. It needs no change to either library.

`Components/HybridThemeSync.razor`:

```razor
@using YourApp.Components.Native
@implements IAsyncDisposable
@inject IJSRuntime JS

@code {
    private IJSObjectReference? _script;
    private DotNetObjectReference<HybridThemeSync>? _self;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;
        _self = DotNetObjectReference.Create(this);
        _script = await JS.InvokeAsync<IJSObjectReference>("import", "./hybridThemeSync.js");
        OnPageThemeChanged(await _script.InvokeAsync<bool>("start", _self));
        ShellTheme.ThemeChanged += OnNativeThemeChanged;
    }

    // Native changed: the page follows.
    private void OnNativeThemeChanged(object? sender, EventArgs e) =>
        _ = InvokeAsync(async () => { if (_script is not null) await _script.InvokeVoidAsync("setDark", ShellTheme.IsDarkMode); });

    // The page changed: native follows.
    [JSInvokable]
    public void OnPageThemeChanged(bool dark) => MainThread.BeginInvokeOnMainThread(() =>
    {
        if (ShellTheme.IsDarkMode != dark) ShellTheme.SetTheme(dark ? AppTheme.Dark : AppTheme.Light);
    });

    public async ValueTask DisposeAsync()
    {
        ShellTheme.ThemeChanged -= OnNativeThemeChanged;
        try
        {
            if (_script is not null)
            {
                await _script.InvokeVoidAsync("stop");
                await _script.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The web view closed first.
        }
        _self?.Dispose();
    }
}
```

`wwwroot/hybridThemeSync.js`:

```js
const root = document.documentElement;
let observer;

// Returns the theme the page starts with: its own toggle remembers the last choice.
export function start(dotnet) {
    let last = root.classList.contains("dark");
    observer = new MutationObserver(() => {
        const now = root.classList.contains("dark");
        if (now === last) return;
        last = now;
        dotnet.invokeMethodAsync("OnPageThemeChanged", now);
    });
    observer.observe(root, { attributes: true, attributeFilter: ["class"] });
    return last;
}

export function setDark(dark) {
    root.classList.toggle("dark", dark);
    localStorage.setItem("theme", dark ? "dark" : "light");
}

export function stop() {
    observer?.disconnect();
}
```

Put it once in `Components/Layout/MainLayout.razor`:

```razor
<HybridThemeSync />
```

The app opens with the theme the page remembers (`localStorage`, set by ShellUI's `ThemeToggle`);
`ShellTheme` doesn't store one itself. Change `YourApp` to your namespace, and
`Components.Native` if your native components are in another folder.

### Your own colors

Colors from your Blazor theme (tweakcn, or your own values in `input.css`) have to be set on the
native side too. The token names match: `--primary-foreground` is `ShellToken.PrimaryForeground`,
`--chart-1` is `ShellToken.Chart1`. Values from `:root` go in `Light`, those from `.dark` in `Dark`:

```csharp
// App.xaml.cs, before the first page loads
ShellTheme.Light[ShellToken.Primary] = Color.FromArgb("#2563EB");            // :root   --primary
ShellTheme.Light[ShellToken.PrimaryForeground] = Color.FromArgb("#FFFFFF");
ShellTheme.Dark[ShellToken.Primary] = Color.FromArgb("#3B82F6");             // .dark   --primary
ShellTheme.Dark[ShellToken.PrimaryForeground] = Color.FromArgb("#0B1220");
ShellTheme.Radius = 10;                                                     // :root   --radius: 0.625rem
ShellTheme.Apply();
```

MAUI has no parser for `oklch(...)`. To get the hex value, run this in the browser's console:

```js
const c = document.createElement("canvas").getContext("2d", { willReadFrequently: true });
const hex = (color) => {
    c.fillStyle = color;
    c.fillRect(0, 0, 1, 1);
    return "#" + [...c.getImageData(0, 0, 1, 1).data].slice(0, 3).map(v => v.toString(16).padStart(2, "0")).join("");
};
hex("oklch(0.546 0.245 262.881)");   // "#155dfc"
```

## Recommendations

1. **Start with Blazor** - Most hybrid apps are Blazor-heavy. Start with [ShellUI Blazor](https://shellui.dev/) only.

2. **Add Native as Needed** - Only add ShellUI Native when you need truly native controls.

3. **Keep Separate** - The two libraries have their own folders and namespaces (`Components/UI/` for Blazor, `Components/Native/` for native) and configs (`shellui.json` vs `shellui-native.json`).

4. **Consistent Design** - Both libraries share the same design tokens, so your app will look consistent even when mixing native and web components. See [One Theme for Both Halves](#one-theme-for-both-halves) to keep light and dark in step.

## Performance Notes

- **Blazor components** run inside a WebView (HTML/CSS rendering)
- **Native components** run as true platform controls (faster, no web overhead)

For maximum performance in areas outside the WebView, use ShellUI Native.
