using System;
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
        private const string DayStateKey = "cjber.RudeDialogueChoices.dayState";
        private const string HeartEventStateKey = "cjber.RudeDialogueChoices.heartEventState";
        private const string GrudgeStateKey = "cjber.RudeDialogueChoices.grudgeState";
        private const string GmcmUniqueId = "spacechase0.GenericModConfigMenu";

        private ModConfig config = new();

        /// <summary>Villagers already handled today, per local player.</summary>
        private readonly PerScreen<DailyReplyTracker> tracker = new(() => new DailyReplyTracker());

        /// <summary>Villagers still upset after an earlier reply, per local player.</summary>
        private readonly PerScreen<GrudgeBook> grudges = new(() => new GrudgeBook());

        /// <summary>Reaction dialogue waiting to show, per local player.</summary>
        private readonly PerScreen<ReactionQueue> reactions = new(() => new ReactionQueue());

        /// <summary>Current event and its heart-event villagers, per local player.</summary>
        private readonly PerScreen<HeartEventWatch> heartEvents = new(() => new HeartEventWatch());

        private sealed class HeartEventWatch
        {
            public Event? ActiveEvent { get; set; }

            public List<string> NpcNames { get; set; } = new();
        }

        public override void Entry(IModHelper helper)
        {
            this.config = this.Normalize(helper.ReadConfig<ModConfig>());

            helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
            helper.Events.GameLoop.DayStarted += this.OnDayStarted;
            helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
            helper.Events.GameLoop.ReturnedToTitle += this.OnReturnedToTitle;
            helper.Events.Player.Warped += this.OnWarped;
            helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
        }

        private ModConfig Normalize(ModConfig? loaded)
        {
            ModConfig result = loaded ?? new ModConfig();
            result.Normalize();
            return result;
        }

        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            IGenericModConfigMenuApi? api = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>(GmcmUniqueId);
            if (api is null)
                return;
            this.RegisterConfigMenu(api);
        }

        private void RegisterConfigMenu(IGenericModConfigMenuApi api)
        {
            ITranslationHelper translation = this.Helper.Translation;

            api.Register(
                this.ModManifest,
                reset: () =>
                {
                    this.config = new ModConfig();
                    this.config.Normalize();
                    this.Helper.WriteConfig(this.config);
                },
                save: () =>
                {
                    this.config.Normalize();
                    this.Helper.WriteConfig(this.config);
                }
            );

            api.AddSectionTitle(this.ModManifest, () => translation.Get("config.section.general").ToString());
            api.AddBoolOption(
                this.ModManifest,
                getValue: () => this.config.Enabled,
                setValue: value => this.config.Enabled = value,
                name: () => translation.Get("config.enabled.name").ToString(),
                tooltip: () => translation.Get("config.enabled.tooltip").ToString(),
                fieldId: "enabled"
            );
            api.AddNumberOption(
                this.ModManifest,
                getValue: () => (float)this.config.ChanceToAsk,
                setValue: value => this.config.ChanceToAsk = Math.Round(value, 2),
                name: () => translation.Get("config.chance.name").ToString(),
                tooltip: () => translation.Get("config.chance.tooltip").ToString(),
                min: 0f,
                max: 1f,
                interval: 0.05f,
                formatValue: value => $"{value:0%}",
                fieldId: "chanceToAsk"
            );

            api.AddSectionTitle(this.ModManifest, () => translation.Get("config.section.replies").ToString());
            api.AddNumberOption(
                this.ModManifest,
                getValue: () => this.config.PoliteFriendship,
                setValue: value => this.config.PoliteFriendship = value,
                name: () => translation.Get("config.polite.name").ToString(),
                tooltip: () => translation.Get("config.polite.tooltip").ToString(),
                min: -2500,
                max: 2500,
                interval: 10,
                fieldId: "politeFriendship"
            );
            api.AddNumberOption(
                this.ModManifest,
                getValue: () => this.config.DismissiveFriendship,
                setValue: value => this.config.DismissiveFriendship = value,
                name: () => translation.Get("config.dismissive.name").ToString(),
                tooltip: () => translation.Get("config.dismissive.tooltip").ToString(),
                min: -2500,
                max: 2500,
                interval: 10,
                fieldId: "dismissiveFriendship"
            );
            api.AddNumberOption(
                this.ModManifest,
                getValue: () => this.config.RudeFriendship,
                setValue: value => this.config.RudeFriendship = value,
                name: () => translation.Get("config.rude.name").ToString(),
                tooltip: () => translation.Get("config.rude.tooltip").ToString(),
                min: -2500,
                max: 2500,
                interval: 10,
                fieldId: "rudeFriendship"
            );
            api.AddBoolOption(
                this.ModManifest,
                getValue: () => this.config.Grudges,
                setValue: value => this.config.Grudges = value,
                name: () => translation.Get("config.grudges.name").ToString(),
                tooltip: () => translation.Get("config.grudges.tooltip").ToString(),
                fieldId: "grudges"
            );
            api.AddNumberOption(
                this.ModManifest,
                getValue: () => this.config.ApologyRefundPercent,
                setValue: value => this.config.ApologyRefundPercent = value,
                name: () => translation.Get("config.refund.name").ToString(),
                tooltip: () => translation.Get("config.refund.tooltip").ToString(),
                min: 0,
                max: 100,
                interval: 5,
                formatValue: value => $"{value}%",
                fieldId: "apologyRefundPercent"
            );
            api.AddBoolOption(
                this.ModManifest,
                getValue: () => this.config.PersonalityDeltas,
                setValue: value => this.config.PersonalityDeltas = value,
                name: () => translation.Get("config.personality.name").ToString(),
                tooltip: () => translation.Get("config.personality.tooltip").ToString(),
                fieldId: "personalityDeltas"
            );
            api.AddBoolOption(
                this.ModManifest,
                getValue: () => this.config.ShowEmote,
                setValue: value => this.config.ShowEmote = value,
                name: () => translation.Get("config.emote.name").ToString(),
                tooltip: () => translation.Get("config.emote.tooltip").ToString(),
                fieldId: "showEmote"
            );
            api.AddTextOption(
                this.ModManifest,
                getValue: () => ConfigList.Format(this.config.ExcludedNpcs),
                setValue: value => this.config.ExcludedNpcs = ConfigList.Parse(value),
                name: () => translation.Get("config.excluded.name").ToString(),
                tooltip: () => translation.Get("config.excluded.tooltip").ToString(),
                fieldId: "excludedNpcs"
            );
        }

        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            this.RestoreDayState();
            this.PersistState();
        }

        private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
        {
            this.RestoreDayState();
        }

        private void OnReturnedToTitle(object? sender, ReturnedToTitleEventArgs e)
        {
            this.tracker.Value.Reset();
            this.grudges.Value.Clear();
            this.reactions.Value.Clear();
            this.heartEvents.Value.ActiveEvent = null;
            this.heartEvents.Value.NpcNames = new();
        }

        private void OnWarped(object? sender, WarpedEventArgs e)
        {
            if (e.IsLocalPlayer)
                this.tracker.Value.CancelPending();
        }

        private void RestoreDayState()
        {
            if (Game1.player is null)
                return;
            int day = (int)Game1.stats.DaysPlayed;
            string? saved = Game1.player.modData.TryGetValue(DayStateKey, out string value) ? value : null;
            DayStateCodec.TryRestore(this.tracker.Value, day, saved);
            string? savedHeart = Game1.player.modData.TryGetValue(HeartEventStateKey, out string heartValue) ? heartValue : null;
            this.grudges.Value.Restore(Game1.player.modData.TryGetValue(GrudgeStateKey, out string grudgeValue) ? grudgeValue : null);
            this.grudges.Value.Expire(day);
            if (DayStateCodec.TryParse(savedHeart, out int heartDay, out List<string> heartNames) && heartDay == day)
                this.tracker.Value.RestoreHeartEvents(heartNames);
        }

        private void PersistState()
        {
            if (Game1.player is null)
                return;
            int day = (int)Game1.stats.DaysPlayed;
            Game1.player.modData[DayStateKey] = DayStateCodec.Serialize(day, this.tracker.Value.HandledNames);
            Game1.player.modData[HeartEventStateKey] = DayStateCodec.Serialize(day, this.tracker.Value.HeartEventNames);
            Game1.player.modData[GrudgeStateKey] = this.grudges.Value.Serialize();
        }

        private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady || Game1.currentLocation is null || Game1.player is null)
                return;

            bool festivalDay = Utility.isFestivalDay();
            Event? currentEvent = Game1.currentLocation.currentEvent;
            bool festivalFreeRoam = festivalDay && currentEvent is { isFestival: true } && currentEvent.festivalTimer <= 0;
            bool blockingEvent = Game1.eventUp && !festivalFreeRoam;

            this.TrackHeartEvent();
            this.TryShowReaction(blockingEvent);

            if (!this.config.Enabled)
                return;

            Farmer player = Game1.player;
            if (ReplyRules.CanTrackTalk(blockingEvent))
            {
                foreach (NPC npc in this.CurrentCharacters())
                {
                    if (!npc.IsVillager || !npc.CanSocialize)
                        continue;
                    if (player.friendshipData.TryGetValue(npc.Name, out Friendship friendship) && friendship.TalkedToToday)
                        this.tracker.Value.ObserveTalked(npc.Name);
                }
            }

            bool canOffer = ReplyRules.CanOffer(
                blockingEvent,
                Game1.dialogueUp,
                Game1.activeClickableMenu != null,
                Context.CanPlayerMove
            );
            if (!this.tracker.Value.HasPending || !canOffer)
                return;

            bool TryFindSpeaker(string name) => this.CurrentCharacters().Any(c => c.Name == name && c.IsVillager && c.CanSocialize);
            if (!this.tracker.Value.TryTakeNext(TryFindSpeaker, out string? name) || name is null)
                return;
            this.PersistState();

            NPC? speaker = this.CurrentCharacters().FirstOrDefault(c => c.Name == name);
            if (speaker is null)
                return;

            if (ReplyRules.ShouldAsk(this.config, name, Game1.random.NextDouble()))
            {
                ReplyContext context = this.tracker.Value.HasHeartEventToday(name)
                    ? ReplyContext.HeartEvent
                    : festivalFreeRoam ? ReplyContext.Festival : ReplyContext.Normal;
                this.Ask(speaker, context);
            }
        }

        private void TrackHeartEvent()
        {
            HeartEventWatch watch = this.heartEvents.Value;
            Event? current = Game1.currentLocation?.currentEvent;
            if (Game1.eventUp && current is not null)
            {
                if (!ReferenceEquals(watch.ActiveEvent, current))
                {
                    watch.ActiveEvent = current;
                    watch.NpcNames = this.FindHeartEventNpcs(current).ToList();
                    if (watch.NpcNames.Count > 0)
                        this.Monitor.Log($"Watching heart event {current.id} for {string.Join(", ", watch.NpcNames)}.", LogLevel.Trace);
                }
                return;
            }
            if (watch.ActiveEvent is null)
                return;

            List<string> names = watch.NpcNames;
            watch.ActiveEvent = null;
            watch.NpcNames = new();
            if (names.Count == 0 || Game1.player is null)
                return;

            foreach (string name in names)
                this.tracker.Value.MarkHeartEvent(name);
            this.PersistState();
            this.Monitor.Log($"Heart event finished; next chat today uses heart-event lines for {string.Join(", ", names)}.", LogLevel.Trace);
        }

        private IEnumerable<string> FindHeartEventNpcs(Event currentEvent)
        {
            if (currentEvent.isFestival || currentEvent.isWedding)
                return Array.Empty<string>();
            if (string.IsNullOrWhiteSpace(currentEvent.fromAssetName) || string.IsNullOrWhiteSpace(currentEvent.id))
                return Array.Empty<string>();
            if (currentEvent.id == "-1" || currentEvent.id == "-2")
                return Array.Empty<string>();
            try
            {
                Dictionary<string, string> events = this.Helper.GameContent.Load<Dictionary<string, string>>(currentEvent.fromAssetName);
                return HeartEventRule.InvolvedNpcs(events.Keys, currentEvent.id);
            }
            catch (Exception ex)
            {
                this.Monitor.Log($"Could not read event data for {currentEvent.fromAssetName}: {ex.Message}", LogLevel.Trace);
                return Array.Empty<string>();
            }
        }

        private IEnumerable<NPC> CurrentCharacters()
        {
            if (Game1.currentLocation is null)
                yield break;
            foreach (NPC npc in Game1.currentLocation.characters)
                yield return npc;
            Event? currentEvent = Game1.currentLocation.currentEvent;
            if (currentEvent is not { isFestival: true })
                yield break;
            foreach (NPC npc in currentEvent.actors)
                yield return npc;
        }

        private void TryShowReaction(bool blockingEvent)
        {
            if (Game1.currentLocation is null || Game1.player is null)
                return;

            bool canShow = ReplyRules.CanOffer(
                blockingEvent,
                Game1.dialogueUp,
                Game1.activeClickableMenu != null,
                Context.CanPlayerMove
            );
            bool NpcPresent(string name) => this.CurrentCharacters().Any(c => c.Name == name);
            if (!this.reactions.Value.TryTake((int)Game1.stats.DaysPlayed, canShow, NpcPresent, out PendingReaction pending))
                return;

            NPC? speaker = this.CurrentCharacters().FirstOrDefault(c => c.Name == pending.NpcName);
            if (speaker is null)
                return;

            speaker.CurrentDialogue.Push(new Dialogue(speaker, null, pending.Text));
            Game1.drawDialogue(speaker);
        }

        private void Ask(NPC npc, ReplyContext context)
        {
            int day = (int)Game1.stats.DaysPlayed;
            bool upset = this.config.Grudges && this.grudges.Value.IsUpset(npc.Name, day);
            Response[] responses = ReplyRules.ChoicesFor(upset)
                .Select(tone =>
                {
                    string key = tone == ReplyTone.Apologise
                        ? ReplyRules.ApologyReplyKey(npc.Name)
                        : ReplyRules.ReplyKey(npc.Name, tone, ReplyRules.LineIndex(npc.Name, day, tone, context), context);
                    return new Response(tone.ToString(), this.Helper.Translation.Get(key));
                })
                .ToArray();

            Game1.currentLocation.createQuestionDialogue(
                this.Helper.Translation.Get(upset ? "question.grudge" : "question", new { name = npc.displayName }),
                responses,
                (who, answer) => this.OnAnswered(npc, who, answer, context),
                npc
            );
        }

        private void OnAnswered(NPC npc, Farmer who, string answer, ReplyContext context)
        {
            if (!ReplyRules.TryParseTone(answer, out ReplyTone tone))
                return;

            int day = (int)Game1.stats.DaysPlayed;
            int before = who.getFriendshipLevelForNPC(npc.Name);
            int delta = tone == ReplyTone.Apologise
                ? this.grudges.Value.Apologise(npc.Name, day, this.config.ApologyRefundPercent)
                : ReplyRules.FriendshipDelta(this.config, npc.Name, tone);
            if (delta != 0)
                who.changeFriendship(delta, npc);
            int after = who.getFriendshipLevelForNPC(npc.Name);
            if (this.config.Grudges)
                this.grudges.Value.Record(npc.Name, day, tone, after - before);
            this.PersistState();
            this.Monitor.Log(
                $"{npc.Name}: {tone} reply ({NpcProfiles.PersonalityOf(npc.Name)}, {context}), friendship {before} -> {after} ({delta:+0;-0;0}).",
                LogLevel.Trace
            );

            bool closeRelationship = who.friendshipData.TryGetValue(npc.Name, out Friendship friendship)
                && (friendship.IsDating() || friendship.IsEngaged() || friendship.IsMarried() || friendship.IsRoommate());
            string key = tone == ReplyTone.Apologise
                ? ReplyRules.ApologyReactionKey(npc.Name, closeRelationship)
                : ReplyRules.ReactionKey(npc.Name, tone, ReplyRules.LineIndex(npc.Name, day, tone, context), closeRelationship, context);
            string text = this.Helper.Translation.Get(key) + ReplyRules.Portrait(tone, npc.Name);

            if (ReplyRules.Emote(tone, this.config.ShowEmote) is int emote)
                npc.doEmote(emote);

            // The question box is still closing during this callback, so show the reaction once the player is free.
            this.reactions.Value.Enqueue(npc.Name, day, text);
        }
    }
}
