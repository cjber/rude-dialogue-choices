using System.Collections.Generic;
using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;

namespace RudeDialogueChoices
{
    /// <summary>Offers polite, dismissive and rude replies after the first chat of the day with a villager.</summary>
    public sealed class ModEntry : Mod
    {
        private const int LinesPerTone = 3;

        private ModConfig config = new();

        /// <summary>Villagers already offered (or skipped by chance) today, per local player.</summary>
        private readonly PerScreen<HashSet<string>> handledToday = new(() => new HashSet<string>());

        /// <summary>Villagers talked to today who are waiting for the reply prompt once the dialogue closes.</summary>
        private readonly PerScreen<HashSet<string>> pending = new(() => new HashSet<string>());

        public override void Entry(IModHelper helper)
        {
            this.config = helper.ReadConfig<ModConfig>();
            helper.Events.GameLoop.DayStarted += this.OnDayStarted;
            helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
        }

        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            this.handledToday.Value.Clear();
            this.pending.Value.Clear();
        }

        private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady || !this.config.Enabled || Game1.currentLocation is null)
                return;

            Farmer player = Game1.player;
            foreach (NPC npc in Game1.currentLocation.characters)
            {
                if (!npc.IsVillager || !npc.CanSocialize || this.handledToday.Value.Contains(npc.Name) || this.pending.Value.Contains(npc.Name))
                    continue;
                if (player.friendshipData.TryGetValue(npc.Name, out Friendship friendship) && friendship.TalkedToToday)
                    this.pending.Value.Add(npc.Name);
            }

            // Wait until the villager's own dialogue has fully closed and the player is free.
            if (this.pending.Value.Count == 0 || Game1.activeClickableMenu != null || !Context.CanPlayerMove || Game1.eventUp || Game1.dialogueUp)
                return;

            string name = this.pending.Value.First();
            this.pending.Value.Remove(name);
            this.handledToday.Value.Add(name);

            NPC? speaker = Game1.currentLocation.characters.FirstOrDefault(c => c.Name == name);
            if (speaker is null)
                return;

            if (ReplyRules.ShouldAsk(this.config, name, Game1.random.NextDouble()))
                this.Ask(speaker);
        }

        private void Ask(NPC npc)
        {
            int day = (int)Game1.stats.DaysPlayed;
            Response[] responses = ReplyRules.Tones
                .Select(tone => new Response(tone.ToString(), this.Helper.Translation.Get($"reply.{tone}.{ReplyRules.PickIndex(LinesPerTone, npc.Name, day, tone)}")))
                .ToArray();

            Game1.currentLocation.createQuestionDialogue(
                this.Helper.Translation.Get("question", new { name = npc.displayName }),
                responses,
                (who, answer) => this.OnAnswered(npc, who, answer),
                npc
            );
        }

        private void OnAnswered(NPC npc, Farmer who, string answer)
        {
            if (!ReplyRules.TryParseTone(answer, out ReplyTone tone))
                return;

            int before = who.getFriendshipLevelForNPC(npc.Name);
            int delta = ReplyRules.FriendshipDelta(this.config, tone);
            if (delta != 0)
                who.changeFriendship(delta, npc);
            int after = who.getFriendshipLevelForNPC(npc.Name);
            this.Monitor.Log($"{npc.Name}: {tone} reply, friendship {before} -> {after}.", LogLevel.Trace);

            int line = ReplyRules.PickIndex(LinesPerTone, npc.Name, (int)Game1.stats.DaysPlayed, tone);
            string text = this.Helper.Translation.Get($"reaction.{tone}.{line}") + ReplyRules.Portrait(tone);

            if (ReplyRules.Emote(tone, this.config.ShowEmote) is int emote)
                npc.doEmote(emote);

            // The question box is still closing during this callback, so show the reaction next tick.
            this.Helper.Events.GameLoop.UpdateTicked += ShowReaction;
            void ShowReaction(object? sender, UpdateTickedEventArgs e)
            {
                if (Game1.activeClickableMenu != null)
                    return;
                this.Helper.Events.GameLoop.UpdateTicked -= ShowReaction;
                npc.CurrentDialogue.Push(new Dialogue(npc, null, text));
                Game1.drawDialogue(npc);
            }
        }
    }
}
