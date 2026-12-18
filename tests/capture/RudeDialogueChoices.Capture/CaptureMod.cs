using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;

namespace RudeDialogueChoices.Capture;

/// <summary>Test-only SMAPI mod that creates a fresh farm at runtime, checks the reply features in game and saves screenshots on Xvfb.</summary>
public sealed class CaptureMod : Mod
{
    private const string ModId = "cjber.RudeDialogueChoices";
    private const string DayStateKey = "cjber.RudeDialogueChoices.dayState";
    private const string HeartEventStateKey = "cjber.RudeDialogueChoices.heartEventState";

    private readonly string? outputDir = Environment.GetEnvironmentVariable("RDC_CAPTURE_OUT");

    private DateTime titleSeenAt;
    private bool createRequested;
    private bool saveLoaded;
    private int step;
    private DateTime stepAt;
    private DateTime waitDeadline;
    private int friendshipBeforeAnswer;
    private bool raiseCamera;
    private bool showTitle;

    public override void Entry(IModHelper helper)
    {
        helper.Events.GameLoop.SaveLoaded += (_, _) =>
        {
            this.saveLoaded = true;
            this.step = 0;
            this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(5);
            this.Monitor.Log(
                $"world ready; location={Game1.currentLocation?.NameOrUniqueName} tile={Game1.player.TilePoint.X},{Game1.player.TilePoint.Y} date={Game1.currentSeason} {Game1.dayOfMonth} time={Game1.timeOfDay} daysPlayed={Game1.stats.DaysPlayed}",
                LogLevel.Info);
        };
        helper.Events.GameLoop.UpdateTicked += (_, _) => this.OnUpdateTicked();
        // The lead image carries the mod's name in the game's own scroll lettering, drawn over the live scene.
        helper.Events.Display.RenderedActiveMenu += (_, e) =>
        {
            if (this.showTitle)
                StardewValley.BellsAndWhistles.SpriteText.drawStringWithScrollCenteredAt(e.SpriteBatch, "Rude Dialogue Choices", Game1.uiViewport.Width / 2, 48);
        };
    }

    private void OnUpdateTicked()
    {
        // The software cursor is drawn by the game itself and would sit in every screenshot.
        Game1.options.hardwareCursor = true;
        this.HoldCamera();

        if (!this.createRequested && Game1.activeClickableMenu is TitleMenu title)
        {
            if (this.titleSeenAt == default)
                this.titleSeenAt = DateTime.UtcNow;
            if (DateTime.UtcNow - this.titleSeenAt < TimeSpan.FromSeconds(2))
                return;
            this.createRequested = true;
            this.Monitor.Log("creating a new farm", LogLevel.Info);
            Game1.player.Name = Game1.player.displayName = "Ada";
            Game1.player.farmName.Value = "Juniper";
            Game1.player.favoriteThing.Value = "Tea";
            Game1.player.isCustomized.Value = true;
            Game1.whichFarm = 0;
            Game1.startingGameSeed = 424242UL;
            title.createdNewCharacter(skipIntro: true);
            Game1.saveOnNewDay = false;
            return;
        }

        if (!this.saveLoaded || !Context.IsWorldReady || Game1.player is null)
            return;

        if (DateTime.UtcNow < this.stepAt)
            return;

        try
        {
            this.RunStep();
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"capture step {this.step} failed: {ex}", LogLevel.Error);
            Environment.Exit(1);
        }
    }

    private void RunStep()
    {
        switch (this.step)
        {
            case 0:
                this.PrepareWorld();
                this.step = 1;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 1:
                this.StartChat("Lewis");
                this.step = 2;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1.2);
                break;
            case 2:
                this.CloseDialogue();
                this.step = 3;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
                break;
            case 3:
                this.WaitForQuestion("Lewis", 4);
                break;
            case 4:
                this.LogQuestion("Lewis", new[]
                {
                    "Good morning, Mayor Lewis. Busy day?",
                    "I can't stop to talk.",
                    "Your shorts are ridiculous."
                });
                this.friendshipBeforeAnswer = this.FriendshipPoints("Lewis");
                this.TakeScreenshot("reply-choices");
                this.AnswerQuestion("Rude");
                this.step = 5;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
                break;
            case 5:
                this.WaitForReaction("Lewis", 6);
                break;
            case 6:
                this.LogReaction("Lewis", "Ahem. I'll pretend I didn't hear that.", angryEmote: true);
                this.CheckFriendship("Lewis", -140);
                this.TakeScreenshot("rude-reaction");
                this.CloseDialogue();
                this.PrepareAbigailScene();
                this.step = 7;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 7:
                this.StartChat("Abigail");
                this.step = 8;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1.2);
                break;
            case 8:
                this.CloseDialogue();
                this.step = 9;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
                break;
            case 9:
                this.WaitForQuestion("Abigail", 10);
                break;
            case 10:
                this.LogQuestion("Abigail", new[]
                {
                    "Any new caves worth exploring?",
                    "Sorry, I'm busy. Catch you later.",
                    "Do you ever stop talking about monsters?"
                });
                this.friendshipBeforeAnswer = this.FriendshipPoints("Abigail");
                this.AnswerQuestion("Rude");
                this.step = 11;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
                break;
            case 11:
                this.WaitForReaction("Abigail", 12);
                break;
            case 12:
                this.LogReaction("Abigail", "That actually hurts, @. I'm going to my room.");
                this.CheckFriendship("Abigail", -120);
                this.TakeScreenshot("close-reaction");
                this.CloseDialogue();
                this.step = 13;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(500);
                break;
            case 13:
                this.WarpToHeartEvent();
                this.step = 131;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1.5);
                break;
            case 131:
                this.StartHeartEvent();
                this.step = 14;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1);
                break;
            case 14:
                this.EndHeartEvent();
                this.step = 15;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(12);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(300);
                break;
            case 15:
                this.WaitForHeartEventFinished();
                break;
            case 16:
                this.PrepareHaleyScene();
                this.step = 17;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                break;
            case 17:
                this.StartChat("Haley");
                this.step = 18;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1.2);
                break;
            case 18:
                this.CloseDialogue();
                this.step = 19;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
                break;
            case 19:
                this.WaitForQuestion("Haley", 20);
                break;
            case 20:
                this.LogQuestion("Haley", new[]
                {
                    "Thanks for showing me that, Haley.",
                    "That's a lot of feelings.",
                    "Don't get sappy on me."
                });
                this.friendshipBeforeAnswer = this.FriendshipPoints("Haley");
                this.AnswerQuestion("Rude");
                this.step = 21;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
                break;
            case 21:
                this.WaitForReaction("Haley", 22);
                break;
            case 22:
                this.LogReaction("Haley", "Wow. I actually try to be real with you and you say that?");
                this.TakeScreenshot("heart-event-variant");
                this.CloseDialogue();
                this.step = 23;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1);
                break;
            case 23:
                this.StartNextDay();
                this.step = 230;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 230:
                this.StartChat("Lewis");
                this.step = 231;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1.2);
                break;
            case 231:
                this.CloseDialogue();
                this.step = 232;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
                break;
            case 232:
                this.WaitForQuestion("Lewis", 233);
                break;
            case 233:
                this.LogQuestion("Lewis", new[]
                {
                    "The town looks well kept under your care.",
                    "Mm, I'm busy today.",
                    "About time you did some real work, Mayor.",
                    "I was out of line, Mayor. I apologise."
                });
                this.friendshipBeforeAnswer = this.FriendshipPoints("Lewis");
                this.showTitle = true;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(400);
                this.step = 234;
                break;
            case 234:
                this.TakeScreenshot("apology-choices");
                this.showTitle = false;
                this.AnswerQuestion("Apologise");
                this.step = 235;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
                break;
            case 235:
                this.WaitForReaction("Lewis", 236);
                break;
            case 236:
                this.LogReaction("Lewis", "Very well. Apology accepted, young one.");
                this.CheckFriendship("Lewis", 70);
                this.TakeScreenshot("apology-accepted");
                this.CloseDialogue();
                this.step = 237;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(500);
                break;
            case 237:
                this.OpenConfigMenu();
                this.step = 24;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 24:
                this.ShowTopConfigRows();
                this.step = 241;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1);
                break;
            case 241:
                this.TakeScreenshot("gmcm-settings");
                this.CloseDialogue();
                this.step = 25;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(500);
                break;
            case 25:
                Game1.warpFarmer("Town", 42, 74, 0);
                this.step = 251;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1.5);
                break;
            case 251:
                this.PrepareFestival();
                this.step = 26;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(20);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(500);
                break;
            case 26:
                this.WaitForFestivalReady();
                break;
            case 27:
                this.StartChat("Sam");
                this.step = 28;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1.2);
                break;
            case 28:
                this.CloseDialogue();
                this.step = 29;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
                break;
            case 29:
                this.WaitForQuestion("Sam", 30);
                break;
            case 30:
                this.LogQuestion("Sam", new[]
                {
                    "Are you enjoying the festival, Sam?",
                    "I'm just checking out the food.",
                    "This festival is kind of lame."
                });
                this.TakeScreenshot("festival-variant");
                this.AnswerQuestion("Rude");
                this.step = 31;
                this.waitDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
                break;
            case 31:
                this.WaitForReaction("Sam", 32);
                break;
            case 32:
                this.LogReaction("Sam", "Hey, I like it. There's music and free food.");
                this.Monitor.Log("capture complete", LogLevel.Info);
                this.step = 33;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1.5);
                break;
            case 33:
                Environment.Exit(0);
                break;
        }
    }

    // Dialogue boxes cover the lower third of the screen, so keep the farmer and the villager in the upper part.
    private void HoldCamera()
    {
        GameLocation? location = Game1.currentLocation;
        bool hold = this.raiseCamera && location is not null && !Game1.eventUp;
        Game1.viewportFreeze = hold;
        if (location is null || !hold)
            return;
        const int raise = 170;
        Vector2 at = Game1.player.Position;
        int x = (int)at.X + 32 - Game1.viewport.Width / 2;
        int y = (int)at.Y + 32 - Game1.viewport.Height / 2 + raise;
        Game1.viewport.X = Math.Clamp(x, 0, Math.Max(0, location.map.DisplayWidth - Game1.viewport.Width));
        Game1.viewport.Y = Math.Clamp(y, 0, Math.Max(0, location.map.DisplayHeight - Game1.viewport.Height));
    }

    private void PrepareWorld()
    {
        this.raiseCamera = true;
        // The new-player controls panels are shown once per save and gated by these mail flags.
        Game1.player.mailReceived.Add("button_tut_1");
        Game1.player.mailReceived.Add("button_tut_2");
        foreach (IClickableMenu panel in Game1.onScreenMenus.Where(m => m is ButtonTutorialMenu).ToList())
            Game1.onScreenMenus.Remove(panel);
        Game1.timeOfDay = 1000;
        Game1.currentSeason = "spring";
        Game1.dayOfMonth = 4;
        Game1.year = 1;
        Game1.stats.DaysPlayed = 4;
        Game1.setGraphicsForSeason();
        Game1.isRaining = false;
        Game1.isSnowing = false;
        Game1.isDebrisWeather = false;
        Game1.isLightning = false;
        Game1.options.desiredBaseZoomLevel = 1f;
        CloseOverlays();
        ClearHud();
        Game1.player.modData.Remove(DayStateKey);
        Game1.player.modData.Remove(HeartEventStateKey);

        this.ResetFriendship("Lewis", FriendshipStatus.Friendly, 500);
        this.ResetFriendship("Abigail", FriendshipStatus.Friendly, 500);

        NPC lewis = this.RequireNpc("Lewis");
        Game1.warpCharacter(lewis, "Town", new Point(47, 57));
        lewis.Halt();
        lewis.faceDirection(3);
        Game1.warpFarmer("Town", 46, 57, 1);
        Game1.player.FacingDirection = 1;

        this.Monitor.Log(
            $"prepared world at Town {Game1.player.TilePoint.X},{Game1.player.TilePoint.Y}; lewis={lewis.currentLocation?.NameOrUniqueName} {lewis.TilePoint.X},{lewis.TilePoint.Y} time={Game1.timeOfDay} season={Game1.currentSeason} day={Game1.dayOfMonth}",
            LogLevel.Info);
    }

    // The next morning: Lewis can be talked to again, and the grudge from the rude reply is still held.
    private void StartNextDay()
    {
        CloseOverlays();
        ClearHud();
        Game1.currentSeason = "spring";
        Game1.dayOfMonth = 5;
        Game1.stats.DaysPlayed = 5;
        Game1.timeOfDay = 1730;
        Game1.setGraphicsForSeason();
        Game1.isRaining = false;
        IModInfo info = this.Helper.ModRegistry.Get(ModId) ?? throw new InvalidOperationException("mod not loaded");
        object mod = Member(info, "Mod");
        mod.GetType().GetMethod("RestoreDayState", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(mod, null);
        foreach (Friendship friendship in Game1.player.friendshipData.Values)
            friendship.TalkedToToday = false;
        NPC lewis = this.RequireNpc("Lewis");
        Game1.warpCharacter(lewis, "Beach", new Point(35, 12));
        lewis.Halt();
        lewis.faceDirection(3);
        Game1.warpFarmer("Beach", 34, 12, 1);
        Game1.player.FacingDirection = 1;
        this.raiseCamera = true;
    }

    private void PrepareAbigailScene()
    {
        ClearHud();
        CloseOverlays();
        this.ResetFriendship("Abigail", FriendshipStatus.Dating, 500);
        NPC abigail = this.RequireNpc("Abigail");
        Game1.warpCharacter(abigail, "Town", new Point(41, 72));
        abigail.Halt();
        abigail.faceDirection(3);
        Game1.warpFarmer("Town", 40, 72, 1);
        Game1.player.FacingDirection = 1;
        Friendship friendship = Game1.player.friendshipData["Abigail"];
        this.Monitor.Log(
            $"prepared close relationship scene at Town {Game1.player.TilePoint.X},{Game1.player.TilePoint.Y}; abigail={abigail.currentLocation?.NameOrUniqueName} {abigail.TilePoint.X},{abigail.TilePoint.Y} status={friendship.Status} dating={friendship.IsDating()}",
            LogLevel.Info);
    }

    private void WarpToHeartEvent()
    {
        CloseOverlays();
        ClearHud();
        this.ResetFriendship("Haley", FriendshipStatus.Friendly, 500);
        Game1.warpFarmer("Beach", 35, 8, 2);
    }

    private void StartHeartEvent()
    {
        GameLocation beach = Game1.currentLocation;
        Event? heartEvent = beach.findEventById("13");
        if (heartEvent is null)
        {
            this.Monitor.Log("could not find Beach heart event 13", LogLevel.Error);
            Environment.Exit(1);
            return;
        }
        this.Monitor.Log(
            $"starting heart event id={heartEvent.id} asset={heartEvent.fromAssetName} isFestival={heartEvent.isFestival}",
            LogLevel.Info);
        beach.startEvent(heartEvent);
    }

    private void EndHeartEvent()
    {
        Event? heartEvent = Game1.currentLocation?.currentEvent;
        if (heartEvent is null)
        {
            this.Monitor.Log("heart event was not active when ending it", LogLevel.Error);
            Environment.Exit(1);
            return;
        }
        this.Monitor.Log($"ending heart event id={heartEvent.id} eventUp={Game1.eventUp}", LogLevel.Info);
        heartEvent.exitEvent();
    }

    private void WaitForHeartEventFinished()
    {
        if (!Game1.eventUp && Game1.player.CanMove)
        {
            string saved = Game1.player.modData.TryGetValue(HeartEventStateKey, out string value) ? value : "";
            this.Monitor.Log($"heart event finished; heartState='{saved}' eventUp={Game1.eventUp} location={Game1.currentLocation?.NameOrUniqueName} time={Game1.timeOfDay}", LogLevel.Info);
            if (!saved.Contains("Haley"))
            {
                this.Monitor.Log("heart event state did not record Haley", LogLevel.Error);
                Environment.Exit(1);
                return;
            }
            this.step = 16;
            this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
            return;
        }
        if (DateTime.UtcNow >= this.waitDeadline)
        {
            this.Monitor.Log(
                $"timed out waiting for heart event to finish; eventUp={Game1.eventUp} canMove={Game1.player.CanMove} location={Game1.currentLocation?.NameOrUniqueName}",
                LogLevel.Error);
            Environment.Exit(1);
        }
        this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
    }

    private void PrepareHaleyScene()
    {
        ClearHud();
        CloseOverlays();
        Game1.warpCharacter(this.RequireNpc("Abigail"), "SeedShop", new Point(6, 5));
        NPC haley = this.RequireNpc("Haley");
        Game1.warpCharacter(haley, "Beach", new Point(35, 12));
        haley.Halt();
        haley.faceDirection(3);
        Game1.warpFarmer("Beach", 34, 12, 1);
        Game1.player.FacingDirection = 1;
        this.Monitor.Log(
            $"prepared heart-event scene at Beach {Game1.player.TilePoint.X},{Game1.player.TilePoint.Y}; haley={haley.currentLocation?.NameOrUniqueName} {haley.TilePoint.X},{haley.TilePoint.Y}",
            LogLevel.Info);
    }

    private void PrepareFestival()
    {
        this.raiseCamera = false;
        ClearHud();
        CloseOverlays();
        this.ResetFriendship("Sam", FriendshipStatus.Friendly, 500);
        Game1.currentSeason = "spring";
        Game1.dayOfMonth = 13;
        Game1.year = 1;
        Game1.setGraphicsForSeason();
        Game1.timeOfDay = 1000;
        Game1.isRaining = false;
        bool loaded = Event.tryToLoadFestival("spring13", out Event? festivalEvent);
        this.Monitor.Log($"tryToLoadFestival result={loaded} id={festivalEvent?.id ?? "none"} commands={festivalEvent?.eventCommands?.Length ?? -1}", LogLevel.Info);
        if (!loaded)
            Game1.currentLocation?.checkForEvents();
        else
            Game1.currentLocation?.startEvent(festivalEvent!);
        Event? active = Game1.currentLocation?.currentEvent;
        this.Monitor.Log(
            $"prepared festival; date={Game1.currentSeason} {Game1.dayOfMonth} time={Game1.timeOfDay} location={Game1.currentLocation?.NameOrUniqueName} temp={Game1.currentLocation?.IsTemporary} eventUp={Game1.eventUp} festival={Utility.isFestivalDay()} active={active?.id ?? "none"} activeFestival={active?.isFestival}",
            LogLevel.Info);
    }

    private void WaitForFestivalReady()
    {
        Event? ev = Game1.currentLocation?.currentEvent;
        bool festival = ev is { isFestival: true };
        bool canMove = Context.CanPlayerMove && !Game1.dialogueUp && Game1.activeClickableMenu is null;
        NPC? sam = ev?.actors?.FirstOrDefault(c => c.Name == "Sam");
        if (festival && canMove && sam is not null && ev is not null)
        {
            Event readyEvent = ev;
            this.Monitor.Log(
                $"festival ready; location={Game1.currentLocation?.NameOrUniqueName} eventUp={Game1.eventUp} eventId={readyEvent.id} canMove={Context.CanPlayerMove} sam={sam.TilePoint.X},{sam.TilePoint.Y} actors={readyEvent.actors.Count} characters={Game1.currentLocation?.characters.Count} samSocial={sam.IsVillager}/{sam.CanSocialize}",
                LogLevel.Info);
            sam.Halt();
            sam.faceDirection(3);
            Game1.player.Position = new Vector2(sam.Position.X - 64f, sam.Position.Y);
            Game1.player.Halt();
            Game1.player.faceDirection(1);
            this.step = 27;
            this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1.5);
            return;
        }
        if (DateTime.UtcNow >= this.waitDeadline)
        {
            this.Monitor.Log(
                $"timed out waiting for festival; location={Game1.currentLocation?.NameOrUniqueName} eventUp={Game1.eventUp} dialogueUp={Game1.dialogueUp} menu={Game1.activeClickableMenu?.GetType().Name ?? "none"} canMove={Game1.player?.CanMove} festival={Utility.isFestivalDay()} eventId={ev?.id ?? "none"} isFestival={ev?.isFestival} characters={Game1.currentLocation?.characters.Count} actors={ev?.actors?.Count ?? -1} sam={sam is not null}",
                LogLevel.Error);
            Environment.Exit(1);
        }
        if (DateTime.UtcNow >= this.stepAt)
        {
            this.Monitor.Log(
                $"waiting for festival; location={Game1.currentLocation?.NameOrUniqueName} eventUp={Game1.eventUp} dialogueUp={Game1.dialogueUp} canMove={Game1.player?.CanMove} eventId={ev?.id ?? "none"} isFestival={ev?.isFestival} characters={Game1.currentLocation?.characters.Count} actors={ev?.actors?.Count ?? -1} control={ev?.playerControlSequence}",
                LogLevel.Info);
            this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
        }
    }

    private void ResetFriendship(string name, FriendshipStatus status, int points)
    {
        if (!Game1.player.friendshipData.ContainsKey(name))
            Game1.player.friendshipData[name] = new Friendship();
        Friendship friendship = Game1.player.friendshipData[name];
        friendship.TalkedToToday = false;
        friendship.Status = status;
        friendship.Points = points;
    }

    private int FriendshipPoints(string name)
    {
        return Game1.player.friendshipData.TryGetValue(name, out Friendship friendship) ? friendship.Points : 0;
    }

    private void CheckFriendship(string name, int expectedDelta)
    {
        int after = this.FriendshipPoints(name);
        int actual = after - this.friendshipBeforeAnswer;
        this.Monitor.Log($"friendship for {name}: {this.friendshipBeforeAnswer} -> {after} ({actual:+0;-0;0})", LogLevel.Info);
        if (actual != expectedDelta)
        {
            this.Monitor.Log($"expected friendship change {expectedDelta} for {name}, got {actual}", LogLevel.Error);
            Environment.Exit(1);
        }
    }

    private void StartChat(string name)
    {
        NPC npc = this.FindNpc(name) ?? this.RequireNpc(name);
        bool result = npc.checkAction(Game1.player, Game1.currentLocation);
        bool talked = Game1.player.friendshipData.TryGetValue(name, out Friendship friendship) && friendship.TalkedToToday;
        this.Monitor.Log(
            $"started chat with {name} result={result} dialogueUp={Game1.dialogueUp} activeMenu={Game1.activeClickableMenu?.GetType().Name ?? "none"} talked={talked} npcLocation={npc.currentLocation?.NameOrUniqueName}",
            LogLevel.Info);
    }

    private void WaitForQuestion(string name, int nextStep)
    {
        if (Game1.activeClickableMenu is DialogueBox box && box.isQuestion)
        {
            this.step = nextStep;
            this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(1);
            this.Monitor.Log($"question dialogue ready for {name}", LogLevel.Info);
            return;
        }
        if (DateTime.UtcNow >= this.waitDeadline)
        {
            this.Monitor.Log(
                $"timed out waiting for {name} question dialogue; activeMenu={Game1.activeClickableMenu?.GetType().Name ?? "none"} dialogueUp={Game1.dialogueUp} canMove={Context.CanPlayerMove}",
                LogLevel.Error);
            Environment.Exit(1);
            return;
        }
        this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(200);
    }

    private void WaitForReaction(string name, int nextStep)
    {
        if (Game1.activeClickableMenu is DialogueBox box && !box.isQuestion && string.Equals(box.characterDialogue?.speaker?.Name, name, StringComparison.Ordinal))
        {
            if (box.characterIndexInDialogue < box.getCurrentString().Length)
                box.finishTyping();
            this.step = nextStep;
            this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(300);
            this.Monitor.Log($"reaction dialogue ready for {name}", LogLevel.Info);
            return;
        }
        if (DateTime.UtcNow >= this.waitDeadline)
        {
            this.Monitor.Log(
                $"timed out waiting for {name} reaction dialogue; activeMenu={Game1.activeClickableMenu?.GetType().Name ?? "none"} speaker={Game1.currentSpeaker?.Name ?? "none"} dialogueUp={Game1.dialogueUp}",
                LogLevel.Error);
            Environment.Exit(1);
            return;
        }
        this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(100);
    }

    private void LogQuestion(string name, string[] expected)
    {
        if (Game1.activeClickableMenu is not DialogueBox box || !box.isQuestion)
        {
            this.Monitor.Log($"no question dialogue open for {name}", LogLevel.Error);
            Environment.Exit(1);
            return;
        }
        string question = box.dialogues.FirstOrDefault() ?? "";
        string responses = string.Join(" | ", box.responses.Select(r => $"{r.responseKey}={r.responseText}"));
        this.Monitor.Log($"question for {name}: '{question}' responses=[{responses}]", LogLevel.Info);
        string[] actual = box.responses.Select(r => r.responseText).ToArray();
        if (!actual.SequenceEqual(expected))
        {
            this.Monitor.Log($"unexpected responses for {name}: got [{string.Join(" | ", actual)}]", LogLevel.Error);
            Environment.Exit(1);
        }
    }

    private void AnswerQuestion(string key)
    {
        if (Game1.activeClickableMenu is not DialogueBox box || !box.isQuestion)
        {
            this.Monitor.Log($"cannot answer {key}: no question dialogue open", LogLevel.Error);
            Environment.Exit(1);
            return;
        }
        Response? response = box.responses.FirstOrDefault(r => string.Equals(r.responseKey, key, StringComparison.Ordinal));
        if (response is null)
        {
            this.Monitor.Log($"cannot answer {key}: response key missing", LogLevel.Error);
            Environment.Exit(1);
            return;
        }
        string text = response.responseText;
        bool answered = Game1.currentLocation.answerDialogue(response);
        this.Monitor.Log($"answered with key={key} text='{text}' result={answered}", LogLevel.Info);
        box.closeDialogue();
    }

    private void LogReaction(string name, string expected, bool angryEmote = false)
    {
        if (Game1.activeClickableMenu is not DialogueBox box || box.isQuestion)
        {
            this.Monitor.Log($"no reaction dialogue open for {name}", LogLevel.Error);
            Environment.Exit(1);
            return;
        }
        string line = box.characterDialogue?.getCurrentDialogue() ?? "";
        NPC? npc = this.FindNpc(name);
        this.Monitor.Log($"reaction for {name}: '{line}' speaker={box.characterDialogue?.speaker?.Name ?? "none"} emote={npc?.CurrentEmote ?? 0} isEmoting={npc?.isEmoting ?? false}", LogLevel.Info);
        string rendered = expected.Replace("@", Game1.player.Name);
        if (line != rendered)
        {
            this.Monitor.Log($"unexpected reaction for {name}: expected '{rendered}', got '{line}'", LogLevel.Error);
            Environment.Exit(1);
        }
        // Vanilla emote 12 is the angry bubble the mod shows after a rude reply.
        if (angryEmote && !(npc is { isEmoting: true, CurrentEmote: 12 }))
        {
            this.Monitor.Log($"the angry emote is not showing for {name}", LogLevel.Error);
            Environment.Exit(1);
        }
    }

    private void OpenConfigMenu()
    {
        CloseOverlays();
        ClearHud();
        IGenericModConfigMenuApi? configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
        IManifest? mod = this.Helper.ModRegistry.Get(ModId)?.Manifest;
        if (configMenu is null || mod is null)
        {
            this.Monitor.Log($"cannot open config menu (gmcm={configMenu is not null}, mod={mod is not null})", LogLevel.Error);
            Environment.Exit(1);
            return;
        }
        configMenu.OpenModMenu(mod);
        this.Monitor.Log($"opened config menu; activeMenu={Game1.activeClickableMenu?.GetType().Name ?? "none"}", LogLevel.Info);
    }

    private NPC RequireNpc(string name)
    {
        NPC? npc = Game1.getCharacterFromName(name, mustBeVillager: true, includeEventActors: true);
        if (npc is null)
        {
            this.Monitor.Log($"missing NPC {name}", LogLevel.Error);
            Environment.Exit(1);
            throw new InvalidOperationException($"missing NPC {name}");
        }
        return npc;
    }

    private NPC? FindNpc(string name)
    {
        NPC? actor = Game1.currentLocation?.currentEvent?.actors?.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.Ordinal));
        if (actor is not null)
            return actor;
        NPC? local = Game1.currentLocation?.characters.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.Ordinal));
        if (local is not null)
            return local;
        return Game1.getCharacterFromName(name, mustBeVillager: true, includeEventActors: true);
    }

    private static void CloseOverlays()
    {
        if (Game1.activeClickableMenu is not null)
            Game1.exitActiveMenu();
        Game1.dialogueUp = false;
        Game1.currentSpeaker = null;
        Game1.eventUp = false;
        Game1.farmEvent = null;
        Game1.farmEventOverride = null;
        if (Game1.currentLocation?.currentEvent is { } currentEvent)
        {
            currentEvent.cleanup();
            Game1.currentLocation.currentEvent = null;
        }
        Game1.player?.forceCanMove();
    }

    private static void ClearHud()
    {
        FieldInfo? field = typeof(Game1).GetField("hudMessages", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        if (field?.GetValue(null) is IList messages)
            messages.Clear();
    }

    private void CloseDialogue()
    {
        if (Game1.activeClickableMenu is DialogueBox box)
        {
            MethodInfo? close = box.GetType().GetMethod("closeDialogue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            close?.Invoke(box, null);
        }
        if (Game1.activeClickableMenu is not null)
            Game1.exitActiveMenu();
        Game1.dialogueUp = false;
        Game1.currentSpeaker = null;
        Game1.player?.forceCanMove();
        this.Monitor.Log($"closed dialogue; activeMenu={Game1.activeClickableMenu?.GetType().Name ?? "none"} dialogueUp={Game1.dialogueUp}", LogLevel.Info);
    }

    /// <summary>
    /// Scrolls the open config page to its top and hides the rows the table would only show partly,
    /// so every visible row is whole. Everything shown is the real menu.
    /// </summary>
    private void ShowTopConfigRows()
    {
        IClickableMenu menu = Game1.activeClickableMenu ?? throw new InvalidOperationException("config menu is not open");
        object table = Member(menu, "Table");
        object scrollbar = Member(table, "Scrollbar");
        Member(scrollbar, "TopRow", 0);

        var rows = (System.Collections.IEnumerable)Member(table, "Rows");
        float tableTop = ((Vector2)Member(table, "Position")).Y;
        float tableBottom = tableTop + ((Vector2)Member(table, "Size")).Y;
        foreach (Array row in rows)
        {
            foreach (object element in row)
            {
                // Table.Update moves the rows every tick, so the test runs against the live layout.
                Member(element, "ForceHide", (Func<bool>)(() =>
                {
                    float y = ((Vector2)Member(element, "Position")).Y;
                    return y < tableTop || y + (int)Member(element, "Height") > tableBottom;
                }));
            }
        }
    }

    private static object Member(object target, string name, object? set = null)
    {
        const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        Type? type = target.GetType();
        while (type is not null)
        {
            System.Reflection.FieldInfo? field = type.GetField(name, flags | System.Reflection.BindingFlags.DeclaredOnly);
            if (field is not null)
            {
                if (set is not null)
                    field.SetValue(target, set);
                return field.GetValue(target)!;
            }
            System.Reflection.PropertyInfo? property = type.GetProperty(name, flags | System.Reflection.BindingFlags.DeclaredOnly);
            if (property is not null)
            {
                if (set is not null)
                    property.SetValue(target, set);
                return property.GetValue(target)!;
            }
            type = type.BaseType;
        }
        throw new InvalidOperationException($"{target.GetType().Name} has no member {name}");
    }

    private void TakeScreenshot(string name)
    {
        try
        {
            string dir = !string.IsNullOrEmpty(this.outputDir) ? this.outputDir : Path.Combine(Environment.CurrentDirectory, "docs", "screenshots");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, name + ".png");
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = "import",
                ArgumentList = { "-window", "root", path },
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            });
            if (process is null)
            {
                this.Monitor.Log("failed to start import", LogLevel.Error);
                Environment.Exit(1);
                return;
            }
            process.WaitForExit(10000);
            if (process.ExitCode == 0)
                this.Monitor.Log($"saved screenshot {path} activeMenu={Game1.activeClickableMenu?.GetType().Name ?? "none"} dialogueUp={Game1.dialogueUp}", LogLevel.Info);
            else
            {
                this.Monitor.Log($"import failed: {process.StandardError.ReadToEnd()}", LogLevel.Error);
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"screenshot {name} failed: {ex}", LogLevel.Error);
            Environment.Exit(1);
        }
    }
}
