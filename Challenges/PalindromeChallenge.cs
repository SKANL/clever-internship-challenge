using DesafioClever.App;

namespace DesafioClever.Challenges;

public sealed class PalindromeChallenge : IChallenge
{
    public string Name => "Palíndromos";

    public void Run(TextReader input, ConsoleTheme theme)
    {
        theme.WriteSection(Name);
        theme.WriteText("Verifica si el texto se lee igual de izquierda a derecha que al revés.");
        theme.WriteKeyValue("Ejemplo", "aabaa -> true");
        theme.WriteKeyValue("Ejemplo", "abac -> false");
        theme.WriteKeyValue("Ejemplo", "salas -> true");

        theme.WritePrompt("Ingresa un texto para evaluar");
        var value = input.ReadLine() ?? string.Empty;
        var result = IsPalindrome(value);

        theme.WriteSuccess($"Resultado: {result.ToString().ToLowerInvariant()}");
    }

    public static bool IsPalindrome(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var left = 0;
        var right = input.Length - 1;

        while (left < right)
        {
            if (input[left] != input[right])
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }
}
