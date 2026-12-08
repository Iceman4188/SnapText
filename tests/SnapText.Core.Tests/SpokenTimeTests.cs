using SnapText.Core.Text;

namespace SnapText.Core.Tests;

/// <summary>Ported from the macOS app's SpokenTimeTests (cmagnussen/blitztext-app, MIT).</summary>
public class SpokenTimeTests
{
    private static string Format(string text, string language = "de") => SpokenTime.Format(text, language);

    [Fact]
    public void TheFeedbackExample() =>
        Assert.Equal("Der Slot ist von 16:45 bis 17:05 Uhr.", Format("Der Slot ist von 16 Uhr 45 bis 17 Uhr 5."));

    [Fact]
    public void SingleTimes()
    {
        Assert.Equal("Wir treffen uns um 9:30 Uhr im Büro.", Format("Wir treffen uns um 9 Uhr 30 im Büro."));
        Assert.Equal("Abfahrt 23:00 Uhr", Format("Abfahrt 23 Uhr 0"));
        Assert.Equal("um 10:30 Uhr treffen wir uns", Format("um 10 Uhr 30 treffen wir uns"));
    }

    [Fact]
    public void FullHoursAndCountsStay()
    {
        Assert.Equal("Wir treffen uns um 10 Uhr.", Format("Wir treffen uns um 10 Uhr."));
        Assert.Equal("um 10 Uhr 3 Personen", Format("um 10 Uhr 3 Personen"));
        Assert.Equal("um 10 Uhr 5 Minuten später", Format("um 10 Uhr 5 Minuten später"));
    }

    [Fact]
    public void InvalidValuesStay()
    {
        Assert.Equal("um 25 Uhr 10", Format("um 25 Uhr 10"));
        Assert.Equal("um 10 Uhr 75", Format("um 10 Uhr 75"));
        Assert.Equal("Seite 1.10 Uhr 5", Format("Seite 1.10 Uhr 5"));
    }

    [Fact]
    public void RangeWithFullHourKeepsBothUhr() =>
        Assert.Equal("von 16 Uhr bis 17:30 Uhr", Format("von 16 Uhr bis 17 Uhr 30"));

    [Fact]
    public void OnlyGerman() => Assert.Equal("at 16 Uhr 45", Format("at 16 Uhr 45", "en"));
}
