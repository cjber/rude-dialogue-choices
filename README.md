# Rude Dialogue Choices

A Stardew Valley mod that lets you answer villagers politely, dismissively or rudely. After your first chat of the day with a villager, you pick a reply. Rude and dismissive replies cost friendship, and the villager reacts with a hurt or angry line, portrait and emote.

![Reply choices after talking to Lewis](docs/screenshots/reply-choices.png)

## Prerequisites

- Stardew Valley 1.6.15
- [SMAPI](https://smapi.io/) 4.5.2 or later

## Install

1. Download `rude-dialogue-choices.zip` from the [releases page](https://github.com/cjber/rude-dialogue-choices/releases).
2. Unzip it into your `Mods` folder, so you have `Mods/RudeDialogueChoices/manifest.json`.
3. Start the game through SMAPI.

## Quickstart

Talk to any villager. When their dialogue closes, choose a reply:

| Reply | Default friendship | Villager reaction |
| --- | --- | --- |
| Polite | 0 | Happy line |
| Dismissive | -40 | Sad line and sad emote |
| Rude | -100 | Angry line and angry emote |

One heart is 250 points. Each villager asks once per day.

![Lewis reacting to a rude reply](docs/screenshots/rude-reaction.png)

## Configuration

Run the game once to create `Mods/RudeDialogueChoices/config.json`:

| Setting | Default | What it does |
| --- | --- | --- |
| `Enabled` | `true` | Turns reply choices on or off. |
| `ChanceToAsk` | `1.0` | Chance from 0 to 1 that a villager waits for your reply after the first chat of the day. |
| `PoliteFriendship` | `0` | Friendship points for a polite reply. |
| `DismissiveFriendship` | `-40` | Friendship points for a dismissive reply. |
| `RudeFriendship` | `-100` | Friendship points for a rude reply. |
| `ShowEmote` | `true` | Shows a sad or angry emote after a dismissive or rude reply. |
| `ExcludedNpcs` | `[]` | Internal NPC names that never get reply choices, for example `["Krobus"]`. |

Text lives in `i18n/default.json`, so translations can be added as `i18n/<locale>.json`.

## Development

```sh
scripts/gate.sh                  # tests, mod build (needs a local game install) and dist/rude-dialogue-choices.zip
SKIP_MOD_BUILD=1 scripts/gate.sh # tests only
```

The game install path is set by `GamePath` in `RudeDialogueChoices/RudeDialogueChoices.csproj`.

## License

[MIT](LICENSE)
