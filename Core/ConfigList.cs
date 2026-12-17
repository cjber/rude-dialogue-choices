using System;
using System.Collections.Generic;
using System.Linq;

namespace RudeDialogueChoices
{
    /// <summary>Parsing and cleanup for comma-separated NPC lists in settings.</summary>
    public static class ConfigList
    {
        /// <summary>Split player text into a clean NPC name list.</summary>
        public static List<string> Parse(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();
            return NormalizeNames(text.Split(','));
        }

        /// <summary>Format a name list for a single settings text field.</summary>
        public static string Format(IEnumerable<string>? names)
        {
            return string.Join(", ", NormalizeNames(names));
        }

        /// <summary>Trim names, drop blanks and remove case-insensitive duplicates, keeping the first order.</summary>
        public static List<string> NormalizeNames(IEnumerable<string?>? names)
        {
            var result = new List<string>();
            if (names is null)
                return result;

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string? name in names)
            {
                string? trimmed = name?.Trim();
                if (string.IsNullOrEmpty(trimmed) || !seen.Add(trimmed))
                    continue;
                result.Add(trimmed);
            }
            return result;
        }
    }
}
