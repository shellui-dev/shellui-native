![ShellUI Native](https://raw.githubusercontent.com/shellui-dev/shellui-native/main/assets/icon.svg)

# ShellUI Native CLI

Command-line interface for ShellUI Native: shadcn-style, copy-and-own components for .NET MAUI and Avalonia, with the same design tokens as [ShellUI](https://shellui.dev/) for Blazor.

## Installation

```bash
dotnet tool install -g ShellUI.Native.CLI --prerelease
```

Requires the .NET 10 SDK.

## Commands

```bash
shellui-native init [--yes] [--force]     # Initialize project
shellui-native add <components>           # Add components
shellui-native list [--installed]         # List components
shellui-native remove <components>        # Remove components
shellui-native update [--all]             # Update components
```

## Quick Start

```bash
# Navigate to your MAUI or Avalonia project
cd YourProject

# Initialize ShellUI Native
shellui-native init --yes

# Add components
shellui-native add button input card
```

Components are written to `Components/UI/` as plain C# files you own (`Components/Native/` in a project that also uses ShellUI for Blazor). `init` detects whether the project is MAUI or Avalonia and installs that platform's version of each component.

Blocks are ready-made screens built from components, numbered like ShellUI's `dashboard-01`: `shellui-native add bottom-nav-01` writes `Components/Blocks/BottomNav01.cs` and installs the components it uses. Available: `auth-01`, `settings-01`, `not-found-01`, `bottom-nav-01` to `bottom-nav-05` (app shells with a bottom tab bar) and `edge-menu-01` (a page with a tool dock on its edge).

## More Information

- [Component reference](https://github.com/shellui-dev/shellui-native/blob/main/docs/COMPONENTS.md)
- [Release notes](https://github.com/shellui-dev/shellui-native/blob/main/docs/RELEASE_NOTES.md)
- Docs site: [native.shellui.dev](https://native.shellui.dev)

## The Shell family

| | Project | |
|---|---|---|
| ![](https://raw.githubusercontent.com/shellui-dev/shellui-native/main/assets/brand/shellui.svg) | [ShellUI](https://www.nuget.org/packages/ShellUI.CLI) | The Blazor component library this one mirrors |
| ![](https://raw.githubusercontent.com/shellui-dev/shellui-native/main/assets/brand/shellicons.svg) | [ShellIcons](https://www.nuget.org/packages/ShellIcons.Blazor) | Lucide icons for Blazor, MAUI and Avalonia |
| ![](https://raw.githubusercontent.com/shellui-dev/shellui-native/main/assets/brand/shelldocs.svg) | [ShellDocs](https://www.nuget.org/packages/ShellDocs.CLI) | The docs framework behind the ShellUI sites |
