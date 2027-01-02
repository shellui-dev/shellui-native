using System.Diagnostics;
using System.Xml.Linq;
using Spectre.Console;
using ShellUI.Native.Core.Models;
using ShellUI.Native.Templates;

namespace ShellUI.Native.CLI.Services;

// Adds the NuGet packages components need to the project, with `dotnet add package`.
public static class NuGetInstaller
{
    // The packages these components need; the highest version when several ask for the same one.
    public static List<NuGetDependency> PackagesOf(IEnumerable<string> components) =>
        components.Select(ComponentRegistry.GetMetadata)
            .SelectMany(metadata => metadata?.NuGetDependencies ?? [])
            .GroupBy(package => package.PackageId, StringComparer.OrdinalIgnoreCase)
            .Select(same => same.Aggregate((a, b) => SatisfiesMinimum(a.Version, b.Version) ? a : b))
            .ToList();

    // Returns the packages that could not be added.
    public static async Task<List<NuGetDependency>> InstallAsync(string projectPath, IEnumerable<NuGetDependency> dependencies)
    {
        var failed = new List<NuGetDependency>();
        foreach (var dependency in dependencies)
        {
            // `dotnet add package --version` sets that version even over a newer one, so only add or raise.
            var existing = ExistingVersion(projectPath, dependency.PackageId);
            if (existing != null && SatisfiesMinimum(existing, dependency.Version))
            {
                AnsiConsole.MarkupLine($"[dim]Kept {dependency.PackageId} {(existing.Length > 0 ? existing : "(version set elsewhere)").EscapeMarkup()}; ShellUI Native needs {dependency.Version} or later[/]");
                continue;
            }

            AnsiConsole.MarkupLine($"[dim]Adding NuGet package {dependency.PackageId} {dependency.Version}...[/]");
            var error = await AddPackageAsync(projectPath, dependency);
            if (error == null)
            {
                AnsiConsole.MarkupLine($"[green]✓ Added package '{dependency.PackageId}'[/] [dim]({dependency.Version})[/]");
                continue;
            }
            failed.Add(dependency);
            AnsiConsole.MarkupLine($"[red]Could not add package '{dependency.PackageId}':[/] {error.EscapeMarkup()}");
            AnsiConsole.MarkupLine($"[yellow]Run 'dotnet add package {dependency.PackageId} --version {dependency.Version}'[/]");
        }
        return failed;
    }

    // Null when the package was added, else what went wrong.
    private static async Task<string?> AddPackageAsync(string projectPath, NuGetDependency dependency)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            ArgumentList = { "add", projectPath, "package", dependency.PackageId, "--version", dependency.Version },
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        try
        {
            using var process = Process.Start(start);
            if (process == null) return "dotnet did not start";
            // Read both streams while it runs: a full pipe would block it.
            var output = process.StandardOutput.ReadToEndAsync();
            var errors = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();
            if (process.ExitCode == 0) return null;
            var lines = $"{await errors}\n{await output}".Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return lines.FirstOrDefault(line => line.Contains("error", StringComparison.OrdinalIgnoreCase))
                ?? lines.FirstOrDefault() ?? $"dotnet exited with code {process.ExitCode}";
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            return ex.Message;
        }
    }

    // The version the project references: from its PackageReference, or Directory.Packages.props under
    // central package management. "" when referenced with no version we can find, null when not referenced.
    internal static string? ExistingVersion(string projectPath, string packageId)
    {
        if (!File.Exists(projectPath)) return null;
        bool Matches(XElement e) =>
            string.Equals((string?)e.Attribute("Include") ?? (string?)e.Attribute("Update"), packageId, StringComparison.OrdinalIgnoreCase);
        static string? VersionOf(XElement e) =>
            (string?)e.Attribute("VersionOverride") ?? (string?)e.Attribute("Version")
            ?? e.Elements().FirstOrDefault(c => c.Name.LocalName is "VersionOverride" or "Version")?.Value;

        var reference = XDocument.Load(projectPath).Descendants()
            .FirstOrDefault(e => e.Name.LocalName == "PackageReference" && Matches(e));
        if (reference == null) return null;
        if (VersionOf(reference) is { Length: > 0 } version) return version.Trim();

        for (var directory = Path.GetDirectoryName(Path.GetFullPath(projectPath)); directory != null; directory = Path.GetDirectoryName(directory))
        {
            var props = Path.Combine(directory, "Directory.Packages.props");
            if (!File.Exists(props)) continue;
            var central = XDocument.Load(props).Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "PackageVersion" && Matches(e));
            return central != null && VersionOf(central) is { Length: > 0 } pinned ? pinned.Trim() : "";
        }
        return "";
    }

    // Floating versions, ranges and unknown versions count as enough: the project chose them.
    internal static bool SatisfiesMinimum(string existing, string minimum)
    {
        if (existing.Length == 0 || existing.IndexOfAny(['*', '[', '(', '$']) >= 0) return true;
        static (Version Release, string? Pre) Parse(string text)
        {
            var dash = text.IndexOf('-');
            var core = (dash < 0 ? text : text[..dash]).Split('+')[0];
            var parts = core.Split('.').Select(p => int.TryParse(p, out var n) ? n : 0).Concat([0, 0, 0, 0]).Take(4).ToArray();
            return (new Version(parts[0], parts[1], parts[2], parts[3]), dash < 0 ? null : text[(dash + 1)..]);
        }
        var (have, havePre) = Parse(existing);
        var (need, needPre) = Parse(minimum);
        if (have != need) return have > need;
        if (havePre == null || needPre == null) return havePre == null;
        return string.CompareOrdinal(havePre, needPre) >= 0;
    }
}
