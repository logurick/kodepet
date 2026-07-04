using KodePet.Domain;

namespace KodePet.Application;

public sealed class ContextClassifier
{
    private readonly Dictionary<string, (string Category, string Application)> rules = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Code.exe"] = ("development", "Visual Studio Code"),
        ["devenv.exe"] = ("development", "Visual Studio"),
        ["rider64.exe"] = ("development", "JetBrains Rider"),
        ["powershell.exe"] = ("terminal", "PowerShell"),
        ["pwsh.exe"] = ("terminal", "PowerShell"),
        ["cmd.exe"] = ("terminal", "Command Prompt"),
        ["WindowsTerminal.exe"] = ("terminal", "Windows Terminal"),
        ["chrome.exe"] = ("browser", "Google Chrome"),
        ["msedge.exe"] = ("browser", "Microsoft Edge"),
        ["firefox.exe"] = ("browser", "Firefox"),
        ["mstsc.exe"] = ("remote", "Remote Desktop"),
        ["obsidian.exe"] = ("documentation", "Obsidian")
    };

    public ContextClassification Classify(WindowContext context)
    {
        if (context.IsSensitive)
        {
            return new ContextClassification("sensitive_context", "Sensitive", 1.0);
        }

        var processName = context.ProcessName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
            ? context.ProcessName
            : context.ProcessName + ".exe";

        return rules.TryGetValue(processName, out var match)
            ? new ContextClassification(match.Category, match.Application, 1.0)
            : new ContextClassification("other", context.ProcessName, 0.5);
    }
}
