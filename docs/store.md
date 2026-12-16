# Rude Dialogue Choices

Rude Dialogue Choices adds a reply prompt after your first chat of the day with each villager in Stardew Valley. Answer politely, dismissively or rudely, and the villager reacts while friendship changes by the amount each reply sets.

For Stardew Valley 1.6.15 on SMAPI 4.5.2 or later.

![Reply choices after talking to Lewis](https://raw.githubusercontent.com/cjber/rude-dialogue-choices/main/docs/screenshots/reply-choices.png)

*The three reply choices after talking to Lewis.*

## How it works

Talk to a villager as usual. When their dialogue closes, choose a reply:

| Reply | Default friendship | Villager reaction |
| --- | --- | --- |
| Polite | 0 | Happy line and portrait |
| Dismissive | -40 | Sad line and portrait, with a sad emote |
| Rude | -100 | Angry line and portrait, with an angry emote |

One heart is 250 points. Each villager asks once per day, and the reply and reaction lines vary by villager and day.

![Lewis reacts to a rude reply](https://raw.githubusercontent.com/cjber/rude-dialogue-choices/main/docs/screenshots/rude-reaction.png)

*Lewis reacts to a rude reply.*

## Install

1. Install [SMAPI](https://smapi.io/) 4.5.2 or later.
2. Unzip the download into your `Mods` folder, so you have `Mods/RudeDialogueChoices/manifest.json`.
3. Start the game through SMAPI.

## Configuration

Edit `Mods/RudeDialogueChoices/config.json` after the first launch, then restart the game:

| Setting | Default | What it does |
| --- | --- | --- |
| `Enabled` | `true` | Turns reply choices on or off. |
| `ChanceToAsk` | `1.0` | Chance from 0 to 1 that a villager waits for your reply after the first chat of the day. |
| `PoliteFriendship` | `0` | Friendship points for a polite reply. |
| `DismissiveFriendship` | `-40` | Friendship points for a dismissive reply. |
| `RudeFriendship` | `-100` | Friendship points for a rude reply. |
| `ShowEmote` | `true` | Shows a sad or angry emote after a dismissive or rude reply. |
| `ExcludedNpcs` | `[]` | Internal NPC names that never get reply choices, for example `["Krobus"]`. |

## Compatibility

Works in single-player and multiplayer. Install the mod on each computer that joins the save so every player gets reply choices; each player answers for their own chat and friendship change.

It adds no items and stores no save data, so removing the mod leaves saves loadable.

Source and issues: https://github.com/cjber/rude-dialogue-choices
