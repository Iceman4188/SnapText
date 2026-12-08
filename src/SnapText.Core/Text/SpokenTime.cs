using System.Globalization;
using System.Text.RegularExpressions;

namespace SnapText.Core.Text;

/// <summary>
/// Writes spoken German times as times: speech recognition puts down what was said, so
/// "sechzehn Uhr fünfundvierzig bis siebzehn Uhr fünf" comes out as "16 Uhr 45 bis 17 Uhr 5".
/// That becomes "16:45 bis 17:05 Uhr". Plain string code, German only, and only an hour 0 to 23
/// with "Uhr" and minutes 0 to 59 right after it; "um 10 Uhr" and "um 10 Uhr 3 Personen" stay
/// as they are. Ported from the macOS Blitztext app (cmagnussen/blitztext-app, MIT).
/// </summary>
public static class SpokenTime
{
    // "16 Uhr 45" -> "16:45 Uhr". The minutes must end the clause or be followed by a
    // lower-case word: a capitalised word after them is a noun the number counts.
    private static readonly Regex Time = new(
        @"(?<![\d:.,])\b([01]?\d|2[0-3]) Uhr (\d{1,2})\b(?![\d:.,]\d)(?=$|[^\s\p{L}\d]|\s+\p{Ll})",
        RegexOptions.CultureInvariant);

    // "16:45 Uhr bis 17:05 Uhr" -> "16:45 bis 17:05 Uhr".
    private static readonly Regex Range = new(
        @"\b(\d{1,2}:\d{2}) Uhr (bis) (\d{1,2}:\d{2}) Uhr\b",
        RegexOptions.CultureInvariant);

    public static string Format(string text, string language)
    {
        if (!language.StartsWith("de", StringComparison.OrdinalIgnoreCase)) return text;
        var result = Time.Replace(text, match =>
        {
            var hour = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            var minute = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
            return minute < 60
                ? string.Create(CultureInfo.InvariantCulture, $"{hour}:{minute:00} Uhr")
                : match.Value;
        });
        return Range.Replace(result, "$1 $2 $3 Uhr");
    }
}
