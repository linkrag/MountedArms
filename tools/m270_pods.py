"""One-off, batch 3: M270 top, loaded and empty, from the owner's image with the two open pod mouths (m270_top_v2).

Usage: python tools/m270_pods.py <raw dir>   writes m270_top_empty.jpeg (same image) and m270_top_fill.jpeg (lids on)
One ATACMS per bay, so one mouth per bay. The lid is painted from the roof texture of the same image.
"""
import sys
from PIL import Image, ImageDraw, ImageEnhance
RAW = sys.argv[1]
SS = 4
INK, SHADE, EDGE = (24, 26, 18), (72, 76, 54), (142, 146, 108)

src = Image.open(f'{RAW}/m270_top_v2.jpeg').convert('RGB')
K = src.width / 1932                                  # boxes below were read on a 1932 px preview


def q(*v): return tuple(round(i * K) for i in v)


def lid(w, h, tex):
    W, H = w * SS, h * SS; u = SS * w / 74
    im = ImageEnhance.Brightness(tex.resize((W, H), Image.LANCZOS)).enhance(1.12); d = ImageDraw.Draw(im)
    def box(i, **k): d.rectangle((i * u, i * u, W - i * u, H - i * u), **k)
    box(0, outline=INK, width=round(3 * u))
    d.line((4 * u, 4 * u, W - 4 * u, 4 * u), fill=EDGE, width=round(3 * u)); d.line((4 * u, 4 * u, 4 * u, H - 4 * u), fill=EDGE, width=round(2 * u))
    d.line((4 * u, H - 4 * u, W - 4 * u, H - 4 * u), fill=SHADE, width=round(3 * u))
    d.rectangle((20 * u, 30 * u, W - 20 * u, H - 30 * u), outline=INK, width=round(2 * u))       # raised panel
    d.line((22 * u, 33 * u, W - 22 * u, 33 * u), fill=EDGE, width=round(2 * u))
    for y in (16 * u, H - 16 * u):                                                               # bolts
        for x in (14 * u, W - 14 * u):
            d.ellipse((x - 5 * u, y - 5 * u, x + 5 * u, y + 5 * u), fill=INK); d.ellipse((x - 3 * u, y - 3 * u, x + 3 * u, y + 3 * u), fill=EDGE)
    return im.resize((w, h), Image.LANCZOS)


src.save(f'{RAW}/m270_top_empty.jpeg', quality=97, subsampling=0)
for x0, y0, x1, y1 in (q(1475, 660, 1551, 905), q(1475, 1027, 1551, 1272)):
    tex = src.crop((q(560)[0], y0, q(560)[0] + x1 - x0, y1) if y0 < src.height // 2 else (q(860)[0], y0, q(860)[0] + x1 - x0, y1))
    src.paste(lid(x1 - x0, y1 - y0, tex), (x0, y0))
src.save(f'{RAW}/m270_top_fill.jpeg', quality=97, subsampling=0)
