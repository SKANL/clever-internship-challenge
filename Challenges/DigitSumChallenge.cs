using System.Globalization;
using DesafioClever.App;

namespace DesafioClever.Challenges;

public sealed class DigitSumChallenge : IChallenge
{
    public string Name => "Suma de dígitos";

    public void Run(TextReader input, ConsoleTheme theme)
    {
        theme.WriteSection(Name);
        theme.WriteText("Calcula la suma de los dígitos de un entero sin usar funciones nativas de suma de dígitos.");
        theme.WriteKeyValue("Ejemplo", "12345 -> 15");
        theme.WriteKeyValue("Ejemplo", "9184501 -> 28");
        theme.WriteKeyValue("Ejemplo", "999 -> 27");

        var value = ReadLong(input, theme, "Ingresa un entero para sumar sus dígitos");
        var result = Calculate(value);

        theme.WriteSuccess($"Resultado: {result}");
    }

    public static int Calculate(long input)
    {
        var sum = 0;
        foreach (var character in input.ToString(CultureInfo.InvariantCulture))
        {
            if (char.IsDigit(character))
            {
                sum += character - '0';
            }
        }

        return sum;
    }

    private static long ReadLong(TextReader input, ConsoleTheme theme, string prompt)
    {
        while (true)
        {
            theme.WritePrompt(prompt);
            var raw = input.ReadLine();

            if (long.TryParse(raw, out var value))
            {
                return value;
            }

            theme.WriteError("Ingresa un número entero válido.");
        }
    }
}
