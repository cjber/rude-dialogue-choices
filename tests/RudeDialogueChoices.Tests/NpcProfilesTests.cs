using System.Linq;
using RudeDialogueChoices;
using Xunit;

public class NpcProfilesTests
{
    [Fact]
    public void EveryVanillaVillagerHasAVoiceAndCloseCandidatesAreMarked()
    {
        Assert.Equal(34, NpcProfiles.VillagerNames.Count);
        Assert.Equal(13, NpcProfiles.CloseVillagerNames.Count);
        foreach (string name in NpcProfiles.VillagerNames)
            Assert.Equal(name, NpcProfiles.VoiceName(name));
        Assert.Equal("Abigail", NpcProfiles.VoiceName("ABIGAIL"));
        Assert.Null(NpcProfiles.VoiceName("ModdedNpc"));
        Assert.Null(NpcProfiles.VoiceName(" "));
        Assert.Contains("Krobus", NpcProfiles.CloseVillagerNames);
        Assert.DoesNotContain("Lewis", NpcProfiles.CloseVillagerNames);
        Assert.DoesNotContain("ModdedNpc", NpcProfiles.CloseVillagerNames);
    }

    [Theory]
    [InlineData("Emily", NpcPersonality.Warm)]
    [InlineData("Penny", NpcPersonality.Sensitive)]
    [InlineData("Haley", NpcPersonality.Proud)]
    [InlineData("Sam", NpcPersonality.Playful)]
    [InlineData("Pam", NpcPersonality.Blunt)]
    [InlineData("Sebastian", NpcPersonality.Stoic)]
    [InlineData("ModdedNpc", NpcPersonality.Neutral)]
    public void PersonalityMatchesTheHandAuthoredTable(string name, NpcPersonality expected)
    {
        Assert.Equal(expected, NpcProfiles.PersonalityOf(name));
    }

    [Theory]
    [InlineData("Emily", ReplyTone.Polite, 10)]
    [InlineData("Emily", ReplyTone.Dismissive, -15)]
    [InlineData("Emily", ReplyTone.Rude, -30)]
    [InlineData("Penny", ReplyTone.Polite, 15)]
    [InlineData("Penny", ReplyTone.Dismissive, -30)]
    [InlineData("Penny", ReplyTone.Rude, -60)]
    [InlineData("Haley", ReplyTone.Polite, 5)]
    [InlineData("Haley", ReplyTone.Dismissive, -15)]
    [InlineData("Haley", ReplyTone.Rude, -40)]
    [InlineData("Sam", ReplyTone.Polite, 10)]
    [InlineData("Sam", ReplyTone.Dismissive, 0)]
    [InlineData("Sam", ReplyTone.Rude, -20)]
    [InlineData("Pam", ReplyTone.Polite, 0)]
    [InlineData("Pam", ReplyTone.Dismissive, 15)]
    [InlineData("Pam", ReplyTone.Rude, -10)]
    [InlineData("Sebastian", ReplyTone.Polite, 5)]
    [InlineData("Sebastian", ReplyTone.Dismissive, 10)]
    [InlineData("Sebastian", ReplyTone.Rude, 30)]
    [InlineData("ModdedNpc", ReplyTone.Dismissive, 0)]
    public void PersonalityAdjustmentsFollowTheTable(string name, ReplyTone tone, int expected)
    {
        Assert.Equal(expected, NpcProfiles.PersonalityAdjustment(name, tone));
    }
}
