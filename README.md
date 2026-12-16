# Rude Dialogue Choices

[![CI](https://github.com/cjber/rude-dialogue-choices/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/rude-dialogue-choices/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/cjber/rude-dialogue-choices)](https://github.com/cjber/rude-dialogue-choices/releases)

Rude Dialogue Choices adds a reply prompt after your first chat of the day with each villager in Stardew Valley. Answer politely, dismissively or rudely, and the villager reacts while friendship changes by the amount each reply sets.

![Reply choices after talking to Lewis](docs/screenshots/reply-choices.png)

*The three reply choices after talking to Lewis.*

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
| Polite | 0 | Happy line and portrait |
| Dismissive | -40 | Sad line and portrait, with a sad emote |
| Rude | -100 | Angry line and portrait, with an angry emote |

One heart is 250 points. Each villager asks once per day, and the reply and reaction lines vary by villager and day.

![Lewis reacting to a rude reply](docs/screenshots/rude-reaction.png)

*Lewis reacts to a rude reply.*

## Configuration

Run the game once to create `Mods/RudeDialogueChoices/config.json`, then restart the game after editing it:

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

## Development

Needs the .NET 6 and 8 SDKs. Building the mod also needs a local Stardew Valley install with SMAPI; set `GAME_PATH` if the game is not in the default Steam location.

```sh
scripts/gate.sh                  # tests, mod build and dist/rude-dialogue-choices.zip
SKIP_MOD_BUILD=1 scripts/gate.sh # tests only, no game needed
```

The reply rules live in `Core/` and are compiled into both the mod and the xunit tests. Reply and reaction text lives in `RudeDialogueChoices/i18n/default.json`, and translations can be added as `RudeDialogueChoices/i18n/<locale>.json`. See [AGENTS.md](AGENTS.md) for commands and [THIRD_PARTY.md](THIRD_PARTY.md) for credits.

## Contributing

Read [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md). Report security problems privately as [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md) describes. Issues and questions go on the [issue tracker](https://github.com/cjber/rude-dialogue-choices/issues).

## Licence

[MIT](LICENSE)
