using System.Text.RegularExpressions;
using KodePet.Domain;

namespace KodePet.Application;

public sealed class PrivacyFilter
{
    private readonly PrivacySettings settings;

    public PrivacyFilter(PrivacySettings settings)
    {
        this.settings = settings;
    }

    public WindowContext Apply(WindowContext context)
    {
        return IsSensitive(context) ? context.Redact() : context;
    }

    public bool IsSensitive(WindowContext context)
    {
        if (settings.DenyProcessNames.Any(process =>
                string.Equals(process, context.ProcessName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(Path.GetFileNameWithoutExtension(process), context.ProcessName, StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(context.WindowTitle))
        {
            return false;
        }

        return settings.SensitiveTitlePatterns.Any(pattern =>
            Regex.IsMatch(context.WindowTitle, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant));
    }
}
