namespace Scheduly.Architecture.Tests;

public class SolutionStructureTests
{
    private static readonly string SolutionDir = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    private static string ProjectPath(params string[] segments) =>
        Path.Combine([SolutionDir, .. segments]);

    [Fact]
    public void Domain_project_file_exists()
    {
        var path = ProjectPath("src", "Domain", "Scheduly.Domain.csproj");
        File.Exists(path).Should().BeTrue("Domain classlib project must exist at src/Domain/");
    }

    [Fact]
    public void Application_project_file_exists()
    {
        var path = ProjectPath("src", "Application", "Scheduly.Application.csproj");
        File.Exists(path).Should().BeTrue("Application classlib project must exist at src/Application/");
    }

    [Fact]
    public void Infrastructure_project_file_exists()
    {
        var path = ProjectPath("src", "Infrastructure", "Scheduly.Infrastructure.csproj");
        File.Exists(path).Should().BeTrue("Infrastructure classlib project must exist at src/Infrastructure/");
    }

    [Fact]
    public void Web_project_file_exists()
    {
        var path = ProjectPath("src", "Web", "Scheduly.Web.csproj");
        File.Exists(path).Should().BeTrue("Web webapi project must exist at src/Web/");
    }

    [Fact]
    public void Application_references_Domain()
    {
        var path = ProjectPath("src", "Application", "Scheduly.Application.csproj");
        File.Exists(path).Should().BeTrue("Application csproj must exist to verify reference");
        var content = File.ReadAllText(path);
        content.Should().Contain("Scheduly.Domain.csproj",
            "Application must reference Domain (Clean Architecture)");
    }

    [Fact]
    public void Infrastructure_references_Application()
    {
        var path = ProjectPath("src", "Infrastructure", "Scheduly.Infrastructure.csproj");
        File.Exists(path).Should().BeTrue("Infrastructure csproj must exist to verify reference");
        var content = File.ReadAllText(path);
        content.Should().Contain("Scheduly.Application.csproj",
            "Infrastructure must reference Application (Clean Architecture)");
    }

    [Fact]
    public void Web_references_Infrastructure()
    {
        var path = ProjectPath("src", "Web", "Scheduly.Web.csproj");
        File.Exists(path).Should().BeTrue("Web csproj must exist to verify reference");
        var content = File.ReadAllText(path);
        content.Should().Contain("Scheduly.Infrastructure.csproj",
            "Web must reference Infrastructure (Clean Architecture)");
    }

    [Fact]
    public void Domain_has_no_project_dependencies()
    {
        var path = ProjectPath("src", "Domain", "Scheduly.Domain.csproj");
        var content = File.ReadAllText(path);
        content.Should().NotContain("<ProjectReference",
            "Domain must have zero dependencies (Clean Architecture)");
    }
}
