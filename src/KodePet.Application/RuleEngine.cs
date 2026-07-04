using KodePet.Domain;

namespace KodePet.Application;

public sealed class RuleEngine
{
    public IReadOnlyList<AdviceCandidate> Evaluate(ContextSnapshot snapshot)
    {
        var results = new List<AdviceCandidate>();

        if (snapshot.Classification.Category == "sensitive_context")
        {
            return results;
        }

        if (snapshot.Activity.ContinuousActivity >= TimeSpan.FromMinutes(50))
        {
            results.Add(new AdviceCandidate(
                "long_continuous_activity",
                "そろそろ1時間だよ。少し休憩しない？",
                "low"));
        }

        if (snapshot.Activity.SameWindow >= TimeSpan.FromMinutes(20) &&
            (snapshot.Classification.Category == "development" || snapshot.Classification.Category == "terminal"))
        {
            results.Add(new AdviceCandidate(
                "same_window_long_time",
                "同じ画面でしばらく作業してるね。少し詰まってない？",
                "low",
                RequiresAi: true));
        }

        if (snapshot.Activity.WindowSwitchCountLast10Minutes >= 20)
        {
            results.Add(new AdviceCandidate(
                "frequent_window_switching",
                "画面の行き来が増えてるみたい。いったん状況を整理する？",
                "low"));
        }

        return results;
    }
}
