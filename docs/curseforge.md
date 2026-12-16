# Rude Dialogue Choices

Not every chat has to end nicely. After your first conversation of the day with a villager, Rude Dialogue Choices lets you pick how you answer: politely, dismissively or rudely. Rude and dismissive replies cost friendship, and the villager reacts with a hurt or angry line, portrait and emote.

For Stardew Valley 1.6.15 with SMAPI 4.5.2.

![Reply choices after talking to Lewis](https://raw.githubusercontent.com/cjber/rude-dialogue-choices/main/docs/screenshots/reply-choices.png)

## How it works

Talk to a villager as usual. When their dialogue closes, a reply prompt appears:

- **Polite**: no friendship change by default, and a happy reaction.
- **Dismissive**: -40 friendship by default, a sad reaction and a sad emote.
- **Rude**: -100 friendship by default, an angry reaction and an angry emote.

One heart is 250 points. Each villager asks once per day, and the replies vary from day to day.

![Lewis reacting to a rude reply](https://raw.githubusercontent.com/cjber/rude-dialogue-choices/main/docs/screenshots/rude-reaction.png)

## Install

1. Install [SMAPI](https://smapi.io/).
2. Unzip the download into your `Mods` folder.
3. Start the game through SMAPI.

## Configuration

Edit `Mods/RudeDialogueChoices/config.json` after the first launch:

- `Enabled` (default `true`): turns reply choices on or off.
- `ChanceToAsk` (default `1.0`): chance from 0 to 1 that a villager waits for your reply.
- `PoliteFriendship`, `DismissiveFriendship`, `RudeFriendship` (defaults `0`, `-40`, `-100`): friendship points for each reply.
- `ShowEmote` (default `true`): shows a sad or angry emote after a dismissive or rude reply.
- `ExcludedNpcs` (default `[]`): internal NPC names that never get reply choices.

There are no console commands. Text can be translated through the `i18n` folder.

## Source

[github.com/cjber/rude-dialogue-choices](https://github.com/cjber/rude-dialogue-choices), MIT licensed.
