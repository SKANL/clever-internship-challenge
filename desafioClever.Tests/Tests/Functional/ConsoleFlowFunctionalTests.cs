using DesafioClever.Tests.TestSupport;

namespace DesafioClever.Tests.Functional;

public class ConsoleFlowFunctionalTests
{
    [Fact]
    [Trait("Category", "Functional")]
    public async Task InteractiveMenu_RecoversFromBadChoices_AndCompletesFlow()
    {
        var result = await ConsoleAppRunner.RunAsync(string.Empty, "banana\n1\n12345\n\n2\naabaa\n\n3\n5,-2,10,0,3,-7\n\n0\n");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Opción inválida.", result.StandardOutput);
        Assert.Contains("Suma de dígitos", result.StandardOutput);
        Assert.Contains("Resultado: 15", result.StandardOutput);
        Assert.Contains("Palíndromos", result.StandardOutput);
        Assert.Contains("Resultado: true", result.StandardOutput);
        Assert.Contains("Ordenamiento", result.StandardOutput);
        Assert.Contains("Resultado: [-7, -2, 0, 3, 5, 10]", result.StandardOutput);
        Assert.Equal(string.Empty, result.StandardError);
    }

    [Fact]
    [Trait("Category", "Functional")]
    public async Task InteractivePalindrome_RejectsWhitespaceSensitiveInput()
    {
        var result = await ConsoleAppRunner.RunAsync("palindrome", "salas \n");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Resultado: false", result.StandardOutput);
    }
}
