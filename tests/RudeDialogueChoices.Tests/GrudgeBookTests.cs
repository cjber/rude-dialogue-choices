using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using RudeDialogueChoices;
using Xunit;

public class GrudgeBookTests
{
    [Fact]
    public void PoliteRepliesAndFriendshipGainsStartNoGrudge()
    {
        var book = new GrudgeBook();
        book.Record("Lewis", 10, ReplyTone.Polite, 0);
        book.Record("Krobus", 10, ReplyTone.Rude, 30);
        Assert.False(book.IsUpset("Lewis", 11));
        Assert.False(book.IsUpset("Krobus", 11));
        Assert.Equal(0, book.Count);
    }

    [Theory]
    [InlineData(ReplyTone.Dismissive, 12, true)]
    [InlineData(ReplyTone.Dismissive, 13, false)]
    [InlineData(ReplyTone.Rude, 14, true)]
    [InlineData(ReplyTone.Rude, 15, false)]
    public void GrudgeLastsLongerForRudeReplies(ReplyTone tone, int day, bool upset)
    {
        var book = new GrudgeBook();
        book.Record("Lewis", 10, tone, -40);
        Assert.Equal(upset, book.IsUpset("Lewis", day));
    }

    [Fact]
    public void RepeatedOffencesExtendTheGrudgeAndAddUpWhatWasLost()
    {
        var book = new GrudgeBook();
        book.Record("Lewis", 10, ReplyTone.Rude, -140);
        book.Record("Lewis", 12, ReplyTone.Dismissive, -55);
        Assert.Equal(195, book.Lost("Lewis", 12));
        Assert.True(book.IsUpset("Lewis", 14));
        Assert.False(book.IsUpset("Lewis", 15));
    }

    [Fact]
    public void ExpiredGrudgeStartsAgainWithoutOldLoss()
    {
        var book = new GrudgeBook();
        book.Record("Lewis", 10, ReplyTone.Rude, -140);
        book.Record("Lewis", 20, ReplyTone.Dismissive, -55);
        Assert.Equal(55, book.Lost("Lewis", 21));
    }

    [Fact]
    public void ApologyReturnsShareOfLossAndSettlesTheGrudge()
    {
        var book = new GrudgeBook();
        book.Record("Lewis", 10, ReplyTone.Rude, -140);
        Assert.Equal(70, book.Apologise("Lewis", 11, 50));
        Assert.False(book.IsUpset("Lewis", 11));
        Assert.Equal(0, book.Apologise("Lewis", 11, 50));
    }

    [Theory]
    [InlineData(140, 50, 70)]
    [InlineData(140, 0, 0)]
    [InlineData(140, 100, 140)]
    [InlineData(140, 250, 140)]
    [InlineData(140, -5, 0)]
    [InlineData(55, 50, 27)]
    public void RefundIsClampedPercent(int lost, int percent, int expected)
    {
        Assert.Equal(expected, GrudgeBook.Refund(lost, percent));
    }

    [Fact]
    public void ExpireForgetsOnlyFinishedGrudges()
    {
        var book = new GrudgeBook();
        book.Record("Lewis", 10, ReplyTone.Dismissive, -40);
        book.Record("Haley", 10, ReplyTone.Rude, -100);
        book.Expire(13);
        Assert.Equal(1, book.Count);
        Assert.True(book.IsUpset("Haley", 13));
    }

    [Fact]
    public void GrudgesSurviveSaveAndReload()
    {
        var book = new GrudgeBook();
        book.Record("Lewis", 10, ReplyTone.Rude, -140);
        book.Record("Mod NPC|:", 11, ReplyTone.Dismissive, -40);
        var restored = new GrudgeBook();
        restored.Restore(book.Serialize());
        Assert.Equal(book.Serialize(), restored.Serialize());
        Assert.Equal(140, restored.Lost("Lewis", 12));
        Assert.True(restored.IsUpset("Mod NPC|:", 12));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("garbage")]
    [InlineData("Lewis:x:5|Haley:3")]
    [InlineData("Lewis:-1:5|:4:9|Sam:4:0")]
    public void MalformedStateIsIgnored(string? text)
    {
        var book = new GrudgeBook();
        book.Record("Lewis", 1, ReplyTone.Rude, -1);
        book.Restore(text);
        Assert.Equal(0, book.Count);
    }

    [Fact]
    public void ApologyIsOnlyOfferedWhileUpset()
    {
        Assert.Equal(new[] { ReplyTone.Polite, ReplyTone.Dismissive, ReplyTone.Rude }, ReplyRules.ChoicesFor(false).ToArray());
        Assert.Equal(new[] { ReplyTone.Polite, ReplyTone.Dismissive, ReplyTone.Rude, ReplyTone.Apologise }, ReplyRules.ChoicesFor(true).ToArray());
    }

    [Fact]
    public void ApologyHasNoBaseOrPersonalityFriendshipChange()
    {
        var config = new ModConfig();
        Assert.Equal(0, ReplyRules.FriendshipDelta(config, "Penny", ReplyTone.Apologise));
        Assert.Equal("$h", ReplyRules.Portrait(ReplyTone.Apologise, "Pam"));
        Assert.Null(ReplyRules.Emote(ReplyTone.Apologise, true));
        Assert.True(ReplyRules.TryParseTone("Apologise", out ReplyTone tone));
        Assert.Equal(ReplyTone.Apologise, tone);
    }

    [Theory]
    [InlineData("Abigail", false, "reaction.Abigail.Apologise")]
    [InlineData("Abigail", true, "reaction.Abigail.Apologise.close")]
    [InlineData("Lewis", true, "reaction.Lewis.Apologise")]
    [InlineData("ModdedNpc", true, "reaction.generic.Apologise.close")]
    public void ApologyReactionKeyPicksVoiceAndCloseness(string npc, bool close, string expected)
    {
        Assert.Equal(expected, ReplyRules.ApologyReactionKey(npc, close));
        Assert.Equal($"reply.{expected.Split('.')[1]}.Apologise", ReplyRules.ApologyReplyKey(npc));
    }

    [Fact]
    public void ConfigClampsRefundAndKeepsGrudgesOnByDefault()
    {
        var config = new ModConfig { ApologyRefundPercent = 400 };
        config.Normalize();
        Assert.Equal(100, config.ApologyRefundPercent);
        var defaults = new ModConfig();
        Assert.True(defaults.Grudges);
        Assert.Equal(50, defaults.ApologyRefundPercent);
    }

    [Fact]
    public void TranslationsCoverApologies()
    {
        var dir = new DirectoryInfo(System.AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "AGENTS.md")))
            dir = dir.Parent;
        var keys = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(dir!.FullName, "RudeDialogueChoices", "i18n", "default.json")))!;
        Assert.Contains("{{name}}", keys["question.grudge"]);
        foreach (string voice in new[] { "generic" }.Concat(NpcProfiles.VillagerNames))
        {
            Assert.False(string.IsNullOrWhiteSpace(keys[$"reply.{voice}.Apologise"]));
            Assert.False(string.IsNullOrWhiteSpace(keys[$"reaction.{voice}.Apologise"]));
        }
        foreach (string voice in new[] { "generic" }.Concat(NpcProfiles.CloseVillagerNames))
            Assert.False(string.IsNullOrWhiteSpace(keys[$"reaction.{voice}.Apologise.close"]));
        foreach (string key in new[] { "config.grudges.name", "config.grudges.tooltip", "config.refund.name", "config.refund.tooltip" })
            Assert.False(string.IsNullOrWhiteSpace(keys[key]));
    }
}
