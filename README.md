# Rude Dialogue Choices

[![CI](https://github.com/cjber/rude-dialogue-choices/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/rude-dialogue-choices/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/cjber/rude-dialogue-choices)](https://github.com/cjber/rude-dialogue-choices/releases)

Rude Dialogue Choices adds a reply prompt after your first chat of the day with each villager in Stardew Valley. Answer politely, dismissively or rudely, and the villager answers in their own voice while friendship changes by the amount for that reply and their personality.

![Lewis's reply choices](docs/screenshots/reply-choices.png)

*The three reply choices after talking to Lewis in Town.*

## How it works

Talk to a villager as usual. When their dialogue closes, a question asks how you answer them:

| Reply | Default friendship | Villager reaction |
| --- | --- | --- |
| Polite | 0 | Happy line and portrait |
| Dismissive | -40 | Sad line and portrait, with a sad emote |
| Rude | -100 | Angry line and portrait, with an angry emote |

One heart is 250 points. Every vanilla villager has two hand-written replies and two reactions for each tone, and the line rotates by day. Spouses, dating and engaged partners, and roommates get their own close relationship reactions for each tone. Custom NPCs from other mods use neutral lines unless you exclude them.

![Lewis reacts to a rude reply](docs/screenshots/rude-reaction.png)

*Lewis answers a rude reply in his own voice, with his portrait and an angry emote.*

![Abigail reacts to a rude reply as a dating partner](docs/screenshots/close-reaction.png)

*Abigail, the farmer's dating partner, uses her close relationship line: That actually hurts, Berry. I'm going to my room.*

### Personalities

Each vanilla villager has one of six personalities. With the Personality shifts setting on, the values below are added to the friendship points from your settings:

| Personality | Villagers | Polite | Dismissive | Rude |
| --- | --- | --- | --- | --- |
| Warm | Emily, Evelyn, Gus, Jodi, Marnie, Robin, Sandy | +10 | -15 | -30 |
| Sensitive | Clint, Harvey, Jas, Leah, Penny | +15 | -30 | -60 |
| Proud | Alex, Elliott, George, Haley, Lewis, Pierre | +5 | -15 | -40 |
| Playful | Abigail, Caroline, Leo, Maru, Sam, Vincent | +10 | 0 | -20 |
| Blunt | Dwarf, Pam, Shane, Willy | 0 | +15 | -10 |
| Stoic | Demetrius, Kent, Krobus, Linus, Sebastian, Wizard | +5 | +10 | +30 |

For example, with the default rude value of -100, a rude reply costs Penny 160 points and Sebastian 70. Turn Personality shifts off to use only the three values from your settings.

### Festivals and heart events

On festival days, your first chat with a villager during the festival uses festival reply choices and festival reactions written for that villager. Prompts wait while a festival minigame, cutscene or other event is running.

When a villager's heart event finishes, your next reply to that villager that day uses their heart-event reply choices and reactions. Group events give the heart-event lines to each villager named in the event's friendship conditions.

![Penny reacts after her heart event](docs/screenshots/heart-event-variant.png)

*Penny's heart-event reaction after talking to her in Town.*

![Sam's festival replies at the Egg Festival](docs/screenshots/festival-variant.png)

*Sam's festival reply choices during the Egg Festival.*

## Install

Rude Dialogue Choices needs Stardew Valley 1.6.15 and [SMAPI](https://smapi.io/) 4.5.2 or later.

1. Download `rude-dialogue-choices.zip` from the [releases page](https://github.com/cjber/rude-dialogue-choices/releases).
2. Unzip it into your `Mods` folder, so you have `Mods/RudeDialogueChoices/manifest.json`.
3. Start the game through SMAPI.

## Configuration

If [Generic Mod Config Menu](https://www.nexusmods.com/stardewvalley/mods/5098) is installed, every setting below appears in its menu and takes effect when you save.

![The Rude Dialogue Choices settings in Generic Mod Config Menu](docs/screenshots/gmcm-settings.png)

*The Rude Dialogue Choices page in Generic Mod Config Menu, showing General and Replies with Personality shifts on.*

Without Generic Mod Config Menu, run the game once to create `Mods/RudeDialogueChoices/config.json`, then restart the game after editing it:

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

Rude Dialogue Choices works in single-player, split-screen and multiplayer. Install the mod on each computer that joins the save so every player gets reply choices; each player answers for their own chat and friendship change, and progress is tracked per player.

Villagers added by content mods get reply choices when they can socialize and use the neutral lines. You can exclude any of them by internal name. Prompts are skipped while a scripted event or cutscene is playing.

The mod adds no items. It stores a short daily record of answered villagers and heart events in each player's save data, so reloading mid-day does not ask again or lose the heart-event variant. Removing the mod leaves saves loadable.

## Development

Needs the .NET 6 and 8 SDKs. Building the mod also needs a local Stardew Valley install with SMAPI; set `GAME_PATH` if the game is not in the default Steam location.

```sh
scripts/gate.sh                  # tests, mod build and dist/rude-dialogue-choices.zip
SKIP_MOD_BUILD=1 scripts/gate.sh # tests only, no game needed
scripts/capture.sh               # rebuild docs/screenshots and run the SMAPI harness on Xvfb
python3 scripts/icon.py          # rebuild media/icon-400.png from dumped emote sprites
```

The reply rules, personality table, heart-event rule and daily state live in `Core/` and are compiled into both the mod and the xunit tests. Reply and reaction text lives in `RudeDialogueChoices/i18n/default.json`, with per-villager keys and a neutral `generic` fallback, and translations can be added as `RudeDialogueChoices/i18n/<locale>.json`.

The capture script loads a fixed test save in a repo-local profile, runs the mod with a test-only capture helper in `tests/capture/`, and records the scenes on Xvfb. The helper checks the expected reply lines, friendship changes, heart-event state and festival lines before saving each shot. It is not part of the mod build or release package. It also dumps the game's emote sheet for `scripts/icon.py`.

See [AGENTS.md](AGENTS.md) for commands and [THIRD_PARTY.md](THIRD_PARTY.md) for credits.

## Contributing

Read [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md). Report security problems privately as [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md) describes. Issues and questions go on the [issue tracker](https://github.com/cjber/rude-dialogue-choices/issues).

## Licence

[MIT](LICENSE)
