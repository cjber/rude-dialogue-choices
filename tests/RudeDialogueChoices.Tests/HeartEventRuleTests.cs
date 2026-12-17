using System.Collections.Generic;
using System.Linq;
using RudeDialogueChoices;
using Xunit;

public class HeartEventRuleTests
{
    [Fact]
    public void FindsVillagerFromFriendshipPrecondition()
    {
        var keys = new[]
        {
            "Town4/f Abigail 1500/t 2100 2400/w sunny",
            "Town45/f Sam 1500/t 1200 1600/w sunny"
        };
        Assert.Equal(new[] { "Abigail" }, HeartEventRule.InvolvedNpcs(keys, "Town4"));
        Assert.Equal(new[] { "Sam" }, HeartEventRule.InvolvedNpcs(keys, "Town45"));
    }

    [Fact]
    public void FindsAllParticipantsInGroupEvent()
    {
        var keys = new[]
        {
            "HaleyHouse195019/f Haley 2500/f Emily 2500/f Penny 2500/f Abigail 2500/f Leah 2500/f Maru 2500/o Abigail/o Penny"
        };
        Assert.Equal(
            new[] { "Haley", "Emily", "Penny", "Abigail", "Leah", "Maru" },
            HeartEventRule.InvolvedNpcs(keys, "HaleyHouse195019")
        );
    }

    [Fact]
    public void CombinesSeasonalEntriesWithTheSameId()
    {
        var keys = new[]
        {
            "Beach20/f Alex 500/z winter/p Alex",
            "Beach20/f Alex 500/z spring/p Alex"
        };
        Assert.Equal(new[] { "Alex" }, HeartEventRule.InvolvedNpcs(keys, "Beach20"));
    }

    [Fact]
    public void IgnoresOtherEventsAndNonFriendshipPreconditions()
    {
        var keys = new[]
        {
            "Town4/f Abigail 1500/t 2100 2400",
            "Town5/e 44/t 600 800",
            "Town6/f",
            "Town7/ f   Abigail  250 "
        };
        Assert.Empty(HeartEventRule.InvolvedNpcs(keys, "Town5"));
        Assert.Empty(HeartEventRule.InvolvedNpcs(keys, "Missing"));
        Assert.Empty(HeartEventRule.InvolvedNpcs(null, "Town4"));
        Assert.Empty(HeartEventRule.InvolvedNpcs(keys, null));
        Assert.Equal(new[] { "Abigail" }, HeartEventRule.InvolvedNpcs(keys, "Town7"));
    }
}
