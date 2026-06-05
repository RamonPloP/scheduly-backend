using System.Xml.Linq;

namespace Scheduly.Architecture.Tests;

public class NuGetPackageTests
{
    private static readonly string SolutionDir = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    private static XDocument LoadCsproj(params string[] segments)
    {
        var path = Path.Combine([SolutionDir, .. segments]);
        File.Exists(path).Should().BeTrue($"csproj not found: {path}");
        return XDocument.Load(path);
    }

    private static void AssertHasPackage(XDocument csproj, string packageId)
    {
        var ns = csproj.Root!.GetDefaultNamespace();
        var pkg = csproj.Descendants(ns + "PackageReference")
            .FirstOrDefault(p => p.Attribute("Include")?.Value == packageId);

        pkg.Should().NotBeNull($"Package '{packageId}' must be referenced");
    }

    [Fact]
    public void Infrastructure_has_EFCore()
    {
        var csproj = LoadCsproj("src", "Infrastructure", "Scheduly.Infrastructure.csproj");
        AssertHasPackage(csproj, "Microsoft.EntityFrameworkCore");
    }

    [Fact]
    public void Infrastructure_has_Npgsql()
    {
        var csproj = LoadCsproj("src", "Infrastructure", "Scheduly.Infrastructure.csproj");
        AssertHasPackage(csproj, "Npgsql.EntityFrameworkCore.PostgreSQL");
    }

    [Fact]
    public void TestProject_has_FluentAssertions()
    {
        var csproj = LoadCsproj("tests", "Scheduly.Architecture.Tests", "Scheduly.Architecture.Tests.csproj");
        AssertHasPackage(csproj, "FluentAssertions");
    }

    [Fact]
    public void TestProject_has_TestContainers()
    {
        var csproj = LoadCsproj("tests", "Scheduly.Architecture.Tests", "Scheduly.Architecture.Tests.csproj");
        AssertHasPackage(csproj, "Testcontainers.PostgreSql");
    }
}
