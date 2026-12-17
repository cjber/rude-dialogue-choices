# AGENTS.md

SMAPI mod for Stardew Valley 1.6.15 (SMAPI 4.5.2, C#, .NET 6) that adds polite, dismissive and rude replies after talking to villagers, with per-villager voices, personality-based friendship changes and festival and heart-event variants.

## Commands

- Setup: .NET 8 SDK for the tests, plus the .NET 6 SDK and a local Stardew Valley install with SMAPI for the mod build (`GAME_PATH` overrides the detected game path).
- Gate (tests, build mod, package `dist/`): `scripts/gate.sh`
- Tests only (no game install needed): `SKIP_MOD_BUILD=1 scripts/gate.sh`
- Capture and SMAPI harness: `scripts/capture.sh` runs the mod and the test-only `tests/capture/` helper on Xvfb with a repo-local profile and fixed test save, checks reply lines, friendship changes, heart-event state and festival lines, and rebuilds `docs/screenshots/`. It also dumps the emote sheet used by `scripts/icon.py` for `media/icon-400.png`.
- Release: bump `Version` in `RudeDialogueChoices/manifest.json` and `RudeDialogueChoices/RudeDialogueChoices.csproj`, move the `CHANGELOG.md` entries under the new version, run the gate, push a signed `vX.Y.Z` tag to `main`, then attach `dist/rude-dialogue-choices.zip` to the GitHub release with `gh release upload`.

## Conventions

- `Core/` holds game-independent rules and is compiled into both the mod and the tests. Keep game types out of it.
- `tests/capture/` is a test-only SMAPI capture mod; it must not ship in the release package.
- The mod project needs a local Stardew Valley install; CI runs only the tests.
- Player-facing text lives in `RudeDialogueChoices/i18n/default.json`.
- No em or en dashes in any text.

## Standards

- `repo-standards`
- `game-mod`
- `stardew-mod`

## Waivers

- MOD-13: SMAPI has no headless mode and CI cannot launch the game; `scripts/gate.sh` builds and packages the mod locally against the installed game, `scripts/capture.sh` runs the SMAPI harness under Xvfb, and the xunit tests cover the reply rules.
- MOD-15: the game DLLs cannot be fetched in CI; `scripts/gate.sh` builds and packages the mod locally, and CI runs the tests.
