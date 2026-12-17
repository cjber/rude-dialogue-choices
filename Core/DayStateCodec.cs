using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace RudeDialogueChoices
{
    /// <summary>Encodes the day's handled villagers for storage on the player.</summary>
    public static class DayStateCodec
    {
        private const char Separator = '|';

        /// <summary>Encode the day number and handled villager names.</summary>
        public static string Serialize(int daysPlayed, IEnumerable<string>? handled)
        {
            var escaped = ConfigList.NormalizeNames(handled).Select(Uri.EscapeDataString);
            return string.Join(Separator, new[] { daysPlayed.ToString(CultureInfo.InvariantCulture) }.Concat(escaped));
        }

        /// <summary>Parse stored day state, rejecting malformed text.</summary>
        public static bool TryParse(string? text, out int daysPlayed, out List<string> handled)
        {
            daysPlayed = 0;
            handled = new List<string>();
            if (string.IsNullOrWhiteSpace(text))
                return false;

            string[] parts = text.Split(Separator);
            if (!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out daysPlayed))
                return false;
            if (daysPlayed < 0)
                return false;

            var names = new List<string>();
            for (int i = 1; i < parts.Length; i++)
            {
                if (parts[i].Length == 0)
                    continue;
                string name = Uri.UnescapeDataString(parts[i]);
                if (string.IsNullOrWhiteSpace(name))
                    return false;
                names.Add(name);
            }
            handled = ConfigList.NormalizeNames(names);
            return true;
        }

        /// <summary>Restore saved state into a tracker only if it belongs to the current day; otherwise clear it.</summary>
        public static bool TryRestore(DailyReplyTracker tracker, int currentDaysPlayed, string? savedText)
        {
            if (!TryParse(savedText, out int daysPlayed, out List<string> handled) || daysPlayed != currentDaysPlayed)
            {
                tracker.Reset();
                return false;
            }
            tracker.RestoreHandled(handled);
            return true;
        }
    }
}
