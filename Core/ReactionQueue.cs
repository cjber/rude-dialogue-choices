using System;
using System.Collections.Generic;

namespace RudeDialogueChoices
{
    /// <summary>A reaction waiting to be shown after the question box closes.</summary>
    public readonly record struct PendingReaction(string NpcName, int DaysPlayed, string Text);

    /// <summary>Queues reaction dialogue and drops entries that are stale or no longer showable.</summary>
    public sealed class ReactionQueue
    {
        private readonly Queue<PendingReaction> queue = new();

        /// <summary>Whether any reaction is waiting.</summary>
        public bool HasPending => this.queue.Count > 0;

        /// <summary>Add a reaction to show as soon as the player is free.</summary>
        public void Enqueue(string npcName, int daysPlayed, string text)
        {
            this.queue.Enqueue(new PendingReaction(npcName, daysPlayed, text));
        }

        /// <summary>
        /// Take the next reaction when it can be shown. Entries from an earlier day or whose villager
        /// is no longer present are dropped; otherwise the queue waits until <paramref name="canShow"/>.
        /// </summary>
        public bool TryTake(int currentDaysPlayed, bool canShow, Func<string, bool> npcPresent, out PendingReaction reaction)
        {
            reaction = default;
            while (this.queue.Count > 0)
            {
                PendingReaction next = this.queue.Peek();
                if (next.DaysPlayed != currentDaysPlayed || !npcPresent(next.NpcName))
                {
                    this.queue.Dequeue();
                    continue;
                }
                if (!canShow)
                    return false;
                reaction = this.queue.Dequeue();
                return true;
            }
            return false;
        }

        /// <summary>Discard all waiting reactions.</summary>
        public void Clear()
        {
            this.queue.Clear();
        }
    }
}
