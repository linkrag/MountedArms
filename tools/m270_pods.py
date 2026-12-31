"""One-off, batch 3: gives the Gemini M270 top its two pod fronts, one ATACMS per bay, full and empty.

Usage: python tools/m270_pods.py <raw dir>   reads m270_top.jpeg, writes m270_top_fill.jpeg and m270_top_empty.jpeg
The front is a thin strip, as if the box were raised a few degrees, like the HIMARS and Patriot tops.
"""
import sys
from PIL import Image, ImageDraw
RAW = sys.argv[1]
K = 2048 / 1932                                       # boxes below were read on a 1932 px preview
SS = 4
INK, DARK, MID, LIGHT, EDGE = (26, 27, 20), (58, 60, 42), (98, 100, 70), (118, 120, 86), (150, 150, 112)


def q(v): return round(v * K)


def front(w, h, full):
    """One pod front, foreshortened: square frame with a single round mouth (lid on, or open and dark)."""
    W, H = w * SS, h * SS; im = Image.new('RGB', (W, H), INK); d = ImageDraw.Draw(im); o = 4 * SS
    d.rectangle((o, o, W - o, H - o), fill=MID)
    d.rectangle((o, o, W - o, 5 * o), fill=LIGHT); d.rectangle((o, H - 5 * o, W - o, H - o), fill=DARK)
    d.rectangle((W - 4 * o, o, W - o, H - o), fill=LIGHT); d.line((W - 4 * o, o, W - 4 * o, H - o), fill=INK, width=o // 2)
    x0, x1, y0, y1 = 2 * o, W - 5 * o, round(H * .12), round(H * .88)
    d.ellipse((x0, y0, x1, y1), fill=INK)
    d.ellipse((x0 + o, y0 + o, x1 - o, y1 - o), fill=EDGE)
    if full:
        d.ellipse((x0 + 2 * o, y0 + 2 * o, x1 - o, y1 - 2 * o), fill=LIGHT)
        d.ellipse((x0 + 4 * o, y0 + 9 * o, x1 - 3 * o, y1 - 9 * o), outline=DARK, width=o // 2)
    else:
        d.ellipse((x0 + 2 * o, y0 + 3 * o, x1 - 2 * o, y1 - 3 * o), fill=(14, 14, 12))
    return im.resize((w, h), Image.LANCZOS)


for state in ('fill', 'empty'):
    im = Image.open(f'{RAW}/m270_top.jpeg').convert('RGB')
    for y0, y1 in ((622, 895), (1038, 1310)):         # upper and lower bay
        im.paste((255, 0, 255), (q(1457), q(y0 - 8), q(1504), q(y1 + 8)))   # old closed door
        im.paste(front(q(1500) - q(1411), q(y1) - q(y0), state == 'fill'), (q(1411), q(y0)))
    im.save(f'{RAW}/m270_top_{state}.jpeg', quality=97, subsampling=0)
