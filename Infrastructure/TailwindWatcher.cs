using System.Diagnostics;

namespace Nouri.Web.Infrastructure;

/// <summary>
/// Development only: runs the Tailwind CLI in watch mode alongside the app, so `dotnet watch`
/// (or your IDE's Run button) is the only command you need. Tailwind rebuilds wwwroot/css/app.css
/// whenever a view or Styles/app.css changes, and dotnet watch sends the new CSS to the browser.
/// </summary>
public sealed class TailwindWatcher(IWebHostEnvironment env, ILogger<TailwindWatcher> logger)
    : IHostedService, IDisposable
{
    private const string TailwindArgs = "@tailwindcss/cli -i ./Styles/app.css -o ./wwwroot/css/app.css --watch";

    private Process? _process;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        // npx is a shell script on macOS/Linux but a .cmd file on Windows, which has to go through cmd.exe.
        var startInfo = OperatingSystem.IsWindows()
            ? new ProcessStartInfo("cmd.exe", $"/c npx {TailwindArgs}")
            : new ProcessStartInfo("npx", TailwindArgs);

        startInfo.WorkingDirectory = env.ContentRootPath;
        startInfo.UseShellExecute = false;
        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;
        // Tailwind's watcher exits when its stdin closes. We hold stdin open, so Tailwind lives exactly
        // as long as this app: if the app stops or crashes, the pipe closes and Tailwind exits too.
        startInfo.RedirectStandardInput = true;

        try
        {
            _process = Process.Start(startInfo);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex,
                "Couldn't start the Tailwind watcher (is Node.js installed?). CSS will only update on the next build.");
            return Task.CompletedTask;
        }

        if (_process is null)
        {
            return Task.CompletedTask;
        }

        // Tailwind prints its normal status lines ("Done in 42ms") to stderr, so read both streams the same way.
        _process.OutputDataReceived += (_, e) => Log(e.Data);
        _process.ErrorDataReceived += (_, e) => Log(e.Data);
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();

        logger.LogInformation("Tailwind watcher started (pid {Pid})", _process.Id);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        if (_process is { HasExited: false })
        {
            // npx starts Tailwind as a child process, so stop the whole tree.
            _process.Kill(entireProcessTree: true);
        }

        return Task.CompletedTask;
    }

    public void Dispose() => _process?.Dispose();

    private void Log(string? line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return;
        }

        if (line.Contains("error", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogWarning("[tailwind] {Line}", line);
        }
        else
        {
            logger.LogInformation("[tailwind] {Line}", line);
        }
    }
}
