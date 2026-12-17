using System;
using System.Collections.Generic;
using System.Linq;

namespace RudeDialogueChoices
{
    /// <summary>Tracks which villagers were talked to today, which are waiting for a reply prompt, and whose heart event played.</summary>
    public sealed class DailyReplyTracker
    {
        /// <summary>Villagers talked to today who are waiting for the reply prompt, in conversation order.</summary>
        private readonly List<string> pending = new();

        /// <summary>Villagers already offered (or skipped by chance) today, in order offered.</summary>
        private readonly List<string> handled = new();

        private readonly HashSet<string> handledSet = new(StringComparer.OrdinalIgnoreCase);

        private readonly List<string> heartEvents = new();

        private readonly HashSet<string> heartEventSet = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Whether any villager is waiting for the reply prompt.</summary>
        public bool HasPending => this.pending.Count > 0;

        /// <summary>Villagers already handled today, for saving and restoring the day.</summary>
        public IReadOnlyList<string> HandledNames => this.handled;

        /// <summary>Villagers whose heart event played today, for saving and restoring the day.</summary>
        public IReadOnlyList<string> HeartEventNames => this.heartEvents;

        /// <summary>Clear the day's state.</summary>
        public void Reset()
        {
            this.pending.Clear();
            this.handled.Clear();
            this.handledSet.Clear();
            this.heartEvents.Clear();
            this.heartEventSet.Clear();
        }

        /// <summary>Restore villagers already handled today from saved state.</summary>
        public void RestoreHandled(IEnumerable<string>? names)
        {
            this.Reset();
            foreach (string name in ConfigList.NormalizeNames(names))
            {
                this.handled.Add(name);
                this.handledSet.Add(name);
            }
        }

        /// <summary>Record a chat for today. Returns false if that villager was already recorded or handled.</summary>
        public bool ObserveTalked(string npcName)
        {
            if (string.IsNullOrWhiteSpace(npcName))
                return false;
            if (this.handledSet.Contains(npcName) || this.pending.Any(n => string.Equals(n, npcName, StringComparison.OrdinalIgnoreCase)))
                return false;
            this.pending.Add(npcName);
            return true;
        }

        /// <summary>Drop villagers waiting for a prompt, for example after the player leaves the area.</summary>
        public void CancelPending()
        {
            this.pending.Clear();
        }

        /// <summary>
        /// Take the first waiting villager that is still available and mark them handled for today.
        /// Villagers who are unavailable stay waiting in their original order.
        /// </summary>
        public bool TryTakeNext(Func<string, bool> isAvailable, out string? npcName)
        {
            for (int i = 0; i < this.pending.Count; i++)
            {
                string name = this.pending[i];
                if (!isAvailable(name))
                    continue;
                this.pending.RemoveAt(i);
                if (this.handledSet.Add(name))
                    this.handled.Add(name);
                npcName = name;
                return true;
            }
            npcName = null;
            return false;
        }

        /// <summary>Mark that a villager's heart event played today, so their next reply uses heart-event lines.</summary>
        public void MarkHeartEvent(string npcName)
        {
            if (string.IsNullOrWhiteSpace(npcName))
                return;
            if (this.heartEventSet.Add(npcName))
                this.heartEvents.Add(npcName);
        }

        /// <summary>Restore today's heart-event villagers from saved state.</summary>
        public void RestoreHeartEvents(IEnumerable<string>? names)
        {
            this.heartEvents.Clear();
            this.heartEventSet.Clear();
            foreach (string name in ConfigList.NormalizeNames(names))
            {
                this.heartEvents.Add(name);
                this.heartEventSet.Add(name);
            }
        }

        /// <summary>Whether this villager's heart event played today.</summary>
        public bool HasHeartEventToday(string npcName) => this.heartEventSet.Contains(npcName);
    }
}
