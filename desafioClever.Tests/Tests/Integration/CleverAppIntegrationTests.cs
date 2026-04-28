using DesafioClever.App;

namespace DesafioClever.Tests.Integration;

public class CleverAppIntegrationTests
{
    [Fact]
    [Trait("Category", "Integration")]
    public void Run_WithDigitsCommand_HandlesInvalidThenValidInput()
    {
        var input = new StringReader("abc\n-9184501\n");
        var output = new StringWriter();
        var app = new CleverApp(input, output);

        app.Run(["digits"]);

        var text = output.ToString();

        Assert.Contains("Suma de dígitos", text);
        Assert.Contains("Ingresa un número entero válido.", text);
        Assert.Contains("Resultado: 28", text);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void Run_WithUnknownCommand_ShowsErrorAndHint()
    {
        var input = new StringReader(string.Empty);
        var output = new StringWriter();
        var app = new CleverApp(input, output);

        app.Run(["banana"]);

        var text = output.ToString();

        Assert.Contains("Comando no reconocido", text);
        Assert.Contains("Usa 1, 2, 3 o all.", text);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void Run_WithAllCommand_ExecutesEveryChallengeOnce()
    {
        var input = new StringReader("12345\naabaa\n5,-2,10,0,3,-7\n");
        var output = new StringWriter();
        var app = new CleverApp(input, output);

        app.Run(["all"]);

        var text = output.ToString();

        Assert.Contains("Suma de dígitos", text);
        Assert.Contains("Palíndromos", text);
        Assert.Contains("Ordenamiento", text);
        Assert.Contains("Resultado: 15", text);
        Assert.Contains("Resultado: true", text);
        Assert.Contains("Resultado: [-7, -2, 0, 3, 5, 10]", text);
    }
}
