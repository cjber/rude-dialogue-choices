using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace RudeDialogueChoices
{
    /// <summary>A villager's lingering anger: the last day it lasts and the friendship points it cost.</summary>
    public sealed record Grudge(int LastDay, int Lost);

    /// <summary>Remembers which villagers are still upset after a dismissive or rude reply, and how much an apology earns back.</summary>
    public sealed class GrudgeBook
    {
        /// <summary>Days a dismissive reply is held against the farmer.</summary>
        public const int DismissiveDays = 2;

        /// <summary>Days a rude reply is held against the farmer.</summary>
        public const int RudeDays = 4;

        private const char EntrySeparator = '|';
        private const char FieldSeparator = ':';

        private readonly Dictionary<string, Grudge> grudges = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Number of villagers currently holding a grudge, expired or not.</summary>
        public int Count => this.grudges.Count;

        /// <summary>Days a grudge lasts after a reply, or 0 when the reply causes none.</summary>
        public static int DaysFor(ReplyTone tone) => tone switch
        {
            ReplyTone.Dismissive => DismissiveDays,
            ReplyTone.Rude => RudeDays,
            _ => 0
        };

        /// <summary>Friendship points an apology returns: the stated percentage of what the grudge cost.</summary>
        public static int Refund(int lost, int percent) => lost * Math.Clamp(percent, 0, 100) / 100;

        /// <summary>Record a reply. Replies that cost friendship start or extend a grudge and add to what an apology returns.</summary>
        /// <param name="npcName">Internal NPC name.</param>
        /// <param name="day">Days played when the reply was given.</param>
        /// <param name="tone">The reply given.</param>
        /// <param name="delta">Friendship points the reply changed.</param>
        public void Record(string npcName, int day, ReplyTone tone, int delta)
        {
            int days = DaysFor(tone);
            if (days == 0 || delta >= 0 || string.IsNullOrWhiteSpace(npcName))
                return;
            this.grudges.TryGetValue(npcName, out Grudge? held);
            Grudge? current = held is not null && held.LastDay >= day ? held : null;
            this.grudges[npcName] = new Grudge(Math.Max(day + days, current?.LastDay ?? 0), (current?.Lost ?? 0) - delta);
        }

        /// <summary>Whether the villager is still upset on a given day.</summary>
        public bool IsUpset(string npcName, int day) =>
            this.grudges.TryGetValue(npcName, out Grudge? grudge) && grudge.LastDay >= day;

        /// <summary>Friendship points the villager's current grudge cost, or 0.</summary>
        public int Lost(string npcName, int day) =>
            this.grudges.TryGetValue(npcName, out Grudge? grudge) && grudge.LastDay >= day ? grudge.Lost : 0;

        /// <summary>Settle the grudge with an apology and return the friendship points it earns back.</summary>
        public int Apologise(string npcName, int day, int percent)
        {
            int refund = Refund(this.Lost(npcName, day), percent);
            this.grudges.Remove(npcName);
            return refund;
        }

        /// <summary>Forget grudges that ended before today.</summary>
        public void Expire(int day)
        {
            foreach (string name in this.grudges.Where(pair => pair.Value.LastDay < day).Select(pair => pair.Key).ToList())
                this.grudges.Remove(name);
        }

        /// <summary>Forget every grudge.</summary>
        public void Clear() => this.grudges.Clear();

        /// <summary>Encode the grudges for storage on the player.</summary>
        public string Serialize() => string.Join(
            EntrySeparator,
            this.grudges
                .OrderBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
                .Select(pair => string.Join(
                    FieldSeparator,
                    Uri.EscapeDataString(pair.Key),
                    pair.Value.LastDay.ToString(CultureInfo.InvariantCulture),
                    pair.Value.Lost.ToString(CultureInfo.InvariantCulture))));

        /// <summary>Restore grudges from stored text, ignoring malformed entries.</summary>
        public void Restore(string? text)
        {
            this.grudges.Clear();
            if (string.IsNullOrWhiteSpace(text))
                return;
            foreach (string entry in text.Split(EntrySeparator))
            {
                string[] fields = entry.Split(FieldSeparator);
                if (fields.Length != 3
                    || !int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out int last)
                    || !int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out int lost))
                    continue;
                string name = Uri.UnescapeDataString(fields[0]);
                if (!string.IsNullOrWhiteSpace(name) && lost > 0)
                    this.grudges[name] = new Grudge(last, lost);
            }
        }
    }
}
