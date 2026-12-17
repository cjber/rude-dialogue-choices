#!/usr/bin/env python3
"""Compose media/icon-400.png from Stardew Valley emote sprites.

Reads TileSheets/emotes dumped by scripts/capture.sh, crops the angry, sad
and happy emote bubbles (16x16 each) and places them on a solid background
sampled from the game's UI palette, scaled 6x with nearest-neighbour sampling.
"""
import sys
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
SHEET = Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT / ".cache" / "capture-textures" / "emotes.png"
OUT = ROOT / "media" / "icon-400.png"
BACKGROUND = (102, 60, 39, 255)
COLUMNS = 4
SPRITE_SIZE = 16
SCALE = 6
EMOTES = (12, 28, 32)


def emote(sheet: Image.Image, emote_id: int) -> Image.Image:
    x = (emote_id % COLUMNS) * SPRITE_SIZE
    y = (emote_id // COLUMNS) * SPRITE_SIZE
    cell = sheet.crop((x, y, x + SPRITE_SIZE, y + SPRITE_SIZE))
    return cell.resize((SPRITE_SIZE * SCALE, SPRITE_SIZE * SCALE), Image.NEAREST)


def main() -> None:
    if not SHEET.exists():
        raise SystemExit(f"missing game texture {SHEET}; run scripts/capture.sh first")

    sheet = Image.open(SHEET).convert("RGBA")
    size = SPRITE_SIZE * SCALE
    gap = 28
    icon = Image.new("RGBA", (size * 3 + gap * 4, 400), BACKGROUND)
    y = (icon.height - size) // 2
    for index, emote_id in enumerate(EMOTES):
        x = gap + index * (size + gap)
        icon.alpha_composite(emote(sheet, emote_id), (x, y))

    OUT.parent.mkdir(exist_ok=True)
    icon.save(OUT)
    colors = len(icon.getcolors(maxcolors=1_000_000) or [])
    print(f"Wrote {OUT} with {colors} colours")


if __name__ == "__main__":
    main()
