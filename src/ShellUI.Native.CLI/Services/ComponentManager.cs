using System.Text.Json;
using Spectre.Console;
using ShellUI.Native.Core.Models;
using ShellUI.Native.Templates;

namespace ShellUI.Native.CLI.Services;

// Handles list, remove, and update commands
public static class ComponentManager
{
    public static void ListComponents(bool installedOnly, bool availableOnly)
    {
        var configPath = Path.Combine(Directory.GetCurrentDirectory(), "shellui-native.json");
        ShellUINativeConfig? config = null;

        if (File.Exists(configPath))
        {
            var json = File.ReadAllText(configPath);
            config = JsonSerializer.Deserialize<ShellUINativeConfig>(json);
        }

        var installedNames = config?.InstalledComponents.Select(c => c.Name).ToHashSet() ?? new HashSet<string>();

        // Get available components (excluding non-available utility components)
        // In an initialized project, list only components with a template for its platform
        var components = ComponentRegistry.Components.Values
            .Where(c => c.IsAvailable)
            .Where(c => config == null || ComponentRegistry.SupportsPlatform(c.Name, config.TargetPlatform))
            .OrderBy(c => c.Category)
            .ThenBy(c => c.Name);

        if (installedOnly)
        {
            components = components.Where(c => installedNames.Contains(c.Name)).OrderBy(c => c.Category).ThenBy(c => c.Name);
        }
        else if (availableOnly)
        {
            components = components.Where(c => !installedNames.Contains(c.Name)).OrderBy(c => c.Category).ThenBy(c => c.Name);
        }

        LogoLoader.WriteHeader("Components");

        var table = new Table();
        table.AddColumn("Component");
        table.AddColumn("Category");
        table.AddColumn("Description");
        table.AddColumn("Status");

        foreach (var component in components)
        {
            var status = installedNames.Contains(component.Name)
                ? "[green]installed[/]"
                : "[dim]available[/]";

            table.AddRow(
                $"[bold]{component.Name}[/]",
                component.Category.ToString(),
                component.Description.Length > 40
                    ? component.Description[..37] + "..."
                    : component.Description,
                status
            );
        }

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine($"\n[dim]Total: {components.Count()} components[/]");
    }

    public static void RemoveComponents(string[] components)
    {
        var configPath = Path.Combine(Directory.GetCurrentDirectory(), "shellui-native.json");

        if (!File.Exists(configPath))
        {
            AnsiConsole.MarkupLine("[red]ShellUI Native not initialized![/]");
            return;
        }

        var json = File.ReadAllText(configPath);
        var config = JsonSerializer.Deserialize<ShellUINativeConfig>(json);

        if (config == null)
        {
            AnsiConsole.MarkupLine("[red]Failed to read shellui-native.json[/]");
            return;
        }

        var removedCount = 0;

        foreach (var componentName in components)
        {
            var metadata = ComponentRegistry.GetMetadata(componentName);
            if (metadata == null)
            {
                AnsiConsole.MarkupLine($"[yellow]Component '{componentName}' not found in registry[/]{ComponentInstaller.DidYouMean(componentName)}");
                continue;
            }

            var componentPath = Path.Combine(Directory.GetCurrentDirectory(), config.ComponentsPath, metadata.FilePath);

            if (File.Exists(componentPath))
            {
                File.Delete(componentPath);
                config.InstalledComponents.RemoveAll(c => c.Name == componentName);
                AnsiConsole.MarkupLine($"[green]✓ Removed '{componentName}'[/]");
                removedCount++;
            }
            else
            {
                AnsiConsole.MarkupLine($"[yellow]Component '{componentName}' not found in project[/]");
            }
        }

        // Save updated config
        var updatedJson = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(configPath, updatedJson);

        AnsiConsole.MarkupLine($"\n[dim]Removed {removedCount} component(s)[/]");
    }

    public static async Task UpdateComponentsAsync(string[] components, bool all)
    {
        var configPath = Path.Combine(Directory.GetCurrentDirectory(), "shellui-native.json");

        if (!File.Exists(configPath))
        {
            AnsiConsole.MarkupLine("[red]ShellUI Native not initialized![/]");
            return;
        }

        var json = File.ReadAllText(configPath);
        var config = JsonSerializer.Deserialize<ShellUINativeConfig>(json);

        if (config == null)
        {
            AnsiConsole.MarkupLine("[red]Failed to read shellui-native.json[/]");
            return;
        }

        var projectInfo = ProjectDetector.DetectProject();

        IEnumerable<string> componentsToUpdate;

        if (all || components.Length == 0)
        {
            var names = config.InstalledComponents.Select(c => c.Name).ToList();
            // Before 0.2.0, init wrote Shell.cs without recording it; update it first, like a new project.
            if (!names.Contains("shell") && ComponentRegistry.GetMetadata("shell") is { } shell &&
                File.Exists(Path.Combine(Directory.GetCurrentDirectory(), config.ComponentsPath, shell.FilePath)))
                names.Insert(0, "shell");
            componentsToUpdate = names;
        }
        else
        {
            componentsToUpdate = components;
        }

        var updatedCount = 0;
        var present = new List<string>();

        foreach (var componentName in componentsToUpdate)
        {
            var metadata = ComponentRegistry.GetMetadata(componentName);
            if (metadata == null)
            {
                AnsiConsole.MarkupLine($"[yellow]Component '{componentName}' not found in registry[/]{ComponentInstaller.DidYouMean(componentName)}");
                continue;
            }

            var installed = FindInstalled(config, componentName, metadata);
            if (installed == null)
            {
                AnsiConsole.MarkupLine($"[yellow]Component '{componentName}' is not installed[/]");
                continue;
            }

            present.Add(metadata.Name);

            // Check if update needed
            if (installed.Version == metadata.Version && !installed.IsCustomized)
            {
                AnsiConsole.MarkupLine($"[dim]'{componentName}' is already up to date (v{metadata.Version})[/]");
                continue;
            }

            if (!ComponentRegistry.SupportsPlatform(componentName, config.TargetPlatform))
            {
                AnsiConsole.MarkupLine(
                    $"[yellow]Skipped '{componentName}': no template for {config.TargetPlatform}.[/]");
                continue;
            }

            var content = ComponentRegistry.GetComponentContent(componentName, config.TargetPlatform);
            if (content == null) continue;

            content = TemplateText.Apply(content, projectInfo.RootNamespace, config.ComponentsPath);

            var componentPath = Path.Combine(Directory.GetCurrentDirectory(), config.ComponentsPath, metadata.FilePath);
            File.WriteAllText(componentPath, content);

            installed.Version = metadata.Version;
            installed.InstalledAt = DateTime.UtcNow;
            installed.IsCustomized = false;

            AnsiConsole.MarkupLine($"[green]✓ Updated '{componentName}' to v{metadata.Version}[/]");
            updatedCount++;
        }

        // Save updated config
        var updatedJson = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(configPath, updatedJson);

        // A new version of a component can need a package, or a newer one.
        await NuGetInstaller.InstallAsync(projectInfo.ProjectPath, NuGetInstaller.PackagesOf(present));

        AnsiConsole.MarkupLine($"\n[dim]Updated {updatedCount} component(s)[/]");
    }

    // The config entry for an installed component. A file an older CLI wrote without recording it
    // (init's Shell.cs before 0.2.0) counts as installed at an unknown version, so it gets updated.
    private static InstalledComponent? FindInstalled(ShellUINativeConfig config, string name, ComponentMetadata metadata)
    {
        var installed = config.InstalledComponents.FirstOrDefault(c => c.Name == name);
        if (installed != null) return installed;
        if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), config.ComponentsPath, metadata.FilePath))) return null;
        installed = new InstalledComponent { Name = name, Version = "unknown", Platform = config.TargetPlatform };
        config.InstalledComponents.Add(installed);
        return installed;
    }
}
