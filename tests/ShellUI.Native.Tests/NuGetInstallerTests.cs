using ShellUI.Native.CLI.Services;
using ShellUI.Native.Templates;
using Xunit;

namespace ShellUI.Native.Tests;

// Which packages `add` and `update` leave alone. Adding one runs `dotnet add package`, which needs
// the network, so it is not covered here.
public sealed class NuGetInstallerTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("shellui-native-nuget").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string Project(string items, string? central = null)
    {
        var path = Path.Combine(_folder, "App.csproj");
        File.WriteAllText(path, $"<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup>{items}</ItemGroup></Project>");
        if (central != null)
            File.WriteAllText(Path.Combine(_folder, "Directory.Packages.props"), $"<Project><ItemGroup>{central}</ItemGroup></Project>");
        return path;
    }

    [Theory]
    [InlineData("", null)]
    [InlineData("<PackageReference Include=\"Other\" Version=\"1.0.0\" />", null)]
    [InlineData("<PackageReference Include=\"QRCoder\" Version=\"1.8.0\" />", "1.8.0")]
    [InlineData("<PackageReference Include=\"qrcoder\" Version=\"1.8.0\" />", "1.8.0")]
    [InlineData("<PackageReference Include=\"QRCoder\"><Version> 1.9.0 </Version></PackageReference>", "1.9.0")]
    public void Finds_the_version_a_project_references(string items, string? expected) =>
        Assert.Equal(expected, NuGetInstaller.ExistingVersion(Project(items), "QRCoder"));

    [Theory]
    [InlineData("<PackageVersion Include=\"QRCoder\" Version=\"1.10.0\" />", "1.10.0")]
    [InlineData("<PackageVersion Include=\"Other\" Version=\"1.0.0\" />", "")]
    public void Finds_a_centrally_managed_version(string central, string expected) =>
        Assert.Equal(expected, NuGetInstaller.ExistingVersion(Project("<PackageReference Include=\"QRCoder\" />", central), "QRCoder"));

    [Theory]
    [InlineData("1.8.0", true)]
    [InlineData("1.8", true)]
    [InlineData("1.10.0", true)] // newer, though it sorts before 1.8.0 as text
    [InlineData("2.0.0-beta.1", true)]
    [InlineData("1.*", true)]
    [InlineData("[1.4.0,2.0.0)", true)]
    [InlineData("$(QrVersion)", true)]
    [InlineData("", true)]
    [InlineData("1.7.0", false)]
    [InlineData("1.8.0-beta.1", false)]
    public void Keeps_a_version_that_is_new_enough(string existing, bool kept) =>
        Assert.Equal(kept, NuGetInstaller.SatisfiesMinimum(existing, "1.8.0"));

    [Fact]
    public void Every_package_a_component_declares_has_an_id_and_a_plain_version()
    {
        var packages = ComponentRegistry.Components.Values.SelectMany(c => c.NuGetDependencies).ToList();
        Assert.Contains(packages, p => p.PackageId == "QRCoder");
        Assert.All(packages, p => Assert.True(Version.TryParse(p.Version, out _), $"{p.PackageId} {p.Version}"));
    }
}
