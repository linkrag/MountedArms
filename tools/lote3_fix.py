"""Batch 3: corrects the raw Gemini images against the real objects (see Docs/sprites/PROMPTS_LOTE3.md, "Correções").

Usage: python tools/lote3_fix.py <raw dir>   writes every batch 3 image, corrected or not, to <raw dir>/lote3. Originals stay.
Coordinates are pixels of the 2048 px raw images.
"""
import os, sys, numpy as np
from concurrent.futures import ThreadPoolExecutor
from PIL import Image, ImageDraw
from scipy import ndimage as nd
RAW = sys.argv[1]; OUT = f'{RAW}/lote3'; os.makedirs(OUT, exist_ok=True)
MAG = (255, 0, 255); C = 1024
done = {}


def load(n): return np.asarray(Image.open(f'{RAW}/{n}.jpeg').convert('RGB')).astype(np.float32).copy()
def rs(a, w, h): return np.asarray(Image.fromarray(np.clip(a, 0, 255).astype('uint8')).resize((max(1, round(w)), max(1, round(h))), Image.LANCZOS)).astype(np.float32)
def fg(a): return (np.minimum(a[..., 0], a[..., 2]) - a[..., 1]) / np.maximum(a.max(2), 1) < .35
def blank(): return np.full((2048, 2048, 3), MAG, np.float32)
def keep(n, a): done[n] = np.clip(a, 0, 255)


def sy(a, k):
    """Vertical scale around the centre."""
    b = rs(a, 2048, 2048 * k); h = b.shape[0]; o = blank(); y = (2048 - h) // 2
    if h <= 2048: o[y:y + h] = b
    else: o = b[-y:-y + 2048]
    return o


def hblend(a, x0, x1, y0, y1):
    """Fill a box by blending its left and right borders."""
    t = np.linspace(0, 1, x1 - x0)[None, :, None]
    l, r = a[y0:y1, x0 - 6:x0].mean(1)[:, None], a[y0:y1, x1:x1 + 6].mean(1)[:, None]
    a[y0:y1, x0:x1] = l * (1 - t) + r * t


def vblend(a, x0, x1, y0, y1):
    b = a.swapaxes(0, 1); hblend(b, y0, y1, x0, x1)


# --- HIMARS: side panels too thin (module 2.19 long, real 1.93); empty state = full state with the mouth strip swapped
def himars(a):
    o = blank(); top, bot = rs(a[600:820], 2048, 220 * 1.27), rs(a[1227:1446], 2048, 219 * 1.27)
    o[820:1227] = a[820:1227]; o[820 - len(top):820] = top; o[1227:1227 + len(bot)] = bot
    return o


f, e = load('himars_top_fill'), load('himars_top_empty')
em = f.copy(); em[845:1205, 1640:1700] = e[845:1205, 1640:1700]
keep('himars_top_fill', himars(f)); keep('himars_top_empty', himars(em))

# --- GMLRS pod: 3.3 -> 3.85 times longer than wide
keep('gmlrs_pod', sy(load('gmlrs_pod'), .855))

# --- GMLRS rocket: olive nose with a dark tip instead of red; canards moved forward onto the nose
a = load('gmlrs_rocket'); m = fg(a)
red = m & (a[..., 0] - a[..., 1] > 18); red[:, :1640] = False; red = nd.binary_dilation(red, iterations=2) & m
L = a.mean(2, keepdims=True); L = L / np.median(L[red])
xx = np.arange(2048)[None, :, None]; tone = np.where(xx < 1843, np.array([88, 93, 74.]), np.array([46, 48, 45.]))
a[red] = (L * tone)[red]
cu, cl = a[905:966, 1532:1630].copy(), a[1081:1142, 1532:1630].copy()
a[880:964, 1530:1632] = MAG; a[1084:1165, 1530:1632] = MAG
hblend(a, 1532, 1632, 964, 1084)
ys = np.nonzero(fg(a)[:, 1770])[0]; yt, yb = ys.min(), ys.max()
for c, y in ((cu, yt + 6 - len(cu)), (cl, yb - 6)):
    t = a[y:y + len(c), 1732:1830]; on = fg(c); t[on] = c[on]
keep('gmlrs_rocket', a)

# --- Patriot: 13 ribs -> 7 per canister, load 1.77 -> 2.1 long; empty state only differs in the mouths
f, e = load('patriot_top_fill'), np.roll(load('patriot_top_empty'), -1, 0)
for x in (522, 724, 924, 1125, 1325, 1524): hblend(f, x - 20, x + 20, 583, 1468)
em = f.copy(); em[580:1471, 1738:1878] = e[580:1471, 1738:1878]
keep('patriot_top_fill', sy(f, .84)); keep('patriot_top_empty', sy(em, .84))
keep('pac3_canister', sy(load('pac3_canister'), .75))

# --- PAC-3 MSE: fixed fins too long, almost touching the tail fins
a = load('pac3_missile'); parts = [(y0, y1, a[y0:y1, 355:1012].copy()) for y0, y1 in ((936, 967), (1080, 1111))]; mid = a[1006:1042, 355:1012].copy()
for y0, y1, _ in parts: a[y0:y1, 355:1012] = MAG
a[966:969, 355:1012] = a[966:969, 1020:1021]; a[1078:1081, 355:1012] = a[1078:1081, 1020:1021]
vblend(a, 355, 1012, 1006, 1042)
for y0, y1, p in parts + [(1006, 1042, mid)]: a[y0:y1, 545:930] = rs(p, 385, y1 - y0)
keep('pac3_missile', a)

# --- ATACMS: four fins at one station, flat profile; span 2.2 diameters; body 6.5 times longer than thick
a = load('atacms_missile'); src = a.copy(); a[:, :428] = MAG
half = lambda x: 88 + (130 - 88) * np.clip((x - 128) / (428 - 128), 0, 1) ** .8
for x in range(128, 428):
    h = half(x); col = src[1023 - 131:1023 + 131, 520 + (x - 128) % 190][:, None]
    c = rs(np.repeat(col, 2, 1), 2, 2 * h); y = round(1023 - h); a[y:y + len(c), x] = c[:, 0]
im = Image.fromarray(np.clip(a, 0, 255).astype('uint8')); SS = 3; im = im.resize((2048 * SS,) * 2, Image.BICUBIC); d = ImageDraw.Draw(im)
P = lambda *p: [(x * SS, y * SS) for x, y in p]; ink = (38, 36, 24)
line = lambda pts, w=5, c=ink: d.line(P(*pts), fill=c, width=w * SS, joint='curve')
d.rectangle((108 * SS, 945 * SS, 130 * SS, 1101 * SS), fill=(92, 95, 84), outline=ink, width=4 * SS)
line([(128, 1023 - half(128)), (128, 1023 + half(128))])
for x in (272, 408): line([(x, 1023 - half(x)), (x, 1023 + half(x))], 3)
for s, col, hi in ((-1, (134, 134, 98), (166, 164, 126)), (1, (88, 93, 68), (112, 115, 86))):
    p = [(212, 1023 + s * (half(212) - 4)), (218, 1023 + s * 288), (312, 1023 + s * 288), (416, 1023 + s * (half(416) - 4))]
    d.polygon(P(*p), fill=col); line(p + [p[0]], 6); line([(226, 1023 + s * 279), (308, 1023 + s * 279)], 4, hi)
    line([(222, 1023 + s * 160), (376, 1023 + s * 160)], 2)
d.polygon(P((208, 1015), (400, 1019), (416, 1023), (400, 1027), (208, 1031)), fill=(120, 121, 90)); line([(208, 1015), (400, 1019), (416, 1023), (400, 1027), (208, 1031), (208, 1015)], 3)
keep('atacms_missile', sy(np.asarray(im.resize((2048, 2048), Image.LANCZOS)).astype(np.float32), 1.07))


# --- Mk 41: haze grey instead of charcoal, solid uptake hatch; open state = closed state with the four cells swapped
def gain(a, k):
    v = a.max(2, keepdims=True); grey = fg(a)[..., None] & (a[..., :1] - a[..., 2:] < 20)
    return np.where(grey, a * (1 + (k - 1) * np.clip((v - 45) / 40, 0, 1)), a)


top, op = load('mk41_top'), load('mk41_top_open')
for a in (top, op):
    vblend(a, 479, 1571, 986, 1062); a[986:1062, 479:1571] = np.median(a[930:985, 420:470], (0, 1)) + np.random.default_rng(1).normal(0, 1.5, (76, 1092, 1))
    a[986:990, 479:1571] *= .6; a[1058:1062, 479:1571] *= .6
top, op = gain(top, 1.35), gain(op, 1.35)
w = np.zeros((2048, 2048), np.float32)
for y0, y1 in ((491, 875), (1173, 1557)):
    for x0, x1 in ((497, 939), (1109, 1551)): w[y0:y1, x0:x1] = 1
top *= 1 + .17 * nd.gaussian_filter(w, 3)[..., None]
w[:] = 0
for y0, y1 in ((345, 975), (1073, 1703)):
    for x0, x1 in ((425, 1006), (1041, 1622)): w[y0:y1, x0:x1] = 1
w = nd.gaussian_filter(w, 5)[..., None]
keep('mk41_top', top); keep('mk41_top_open', top * (1 - w) + op * w); keep('mk41_base', gain(load('mk41_base'), 1.15))

# --- Tomahawk: span 67% -> 48% of the length, unswept wings, body 9.4 -> 10.7
a = load('tomahawk'); wu, wl = a[395:928, 915:1185].copy(), a[1119:1652, 915:1185].copy()
a[:926, 915:1185] = MAG; a[1121:, 915:1185] = MAG; hblend(a, 915, 1185, 922, 1126); a = sy(a, .88)
for wing, up in ((wu, 1), (wl, 0)):
    p = rs(wing, 270 * .76, 533 * .68); h, wd = p.shape[:2]; on = fg(p); rootx = np.nonzero(on[-3 if up else 2])[0].mean()
    y0 = 941 - h if up else 1106
    for i in range(h):
        dist = h - 1 - i if up else i; x = round(1063 - rootx + .13 * dist); r = a[y0 + i, x:x + wd]; r[on[i]] = p[i][on[i]]
keep('tomahawk', a)


# --- Silos: the top turns in game, so the wall must not be lit from one side; same gain map for both states
def even(empty, loaded, r0, r1, rm):
    y, x = np.mgrid[:2048, :2048] - 1023.5; r = np.hypot(x, y); an = np.arctan2(y, x)
    L = empty.mean(2); R = np.arange(r0, r1, 5); A = np.linspace(-np.pi, np.pi, 120, endpoint=False)
    pol = nd.map_coordinates(nd.gaussian_filter(L, 3), [1023.5 + np.outer(R, np.sin(A)), 1023.5 + np.outer(R, np.cos(A))], order=1)
    s = nd.gaussian_filter(nd.gaussian_filter1d(pol, 10, axis=1, mode='wrap'), (3, 0)) + 4
    g = s.mean(1, keepdims=True) / s; g = np.concatenate([g, g[:, :1]], 1)
    G = nd.map_coordinates(g, [np.clip((r - r0) / 5, 0, len(R) - 1), (an + np.pi) / (2 * np.pi) * 120], order=1)
    wt = np.clip((r - r0) / 40, 0, 1) * np.clip((r1 - r) / 12, 0, 1); G = (1 + (G - 1) * wt)[..., None]
    ne = empty * G; k = np.clip((rm + 60 - r) / 40, 0, 1)[..., None]
    return ne, ne * (1 - k) + loaded * k


for n, r0, r1 in (('minuteman', 280, 622), ('sarmat', 270, 560)):
    v, c = even(load(f'{n}_top_vazio'), load(f'{n}_top_carregado'), r0, r1, 262); keep(f'{n}_top_vazio', v); keep(f'{n}_top_carregado', c)

# --- Minuteman closure door: wider than its rails
im = Image.fromarray(load('minuteman_base').astype('uint8')); k = 2048 / 1932
hexa = [(x * k, y * k) for x, y in ((966, 77), (1226, 220), (1226, 496), (966, 639), (706, 496), (706, 220))]
mk = Image.new('L', im.size); ImageDraw.Draw(mk).polygon(hexa, fill=255); z = 1.15; cx, cy = 1024, 639 * k; ny = 717
aff = (1 / z, 0, cx - cx / z, 0, 1 / z, cy - ny / z)
sh = Image.fromarray((nd.gaussian_filter(np.asarray(mk.transform(im.size, Image.AFFINE, aff)).astype(float), 8) * .45).astype('uint8'))
b = np.asarray(im).astype(np.float32); s = np.roll(np.asarray(sh), 12, 0)[..., None] / 255.; b = np.where(fg(b)[..., None], b * (1 - s), b)
im2 = Image.fromarray(b.astype('uint8')); im2.paste(im.transform(im.size, Image.AFFINE, aff, Image.BICUBIC), (0, 0), mk.transform(im.size, Image.AFFINE, aff))
keep('minuteman_base', np.asarray(im2).astype(np.float32))
keep('minuteman_missile', sy(load('minuteman_missile'), .65))

# --- Sarmat missile: no tail stubs; 9.4 -> 11.8 times longer than thick, nose kept blunt
a = load('sarmat_missile'); a[:925, 125:210] = MAG; a[1122:, 125:210] = MAG
a[925:929, 128:210] = 34; a[1118:1122, 128:210] = 34
b = np.concatenate([a[:, :1660], a[:, 1660:]], 1); nose = rs(b[:, 1660:1960], 240, 2048); body = rs(b[:, 95:1660], 1565 + 60, 2048)
o = blank(); o[:, 95:95 + 1625] = body; o[:, 1720:1960] = nose; keep('sarmat_missile', sy(o, .80))

# --- M777: the hole of the traverse ring is closed, no ground showing under the gun
a = load('m777_base'); y, x = np.mgrid[:2048, :2048]; hole = (np.hypot(x - 1024, y - 1037) < 135) & ~fg(a)
hole = nd.binary_dilation(hole, iterations=5) & (np.hypot(x - 1024, y - 1037) < 135); a[hole] = (46, 54, 40); keep('m777_base', a)

for n in ('m777_top himars_base patriot_base m270_top_fill m270_top_empty m270_base tomahawk_canister sarmat_base').split(): keep(n, load(n))
with ThreadPoolExecutor(4) as ex:
    list(ex.map(lambda i: Image.fromarray(i[1].astype('uint8')).save(f'{OUT}/{i[0]}.jpeg', quality=97, subsampling=0), done.items()))
print(len(done), 'images')
