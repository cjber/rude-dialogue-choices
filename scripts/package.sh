#!/usr/bin/env bash
# Package the built mod as dist/rude-dialogue-choices.zip.
set -euo pipefail
cd "$(dirname "$0")/.."

out=RudeDialogueChoices/bin/Release/net6.0
stage=dist/stage/RudeDialogueChoices
rm -rf dist/stage
mkdir -p "$stage"
cp "$out/RudeDialogueChoices.dll" RudeDialogueChoices/manifest.json "$stage/"
cp -r RudeDialogueChoices/i18n "$stage/"
rm -f dist/rude-dialogue-choices.zip
(cd dist/stage && zip -qr ../rude-dialogue-choices.zip RudeDialogueChoices)
rm -rf dist/stage
echo "Packaged dist/rude-dialogue-choices.zip"
