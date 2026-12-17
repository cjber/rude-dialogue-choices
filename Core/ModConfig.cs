using System;
using System.Collections.Generic;

namespace RudeDialogueChoices
{
    /// <summary>Player settings, stored in config.json.</summary>
    public sealed class ModConfig
    {
        /// <summary>Whether reply choices are offered at all.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Chance from 0 to 1 that a villager waits for your reply after your first chat of the day.</summary>
        public double ChanceToAsk { get; set; } = 1.0;

        /// <summary>Friendship points for a polite reply (250 points is one heart).</summary>
        public int PoliteFriendship { get; set; } = 0;

        /// <summary>Friendship points for a dismissive reply.</summary>
        public int DismissiveFriendship { get; set; } = -40;

        /// <summary>Friendship points for a rude reply.</summary>
        public int RudeFriendship { get; set; } = -100;

        /// <summary>Whether each villager's personality adjusts the friendship change for a reply.</summary>
        public bool PersonalityDeltas { get; set; } = true;

        /// <summary>Whether the villager shows an emote bubble after a dismissive or rude reply.</summary>
        public bool ShowEmote { get; set; } = true;

        /// <summary>Internal NPC names that never get reply choices.</summary>
        public List<string> ExcludedNpcs { get; set; } = new();

        /// <summary>Clamp values to their documented ranges and clean up the NPC list.</summary>
        public void Normalize()
        {
            if (double.IsNaN(this.ChanceToAsk) || this.ChanceToAsk < 0)
                this.ChanceToAsk = 0;
            else if (this.ChanceToAsk > 1)
                this.ChanceToAsk = 1;

            this.ExcludedNpcs = ConfigList.NormalizeNames(this.ExcludedNpcs);
        }
    }
}
