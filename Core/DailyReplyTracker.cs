using System.Collections.Generic;
using System.Linq;

namespace RudeDialogueChoices
{
    /// <summary>Tracks which villagers were talked to today and which are waiting for a reply prompt.</summary>
    public sealed class DailyReplyTracker
    {
        /// <summary>Villagers talked to today who are waiting for the reply prompt.</summary>
        private readonly HashSet<string> pending = new();

        /// <summary>Villagers already offered (or skipped by chance) today.</summary>
        private readonly HashSet<string> handled = new();

        /// <summary>Whether any villager is waiting for the reply prompt.</summary>
        public bool HasPending => this.pending.Count > 0;

        /// <summary>Clear the day's state.</summary>
        public void Reset()
        {
            this.pending.Clear();
            this.handled.Clear();
        }

        /// <summary>Record a chat for today. Returns false if that villager was already recorded or handled.</summary>
        public bool ObserveTalked(string npcName)
        {
            if (this.handled.Contains(npcName) || this.pending.Contains(npcName))
                return false;
            this.pending.Add(npcName);
            return true;
        }

        /// <summary>Take the next waiting villager and mark them handled for today, or null if none waits.</summary>
        public string? TakeNext()
        {
            string? name = this.pending.FirstOrDefault();
            if (name is null)
                return null;
            this.pending.Remove(name);
            this.handled.Add(name);
            return name;
        }
    }
}
