"""One-off, batch 3: gives the Gemini M270 top the pod fronts of the HIMARS top (same pod family), full and empty.

Usage: python tools/m270_pods.py <raw dir>   reads m270_top + himars_top_fill/empty, writes m270_top_fill/empty.jpeg
"""
import sys
from PIL import Image
RAW = sys.argv[1]
K = 2048 / 1932                                       # boxes below were read on a 1932 px preview


def q(v): return round(v * K)
def load(n): return Image.open(f'{RAW}/{n}.jpeg').convert('RGB')


for state in ('fill', 'empty'):
    im = load('m270_top'); pod = load(f'himars_top_{state}').crop((1643, 822, 1711, 1229))
    for y0, y1 in ((622, 895), (1038, 1310)):         # upper and lower bay
        im.paste((255, 0, 255), (q(1457), q(y0 - 8), q(1504), q(y1 + 8)))   # old closed door
        im.paste(pod.resize((q(1500) - q(1411), q(y1) - q(y0)), Image.LANCZOS), (q(1411), q(y0)))
    im.save(f'{RAW}/m270_top_{state}.jpeg', quality=97, subsampling=0)
