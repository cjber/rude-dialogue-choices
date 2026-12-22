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
        Assert.True(config.PersonalityDeltas);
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
        Assert.True(tracker.TryTakeNext(_ => true, out string? name));
        Assert.Equal("Abigail", name);
        Assert.False(tracker.HasPending);
        Assert.False(tracker.TryTakeNext(_ => true, out _));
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
        Assert.Equal("$h", ReplyRules.Portrait(ReplyTone.Polite, "Abigail"));
        Assert.Equal("$s", ReplyRules.Portrait(ReplyTone.Dismissive, "Abigail"));
        Assert.Equal("$a", ReplyRules.Portrait(ReplyTone.Rude, "Abigail"));
        // No angry face in these vanilla sheets.
        foreach (string name in new[] { "Jas", "Jodi", "Pam", "Pierre" })
            Assert.Equal("$u", ReplyRules.Portrait(ReplyTone.Rude, name));
        Assert.Equal("$s", ReplyRules.Portrait(ReplyTone.Rude, "Marnie"));
        Assert.Null(ReplyRules.Emote(ReplyTone.Polite, true));
        Assert.Equal(28, ReplyRules.Emote(ReplyTone.Dismissive, true));
        Assert.Equal(12, ReplyRules.Emote(ReplyTone.Rude, true));
        Assert.Null(ReplyRules.Emote(ReplyTone.Rude, false));
    }

    [Fact]
    public void TranslationsCoverEveryVillagerAndVariant()
    {
        string path = Path.Combine(RepoRoot(), "RudeDialogueChoices", "i18n", "default.json");
        var keys = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path))!;
        Assert.Contains("{{name}}", keys["question"]);
        foreach (ReplyTone tone in ReplyRules.Tones)
        {
            for (int i = 0; i < ReplyRules.NormalLineCount; i++)
            {
                foreach (string voice in new[] { "generic" }.Concat(NpcProfiles.VillagerNames))
                {
                    Assert.False(string.IsNullOrWhiteSpace(keys[$"reply.{voice}.{tone}.{i}"]));
                    Assert.False(string.IsNullOrWhiteSpace(keys[$"reaction.{voice}.{tone}.{i}"]));
                }
            }
            foreach (string voice in new[] { "generic" }.Concat(NpcProfiles.VillagerNames))
            {
                Assert.False(string.IsNullOrWhiteSpace(keys[$"festival.reply.{voice}.{tone}"]));
                Assert.False(string.IsNullOrWhiteSpace(keys[$"festival.reaction.{voice}.{tone}"]));
                Assert.False(string.IsNullOrWhiteSpace(keys[$"heart.reply.{voice}.{tone}"]));
                Assert.False(string.IsNullOrWhiteSpace(keys[$"heart.reaction.{voice}.{tone}"]));
            }
            foreach (string voice in new[] { "generic" }.Concat(NpcProfiles.CloseVillagerNames))
                Assert.False(string.IsNullOrWhiteSpace(keys[$"reaction.{voice}.{tone}.close"]));
        }
        foreach (string key in new[]
        {
            "config.section.general", "config.enabled.name", "config.enabled.tooltip",
            "config.chance.name", "config.chance.tooltip", "config.section.replies",
            "config.polite.name", "config.polite.tooltip", "config.dismissive.name",
            "config.dismissive.tooltip", "config.rude.name", "config.rude.tooltip",
            "config.personality.name", "config.personality.tooltip",
            "config.emote.name", "config.emote.tooltip", "config.excluded.name", "config.excluded.tooltip"
        })
            Assert.False(string.IsNullOrWhiteSpace(keys[key]));
        foreach (var pair in keys)
        {
            Assert.DoesNotContain("\u2014", pair.Value);
            Assert.DoesNotContain("\u2013", pair.Value);
            if (pair.Key.StartsWith("question"))
                continue;
            Assert.DoesNotContain("$", pair.Value);
            Assert.DoesNotContain("#", pair.Value);
            Assert.DoesNotContain("{{", pair.Value);
        }
    }

    [Fact]
    public void ApologiesDoNotNameADay()
    {
        // A grudge lasts two or four days, so the apology cannot say when the reply happened.
        string path = Path.Combine(RepoRoot(), "RudeDialogueChoices", "i18n", "default.json");
        var keys = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path))!;
        foreach (var pair in keys.Where(p => p.Key.Contains(".Apologise")))
            Assert.DoesNotContain("yesterday", pair.Value, System.StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void VillagerLinesAreNotSharedBetweenVillagers()
    {
        string path = Path.Combine(RepoRoot(), "RudeDialogueChoices", "i18n", "default.json");
        var keys = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path))!;
        var seen = new Dictionary<string, string>();
        foreach (var pair in keys)
        {
            if (!pair.Key.StartsWith("reply.") && !pair.Key.StartsWith("reaction.") && !pair.Key.StartsWith("festival.") && !pair.Key.StartsWith("heart."))
                continue;
            if (pair.Key.Contains(".generic."))
                continue;
            if (seen.TryGetValue(pair.Value, out string? other))
                Assert.Fail($"'{pair.Value}' is used by both {other} and {pair.Key}.");
            seen[pair.Value] = pair.Key;
        }
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void CanTrackTalkNeedsNoEvent(bool eventUp, bool expected)
    {
        Assert.Equal(expected, ReplyRules.CanTrackTalk(eventUp));
        Assert.Equal(expected, ReplyRules.CanOffer(eventUp, dialogueUp: false, menuOpen: false, canMove: true));
    }

    [Fact]
    public void CanOfferNeedsPlayerFree()
    {
        Assert.True(ReplyRules.CanOffer(false, false, false, true));
        Assert.False(ReplyRules.CanOffer(false, true, false, true));
        Assert.False(ReplyRules.CanOffer(false, false, true, true));
        Assert.False(ReplyRules.CanOffer(false, false, false, false));
        Assert.False(ReplyRules.CanOffer(true, false, false, true));
    }

    [Theory]
    [InlineData("Abigail", ReplyTone.Rude, 1, true, ReplyContext.Normal, "reaction.Abigail.Rude.close")]
    [InlineData("Lewis", ReplyTone.Rude, 1, true, ReplyContext.Normal, "reaction.Lewis.Rude.1")]
    [InlineData("Sam", ReplyTone.Polite, 0, false, ReplyContext.Festival, "festival.reaction.Sam.Polite")]
    [InlineData("Leah", ReplyTone.Dismissive, 0, true, ReplyContext.HeartEvent, "heart.reaction.Leah.Dismissive")]
    [InlineData("Krobus", ReplyTone.Polite, 0, true, ReplyContext.Normal, "reaction.Krobus.Polite.close")]
    [InlineData("ModdedNpc", ReplyTone.Rude, 1, false, ReplyContext.Normal, "reaction.generic.Rude.1")]
    [InlineData("ModdedNpc", ReplyTone.Rude, 1, true, ReplyContext.Normal, "reaction.generic.Rude.close")]
    public void ReactionKeyPicksVoiceCloseAndContext(string npc, ReplyTone tone, int line, bool close, ReplyContext context, string expected)
    {
        Assert.Equal(expected, ReplyRules.ReactionKey(npc, tone, line, close, context));
    }

    [Theory]
    [InlineData("Abigail", ReplyTone.Polite, 1, ReplyContext.Normal, "reply.Abigail.Polite.1")]
    [InlineData("Lewis", ReplyTone.Dismissive, 0, ReplyContext.Festival, "festival.reply.Lewis.Dismissive")]
    [InlineData("Sam", ReplyTone.Rude, 0, ReplyContext.HeartEvent, "heart.reply.Sam.Rude")]
    [InlineData("ModdedNpc", ReplyTone.Polite, 1, ReplyContext.Normal, "reply.generic.Polite.1")]
    [InlineData("ModdedNpc", ReplyTone.Rude, 0, ReplyContext.Festival, "festival.reply.generic.Rude")]
    public void ReplyKeyPicksVoiceAndContext(string npc, ReplyTone tone, int line, ReplyContext context, string expected)
    {
        Assert.Equal(expected, ReplyRules.ReplyKey(npc, tone, line, context));
    }

    [Fact]
    public void LineIndexRotatesNormalLinesOnly()
    {
        for (int day = 1; day < 100; day++)
        {
            int normal = ReplyRules.LineIndex("Haley", day, ReplyTone.Rude, ReplyContext.Normal);
            Assert.InRange(normal, 0, ReplyRules.NormalLineCount - 1);
            Assert.Equal(0, ReplyRules.LineIndex("Haley", day, ReplyTone.Rude, ReplyContext.Festival));
            Assert.Equal(0, ReplyRules.LineIndex("Haley", day, ReplyTone.Rude, ReplyContext.HeartEvent));
        }
    }

    [Fact]
    public void PersonalityAdjustsFriendshipWhenEnabled()
    {
        var config = new ModConfig();
        Assert.Equal(10, ReplyRules.FriendshipDelta(config, "Emily", ReplyTone.Polite));
        Assert.Equal(-55, ReplyRules.FriendshipDelta(config, "Emily", ReplyTone.Dismissive));
        Assert.Equal(-130, ReplyRules.FriendshipDelta(config, "Emily", ReplyTone.Rude));
        Assert.Equal(15, ReplyRules.FriendshipDelta(config, "Penny", ReplyTone.Polite));
        Assert.Equal(-70, ReplyRules.FriendshipDelta(config, "Penny", ReplyTone.Dismissive));
        Assert.Equal(-160, ReplyRules.FriendshipDelta(config, "Penny", ReplyTone.Rude));
        Assert.Equal(0, ReplyRules.FriendshipDelta(config, "ModdedNpc", ReplyTone.Polite));
        Assert.Equal(-40, ReplyRules.FriendshipDelta(config, "ModdedNpc", ReplyTone.Dismissive));
    }

    [Fact]
    public void PersonalityAdjustmentsCanBeTurnedOff()
    {
        var config = new ModConfig { PersonalityDeltas = false };
        foreach (ReplyTone tone in ReplyRules.Tones)
        {
            int baseDelta = ReplyRules.FriendshipDelta(config, tone);
            Assert.Equal(baseDelta, ReplyRules.FriendshipDelta(config, "Penny", tone));
            Assert.Equal(baseDelta, ReplyRules.FriendshipDelta(config, "Pam", tone));
        }
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(System.AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "AGENTS.md")))
            dir = dir.Parent;
        return dir!.FullName;
    }
}
