using System.Collections.Generic;
using RudeDialogueChoices;
using Xunit;

public class DayStateCodecTests
{
    [Fact]
    public void SerializeAndParseRoundTripNamesWithSeparators()
    {
        var names = new List<string> { "Abigail", "Mr. Qi|Test", "Mme. 100%" };
        string text = DayStateCodec.Serialize(123, names);

        Assert.True(DayStateCodec.TryParse(text, out int day, out List<string> parsed));
        Assert.Equal(123, day);
        Assert.Equal(names, parsed);
    }

    [Fact]
    public void SerializeEmptyDayHasNoTrailingNames()
    {
        string text = DayStateCodec.Serialize(7, new List<string>());
        Assert.Equal("7", text);
        Assert.True(DayStateCodec.TryParse(text, out int day, out List<string> parsed));
        Assert.Equal(7, day);
        Assert.Empty(parsed);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-a-day|Abigail")]
    [InlineData("-1|Abigail")]
    [InlineData("   ")]
    public void MalformedStateIsRejected(string? text)
    {
        Assert.False(DayStateCodec.TryParse(text, out _, out _));
    }

    [Fact]
    public void RestoreAppliesStateOnlyForTheCurrentDay()
    {
        var tracker = new DailyReplyTracker();
        string saved = DayStateCodec.Serialize(12, new[] { "Abigail" });

        Assert.True(DayStateCodec.TryRestore(tracker, 12, saved));
        Assert.False(tracker.ObserveTalked("Abigail"));
        Assert.True(tracker.ObserveTalked("Sam"));

        tracker.ObserveTalked("Abigail");
        Assert.False(DayStateCodec.TryRestore(tracker, 13, saved));
        Assert.False(tracker.HasPending);
        Assert.True(tracker.ObserveTalked("Abigail"));
    }

    [Fact]
    public void HeartEventNamesRoundTripThroughTheSameCodec()
    {
        string text = DayStateCodec.Serialize(42, new[] { "Abigail", "Sam" });
        Assert.True(DayStateCodec.TryParse(text, out int day, out List<string> names));
        Assert.Equal(42, day);
        Assert.Equal(new[] { "Abigail", "Sam" }, names);
    }

    [Fact]
    public void RestoreWithMissingStateClearsTracker()
    {
        var tracker = new DailyReplyTracker();
        tracker.ObserveTalked("Sam");
        Assert.False(DayStateCodec.TryRestore(tracker, 1, null));
        Assert.False(tracker.HasPending);
        Assert.True(tracker.ObserveTalked("Sam"));
    }
}
