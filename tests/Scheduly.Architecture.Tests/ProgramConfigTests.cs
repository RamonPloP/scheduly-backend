namespace Scheduly.Architecture.Tests;

public class ProgramConfigTests
{
    private static readonly string SolutionDir = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    [Fact]
    public void Program_does_not_contain_weather_forecast()
    {
        var path = Path.Combine(SolutionDir, "src", "Web", "Program.cs");
        var content = File.ReadAllText(path);
        content.Should().NotContain("WeatherForecast", "Weather template must be removed");
        content.Should().NotContain("summaries", "Weather template must be removed");
    }

    [Fact]
    public void Program_contains_openapi_swagger_config()
    {
        var path = Path.Combine(SolutionDir, "src", "Web", "Program.cs");
        var content = File.ReadAllText(path);
        content.Should().Contain("AddOpenApi", "OpenAPI/Swagger must be configured");
        content.Should().Contain("MapOpenApi", "OpenAPI endpoint must be mapped");
    }

    [Fact]
    public void Program_contains_postgresql_connection_string()
    {
        var path = Path.Combine(SolutionDir, "src", "Web", "Program.cs");
        var content = File.ReadAllText(path);
        content.Should().Contain("UseNpgsql", "PostgreSQL provider must be configured");
    }

    [Fact]
    public void Program_contains_error_handling()
    {
        var path = Path.Combine(SolutionDir, "src", "Web", "Program.cs");
        var content = File.ReadAllText(path);
        content.Should().Contain("UseExceptionHandler", "Global error handling middleware must be registered");
    }

    [Fact]
    public void Program_registers_dbContext()
    {
        var path = Path.Combine(SolutionDir, "src", "Web", "Program.cs");
        var content = File.ReadAllText(path);
        content.Should().Contain("AddDbContext", "EF Core DbContext must be registered in DI");
    }
}
