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
        Rude,
        /// <summary>Only offered while the villager still holds a grudge.</summary>
        Apologise
    }

    /// <summary>When the reply takes place, which selects a villager's variant lines.</summary>
    public enum ReplyContext
    {
        Normal,
        Festival,
        HeartEvent
    }

    /// <summary>Game-independent rules for when to ask and what each reply does.</summary>
    public static class ReplyRules
    {
        /// <summary>Response keys used in the question dialogue, in display order.</summary>
        public static readonly IReadOnlyList<ReplyTone> Tones = new[] { ReplyTone.Polite, ReplyTone.Dismissive, ReplyTone.Rude };

        /// <summary>Reply choices in display order; the apology is added while the villager holds a grudge.</summary>
        public static IReadOnlyList<ReplyTone> ChoicesFor(bool upset) =>
            upset ? Tones.Append(ReplyTone.Apologise).ToArray() : Tones;

        /// <summary>Translation key for the apology the farmer says.</summary>
        public static string ApologyReplyKey(string? npcName) => $"reply.{NpcProfiles.VoiceName(npcName) ?? "generic"}.Apologise";

        /// <summary>Translation key for the villager's answer to an apology.</summary>
        public static string ApologyReactionKey(string? npcName, bool closeRelationship)
        {
            string voice = NpcProfiles.VoiceName(npcName) ?? "generic";
            return closeRelationship && (voice == "generic" || NpcProfiles.CloseVillagerNames.Contains(voice))
                ? $"reaction.{voice}.Apologise.close"
                : $"reaction.{voice}.Apologise";
        }

        /// <summary>Number of normal reply and reaction lines written per tone for each villager.</summary>
        public const int NormalLineCount = 2;

        /// <summary>Portrait command appended to a villager's reaction line.</summary>
        public static string Portrait(ReplyTone tone, string npcName) => tone switch
        {
            ReplyTone.Polite or ReplyTone.Apologise => "$h",
            ReplyTone.Dismissive => "$s",
            // These vanilla portrait sheets have filler where the angry face usually is.
            _ => npcName switch
            {
                "Jas" or "Jodi" or "Pam" or "Pierre" => "$u",
                "Marnie" => "$s",
                _ => "$a"
            }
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

        /// <summary>Base friendship change for a reply, without any villager personality adjustment.</summary>
        public static int FriendshipDelta(ModConfig config, ReplyTone tone) => tone switch
        {
            ReplyTone.Polite => config.PoliteFriendship,
            ReplyTone.Dismissive => config.DismissiveFriendship,
            ReplyTone.Rude => config.RudeFriendship,
            _ => 0
        };

        /// <summary>Friendship change for a reply to a villager, including their personality when enabled.</summary>
        public static int FriendshipDelta(ModConfig config, string? npcName, ReplyTone tone)
        {
            int delta = FriendshipDelta(config, tone);
            if (config.PersonalityDeltas)
                delta += NpcProfiles.PersonalityAdjustment(npcName, tone);
            return delta;
        }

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
            if (config.ExcludedNpcs is not null && config.ExcludedNpcs.Any(n => string.Equals(n, npcName, StringComparison.OrdinalIgnoreCase)))
                return false;
            return roll < config.ChanceToAsk;
        }

        /// <summary>Whether today's chats can start a reply prompt at all.</summary>
        public static bool CanTrackTalk(bool eventUp) => !eventUp;

        /// <summary>Whether the player is free to see a reply prompt or reaction right now.</summary>
        public static bool CanOffer(bool eventUp, bool dialogueUp, bool menuOpen, bool canMove)
        {
            return !eventUp && !dialogueUp && !menuOpen && canMove;
        }

        /// <summary>Translation key for a villager's reply choice line.</summary>
        public static string ReplyKey(string? npcName, ReplyTone tone, int line, ReplyContext context)
        {
            string voice = NpcProfiles.VoiceName(npcName) ?? "generic";
            return context switch
            {
                ReplyContext.Festival => $"festival.reply.{voice}.{tone}",
                ReplyContext.HeartEvent => $"heart.reply.{voice}.{tone}",
                _ => $"reply.{voice}.{tone}.{line}"
            };
        }

        /// <summary>Translation key for a villager's reaction line, with close and context variants.</summary>
        public static string ReactionKey(string? npcName, ReplyTone tone, int line, bool closeRelationship, ReplyContext context)
        {
            string voice = NpcProfiles.VoiceName(npcName) ?? "generic";
            if (context == ReplyContext.HeartEvent)
                return $"heart.reaction.{voice}.{tone}";
            if (context == ReplyContext.Festival)
                return $"festival.reaction.{voice}.{tone}";
            if (closeRelationship && (voice == "generic" || NpcProfiles.CloseVillagerNames.Contains(voice)))
                return $"reaction.{voice}.{tone}.close";
            return $"reaction.{voice}.{tone}.{line}";
        }

        /// <summary>Line index for a villager on a day and context; normal prompts rotate, variants have one line.</summary>
        public static int LineIndex(string npcName, int daysPlayed, ReplyTone tone, ReplyContext context)
        {
            return context == ReplyContext.Normal
                ? PickIndex(NormalLineCount, npcName, daysPlayed, tone)
                : 0;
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
