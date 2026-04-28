using DesafioClever.App;

namespace DesafioClever.Challenges;

public sealed class IntegerSortChallenge : IChallenge
{
    public string Name => "Ordenamiento";

    public void Run(TextReader input, ConsoleTheme theme)
    {
        theme.WriteSection(Name);
        theme.WriteText("Ordena una lista de enteros en orden ascendente usando un algoritmo propio.");
        theme.WriteKeyValue("Ejemplo", "[5, -2, 10, 0, 3, -7] -> [-7, -2, 0, 3, 5, 10]");

        theme.WritePrompt("Ingresa números separados por coma");
        var raw = input.ReadLine() ?? string.Empty;
        var values = ParseNumbers(raw);
        var result = Sort(values);

        theme.WriteSuccess($"Resultado: [{string.Join(", ", result)}]");
    }

    public static int[] Sort(int[] input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var result = new int[input.Length];
        Array.Copy(input, result, input.Length);

        for (var index = 1; index < result.Length; index++)
        {
            var current = result[index];
            var position = index - 1;

            while (position >= 0 && result[position] > current)
            {
                result[position + 1] = result[position];
                position--;
            }

            result[position + 1] = current;
        }

        return result;
    }

    private static int[] ParseNumbers(string raw)
    {
        var tokens = raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var values = new int[tokens.Length];

        for (var index = 0; index < tokens.Length; index++)
        {
            if (!int.TryParse(tokens[index], out var value))
            {
                throw new FormatException($"Número inválido: {tokens[index]}");
            }

            values[index] = value;
        }

        return values;
    }
}
