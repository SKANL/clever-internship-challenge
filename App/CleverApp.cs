using DesafioClever.Challenges;

namespace DesafioClever.App;

public sealed class CleverApp
{
    private readonly TextReader input;
    private readonly TextWriter output;
    private readonly ConsoleTheme theme;
    private readonly IReadOnlyList<IChallenge> challenges;

    public CleverApp(TextReader input, TextWriter output)
    {
        this.input = input;
        this.output = output;
        theme = new ConsoleTheme(output);
        challenges = new IChallenge[]
        {
            new DigitSumChallenge(),
            new PalindromeChallenge(),
            new IntegerSortChallenge()
        };
    }

    public void Run(string[] args)
    {
        if (TryRunCommand(args))
        {
            return;
        }

        while (true)
        {
            ShowHome();

            var choice = PromptChoice();
            if (choice == 0)
            {
                theme.WriteSuccess("Gracias por revisar la solución.");
                return;
            }

            if (choice is >= 1 and <= 3)
            {
                output.WriteLine();
                challenges[choice - 1].Run(input, theme);
                output.WriteLine();
                theme.WriteHint("Presiona Enter para volver al menú.");
                input.ReadLine();
                continue;
            }

            theme.WriteError("Opción inválida.");
        }
    }

    private bool TryRunCommand(string[] args)
    {
        if (args.Length == 0)
        {
            return false;
        }

        var command = args[0].Trim().ToLowerInvariant();

        if (command is "1" or "digits" or "digitsum")
        {
            challenges[0].Run(input, theme);
            return true;
        }

        if (command is "2" or "palindrome")
        {
            challenges[1].Run(input, theme);
            return true;
        }

        if (command is "3" or "sort" or "integer-sort")
        {
            challenges[2].Run(input, theme);
            return true;
        }

        if (command is "all")
        {
            foreach (var challenge in challenges)
            {
                challenge.Run(input, theme);
                output.WriteLine();
            }

            return true;
        }

        theme.WriteError($"Comando no reconocido: {args[0]}");
        theme.WriteHint("Usa 1, 2, 3 o all.");
        return true;
    }

    private void ShowHome()
    {
        output.WriteLine();
        theme.WriteTitle("CLEVER INTERNSHIP - DESAFÍO INICIAL");
        theme.WriteText("Selecciona un desafío para ejecutarlo de forma independiente.");
        output.WriteLine();
        theme.WriteMenuItem("1", challenges[0].Name);
        theme.WriteMenuItem("2", challenges[1].Name);
        theme.WriteMenuItem("3", challenges[2].Name);
        theme.WriteMenuItem("0", "Salir");
        output.WriteLine();
    }

    private int PromptChoice()
    {
        theme.WritePrompt("Ingresa una opción");
        var raw = input.ReadLine();

        if (int.TryParse(raw, out var choice))
        {
            return choice;
        }

        return -1;
    }
}
