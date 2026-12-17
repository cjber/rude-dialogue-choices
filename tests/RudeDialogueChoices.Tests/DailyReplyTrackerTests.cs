using System.Linq;
using RudeDialogueChoices;
using Xunit;

public class DailyReplyTrackerTests
{
    [Fact]
    public void TakesVillagersInConversationOrder()
    {
        var tracker = new DailyReplyTracker();
        Assert.True(tracker.ObserveTalked("Sam"));
        Assert.True(tracker.ObserveTalked("Abigail"));
        Assert.True(tracker.TryTakeNext(_ => true, out string? first));
        Assert.True(tracker.TryTakeNext(_ => true, out string? second));
        Assert.Equal("Sam", first);
        Assert.Equal("Abigail", second);
        Assert.False(tracker.HasPending);
        Assert.False(tracker.TryTakeNext(_ => true, out _));
        Assert.Equal(new[] { "Sam", "Abigail" }, tracker.HandledNames);
    }

    [Fact]
    public void UnavailableVillagerStaysPendingWithoutBlockingOthers()
    {
        var tracker = new DailyReplyTracker();
        tracker.ObserveTalked("Abigail");
        tracker.ObserveTalked("Sam");

        Assert.True(tracker.TryTakeNext(name => name == "Sam", out string? taken));
        Assert.Equal("Sam", taken);
        Assert.True(tracker.HasPending);
        Assert.False(tracker.TryTakeNext(_ => false, out _));
        Assert.True(tracker.HasPending);

        Assert.True(tracker.TryTakeNext(name => name == "Abigail", out string? later));
        Assert.Equal("Abigail", later);
        Assert.False(tracker.HasPending);
    }

    [Fact]
    public void CancellingPendingDropsThemButKeepsHandledToday()
    {
        var tracker = new DailyReplyTracker();
        tracker.ObserveTalked("Abigail");
        tracker.TryTakeNext(_ => true, out _);
        tracker.ObserveTalked("Sam");
        tracker.CancelPending();

        Assert.False(tracker.HasPending);
        Assert.False(tracker.ObserveTalked("Abigail"));
        Assert.True(tracker.ObserveTalked("Sam"));
    }

    [Fact]
    public void RestoreHandledSkipsVillagersAlreadyOfferedToday()
    {
        var tracker = new DailyReplyTracker { };
        tracker.ObserveTalked("Abigail");
        tracker.RestoreHandled(new[] { "Abigail", "abigail", "Leo", "", " " });

        Assert.False(tracker.HasPending);
        Assert.False(tracker.ObserveTalked("Abigail"));
        Assert.False(tracker.ObserveTalked("Leo"));
        Assert.True(tracker.ObserveTalked("Sam"));
        Assert.Equal(new[] { "Abigail", "Leo" }, tracker.HandledNames);
    }

    [Fact]
    public void HeartEventMarkerSurvivesRestoreAndClearsWithReset()
    {
        var tracker = new DailyReplyTracker();
        tracker.ObserveTalked("Abigail");
        tracker.TryTakeNext(_ => true, out _);
        tracker.MarkHeartEvent("Abigail");
        tracker.MarkHeartEvent("abigail");
        tracker.MarkHeartEvent(" ");

        Assert.True(tracker.HasHeartEventToday("Abigail"));
        Assert.True(tracker.HasHeartEventToday("ABIGAIL"));
        Assert.False(tracker.HasHeartEventToday("Sam"));
        Assert.Equal(new[] { "Abigail" }, tracker.HeartEventNames);

        tracker.RestoreHeartEvents(new[] { " abigail ", "Abigail", "Sam" });
        Assert.True(tracker.HasHeartEventToday("Abigail"));
        Assert.True(tracker.HasHeartEventToday("Sam"));
        Assert.Equal(new[] { "abigail", "Sam" }, tracker.HeartEventNames);
        Assert.Equal(new[] { "Abigail" }, tracker.HandledNames);

        tracker.Reset();
        Assert.False(tracker.HasHeartEventToday("Abigail"));
        Assert.Empty(tracker.HeartEventNames);
    }

    [Fact]
    public void SeparateTrackersDoNotShareState()
    {
        var host = new DailyReplyTracker();
        var client = new DailyReplyTracker();
        Assert.True(host.ObserveTalked("Abigail"));
        host.TryTakeNext(_ => true, out _);

        Assert.False(host.ObserveTalked("Abigail"));
        Assert.True(client.ObserveTalked("Abigail"));
        Assert.True(client.TryTakeNext(_ => true, out string? name));
        Assert.Equal("Abigail", name);
        Assert.Equal(new[] { "Abigail" }, client.HandledNames);
    }
}
