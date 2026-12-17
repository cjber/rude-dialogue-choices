# Rude Dialogue Choices

Rude Dialogue Choices adds a reply prompt after your first chat of the day with each villager in Stardew Valley. Answer politely, dismissively or rudely, and the villager answers in their own voice while friendship changes by the amount for that reply and their personality.

For Stardew Valley 1.6.15 on SMAPI 4.5.2 or later.

![Lewis's reply choices](https://raw.githubusercontent.com/cjber/rude-dialogue-choices/main/docs/screenshots/reply-choices.png)

*The three reply choices after talking to Lewis.*

## How it works

Talk to a villager as usual. When their dialogue closes, choose a reply:

| Reply | Default friendship | Villager reaction |
| --- | --- | --- |
| Polite | 0 | Happy line and portrait |
| Dismissive | -40 | Sad line and portrait, with a sad emote |
| Rude | -100 | Angry line and portrait, with an angry emote |

One heart is 250 points. Every vanilla villager has two hand-written replies and two reactions for each tone, rotating by day. Spouses, dating and engaged partners, and roommates get their own close relationship reactions. Custom NPCs from other mods use neutral lines unless you exclude them.

Each villager also has a personality that adjusts friendship with the Personality shifts setting, on by default. Warm villagers like Emily and Marnie react well to kindness and take rudeness to heart. Sensitive villagers like Penny and Leah feel both warmth and rudeness more strongly. Proud villagers like Haley and Lewis care about respect. Playful villagers like Sam and Abigail let dismissiveness roll off. Blunt villagers like Pam and Shane shrug off a brush-off. Stoic villagers like Sebastian and Linus are hardest to rattle.

![Lewis reacts to a rude reply](https://raw.githubusercontent.com/cjber/rude-dialogue-choices/main/docs/screenshots/rude-reaction.png)

*Lewis answers a rude reply in his own voice, with his portrait and an angry emote.*

![Abigail reacts to a rude reply as a dating partner](https://raw.githubusercontent.com/cjber/rude-dialogue-choices/main/docs/screenshots/close-reaction.png)

*Abigail, the farmer's dating partner, uses her close relationship line: That actually hurts, Berry. I'm going to my room.*

On festival days, your first chat with a villager during the festival uses festival reply choices and reactions written for that villager. When a villager's heart event finishes, your next reply to them that day uses their heart-event lines.

![Haley reacts after her heart event](https://raw.githubusercontent.com/cjber/rude-dialogue-choices/main/docs/screenshots/heart-event-variant.png)

*Haley's heart-event reaction on the Beach: Wow. I actually try to be real with you and you say that?*

![Sam's festival replies at the Egg Festival](https://raw.githubusercontent.com/cjber/rude-dialogue-choices/main/docs/screenshots/festival-variant.png)

*Sam's festival reply choices during the Egg Festival.*

## Install

1. Install [SMAPI](https://smapi.io/) 4.5.2 or later.
2. Unzip the download into your `Mods` folder, so you have `Mods/RudeDialogueChoices/manifest.json`.
3. Start the game through SMAPI.

## Configuration

If [Generic Mod Config Menu](https://www.nexusmods.com/stardewvalley/mods/5098) is installed, every setting appears in its menu and takes effect when you save.

![The Rude Dialogue Choices settings in Generic Mod Config Menu](https://raw.githubusercontent.com/cjber/rude-dialogue-choices/main/docs/screenshots/gmcm-settings.png)

*The Rude Dialogue Choices page in Generic Mod Config Menu, showing General and Replies with Personality shifts on.*

Without it, edit `Mods/RudeDialogueChoices/config.json` after the first launch, then restart the game:

| Setting | Default | What it does |
| --- | --- | --- |
| `Enabled` | `true` | Turns reply choices on or off. |
| `ChanceToAsk` | `1.0` | Chance from 0 to 1 that a villager waits for your reply after the first chat of the day. |
| `PoliteFriendship` | `0` | Base friendship points for a polite reply. |
| `DismissiveFriendship` | `-40` | Base friendship points for a dismissive reply. |
| `RudeFriendship` | `-100` | Base friendship points for a rude reply. |
| `PersonalityDeltas` | `true` | Adds each villager's personality adjustment to the three reply values above. |
| `ShowEmote` | `true` | Shows a sad or angry emote after a dismissive or rude reply. |
| `ExcludedNpcs` | `[]` | Internal NPC names that never get reply choices, for example `["Krobus"]`. Names are trimmed and duplicates are ignored. |

`ChanceToAsk` is clamped to 0 and 1 when the config loads.

## Compatibility

Works in single-player, split-screen and multiplayer. Install the mod on each computer that joins the save so every player gets reply choices; each player answers for their own chat and friendship change, and progress is tracked per player.

Villagers added by content mods get reply choices when they can socialize and use the neutral lines. You can exclude any of them by internal name. Prompts are skipped while a scripted event or cutscene is playing.

The mod adds no items. It stores a short daily record of answered villagers and heart events in each player's save data, so reloading mid-day does not ask again or lose the heart-event variant. Removing the mod leaves saves loadable.

Source and issues: https://github.com/cjber/rude-dialogue-choices
