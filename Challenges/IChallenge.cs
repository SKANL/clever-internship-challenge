using DesafioClever.App;

namespace DesafioClever.Challenges;

public interface IChallenge
{
    string Name { get; }

    void Run(TextReader input, ConsoleTheme theme);
}
