#!/usr/bin/env python3
"""Build media/icon-400.png as hand-placed 25x25 pixel art scaled 16x with nearest neighbour.

The icon is one subject on a plain background: a speech bubble with an angry scribble in it.
Run: python3 scripts/icon.py
"""
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "media" / "icon-400.png"
SCALE = 16

PALETTE = {
    ".": (102, 60, 39, 255),     # plain brown background
    "k": (58, 30, 20, 255),      # bubble outline
    "w": (255, 246, 225, 255),   # bubble fill
    "g": (214, 196, 170, 255),   # bubble shade
    "r": (196, 58, 48, 255),     # scribble
}

BUBBLE = [
    ".........................",
    ".........................",
    ".........................",
    "...kkkkkkkkkkkkkkkkkkk...",
    "..kwwwwwwwwwwwwwwwwwwwk..",
    ".kwwwwwwwwwwwwwwwwwwwwwk.",
    ".kwwwwwwwwwwwwwwwwwwwwwk.",
    ".kwwwwwrrwwwwrrwwwwwwwwk.",
    ".kwwwwwrrwwwwrrwwwwrrwwk.",
    ".kwwwwrrrrwwrrrrwwwrrwwk.",
    ".kwwwwrrrrwwrrrrwwrrwwwk.",
    ".kwwwrrwwrrrrwwrrwrrwwwk.",
    ".kwwwrrwwrrrrwwrrrrwwwwk.",
    ".kwwrrwwwwrrwwwwrrrwwwwk.",
    ".kwwrrwwwwrrwwwwrrwwwwwk.",
    ".kwwwwwwwwwwwwwwwwwwwwwk.",
    ".kwwwwwwwwwwwwwwwwwwwwwk.",
    ".kwwwwwwwwwwwwwwwwwwwwwk.",
    "..kgggggggggggggggggggk..",
    "...kkwwwwwkkkkkkkkkkkk...",
    "....kwwwwwk..............",
    ".....kwwwk...............",
    ".....kwwk................",
    "......kk.................",
    ".........................",
]


def main() -> None:
    size = len(BUBBLE)
    if any(len(row) != size for row in BUBBLE):
        raise SystemExit("the icon grid must be square")

    canvas = Image.new("RGBA", (size, size))
    for y, row in enumerate(BUBBLE):
        for x, cell in enumerate(row):
            canvas.putpixel((x, y), PALETTE[cell])
    OUT.parent.mkdir(exist_ok=True)
    icon = canvas.resize((size * SCALE, size * SCALE), Image.NEAREST)
    icon.save(OUT)
    print(f"Wrote {OUT} ({icon.width}x{icon.height}, {len(icon.getcolors(1000000))} colours)")


if __name__ == "__main__":
    main()
