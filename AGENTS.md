# AGENTS.md

SMAPI mod for Stardew Valley 1.6.15 (SMAPI 4.5.2, C#, .NET 6) that adds polite, dismissive and rude replies after talking to villagers.

## Commands

- Gate (tests, build mod, package): `scripts/gate.sh`
- Tests only (no game install needed): `SKIP_MOD_BUILD=1 scripts/gate.sh`

## Conventions

- `Core/` holds game-independent rules and is compiled into both the mod and the tests. Keep game types out of it.
- The mod project needs a local Stardew Valley install; CI runs only the tests.
- Player-facing text lives in `RudeDialogueChoices/i18n/default.json`.
- No em or en dashes in any text.

## Standards

- `repo-standards`
