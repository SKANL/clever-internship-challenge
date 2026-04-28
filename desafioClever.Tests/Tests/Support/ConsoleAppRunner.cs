using System.Diagnostics;

namespace DesafioClever.Tests.TestSupport;

internal sealed record ConsoleRunResult(int ExitCode, string StandardOutput, string StandardError);

internal static class ConsoleAppRunner
{
    public static async Task<ConsoleRunResult> RunAsync(string arguments, string input, TimeSpan? timeout = null)
    {
        var appProject = ResolveProjectFile("desafioClever.csproj");
        var solutionRoot = Path.GetDirectoryName(appProject)!;
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"run --project \"{appProject}\" --no-build -- {arguments}",
            WorkingDirectory = solutionRoot,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = startInfo };
        if (!process.Start())
        {
            throw new InvalidOperationException("Unable to start the console application.");
        }

        await process.StandardInput.WriteAsync(input);
        process.StandardInput.Close();

        using var cts = new CancellationTokenSource(timeout ?? TimeSpan.FromSeconds(30));
        var standardOutputTask = process.StandardOutput.ReadToEndAsync();
        var standardErrorTask = process.StandardError.ReadToEndAsync();
        var exitTask = process.WaitForExitAsync(cts.Token);

        await Task.WhenAll(standardOutputTask, standardErrorTask, exitTask);

        return new ConsoleRunResult(
            process.ExitCode,
            await standardOutputTask,
            await standardErrorTask);
    }

    private static string ResolveProjectFile(string projectFileName)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, projectFileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException($"Could not locate {projectFileName} from {AppContext.BaseDirectory}.");
    }
}
