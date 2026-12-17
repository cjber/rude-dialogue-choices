using RudeDialogueChoices;
using Xunit;

public class ReactionQueueTests
{
    [Fact]
    public void ReactsInOrderOncePlayerCanSeeThem()
    {
        var queue = new ReactionQueue();
        queue.Enqueue("Abigail", 3, "first");
        queue.Enqueue("Sam", 3, "second");

        Assert.True(queue.HasPending);
        Assert.False(queue.TryTake(3, canShow: false, _ => true, out _));
        Assert.True(queue.HasPending);

        Assert.True(queue.TryTake(3, canShow: true, _ => true, out PendingReaction first));
        Assert.Equal("Abigail", first.NpcName);
        Assert.Equal("first", first.Text);
        Assert.True(queue.TryTake(3, canShow: true, _ => true, out PendingReaction second));
        Assert.Equal("second", second.Text);
        Assert.False(queue.HasPending);
    }

    [Fact]
    public void DropsReactionWhenDayChangesOrVillagerLeaves()
    {
        var queue = new ReactionQueue();
        queue.Enqueue("Abigail", 2, "old day");
        queue.Enqueue("Sam", 3, "gone");
        queue.Enqueue("Leo", 3, "still here");

        Assert.False(queue.TryTake(3, canShow: false, name => name != "Sam", out _));
        Assert.True(queue.HasPending);
        Assert.True(queue.TryTake(3, canShow: true, name => name != "Sam", out PendingReaction reaction));
        Assert.Equal("Leo", reaction.NpcName);
        Assert.Equal("still here", reaction.Text);
        Assert.False(queue.HasPending);
    }

    [Fact]
    public void DropsAllWhenNobodyIsPresentAndCanClear()
    {
        var queue = new ReactionQueue();
        queue.Enqueue("Abigail", 3, "gone");
        Assert.False(queue.TryTake(3, canShow: true, _ => false, out _));
        Assert.False(queue.HasPending);

        queue.Enqueue("Sam", 3, "waiting");
        queue.Clear();
        Assert.False(queue.HasPending);
        Assert.False(queue.TryTake(3, canShow: true, _ => true, out _));
    }
}
