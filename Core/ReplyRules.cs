using System;
using System.Collections.Generic;
using System.Linq;

namespace RudeDialogueChoices
{
    /// <summary>How the farmer answers a villager.</summary>
    public enum ReplyTone
    {
        Polite,
        Dismissive,
        Rude
    }

    /// <summary>Game-independent rules for when to ask and what each reply does.</summary>
    public static class ReplyRules
    {
        /// <summary>Response keys used in the question dialogue, in display order.</summary>
        public static readonly IReadOnlyList<ReplyTone> Tones = new[] { ReplyTone.Polite, ReplyTone.Dismissive, ReplyTone.Rude };

        /// <summary>Portrait command appended to each reaction line.</summary>
        public static string Portrait(ReplyTone tone) => tone switch
        {
            ReplyTone.Polite => "$h",
            ReplyTone.Dismissive => "$s",
            _ => "$a"
        };

        /// <summary>Vanilla emote index shown above the villager, or null for none.</summary>
        public static int? Emote(ReplyTone tone, bool showEmote)
        {
            if (!showEmote)
                return null;
            return tone switch
            {
                ReplyTone.Dismissive => 28, // sad
                ReplyTone.Rude => 12, // angry
                _ => null
            };
        }

        /// <summary>Friendship change for a reply.</summary>
        public static int FriendshipDelta(ModConfig config, ReplyTone tone) => tone switch
        {
            ReplyTone.Polite => config.PoliteFriendship,
            ReplyTone.Dismissive => config.DismissiveFriendship,
            _ => config.RudeFriendship
        };

        /// <summary>Parse a response key back into a tone.</summary>
        public static bool TryParseTone(string? key, out ReplyTone tone) => Enum.TryParse(key, ignoreCase: false, out tone) && Enum.IsDefined(typeof(ReplyTone), tone);

        /// <summary>Whether a villager the farmer just talked to waits for a reply.</summary>
        /// <param name="config">Player settings.</param>
        /// <param name="npcName">Internal NPC name.</param>
        /// <param name="roll">Uniform random value in [0, 1).</param>
        public static bool ShouldAsk(ModConfig config, string npcName, double roll)
        {
            if (!config.Enabled)
                return false;
            if (config.ExcludedNpcs.Any(n => string.Equals(n, npcName, StringComparison.OrdinalIgnoreCase)))
                return false;
            return roll < config.ChanceToAsk;
        }

        /// <summary>Pick one of <paramref name="count"/> lines, stable for a villager on a given day.</summary>
        public static int PickIndex(int count, string npcName, int daysPlayed, ReplyTone tone)
        {
            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            return (int)(StableHash($"{npcName}|{daysPlayed}|{tone}") % (uint)count);
        }

        /// <summary>FNV-1a hash; string.GetHashCode is randomized per process.</summary>
        public static uint StableHash(string value)
        {
            uint hash = 2166136261;
            foreach (char c in value)
            {
                hash ^= c;
                hash *= 16777619;
            }
            return hash;
        }
    }
}
