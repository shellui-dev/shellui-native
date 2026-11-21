namespace ShellUI.Native.Core.Models;

// A NuGet package a component's code needs, at Version or later.
public class NuGetDependency
{
    public required string PackageId { get; init; }
    public required string Version { get; init; }
}
