"""Renders the installer art from the 2K monogram (the app icon's 64-unit drawing).

welcome-*.png: the Welcome and Finished pages' background, one per screen scaling Inno picks from (100-214 %):
the monogram large on black down the left, where Inno's sidebar sits, with the rest black for the page's text.
header-*.bmp: the small top-right image on the other pages.
Run: uv run --with pillow python installer/art/render.py
"""
from pathlib import Path
from PIL import Image, ImageDraw

HERE = Path(__file__).parent
WHITE, RED = (255, 255, 255), (255, 92, 98)

# The monogram's strokes in the icon's 64-unit grid: "2" (two cubic curves and a foot), "K" (stem, arm, leg).
def cubic(p0, p1, p2, p3, n=48):
    out = []
    for i in range(n + 1):
        t = i / n
        a, b, c, d = (1 - t) ** 3, 3 * (1 - t) ** 2 * t, 3 * (1 - t) * t ** 2, t ** 3
        out.append((a * p0[0] + b * p1[0] + c * p2[0] + d * p3[0], a * p0[1] + b * p1[1] + c * p2[1] + d * p3[1]))
    return out

STROKES = [
    cubic((11, 22), (11, 13), (27, 13), (27, 21)) + cubic((27, 21), (27, 29), (11, 36), (11, 46))[1:] + [(28, 46)],
    [(36, 15), (36, 47)],
    [(36, 33), (52, 15)],
    [(41, 28), (53, 47)],
]

def monogram(draw, x0, y0, scale, dot=True):
    width = 6 * scale
    r = width / 2
    for stroke in STROKES:
        points = [(x0 + x * scale, y0 + y * scale) for x, y in stroke]
        # A round pen: stamp discs every half pixel along the path, so joins and caps are round with no seams.
        for (ax, ay), (bx, by) in zip(points, points[1:]):
            steps = max(1, int(((bx - ax) ** 2 + (by - ay) ** 2) ** 0.5 * 2))
            for i in range(steps + 1):
                px, py = ax + (bx - ax) * i / steps, ay + (by - ay) * i / steps
                draw.ellipse((px - r, py - r, px + r, py + r), fill=WHITE)
    if dot:  # the "listening" dot, as on the tray icon
        r = 5.5 * scale
        cx, cy = x0 + 58 * scale, y0 + 52 * scale
        draw.ellipse((cx - r, cy - r, cx + r, cy + r), fill=RED)

def render(width, height, supersample=4):
    big = Image.new("RGB", (width * supersample, height * supersample), (0, 0, 0))
    draw = ImageDraw.Draw(big)
    # Inno's sidebar is about a third of the 596-wide page; centre the monogram in it.
    side = width * 0.336 * supersample
    scale = side * 0.62 / 64
    monogram(draw, (side - 64 * scale) / 2, (height * supersample - 64 * scale) / 2 - height * supersample * 0.04, scale)
    return big.resize((width, height), Image.LANCZOS)

def header(size, supersample=8):
    big = Image.new("RGB", (size * supersample, size * supersample), (0, 0, 0))
    scale = size * supersample * 0.8 / 64
    monogram(ImageDraw.Draw(big), size * supersample * 0.1, size * supersample * 0.08, scale)
    return big.resize((size, size), Image.LANCZOS)

if __name__ == "__main__":
    for w, h in [(596, 432), (796, 576), (994, 720), (1193, 864), (1272, 922)]:
        render(w, h).save(HERE / f"welcome-{w}x{h}.png", optimize=True)
    for s in [58, 77, 97, 124]:
        header(s).save(HERE / f"header-{s}x{s}.bmp")
