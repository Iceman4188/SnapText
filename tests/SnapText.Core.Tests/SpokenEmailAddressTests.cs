using SnapText.Core.Text;

namespace SnapText.Core.Tests;

/// <summary>Ported from the macOS app's SpokenEmailAddressTests (cmagnussen/blitztext-app, MIT).</summary>
public class SpokenEmailAddressTests
{
    private static string Format(string text) => SpokenEmailAddress.Format(text);

    private static void Unchanged(params string[] sentences)
    {
        foreach (var sentence in sentences) Assert.Equal(sentence, Format(sentence));
    }

    [Fact]
    public void SpokenAtBeforeWrittenDomain() =>
        Assert.Equal("Das ist ein test@outlook.com", Format("Das ist ein Test at outlook.com"));

    [Fact]
    public void SpokenDots()
    {
        Assert.Equal("Schreib an max.meier@firma.de bitte", Format("Schreib an max punkt meier at firma punkt de bitte"));
        Assert.Equal("info@example.com", Format("info ät example dot com"));
    }

    [Fact]
    public void WrittenAtSignWithSpaces() => Assert.Equal("an paul@example.com", Format("an paul @ example.com"));

    [Fact]
    public void KeepsSentenceEndOutsideTheAddress() =>
        Assert.Equal("Danke. test@outlook.com.", Format("Danke. test at outlook.com."));

    [Fact]
    public void RecognizerSpaceAfterTheDot() => Assert.Equal("test@outlook.com", Format("test at outlook. com"));

    [Fact]
    public void LeavesOrdinaryAtAlone() => Unchanged(
        "Wir treffen uns at home und dann geht's los.",
        "Look at this, it is great.",
        "Die Domain heißt outlook punkt com.");

    [Fact]
    public void SentenceEndIsNoDot()
    {
        Unchanged(
            "Look at this. It is great.",
            "Look at me. No way, I said.",
            "Er war at home. De facto blieb er da.");
        // At the very end a capital top-level domain still counts.
        Assert.Equal("test@outlook.com.", Format("Test at outlook. Com."));
    }

    [Fact]
    public void EnglishAtBeforeAWebsite()
    {
        Unchanged(
            "Find us at example.com",
            "It is available at apple.com.",
            "More info at example.com",
            "You can reach me at paul at example dot com");
        // A written @ is an address in every language.
        Assert.Equal("Write to paul@example.com", Format("Write to paul @ example.com"));
    }

    [Fact]
    public void PunktAsNoun()
    {
        Assert.Equal("Wichtiger Punkt info@firma.de", Format("Wichtiger Punkt info at firma punkt de"));
        Assert.Equal("Der letzte Punkt info@firma.de", Format("Der letzte Punkt info at firma punkt de"));
        Assert.Equal("paul.stegmann@example.com", Format("Paul Punkt Stegmann at Example Punkt com"));
    }

    [Fact]
    public void OnlyAnAddress()
    {
        Assert.Equal("test@outlook.com", Format("Test at outlook.com"));
        Assert.Equal("paul@example.com", Format("Paul at example.com"));
    }

    [Fact]
    public void TwoAddresses() => Assert.Equal("a@b.de und c@d.com", Format("a at b punkt de und c at d punkt com"));

    [Fact]
    public void PipelineWritesAddresses() =>
        Assert.Equal(
            "Schreib an max.meier@firma.de bitte",
            new TranscriptPostProcessor { Language = "de" }.Process("Schreib an max punkt meier at firma punkt de bitte"));
}
