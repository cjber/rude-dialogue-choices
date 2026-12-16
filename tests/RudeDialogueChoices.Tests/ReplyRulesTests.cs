using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using RudeDialogueChoices;
using Xunit;

public class ReplyRulesTests
{
    [Fact]
    public void DefaultsMakeRudeCostMoreThanDismissive()
    {
        var config = new ModConfig();
        Assert.Equal(0, ReplyRules.FriendshipDelta(config, ReplyTone.Polite));
        Assert.Equal(-40, ReplyRules.FriendshipDelta(config, ReplyTone.Dismissive));
        Assert.Equal(-100, ReplyRules.FriendshipDelta(config, ReplyTone.Rude));
    }

    [Fact]
    public void DefaultConfigMatchesDocumentedValues()
    {
        var config = new ModConfig();
        Assert.True(config.Enabled);
        Assert.Equal(1.0, config.ChanceToAsk);
        Assert.Equal(0, config.PoliteFriendship);
        Assert.Equal(-40, config.DismissiveFriendship);
        Assert.Equal(-100, config.RudeFriendship);
        Assert.True(config.ShowEmote);
        Assert.Empty(config.ExcludedNpcs);
    }

    [Fact]
    public void ReplyChoicesAreThreeTonesInOrder()
    {
        Assert.Equal(new[] { ReplyTone.Polite, ReplyTone.Dismissive, ReplyTone.Rude }, ReplyRules.Tones.ToArray());
    }

    [Fact]
    public void TrackerAsksEachVillagerOncePerDay()
    {
        var tracker = new DailyReplyTracker();
        Assert.True(tracker.ObserveTalked("Abigail"));
        Assert.False(tracker.ObserveTalked("Abigail"));
        Assert.True(tracker.HasPending);
        Assert.Equal("Abigail", tracker.TakeNext());
        Assert.False(tracker.HasPending);
        Assert.Null(tracker.TakeNext());
        Assert.False(tracker.ObserveTalked("Abigail"));

        Assert.True(tracker.ObserveTalked("Sam"));
        tracker.Reset();
        Assert.False(tracker.HasPending);
        Assert.True(tracker.ObserveTalked("Abigail"));
    }

    [Fact]
    public void FriendshipDeltaUsesConfig()
    {
        var config = new ModConfig { PoliteFriendship = 10, DismissiveFriendship = -5, RudeFriendship = -250 };
        Assert.Equal(10, ReplyRules.FriendshipDelta(config, ReplyTone.Polite));
        Assert.Equal(-5, ReplyRules.FriendshipDelta(config, ReplyTone.Dismissive));
        Assert.Equal(-250, ReplyRules.FriendshipDelta(config, ReplyTone.Rude));
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void ShouldAskNeedsEnabled(bool enabled, bool expected)
    {
        var config = new ModConfig { Enabled = enabled };
        Assert.Equal(expected, ReplyRules.ShouldAsk(config, "Abigail", 0.5));
    }

    [Fact]
    public void ExcludedNpcsAreNeverAskedCaseInsensitive()
    {
        var config = new ModConfig { ExcludedNpcs = new List<string> { "krobus" } };
        Assert.False(ReplyRules.ShouldAsk(config, "Krobus", 0.0));
        Assert.True(ReplyRules.ShouldAsk(config, "Linus", 0.0));
    }

    [Theory]
    [InlineData(0.0, 0.0, false)]
    [InlineData(0.5, 0.49, true)]
    [InlineData(0.5, 0.5, false)]
    [InlineData(1.0, 0.999, true)]
    public void ChanceToAskGatesOnRoll(double chance, double roll, bool expected)
    {
        var config = new ModConfig { ChanceToAsk = chance };
        Assert.Equal(expected, ReplyRules.ShouldAsk(config, "Sam", roll));
    }

    [Fact]
    public void PickIndexIsStableAndInRange()
    {
        for (int day = 1; day < 200; day++)
        {
            int a = ReplyRules.PickIndex(3, "Haley", day, ReplyTone.Rude);
            Assert.InRange(a, 0, 2);
            Assert.Equal(a, ReplyRules.PickIndex(3, "Haley", day, ReplyTone.Rude));
        }
        var seen = Enumerable.Range(1, 60).Select(d => ReplyRules.PickIndex(3, "Haley", d, ReplyTone.Rude)).Distinct().Count();
        Assert.Equal(3, seen);
    }

    [Fact]
    public void StableHashMatchesFnv1a()
    {
        Assert.Equal(2166136261u, ReplyRules.StableHash(""));
        Assert.Equal(0xE40C292Cu, ReplyRules.StableHash("a"));
    }

    [Fact]
    public void ToneKeysRoundTrip()
    {
        foreach (ReplyTone tone in ReplyRules.Tones)
        {
            Assert.True(ReplyRules.TryParseTone(tone.ToString(), out ReplyTone parsed));
            Assert.Equal(tone, parsed);
        }
        Assert.False(ReplyRules.TryParseTone("7", out _));
        Assert.False(ReplyRules.TryParseTone("polite", out _));
        Assert.False(ReplyRules.TryParseTone(null, out _));
    }

    [Fact]
    public void PortraitAndEmoteMatchTone()
    {
        Assert.Equal("$h", ReplyRules.Portrait(ReplyTone.Polite));
        Assert.Equal("$s", ReplyRules.Portrait(ReplyTone.Dismissive));
        Assert.Equal("$a", ReplyRules.Portrait(ReplyTone.Rude));
        Assert.Null(ReplyRules.Emote(ReplyTone.Polite, true));
        Assert.Equal(28, ReplyRules.Emote(ReplyTone.Dismissive, true));
        Assert.Equal(12, ReplyRules.Emote(ReplyTone.Rude, true));
        Assert.Null(ReplyRules.Emote(ReplyTone.Rude, false));
    }

    [Fact]
    public void TranslationsCoverEveryToneAndLine()
    {
        string path = Path.Combine(RepoRoot(), "RudeDialogueChoices", "i18n", "default.json");
        var keys = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path))!;
        Assert.Contains("{{name}}", keys["question"]);
        foreach (ReplyTone tone in ReplyRules.Tones)
            for (int i = 0; i < 3; i++)
            {
                Assert.False(string.IsNullOrWhiteSpace(keys[$"reply.{tone}.{i}"]));
                Assert.False(string.IsNullOrWhiteSpace(keys[$"reaction.{tone}.{i}"]));
            }
        Assert.DoesNotContain(keys.Values, v => v.Contains('\u2014') || v.Contains('\u2013') || v.Contains('$') || v.Contains('#'));
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(System.AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "AGENTS.md")))
            dir = dir.Parent;
        return dir!.FullName;
    }
}
