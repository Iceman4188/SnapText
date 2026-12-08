using System.Text.RegularExpressions;

namespace SnapText.Core.Text;

/// <summary>
/// Writes dictated e-mail addresses as addresses: "test at outlook punkt com" or
/// "max punkt meier ät firma.de" become "test@outlook.com" and "max.meier@firma.de".
/// Only text that ends in a known top-level domain is touched, so an "at" in a normal
/// sentence stays as it is. Ported from the macOS Blitztext app (cmagnussen/blitztext-app, MIT);
/// the Mac version asks Apple's language recognizer whether the text around an address is
/// English, here a small word list decides.
/// </summary>
public static class SpokenEmailAddress
{
    private static readonly string[] TopLevelDomains =
    [
        "com", "de", "net", "org", "io", "eu", "at", "ch", "info", "biz", "co", "uk", "fr", "it",
        "es", "nl", "be", "dk", "se", "no", "fi", "pl", "cz", "app", "ai", "dev", "me", "tv", "email",
    ];

    /// <summary>
    /// Words that make the next "Punkt" the noun at the start of a sentence ("Letzter Punkt"),
    /// so they cannot become the first part of an address. Inside a sentence the case tells:
    /// a lowercase word before a capital "Punkt" ("ein wichtiger Punkt").
    /// </summary>
    private static readonly string[] NounMarkers =
    [
        "der", "den", "dem", "des", "ein", "einen", "einem", "kein", "keinen", "dieser", "diesen",
        "jeder", "jeden", "welcher", "erster", "zweiter", "dritter", "letzter", "nächster",
        "wichtiger", "weiterer", "anderer", "neuer", "offener", "springender", "toter",
    ];

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(1);

    private static readonly Regex Pattern = BuildPattern();

    private static readonly Regex AnyDot = new(@"\s+(?:punkt|dot)\s+|\s*\.\s*",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Timeout);

    private static readonly Regex Words = new(@"\p{L}+", RegexOptions.CultureInvariant);

    private static Regex BuildPattern()
    {
        // A label: letters, digits and the characters addresses use inside a name.
        const string label = @"[\p{L}\p{N}_%+-]+";
        const string spokenDot = @"\s+(?:punkt|dot)\s+";
        var markers = string.Join("|", NounMarkers);
        // Before the "at" a written dot must not have spaces, or a sentence end would join
        // the address. A label followed by a spoken dot must not make it the noun "Punkt".
        var noun = $@"(?:{markers}){spokenDot}|(?-i:\p{{Ll}}[\p{{L}}\p{{N}}_%+-]*\s+Punkt\s)";
        var local = $@"(?:(?!{noun}){label}(?:{spokenDot}|\.))*{label}";
        const string at = @"\s+(?:at|ät)\s+|\s*@\s*";
        var tld = string.Join("|", TopLevelDomains);
        // Recognizers sometimes put a space next to the last dot ("outlook. com"). After such a
        // dot the top-level domain has to be lowercase or end the text, because a capital letter
        // there usually starts the next sentence ("at this. It is").
        var spacedEnd = $@"(?:\s\.\s?|\.\s)(?:(?-i:(?:{tld}))|(?:{tld})(?=[.!?]?\s*$))";
        var domain = $@"{label}(?:(?:{spokenDot}|\.){label})*(?:(?:{spokenDot}|\.)(?:{tld})|{spacedEnd})";
        var address = $@"(?<![\p{{L}}\p{{N}}_%+.@-])({local})({at})({domain})(?![\p{{L}}\p{{N}}])";
        return new Regex(address, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Timeout);
    }

    public static string Format(string text)
    {
        List<Match> matches;
        try
        {
            matches = Pattern.Matches(text).ToList();
        }
        catch (RegexMatchTimeoutException)
        {
            return text;
        }
        if (matches.Count == 0) return text;

        // A plain "at" is an ordinary word in English ("find us at example.com"), so it only
        // counts outside English text. The text around the addresses decides; a dictation that
        // is just an address counts as one.
        var english = IsEnglish(RemoveMatches(text, matches));

        var result = text;
        // Back to front, so earlier positions stay valid.
        for (var k = matches.Count - 1; k >= 0; k--)
        {
            var match = matches[k];
            if (english && match.Groups[2].Value.Trim().Equals("at", StringComparison.OrdinalIgnoreCase)) continue;
            var address = Joined(match.Groups[1].Value) + "@" + Joined(match.Groups[3].Value);
            result = result.Remove(match.Index, match.Length).Insert(match.Index, address.ToLowerInvariant());
        }
        return result;
    }

    /// <summary>"max punkt meier" or "outlook . com" without spaces and with written dots.</summary>
    private static string Joined(string part) => AnyDot.Replace(part, ".").Replace(" ", "");

    private static string RemoveMatches(string text, List<Match> matches)
    {
        var context = text;
        for (var k = matches.Count - 1; k >= 0; k--)
        {
            context = context.Remove(matches[k].Index, matches[k].Length).Insert(matches[k].Index, " ");
        }
        return context;
    }

    // Short, frequent words that tell the two languages apart. Words both languages use the
    // same way ("in", "info", "at") are on neither list.
    private static readonly HashSet<string> EnglishWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "the", "a", "is", "are", "was", "were", "be", "been", "to", "of", "and", "or", "on", "for",
        "with", "from", "by", "you", "your", "we", "our", "i", "me", "my", "us", "it", "its", "this",
        "that", "these", "those", "can", "could", "will", "would", "should", "please", "find", "more",
        "available", "reach", "contact", "send", "write", "here", "there", "out", "about", "just",
        "not", "have", "has", "do", "does", "look", "home", "great", "it's", "thanks",
    };

    private static readonly HashSet<string> GermanWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "der", "die", "das", "ein", "eine", "einen", "ist", "sind", "war", "und", "oder", "an", "mit",
        "für", "von", "zu", "bitte", "ich", "du", "wir", "sie", "er", "es", "schreib", "schreibe",
        "nicht", "auch", "den", "dem", "des", "im", "auf", "bei", "danke", "hier", "mir", "mich",
        "uns", "dann", "geht", "los", "treffen", "heißt", "letzte", "wichtiger", "punkt",
    };

    /// <summary>True when more of the words are typically English than typically German.</summary>
    internal static bool IsEnglish(string text)
    {
        var english = 0;
        var german = 0;
        foreach (Match word in Words.Matches(text))
        {
            if (EnglishWords.Contains(word.Value)) english++;
            if (GermanWords.Contains(word.Value)) german++;
        }
        return english > 0 && english > german;
    }
}
