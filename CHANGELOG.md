# Changelog

All notable changes to this project are documented here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project uses [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.2.0] - 2026-12-30

### Added

- Machine translations for French, German, Hungarian, Italian, Japanese, Korean, Brazilian Portuguese, Russian, Simplified Chinese, Spanish and Turkish.

### Fixed

- At festivals, the middle reply makes it clearer when you're brushing someone off. Villagers react to the snub.

## [1.1.1] - 2026-12-23

### Fixed

- Replies in a first chat no longer assume the time of day, such as "Good morning" in the evening, and Clint and Lewis now answer the question you ask.
- Abigail's rude reaction no longer refers to earlier conversations about the mines, which a new farmer has not had.
- Abigail's apology no longer says "yesterday" when the grudge is two or more days old.
- Rude replies to Pam, Pierre, Marnie, Jodi and Jas show a face instead of a blank portrait.

## [1.1.0] - 2026-12-18

### Added

- Grudges and apologies: after a dismissive or rude reply a villager stays upset for two or four days, and your next prompts add an Apologise choice that earns back half of the friendship the reply cost. Villagers have their own apology and forgiveness lines, with Grudges and Apology refund settings.
- Hand-written reply choices and reactions for all 34 vanilla villagers, with two lines per tone that rotate by day.
- Per-villager close relationship reactions for dating partners, spouses and roommates.
- Six personality traits that adjust friendship changes for replies, with a Personality shifts setting.
- Festival reply and reaction lines for every villager, and heart-event lines for the rest of the day after a villager's heart event.
- Neutral fallback lines for villagers added by content mods.
- In-game settings through Generic Mod Config Menu when it is installed.
- Excluded NPC names can be edited as a comma-separated list in Generic Mod Config Menu, and duplicates and extra spaces are removed.

### Changed

- The mod now requires SMAPI 4.5.2 or later, matching Stardew Valley 1.6.15.
- Festival days now allow reply prompts during free roaming with festival lines instead of skipping the whole day.

### Fixed

- Reloading a save in the middle of a day no longer asks again for villagers you already answered.
- Reply choices are skipped while an event or cutscene is playing.
- A reaction waits for menus and events to close, and is dropped if the day ends or the villager leaves the area.
- Waiting prompts are cancelled when you change location, and villagers who are not nearby do not block others.
- `ChanceToAsk` values outside 0 to 1 are clamped, and a null `ExcludedNpcs` list in the config file is handled.

## [1.0.0] - 2026-12-16

### Added

- Polite, dismissive and rude reply choices after the first chat of the day with a villager.
- Configurable friendship change per reply, ask chance, emotes and excluded NPCs.
- Villager reaction lines with matching portraits, translatable through `i18n`.
