using DesafioClever.Tests.TestSupport;

namespace DesafioClever.Tests.Smoke;

public class SmokeTests
{
    [Fact]
    [Trait("Category", "Smoke")]
    public async Task AppStartsAndSolvesTheSmallestUsefulCase()
    {
        var result = await ConsoleAppRunner.RunAsync("digits", "999\n");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Suma de dígitos", result.StandardOutput);
        Assert.Contains("Resultado: 27", result.StandardOutput);
        Assert.Equal(string.Empty, result.StandardError);
    }
}
