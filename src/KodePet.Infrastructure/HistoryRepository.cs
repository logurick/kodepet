using KodePet.Domain;

namespace KodePet.Infrastructure;

public sealed class HistoryRepository
{
    private readonly string historyPath;

    public HistoryRepository(string? baseDirectory = null)
    {
        var directory = baseDirectory ??
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KodePet");
        Directory.CreateDirectory(directory);
        historyPath = Path.Combine(directory, "history.jsonl");
    }

    public void Append(ContextSnapshot snapshot, AdviceDecision? decision)
    {
        var safeTitle = snapshot.Window.IsSensitive ? null : snapshot.Window.WindowTitle;
        var line = System.Text.Json.JsonSerializer.Serialize(new
        {
            timestamp = DateTimeOffset.Now,
            category = snapshot.Classification.Category,
            processName = snapshot.Window.ProcessName,
            windowTitle = safeTitle,
            durationSeconds = (int)snapshot.Window.Duration.TotalSeconds,
            reason = decision?.Reason,
            spoken = decision?.ShouldSpeak ?? false
        });
        File.AppendAllText(historyPath, line + Environment.NewLine);
    }
}
