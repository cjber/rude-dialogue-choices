using System;
using System.Collections.Generic;
using System.Linq;

namespace RudeDialogueChoices
{
    /// <summary>Finds which villagers a playing event belongs to from the game's event data keys.</summary>
    public static class HeartEventRule
    {
        /// <summary>
        /// Return the villagers named by friendship preconditions on event entries with the given id.
        /// Vanilla heart events declare their villager with the <c>f &lt;name&gt; &lt;points&gt;</c> precondition.
        /// </summary>
        public static IReadOnlyList<string> InvolvedNpcs(IEnumerable<string>? eventKeys, string? eventId)
        {
            var result = new List<string>();
            if (eventKeys is null || string.IsNullOrWhiteSpace(eventId))
                return result;

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string key in eventKeys)
            {
                if (string.IsNullOrWhiteSpace(key))
                    continue;
                string[] parts = key.Split('/');
                if (!string.Equals(parts[0], eventId, StringComparison.Ordinal))
                    continue;
                for (int i = 1; i < parts.Length; i++)
                {
                    string[] tokens = parts[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (tokens.Length < 3 || !string.Equals(tokens[0], "f", StringComparison.Ordinal))
                        continue;
                    string name = tokens[1];
                    if (seen.Add(name))
                        result.Add(name);
                }
            }
            return result;
        }
    }
}
