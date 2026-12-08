using SnapText.Core.Text;

namespace SnapText.Core.Tests;

/// <summary>Ported from the macOS app's SpokenNumbersTests (cmagnussen/blitztext-app, MIT).</summary>
public class SpokenNumbersTests
{
    private static string Format(string text, string language = "de") => SpokenNumbers.Format(text, language);

    private static void Check((string Input, string Expected)[] cases)
    {
        foreach (var (input, expected) in cases)
        {
            Assert.True(expected == Format(input), $"input: {input}\nexpected: {expected}\nactual:   {Format(input)}");
        }
    }

    [Fact]
    public void TheReportedExample()
    {
        Assert.Equal("Das kostet 12500 Franken.", Format("Das kostet zwölftausendfünfhundert Franken."));
    }

    [Fact]
    public void CompoundsWithHundertAndTausend() => Check(
        [
            ("dreihundertzwanzig", "320"),
            ("Es sind dreihundertzwanzig geworden.", "Es sind 320 geworden."),
            ("einhundert", "100"),
            ("zweihundert", "200"),
            ("hundertzwanzig", "120"),
            ("einhunderteins", "101"),
            ("neunhundertneunundneunzig", "999"),
            ("zweitausend", "2000"),
            ("eintausend", "1000"),
            ("zweitausendfünf", "2005"),
            ("zweitausendfünfundzwanzig", "2025"),
            ("zwölftausend", "12000"),
            ("hunderttausend", "100000"),
            ("dreihunderttausend", "300000"),
            ("zweihundertdreitausend", "203000"),
            ("dreihundertzwölftausendvierhundertfünfundfünfzig", "312455"),
            ("neunhundertneunundneunzigtausendneunhundertneunundneunzig", "999999"),
            ("tausendeinhundert", "1100"),
            ("einundzwanzigtausend", "21000"),
        ]);

    [Fact]
    public void YearsSpokenInHundreds() => Check(
        [
            ("neunzehnhundertneunundachtzig", "1989"),
            ("Im Jahr neunzehnhundert war das anders.", "Im Jahr 1900 war das anders."),
        ]);

    [Fact]
    public void SwissSpellingOfTensIsUnderstood() => Check(
        [
            ("dreissigtausend", "30000"),
            ("dreißigtausend", "30000"),
            ("zweihundertdreissig", "230"),
        ]);

    [Fact]
    public void CapitalisedAndSentenceStart() => Check(
        [
            ("Zwölftausendfünfhundert Franken", "12500 Franken"),
            ("Dreihundert Leute kamen.", "300 Leute kamen."),
            ("ZWEIHUNDERT", "200"),
        ]);

    [Fact]
    public void MagnitudesSplitByTheRecognizer() => Check(
        [
            ("zwölftausend fünfhundert Franken", "12500 Franken"),
            ("zwölf tausend fünfhundert Franken", "12500 Franken"),
            ("drei hundert zwanzig", "320"),
            ("hundert zwanzig", "120"),
            ("zwei tausend", "2000"),
            ("zweitausend zwanzig", "2020"),
        ]);

    [Fact]
    public void SplitWordsAreNotMerged() => Check(
        [
            ("fünf zehn Leute", "fünf zehn Leute"),
            ("zwei drei vier", "zwei drei vier"),
            ("zwölftausend fünf Leute", "12000 fünf Leute"),
            ("vierzig fünf", "vierzig fünf"),
        ]);

    [Fact]
    public void ExactMultiplesKeepTheWord() => Check(
        [
            ("zwei Millionen", "2 Millionen"),
            ("zwei Millionen Franken", "2 Millionen Franken"),
            ("eine Million Euro", "1 Million Euro"),
            ("mit einer Million Euro", "mit 1 Million Euro"),
            ("zwanzig Millionen", "20 Millionen"),
            ("zweihundert Millionen", "200 Millionen"),
            ("hundert Millionen Dollar", "100 Millionen Dollar"),
            ("eine Milliarde", "1 Milliarde"),
            ("zwei Milliarden", "2 Milliarden"),
            ("dreihundert Milliarden Euro", "300 Milliarden Euro"),
        ]);

    [Fact]
    public void MillionsWithARemainderAreWrittenInFull() => Check(
        [
            ("zwei Millionen dreihunderttausend", "2300000"),
            ("zwei Millionen dreihunderttausend Euro", "2300000 Euro"),
            ("zwölf Millionen fünfhunderttausend", "12500000"),
            ("zwei Millionen zweihundert", "2000200"),
            ("zwei Milliarden dreihundert Millionen", "2300000000"),
            ("eine Million zweihunderttausend", "1200000"),
        ]);

    [Fact]
    public void MillionsAreLeftAloneWithoutAMultiplier() => Check(
        [
            ("Millionen Menschen", "Millionen Menschen"),
            ("viele Millionen Euro", "viele Millionen Euro"),
            ("ein paar Millionen", "ein paar Millionen"),
            ("eine halbe Million", "eine halbe Million"),
            ("Millionenschaden", "Millionenschaden"),
            ("zwei Millionen vier Personen", "2 Millionen vier Personen"),
        ]);

    [Fact]
    public void PluralMustMatchTheCount() => Check(
        [
            ("zwei Million", "zwei Million"),
            ("eine Millionen", "eine Millionen"),
        ]);

    [Fact]
    public void SmallNumbersBeforeAUnit() => Check(
        [
            ("zwanzig Euro", "20 Euro"),
            ("Das kostet zwanzig Euro.", "Das kostet 20 Euro."),
            ("fünf Prozent", "5 Prozent"),
            ("zwölf Kilometer", "12 Kilometer"),
            ("dreissig Franken", "30 Franken"),
            ("zwei Kilo Mehl", "2 Kilo Mehl"),
            ("achtzehn Grad", "18 Grad"),
            ("zehn Megabyte", "10 Megabyte"),
            ("fünfzig Cent", "50 Cent"),
            ("null Prozent", "0 Prozent"),
            ("einundzwanzig Meter", "21 Meter"),
            ("zwanzig CHF", "20 CHF"),
            ("zwanzig EUR", "20 EUR"),
            ("fünf km", "5 km"),
            ("hundert Prozent", "100 Prozent"),
            ("tausend Euro", "1000 Euro"),
        ]);

    [Fact]
    public void ArticleBeforeAUnitIsOne() => Check(
        [
            ("ein Kilometer", "1 Kilometer"),
            ("Ein Euro", "1 Euro"),
            ("eine Stunde", "eine Stunde"),
            ("einen Euro", "1 Euro"),
            ("ein Prozent", "1 Prozent"),
        ]);

    [Fact]
    public void CurrencyCodeOrSignBeforeTheNumber() => Check(
        [
            ("CHF zwanzig", "CHF 20"),
            ("EUR fünfzig", "EUR 50"),
            ("€ zwanzig", "€ 20"),
            ("$ dreissig", "$ 30"),
            ("Fr. zwanzig", "Fr. 20"),
        ]);

    [Fact]
    public void SymbolAfterTheNumber() => Check(
        [
            ("zwanzig %", "20 %"),
            ("dreissig €", "30 €"),
        ]);

    [Fact]
    public void NumberAfterTheUnitBelongsToIt() => Check(
        [
            ("zwei Euro fünfzig", "zwei Euro fünfzig"),
            ("ein Meter achtzig", "ein Meter achtzig"),
            ("drei Franken zwanzig", "drei Franken zwanzig"),
        ]);

    [Fact]
    public void UnitsInCompoundsAndHyphensStay() => Check(
        [
            ("zwanzig Kilometerstand", "zwanzig Kilometerstand"),
            ("zwanzig Euro-Scheine", "zwanzig Euro-Scheine"),
            ("ein Euro-Stück", "ein Euro-Stück"),
            ("zwei Prozentpunkte", "2 Prozentpunkte"),
        ]);

    [Fact]
    public void RangesAreWrittenAlike() => Check(
        [
            ("zwanzig bis dreissig Euro", "20 bis 30 Euro"),
            ("zwischen fünf und zehn Prozent", "zwischen 5 und 10 Prozent"),
            ("von zwei bis drei Kilometer", "von 2 bis 3 Kilometer"),
            ("fünf bis zehn bis fünfzehn Prozent", "5 bis 10 bis 15 Prozent"),
            ("ein bis zwei Kilometer", "1 bis 2 Kilometer"),
            ("zwanzig bis dreihundert Leute", "20 bis 300 Leute"),
        ]);

    [Fact]
    public void RangesWithoutAUnitStay() => Check(
        [
            ("zwei bis drei Personen", "zwei bis drei Personen"),
            ("zwischen fünf und zehn Leuten", "zwischen fünf und zehn Leuten"),
            ("fünf und zehn Euro", "fünf und 10 Euro"),
        ]);

    [Fact]
    public void DecimalsWithAUnit() => Check(
        [
            ("drei Komma fünf Prozent", "3,5 Prozent"),
            ("Das sind drei Komma fünf Prozent mehr.", "Das sind 3,5 Prozent mehr."),
            ("null Komma fünf Prozent", "0,5 Prozent"),
            ("zwei Komma null fünf Prozent", "2,05 Prozent"),
            ("zwölf Komma fünf Kilometer", "12,5 Kilometer"),
            ("eins Komma fünf Liter", "1,5 Liter"),
            ("zwei Komma fünf Millionen Euro", "2,5 Millionen Euro"),
            ("drei Komma eins vier Milliarden", "3,14 Milliarden"),
            ("hundertzwanzig Komma fünf Euro", "120,5 Euro"),
            ("drei bis vier Komma fünf Prozent", "3 bis 4,5 Prozent"),
        ]);

    [Fact]
    public void TheModelsCommaIsTheDecimalComma() => Check(
        [
            ("Drei, fünf Prozent.", "3,5 Prozent."),
            ("drei, fünf Prozent", "3,5 Prozent"),
            ("Das sind drei, fünf Prozent mehr.", "Das sind 3,5 Prozent mehr."),
            ("Null, fünf Prozent.", "0,5 Prozent."),
            ("Zwölf, fünf Kilometer", "12,5 Kilometer"),
            ("Hundertzwanzig, fünf Euro", "120,5 Euro"),
            ("Drei, fünf %", "3,5 %"),
            ("Zwei, fünf Liter Wasser", "2,5 Liter Wasser"),
            ("Eins, fünf Prozent", "1,5 Prozent"),
            ("Drei, Komma, fünf Prozent.", "3,5 Prozent."),
            ("Drei Komma, fünf Prozent.", "3,5 Prozent."),
            ("Drei, Komma fünf Prozent.", "3,5 Prozent."),
            ("Drei Komma fünf Prozent.", "3,5 Prozent."),
            ("Zwei, Komma fünf Millionen Euro", "2,5 Millionen Euro"),
            ("Zwei, Komma null fünf Prozent", "2,05 Prozent"),
            ("3, 5 Prozent", "3,5 Prozent"),
            ("3 Komma 5 Prozent", "3,5 Prozent"),
            ("Das sind 12, 5 Kilometer.", "Das sind 12,5 Kilometer."),
            ("3,5 Prozent", "3,5 Prozent"),
        ]);

    [Fact]
    public void ListsAndPlainCommasStay() => Check(
        [
            ("drei, fünf, sieben Äpfel", "drei, fünf, sieben Äpfel"),
            ("Drei, fünf Äpfel", "Drei, fünf Äpfel"),
            ("drei, fünf Personen", "drei, fünf Personen"),
            ("zwei, drei, vier Prozent", "zwei, drei, 4 Prozent"),
            ("3, 5, 7 Prozent", "3, 5, 7 Prozent"),
            ("3, 5 Äpfel", "3, 5 Äpfel"),
            ("Ich habe drei, fünf Minuten Zeit.", "Ich habe drei, fünf Minuten Zeit."),
            ("drei, fünfzig Euro", "drei, 50 Euro"),
            ("Eins, zwei, drei Euro", "Eins, zwei, 3 Euro"),
            ("ein, fünf Prozent", "ein, 5 Prozent"),
            ("drei, fünf Euro fünfzig", "drei, fünf Euro fünfzig"),
        ]);

    [Fact]
    public void DecimalsWithoutAUnitStay() => Check(
        [
            ("drei Komma fünf", "drei Komma fünf"),
            ("Version drei Komma fünf ist da.", "Version drei Komma fünf ist da."),
            ("drei Komma fünf Wasser", "drei Komma fünf Wasser"),
        ]);

    [Fact]
    public void UnreadableDecimalsStayAsSaid() => Check(
        [
            ("drei Komma fünfzig Euro", "drei Komma fünfzig Euro"),
            ("dreihundert Komma fünfhundert Euro", "dreihundert Komma fünfhundert Euro"),
            ("dreihundert Komma", "dreihundert Komma"),
            ("Hallo Komma wie geht es dir", "Hallo Komma wie geht es dir"),
        ]);

    [Fact]
    public void SmallStandaloneNumbersStay() => Check(
        [
            ("zwei Personen", "zwei Personen"),
            ("Wir sind zu dritt, nicht zu viert.", "Wir sind zu dritt, nicht zu viert."),
            ("eins", "eins"),
            ("einer", "einer"),
            ("ein Haus", "ein Haus"),
            ("eine Frau", "eine Frau"),
            ("zehn Minuten", "zehn Minuten"),
            ("vierundzwanzig Stunden", "vierundzwanzig Stunden"),
            ("zwölf Uhr", "zwölf Uhr"),
            ("fünf Uhr dreißig", "fünf Uhr dreißig"),
            ("neunundneunzig", "neunundneunzig"),
            ("Die drei Fragezeichen", "Die drei Fragezeichen"),
            ("null Ahnung", "null Ahnung"),
            ("Ich habe zwanzig Mails bekommen.", "Ich habe zwanzig Mails bekommen."),
        ]);

    [Fact]
    public void OrdinalsAndIdiomsStay() => Check(
        [
            ("auf einen Blick", "auf einen Blick"),
            ("zweimal", "zweimal"),
            ("dreimal so viel", "dreimal so viel"),
            ("das zweite Mal", "das zweite Mal"),
            ("der zwanzigste Mai", "der zwanzigste Mai"),
            ("zweihundertste", "zweihundertste"),
            ("tausendste", "tausendste"),
            ("zweitausendster Besucher", "zweitausendster Besucher"),
            ("Ein Drittel der Leute", "Ein Drittel der Leute"),
            ("Einer von zehn", "Einer von zehn"),
            ("Das ist die Nummer eins.", "Das ist die Nummer eins."),
            ("Hunderte Menschen", "Hunderte Menschen"),
            ("Tausende Euro", "Tausende Euro"),
            ("hundertprozentig sicher", "hundertprozentig sicher"),
            ("tausendfach", "tausendfach"),
            ("hundertmal", "hundertmal"),
            ("Dreitausender", "Dreitausender"),
            ("tausendundeine Nacht", "tausendundeine Nacht"),
            ("hunderteinhalb", "hunderteinhalb"),
        ]);

    [Fact]
    public void BareHundertAndTausendNeedAUnit() => Check(
        [
            ("tausend Dank", "tausend Dank"),
            ("Tausend Dank für alles", "Tausend Dank für alles"),
            ("hundert Gründe", "hundert Gründe"),
            ("Hundert", "Hundert"),
        ]);

    [Fact]
    public void NumbersGluedToOtherCharactersStay() => Check(
        [
            ("Zwanzig-Euro-Schein", "Zwanzig-Euro-Schein"),
            ("dreihundert-Franken-Note", "dreihundert-Franken-Note"),
            ("tausend@firma.de", "tausend@firma.de"),
            ("www.zweitausend.de", "www.zweitausend.de"),
            ("tausend/zwanzig", "tausend/zwanzig"),
            ("zweihundert2", "zweihundert2"),
        ]);

    [Fact]
    public void DigitsAreLeftAlone() => Check(
        [
            ("20 Euro", "20 Euro"),
            ("12500 Franken", "12500 Franken"),
            ("12.500 Franken", "12.500 Franken"),
            ("3,5 Prozent", "3,5 Prozent"),
            ("2 Millionen", "2 Millionen"),
        ]);

    [Fact]
    public void SeveralNumbersInOneText()
    {
        Assert.Equal("Das Budget ist 2 Millionen Franken, davon 20 Prozent für Marketing und 300 Euro für Kaffee.", Format("Das Budget ist zwei Millionen Franken, davon zwanzig Prozent für Marketing und dreihundert Euro für Kaffee."));
        Assert.Equal("Wir haben zwei Personen, aber 12000 Euro und zehn Minuten.", Format("Wir haben zwei Personen, aber zwölftausend Euro und zehn Minuten."));
    }

    [Fact]
    public void MultipleLines()
    {
        Assert.Equal("Erstens 20 Euro.\nZweitens 300 Franken.", Format("Erstens zwanzig Euro.\nZweitens dreihundert Franken."));
    }

    [Fact]
    public void TextWithoutNumbersIsUntouched()
    {
        const string text = "Wir treffen uns morgen im Büro.\n\nDanach gehen wir essen.";
        Assert.Equal(text, Format(text));
        Assert.Equal("", Format(""));
        Assert.Equal("   ", Format("   "));
    }

    [Fact]
    public void DecomposedUmlautsAreRead()
    {
        Assert.Equal("5 Prozent", Format("fu\u0308nf Prozent"));
    }

    [Fact]
    public void OnlyGerman()
    {
        Assert.Equal("zwölftausendfünfhundert Franken", Format("zwölftausendfünfhundert Franken", "en"));
        Assert.Equal("twelve thousand five hundred francs", Format("twelve thousand five hundred francs", "en"));
        Assert.Equal("twenty euros", Format("twenty euros", "en"));
        Assert.Equal("zwanzig Euro", Format("zwanzig Euro", "en-US"));
        Assert.Equal("20 Euro", Format("zwanzig Euro", "de-CH"));
        Assert.Equal("20 Euro", Format("zwanzig Euro", "DE"));
    }

    [Fact]
    public void EnglishWordsAreNeverNumbers() => Check(
        [
            ("one hundred", "one hundred"),
            ("a thousand times", "a thousand times"),
            ("five percent", "five percent"),
        ]);

    // MARK: Whole pipeline

    private static TranscriptPostProcessor Processor(string language = "de") => new() { Language = language };

    [Fact]
    public void PipelineStandardGerman()
    {
        Assert.Equal("Das kostet 12500 Franken.", Processor().Process("Das kostet zwölftausendfünfhundert Franken."));
    }

    [Fact]
    public void PipelineModelCommaAsDecimalComma()
    {
        Assert.Equal("3,5 Prozent.", Processor().Process("Drei, fünf Prozent."));
        Assert.Equal("2,50 Franken.", Processor().Process("Zwei Komma fünf null Franken."));
        Assert.Equal("Wir kaufen drei, fünf, sieben Äpfel.", Processor().Process("Wir kaufen drei, fünf, sieben Äpfel."));
    }

    [Fact]
    public void PipelineKeepsSmallNumbersAsWords()
    {
        Assert.Equal("Wir sind zwei Personen.", Processor().Process("Wir sind zwei Personen."));
    }

    [Fact]
    public void PipelineEnglishAndOtherLanguagesAreUntouched()
    {
        Assert.Equal("It costs zwölftausendfünfhundert Franken.", Processor("en").Process("It costs zwölftausendfünfhundert Franken."));
        Assert.Equal("zwanzig Euro", Processor("other").Process("zwanzig Euro"));
    }

    [Fact]
    public void PipelineRunsAfterFixedReplacements()
    {
        var p = Processor();
        p.Replacements = [new TermReplacement("zwanzig euro", "20 €")];
        Assert.Equal("Das kostet 20 €.", p.Process("Das kostet zwanzig Euro."));
    }

    [Fact]
    public void PipelineTimesAreStillTimes()
    {
        Assert.Equal(
            "Der Slot ist von 16:45 bis 17:05 Uhr und kostet 20 Euro.",
            Processor().Process("Der Slot ist von 16 Uhr 45 bis 17 Uhr 5 und kostet zwanzig Euro."));
    }
}
