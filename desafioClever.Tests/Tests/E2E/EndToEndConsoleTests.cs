using DesafioClever.Tests.TestSupport;

namespace DesafioClever.Tests.E2E;

public class EndToEndConsoleTests
{
    [Fact]
    [Trait("Category", "EndToEnd")]
    public async Task RunningTheBuiltApp_WithAllCommandProducesAllExpectedOutputs()
    {
        var result = await ConsoleAppRunner.RunAsync("all", "12345\naabaa\n5,-2,10,0,3,-7\n");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Resultado: 15", result.StandardOutput);
        Assert.Contains("Resultado: true", result.StandardOutput);
        Assert.Contains("Resultado: [-7, -2, 0, 3, 5, 10]", result.StandardOutput);
        Assert.Equal(string.Empty, result.StandardError);
    }

    [Fact]
    [Trait("Category", "EndToEnd")]
    public async Task RunningTheBuiltApp_ThroughTheMenuCompletesWithoutErrors()
    {
        var result = await ConsoleAppRunner.RunAsync(string.Empty, "1\n12345\n\n0\n");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Suma de dígitos", result.StandardOutput);
        Assert.Contains("Resultado: 15", result.StandardOutput);
        Assert.Equal(string.Empty, result.StandardError);
    }
}
