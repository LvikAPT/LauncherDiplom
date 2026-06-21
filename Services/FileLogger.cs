using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Launcher.Services;

public sealed class FileLogger
{
    private readonly string _logPath;
    private readonly object _sync = new();

    public FileLogger(string logPath)
    {
        _logPath = logPath;
        Directory.CreateDirectory(Path.GetDirectoryName(_logPath) ?? AppContext.BaseDirectory);
    }

    private Task WriteAsync(string level, string message)
    {
        var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {level}: {message}";
        lock (_sync)
        {
            File.AppendAllText(_logPath, line + Environment.NewLine, Encoding.UTF8);
        }
        return Task.CompletedTask;
    }

    public Task LogInfo(string message) => WriteAsync("INFO", message);
    public Task LogWarning(string message) => WriteAsync("WARN", message);

    public void LogError(string message, Exception ex)
    {
        WriteAsync("ERROR", message + Environment.NewLine + ex).GetAwaiter().GetResult();
    }

    public Task LogError(string message)
        => WriteAsync("ERROR", message);
}

