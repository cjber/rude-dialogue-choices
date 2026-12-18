using System;
using System.Collections.Generic;

namespace RudeDialogueChoices
{
    /// <summary>How a villager takes a reply, which adjusts friendship beyond the base settings.</summary>
    public enum NpcPersonality
    {
        Warm,
        Sensitive,
        Proud,
        Playful,
        Blunt,
        Stoic,
        Neutral
    }

    /// <summary>Hand-authored personality and close-relationship facts for vanilla villagers.</summary>
    public static class NpcProfiles
    {
        private static readonly Dictionary<string, NpcPersonality> Personalities = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Abigail"] = NpcPersonality.Playful,
            ["Alex"] = NpcPersonality.Proud,
            ["Caroline"] = NpcPersonality.Playful,
            ["Clint"] = NpcPersonality.Sensitive,
            ["Demetrius"] = NpcPersonality.Stoic,
            ["Dwarf"] = NpcPersonality.Blunt,
            ["Elliott"] = NpcPersonality.Proud,
            ["Emily"] = NpcPersonality.Warm,
            ["Evelyn"] = NpcPersonality.Warm,
            ["George"] = NpcPersonality.Proud,
            ["Gus"] = NpcPersonality.Warm,
            ["Haley"] = NpcPersonality.Proud,
            ["Harvey"] = NpcPersonality.Sensitive,
            ["Jas"] = NpcPersonality.Sensitive,
            ["Jodi"] = NpcPersonality.Warm,
            ["Kent"] = NpcPersonality.Stoic,
            ["Krobus"] = NpcPersonality.Stoic,
            ["Leah"] = NpcPersonality.Sensitive,
            ["Leo"] = NpcPersonality.Playful,
            ["Lewis"] = NpcPersonality.Proud,
            ["Linus"] = NpcPersonality.Stoic,
            ["Marnie"] = NpcPersonality.Warm,
            ["Maru"] = NpcPersonality.Playful,
            ["Pam"] = NpcPersonality.Blunt,
            ["Penny"] = NpcPersonality.Sensitive,
            ["Pierre"] = NpcPersonality.Proud,
            ["Robin"] = NpcPersonality.Warm,
            ["Sam"] = NpcPersonality.Playful,
            ["Sandy"] = NpcPersonality.Warm,
            ["Sebastian"] = NpcPersonality.Stoic,
            ["Shane"] = NpcPersonality.Blunt,
            ["Vincent"] = NpcPersonality.Playful,
            ["Willy"] = NpcPersonality.Blunt,
            ["Wizard"] = NpcPersonality.Stoic
        };

        private static readonly Dictionary<string, string> CanonicalNames = BuildCanonicalNames();

        private static readonly HashSet<string> CloseNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "Abigail", "Alex", "Elliott", "Emily", "Haley", "Harvey",
            "Leah", "Maru", "Penny", "Sam", "Sebastian", "Shane", "Krobus"
        };

        /// <summary>Vanilla villagers with hand-written lines and a personality.</summary>
        public static IReadOnlyCollection<string> VillagerNames => Personalities.Keys;

        /// <summary>Villagers that can be dated, married or become a roommate.</summary>
        public static IReadOnlyCollection<string> CloseVillagerNames => CloseNames;

        /// <summary>Canonical villager name for a known vanilla villager, or null for a custom NPC.</summary>
        public static string? VoiceName(string? npcName)
        {
            if (string.IsNullOrWhiteSpace(npcName))
                return null;
            return CanonicalNames.TryGetValue(npcName, out string? canonical) ? canonical : null;
        }

        /// <summary>Personality for a villager, with Neutral for custom NPCs.</summary>
        public static NpcPersonality PersonalityOf(string? npcName)
        {
            return VoiceName(npcName) is string canonical ? Personalities[canonical] : NpcPersonality.Neutral;
        }

        /// <summary>Friendship point adjustment for a villager's personality and tone.</summary>
        public static int PersonalityAdjustment(string? npcName, ReplyTone tone)
        {
            if (tone == ReplyTone.Apologise)
                return 0;
            NpcPersonality personality = PersonalityOf(npcName);
            return personality switch
            {
                NpcPersonality.Warm => tone switch { ReplyTone.Polite => 10, ReplyTone.Dismissive => -15, _ => -30 },
                NpcPersonality.Sensitive => tone switch { ReplyTone.Polite => 15, ReplyTone.Dismissive => -30, _ => -60 },
                NpcPersonality.Proud => tone switch { ReplyTone.Polite => 5, ReplyTone.Dismissive => -15, _ => -40 },
                NpcPersonality.Playful => tone switch { ReplyTone.Polite => 10, ReplyTone.Dismissive => 0, _ => -20 },
                NpcPersonality.Blunt => tone switch { ReplyTone.Polite => 0, ReplyTone.Dismissive => 15, _ => -10 },
                NpcPersonality.Stoic => tone switch { ReplyTone.Polite => 5, ReplyTone.Dismissive => 10, _ => 30 },
                _ => 0
            };
        }

        private static Dictionary<string, string> BuildCanonicalNames()
        {
            var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string name in Personalities.Keys)
                names[name] = name;
            return names;
        }
    }
}
