namespace DesafioClever.App;

public sealed class ConsoleTheme
{
    private readonly TextWriter output;

    public ConsoleTheme(TextWriter output)
    {
        this.output = output;
    }

    public void WriteTitle(string text)
    {
        WriteColored(text, ConsoleColor.Cyan, true);
    }

    public void WriteText(string text)
    {
        WriteColored(text, ConsoleColor.Gray, true);
    }

    public void WriteHint(string text)
    {
        WriteColored(text, ConsoleColor.DarkGray, true);
    }

    public void WriteSuccess(string text)
    {
        WriteColored(text, ConsoleColor.Green, true);
    }

    public void WriteError(string text)
    {
        WriteColored(text, ConsoleColor.Red, true);
    }

    public void WriteMenuItem(string key, string text)
    {
        WriteColored($"[{key}] {text}", ConsoleColor.Magenta, true);
    }

    public void WritePrompt(string text)
    {
        WriteColored($"{text}: ", ConsoleColor.Yellow, false);
    }

    public void WriteSection(string text)
    {
        output.WriteLine();
        WriteColored(text, ConsoleColor.Blue, true);
        WriteColored(new string('─', text.Length), ConsoleColor.DarkBlue, true);
    }

    public void WriteKeyValue(string key, string value)
    {
        WriteColored($"{key}: ", ConsoleColor.DarkCyan, false);
        WriteColored(value, ConsoleColor.White, true);
    }

    private void WriteColored(string text, ConsoleColor color, bool newline)
    {
        var previousColor = Console.ForegroundColor;
        Console.ForegroundColor = color;

        if (newline)
        {
            output.WriteLine(text);
        }
        else
        {
            output.Write(text);
        }

        Console.ForegroundColor = previousColor;
    }
}
