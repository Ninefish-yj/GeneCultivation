#!/usr/bin/env python3
"""Rebuild the pixel icons for the dimension system and the organization system.

Every icon is resampled from a clean 512x512 RGBA source under ``sources/`` to a
strict logical-pixel grid, then upscaled by an integer factor with nearest
neighbour so the game receives crisp 128x128 / 64x64 RGBA PNGs.

Usage:
    python build_icons.py                 # rebuild all icons + preview sheets
    python build_icons.py --only dim      # dim | tabs | traits
    python build_icons.py --preview       # preview sheets only
    python build_icons.py --check         # verify delivered assets
"""
from __future__ import annotations

import argparse
import hashlib
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
SRC_DIR = Path(__file__).resolve().parent / "sources"
DIM_DIR = ROOT / "GameResources" / "ui" / "dimension_icons"
TAB_DIR = ROOT / "GameResources" / "ui" / "org_icons"
TRAIT_DIR = ROOT / "GameResources" / "trait"
VERIFY_DIR = ROOT / "verification"

STAGES = ("embryo", "projection", "solidified")
STATES = ("stable", "unstable", "threat", "ruin")
DIM_ICONS = [(f"dim_{stage}_{state}", stage, state) for stage in STAGES for state in STATES]
TAB_ICONS = (
    "org_tab_overview",
    "org_tab_members",
    "org_tab_research",
    "org_tab_actions",
    "org_tab_relations",
    "org_tab_succession",
)
TRAIT_ICONS = (
    "ds_sect_founder",
    "ds_sect_leader",
    "ds_sect_deputy",
    "ds_sect_elder",
    "ds_sect_cadre",
    "ds_sect_elite",
    "ds_sect_member",
    "ds_sect_probation",
    "ds_sect_heritage",
    "ds_sect_guardian",
    "ds_sect_guest",
)


# ---------------------------------------------------------------- shared pixel helpers
def _hard_alpha(im: Image.Image) -> Image.Image:
    arr = np.array(im)
    alpha = arr[..., 3]
    alpha[alpha < 128] = 0
    alpha[alpha >= 128] = 255
    arr[..., 3] = alpha
    arr[alpha == 0] = (0, 0, 0, 0)
    return Image.fromarray(arr, "RGBA")


def render_logical(source_path: Path, logical: int, colors: int) -> Image.Image:
    """Resample a clean source onto a logical-pixel grid and limit its palette."""
    im = Image.open(source_path).convert("RGBA")
    small = _hard_alpha(im.resize((logical, logical), Image.LANCZOS))
    quantized = small.quantize(colors=colors, method=Image.FASTOCTREE, dither=Image.NONE).convert("RGBA")
    return _hard_alpha(quantized)


def _badge(state: str) -> Image.Image:
    """A compact 22x22 state medallion shared by all twelve dimension icons."""
    ss, n = 4, 22
    s = n * ss
    im = Image.new("RGBA", (s, s), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)

    def c(v: float) -> int:
        return round(v * ss)

    def disc(r: float, fill: tuple[int, int, int, int]) -> None:
        draw.ellipse((c(11 - r), c(11 - r), c(11 + r), c(11 + r)), fill=fill)

    disc(10.8, (18, 14, 30, 255))
    disc(9.9, (214, 158, 56, 255))
    draw.arc((c(2.1), c(2.1), c(19.9), c(19.9)), 195, 310, fill=(255, 228, 138, 255), width=c(1.3))
    draw.arc((c(2.1), c(2.1), c(19.9), c(19.9)), 20, 120, fill=(126, 82, 28, 255), width=c(1.4))
    disc(8.0, (40, 32, 58, 255))

    palette = {
        "stable": ((24, 120, 92, 255), (92, 231, 168, 255), (255, 246, 214, 255), (12, 54, 42, 255)),
        "unstable": ((158, 92, 16, 255), (255, 205, 86, 255), (255, 246, 214, 255), (92, 50, 8, 255)),
        "threat": ((132, 24, 38, 255), (255, 92, 106, 255), (255, 244, 222, 255), (74, 6, 18, 255)),
        "ruin": ((66, 64, 82, 255), (166, 164, 186, 255), (228, 224, 236, 255), (26, 24, 38, 255)),
    }[state]
    base, highlight, ivory, dark = palette
    disc(7.1, base)
    draw.arc((c(4.6), c(4.6), c(17.4), c(17.4)), 195, 305, fill=highlight, width=c(1.2))

    if state == "stable":
        pts = [(c(6.2), c(11.4)), (c(9.2), c(14.4)), (c(15.8), c(7.2))]
        draw.line([(x + c(0.5), y + c(0.6)) for x, y in pts], fill=dark, width=c(2.6), joint="curve")
        draw.line(pts, fill=ivory, width=c(2.6), joint="curve")
    elif state == "unstable":
        pts = [
            (c(12.6), c(4.2)),
            (c(6.2), c(11.6)),
            (c(10.2), c(11.6)),
            (c(8.8), c(17.8)),
            (c(15.6), c(9.8)),
            (c(11.6), c(9.8)),
        ]
        draw.polygon([(x + c(0.5), y + c(0.6)) for x, y in pts], fill=dark)
        draw.polygon(pts, fill=ivory)
    elif state == "threat":
        tri = [(c(11), c(4.4)), (c(18.2), c(17.2)), (c(3.8), c(17.2))]
        draw.polygon([(x + c(0.5), y + c(0.6)) for x, y in tri], fill=dark)
        draw.polygon(tri, fill=ivory)
        draw.rectangle((c(10.0), c(7.4), c(12.0), c(12.8)), fill=dark)
        draw.ellipse((c(9.7), c(14.0), c(12.3), c(16.6)), fill=dark)
    else:
        draw.ellipse((c(4.2), c(4.2), c(17.8), c(15.8)), fill=ivory)
        draw.rounded_rectangle((c(7.4), c(11.5), c(14.6), c(18.2)), radius=c(1.4), fill=ivory)
        draw.ellipse((c(6.6), c(8.2), c(10.2), c(11.8)), fill=dark)
        draw.ellipse((c(11.8), c(8.2), c(15.4), c(11.8)), fill=dark)
        draw.polygon([(c(11), c(11.2)), (c(12.6), c(13.8)), (c(9.4), c(13.8))], fill=dark)
        draw.rectangle((c(10.2), c(14.6), c(11.0), c(18.0)), fill=dark)
        draw.rectangle((c(12.0), c(14.6), c(12.8), c(18.0)), fill=dark)
        draw.line([(c(13.6), c(4.6)), (c(12.4), c(7.0)), (c(14.0), c(8.4))], fill=dark, width=c(1.0), joint="curve")

    small = _hard_alpha(im.resize((n, n), Image.LANCZOS))
    q = small.quantize(colors=32, method=Image.FASTOCTREE, dither=Image.NONE).convert("RGBA")
    return _hard_alpha(q)


def build_dimension(name: str, state: str) -> Image.Image:
    main = render_logical(SRC_DIR / f"{name}.png", 54, 64)
    grid = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    grid.alpha_composite(main, (1, 1))
    grid.alpha_composite(_badge(state), (41, 41))
    return grid.resize((128, 128), Image.NEAREST)


def build_small(name: str) -> Image.Image:
    logical = render_logical(SRC_DIR / f"{name}.png", 32, 40)
    return logical.resize((64, 64), Image.NEAREST)


# ---------------------------------------------------------------- preview sheets
BG = (22, 19, 31, 255)
CARD = (31, 27, 43, 255)
INK = (214, 207, 229, 255)
MUTED = (137, 128, 160, 255)
GOLD = (231, 190, 107, 255)
GREEN = (117, 220, 158, 255)
AMBER = (255, 190, 82, 255)
RED = (255, 104, 110, 255)
GREY = (170, 170, 186, 255)


def _font(size: int, bold: bool = False) -> ImageFont.FreeTypeFont | ImageFont.ImageFont:
    candidates = [
        "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf" if bold else "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
        "/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc",
    ]
    for path in candidates:
        try:
            return ImageFont.truetype(path, size)
        except OSError:
            continue
    return ImageFont.load_default()


def _paste_scaled(sheet: Image.Image, icon: Image.Image, x: int, y: int, sizes: tuple[int, ...]) -> None:
    for i, size in enumerate(sizes):
        thumb = icon.resize((size, size), Image.NEAREST)
        sheet.alpha_composite(thumb, (x + i * (max(sizes) + 12) + (max(sizes) - size) // 2, y + (max(sizes) - size) // 2))


def preview_dimension(icons: dict[str, Image.Image]) -> None:
    sheet = Image.new("RGBA", (1120, 770), BG)
    draw = ImageDraw.Draw(sheet)
    draw.text((36, 22), "DIMENSION ICONS - PIXEL REDESIGN", font=_font(22, True), fill=GOLD)
    draw.text((36, 54), "3 stages x 4 states  |  128x128 RGBA  |  logical 64px pipeline", font=_font(13), fill=MUTED)
    cols = (("STABLE", GREEN), ("UNSTABLE", AMBER), ("THREAT", RED), ("RUIN", GREY))
    rows = ("EMBRYO", "PROJECTION", "SOLIDIFIED")
    x0, y0, cw, ch = 150, 118, 226, 206
    for j, (label, color) in enumerate(cols):
        draw.text((x0 + j * cw + 20, 92), label, font=_font(14, True), fill=color)
    for i, row in enumerate(rows):
        y = y0 + i * ch
        draw.text((36, y + 86), row, font=_font(15, True), fill=GOLD)
        for j in range(4):
            x = x0 + j * cw
            draw.rounded_rectangle((x, y, x + cw - 18, y + ch - 14), radius=12, fill=CARD)
            icon = icons[f"dim_{row.lower()}_{cols[j][0].lower()}"]
            sheet.alpha_composite(icon, (x + (cw - 18 - 128) // 2, y + 10))
            _paste_scaled(sheet, icon, x + 16, y + 144, (48, 32, 24))
    sheet.convert("RGB").save(VERIFY_DIR / "dimension_icons_sample_sheet.png")


def preview_tabs(icons: dict[str, Image.Image]) -> None:
    sheet = Image.new("RGBA", (1120, 312), BG)
    draw = ImageDraw.Draw(sheet)
    draw.text((36, 22), "ORGANIZATION TAB ICONS - PIXEL REDESIGN", font=_font(22, True), fill=GOLD)
    draw.text((36, 54), "6 tabs  |  64x64 RGBA  |  logical 32px pipeline", font=_font(13), fill=MUTED)
    labels = ("OVERVIEW", "MEMBERS", "RESEARCH", "ACTIONS", "RELATIONS", "SUCCESSION")
    for i, (name, label) in enumerate(zip(TAB_ICONS, labels)):
        x, y, w, h = 32 + i * 180, 92, 164, 194
        draw.rounded_rectangle((x, y, x + w, y + h), radius=12, fill=CARD)
        icon = icons[name]
        sheet.alpha_composite(icon.resize((96, 96), Image.NEAREST), (x + (w - 96) // 2, y + 10))
        _paste_scaled(sheet, icon, x + 22, y + 108, (40, 28, 20))
        draw.text((x + w // 2, y + 174), label, font=_font(11, True), fill=INK, anchor="mm")
    sheet.convert("RGB").save(VERIFY_DIR / "org_tabs_sample_sheet.png")


def preview_traits(icons: dict[str, Image.Image]) -> None:
    sheet = Image.new("RGBA", (1120, 500), BG)
    draw = ImageDraw.Draw(sheet)
    draw.text((36, 22), "ORGANIZATION TRAITS - PIXEL REDESIGN", font=_font(22, True), fill=GOLD)
    draw.text((36, 54), "11 hexagonal badges  |  64x64 RGBA  |  logical 32px pipeline", font=_font(13), fill=MUTED)
    labels = ("FOUNDER", "LEADER", "DEPUTY", "COMMANDER", "CAPTAIN", "ELITE", "MEMBER", "PROBATION", "HERITAGE", "GUARDIAN", "GUEST")
    for i, (name, label) in enumerate(zip(TRAIT_ICONS, labels)):
        col, row = i % 6, i // 6
        x, y, w, h = 32 + col * 180, 92 + row * 192, 164, 188
        draw.rounded_rectangle((x, y, x + w, y + h), radius=12, fill=CARD)
        icon = icons[name]
        sheet.alpha_composite(icon.resize((96, 96), Image.NEAREST), (x + (w - 96) // 2, y + 8))
        _paste_scaled(sheet, icon, x + 26, y + 106, (36, 24, 16))
        draw.text((x + w // 2, y + 170), label, font=_font(10, True), fill=INK, anchor="mm")
    sheet.convert("RGB").save(VERIFY_DIR / "org_traits_sample_sheet.png")


# ---------------------------------------------------------------- build / verify
def write_icons(only: str | None) -> dict[str, Image.Image]:
    icons: dict[str, Image.Image] = {}
    if only in (None, "dim"):
        DIM_DIR.mkdir(parents=True, exist_ok=True)
        for name, _stage, state in DIM_ICONS:
            icon = build_dimension(name, state)
            icon.save(DIM_DIR / f"{name}.png")
            icons[name] = icon
    if only in (None, "tabs"):
        TAB_DIR.mkdir(parents=True, exist_ok=True)
        for name in TAB_ICONS:
            icon = build_small(name)
            icon.save(TAB_DIR / f"{name}.png")
            icons[name] = icon
    if only in (None, "traits"):
        TRAIT_DIR.mkdir(parents=True, exist_ok=True)
        for name in TRAIT_ICONS:
            icon = build_small(name)
            icon.save(TRAIT_DIR / f"{name}.png")
            icons[name] = icon
    return icons


def load_current_icons() -> dict[str, Image.Image]:
    found: dict[str, Image.Image] = {}
    for name, _stage, _state in DIM_ICONS:
        found[name] = Image.open(DIM_DIR / f"{name}.png").convert("RGBA")
    for name in TAB_ICONS:
        found[name] = Image.open(TAB_DIR / f"{name}.png").convert("RGBA")
    for name in TRAIT_ICONS:
        found[name] = Image.open(TRAIT_DIR / f"{name}.png").convert("RGBA")
    return found


def write_previews(icons: dict[str, Image.Image]) -> None:
    VERIFY_DIR.mkdir(parents=True, exist_ok=True)
    preview_dimension(icons)
    preview_tabs(icons)
    preview_traits(icons)


def check_assets() -> None:
    def verify(directory: Path, names: tuple[str, ...] | list[str], size: tuple[int, int], label: str) -> None:
        actual = sorted(p.name for p in directory.glob("*.png")) if label != "org_traits" else sorted(p.name for p in directory.glob("ds_sect_*.png"))
        expected = sorted(f"{n}.png" for n in names)
        if actual != expected:
            raise SystemExit(f"{label}: file set mismatch\nexpected={expected}\nactual={actual}")
        digests = set()
        for filename in actual:
            path = directory / filename
            data = path.read_bytes()
            if data[:8] != b"\x89PNG\r\n\x1a\n":
                raise SystemExit(f"{label}: not PNG {filename}")
            if data[16:26] != bytes([0, 0, 0, size[0], 0, 0, 0, size[1], 8, 6]):
                raise SystemExit(f"{label}: wrong IHDR {filename}")
            im = Image.open(path)
            if im.mode != "RGBA" or im.size != size:
                raise SystemExit(f"{label}: wrong mode/size {filename}")
            if im.getchannel("A").getextrema()[0] != 0:
                raise SystemExit(f"{label}: no transparent pixels {filename}")
            digest = hashlib.sha256(data).hexdigest()
            if digest in digests:
                raise SystemExit(f"{label}: duplicate icon {filename}")
            digests.add(digest)
        print(f"{label}: {len(actual)} icons OK ({size[0]}x{size[1]} RGBA)")

    verify(DIM_DIR, [n for n, _s, _st in DIM_ICONS], (128, 128), "dimension")
    verify(TAB_DIR, TAB_ICONS, (64, 64), "org_tabs")
    verify(TRAIT_DIR, TRAIT_ICONS, (64, 64), "org_traits")
    missing_sources = [n for n in (*[n for n, _s, _st in DIM_ICONS], *TAB_ICONS, *TRAIT_ICONS) if not (SRC_DIR / f"{n}.png").exists()]
    if missing_sources:
        raise SystemExit(f"missing sources: {missing_sources}")
    for sheet in ("dimension_icons_sample_sheet.png", "org_tabs_sample_sheet.png", "org_traits_sample_sheet.png"):
        if not (VERIFY_DIR / sheet).exists():
            raise SystemExit(f"missing preview sheet: {sheet}")
    print("sources and preview sheets OK")


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--only", choices=("dim", "tabs", "traits"))
    parser.add_argument("--preview", action="store_true", help="only rebuild preview sheets from current assets")
    parser.add_argument("--check", action="store_true", help="verify assets without writing")
    args = parser.parse_args()
    if args.check:
        check_assets()
        return
    if args.preview:
        write_previews(load_current_icons())
        print("preview sheets rebuilt")
        return
    icons = write_icons(args.only)
    if args.only is None:
        write_previews(icons)
    print("icons written" + ("" if args.only is None else f" ({args.only})"))


if __name__ == "__main__":
    main()
