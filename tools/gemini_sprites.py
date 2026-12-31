"""Turns the raw Gemini images (magenta background, _dev/gemini_pics) into turret sprites.

Keys the magenta out, fixes proportions, sets the real scale and the pivot, adds outline and shadow.
Usage: python tools/gemini_sprites.py <raw dir> <out dir> [name ...]
Writes <name>_Base.png, <name>_Top.png, <name>_Icon.png and prints the drawSize (cells) of each canvas.
Coordinates below are in 1/796 of the raw image side (SHEET units). 1 cell = 1 m, times `k` for small guns.
"""
import sys, os, math, numpy as np
from PIL import Image
from scipy import ndimage as nd
U = 2                      # working pixels per sheet unit
N = 796 * U
INK = np.array([24, 26, 29])

# (raw file, length in cells of `span` units, span in units measured BEFORE `ops`, pivot BEFORE ops, ops)
# ops: ('x'|'y', from, to, factor) stretches a strip; ('erase', x0, y0, x1, y1); ('gain', brightness[, x0, y0, x1, y1])
#      ('fill', x0, y0, x1, y1, r, g, b): paints what is transparent inside the box
#      ('scale', x0, y0, x1, y1, factor, cx, cy): resizes a loose part and moves it (keep it last)
GUNS = {
 'Gatling': dict(k=1.05, top=('colt_top', 1.321, (40, 756), (352, 398), []),
                 base=('colt_base', 1.372, (180, 598), (398, 385), [])),
 'M240': dict(k=1.3, top=('m240_top', 1.26, (20, 776), (495, 399), []),
              base=('m240_base', 1.25, (40, 755), (398, 392), [])),
 'M134': dict(k=1.6, top=('m134_top', .802, (40, 756), (312, 398), []),
              base=('m134_base', 1.0, (60, 736), (398, 402), [])),
 # bare barrel 39% -> 46% of the gun; front leg of the M3 tripod 41% -> 29% of its length
 'M2': dict(k=.88, top=('m2hb_top', 1.654 * 755 / 852, (20, 775), (335, 452), [('x', 562, 738, 1.55)]),
            base=('m3_tripod_base', 1.93 * 680 / 559, (58, 738), (398, 342), [('y', 208, 254, .02), ('y', 106, 176, .02), ('scale', 100, 184, 214, 410, .5, 236, 300)])),
 # receiver 45% -> 58% of the gun
 'Mk19': dict(k=1.2, top=('mk19_top', 1.092 * 755 / 586, (20, 775), (266, 450), [('x', 650, 775, .66), ('x', 362, 648, .57)]),
              base='M2'),
 'Mk44': dict(k=1.0, top=('bushmaster_top', 3.405, (48, 755), (250, 398), []),
              base=('bushmaster_base', 1.75, (81, 715), (398, 398), [('erase', 330, 742, 470, 796)])),
 'TOW': dict(k=1.0, top=('tow_top', 2.0, (40, 756), (354, 425), []),
             base=('TOW_base', 1.75, (72, 724), (398, 402), [])),
 'M252': dict(k=1.3, top=('m252_top', 1.05, (40, 756), (58, 397), []),
              base=('m3a1_base', .55, (186, 610), (398, 398), [('scale', 30, 605, 265, 765, 1.7, 205, 720)])),
 'Hydra': dict(k=1.0, top=('b8v20_top', 1.793, (40, 756), (443, 398), []),
               base=('b8v20_base', 1.8, (80, 716), (398, 398), [('erase', 165, 330, 243, 462), ('erase', 554, 330, 630, 464)])),
 'APKWS': dict(k=1.0, top=('mlhs_top', 1.892, (40, 756), (398, 398), []),
               base=('mlhs_base', 1.85, (81, 715), (398, 398), [('gain', .78)])),       # darker than the launcher, so it reads
 # radome = 1 cell (no sourced size): the deck frame then fills the 2x2 footprint; bare barrels 1.13 -> 0.9 radomes ahead
 'CIWS': dict(k=1.0, top=('phalanx_top', 1.0, (75, 395), (235, 398), [('x', 556, 674, .45)]),
              base=('phalanx_base', 2.0, (105, 689), (398, 398), [])),
 # scale from the 1 m tracking dish; search radar enlarged towards its real 2 m
 'Goalkeeper': dict(k=1.0, top=('goalkeeper_top', 1.0, (278, 520), (264, 398), [('scale', 23, 78, 318, 148, 1.3, 170, 103)]),
                    base=('goalkeeper_base', 2.2, (61, 734), (398, 398), [('fill', 425, 292, 492, 356, 45, 48, 54)])),
 # manned anti-aircraft guns share k, so the same Bofors has the same size on both mounts; barrels brought together
 'BoforsTwin': dict(k=.75, top=('bofors_twin_top', 3.78, (115, 753), (323, 398), [('y', 385, 417, .15)]),
                    base=('bofors_twin_base', 2 / .75, (132, 663), (398, 398), [])),
 'BoforsQuad': dict(k=.75, top=('bofors_quad_top', 3.78, (166, 756), (362, 398), [('y', 532, 546, .1), ('y', 360, 440, .65), ('y', 257, 272, .1)]),
                    base=('bofors_quad_base', 3 / .75, (36, 760), (398, 398), [])),
 # 2A14 gun 2.55 m; the base is matched to the top by the turntable ring
 'ZU23': dict(k=.75, top=('ZU-23-2_top', 2.55, (295, 754), (270, 398), []),
              base=('ZU-23-2_base', 2.92, (44, 755), (398, 398), [])),
 'Avenger': dict(k=.95, top=('avenger_top', 2.2, (54, 741), (358, 398), [('gain', .4, 640, 40, 662, 200), ('gain', .4, 640, 600, 662, 760)]),
                 base=('avenger_base', 2.1 / .95, (55, 740), (398, 398), [('gain', .78)])),
 # scale from the 450 mm optic (rim about 0.53 m)
 'LaserCIWS': dict(k=1.0, top=('rafael_top', .535, (288, 512), (373, 398), [('erase', 0, 470, 82, 560)]),
                   base=('rafael_base', 2.0, (56, 739), (398, 398), [])),
 # same pixel scale in both, so the turntable rings match; panel 1.7 -> 1.4 times the frame; darker base
 'Microwave': dict(k=1.0, top=('leonidas_top', 2.1, (63, 733), (398, 399), [('y', 552, 632, .5), ('y', 164, 244, .5)]),
                   base=('leonidas_base', 2.1, (63, 733), (398, 398), [('gain', .78)])),
}
ITEMS = {'Stinger_Item': 'stinger'}      # no base or pivot: one loose object, drawn diagonally with its front up


def key(path):
    a = np.asarray(Image.open(path).convert('RGB').resize((N, N), Image.LANCZOS)).astype(float)
    r = (np.minimum(a[..., 0], a[..., 2]) - a[..., 1]) / np.maximum(a.max(2), 1)
    m = 1 - np.clip((r - .22) / .25, 0, 1)
    edge = nd.binary_dilation(m < .95, iterations=3)
    a[edge] = np.minimum(a[edge], (a[..., 1] + 22)[edge][:, None])
    lab, n = nd.label(m > .5)                       # drop specks
    size = nd.sum(m > .5, lab, range(1, n + 1))
    m[np.isin(lab, np.flatnonzero(size < 60) + 1)] = 0
    return np.dstack([a, m * 255])


def resize(a, w, h):
    p = a.copy(); p[..., :3] *= p[..., 3:] / 255     # premultiplied, no magenta fringe
    p = np.dstack([np.asarray(Image.fromarray(p[..., i].astype('float32')).resize((w, h), Image.LANCZOS)) for i in range(4)])
    al = np.clip(p[..., 3:], 0, 255)
    return np.dstack([np.clip(np.where(al > 1, p[..., :3] * 255 / np.maximum(al, 1), 0), 0, 255), al])


def build(raw, spec, k):
    f, length, span, (px, py), ops = spec
    a = key(f'{raw}/{f}.jpeg'); px, py = px * U, py * U
    for o in ops:
        if o[0] == 'gain':
            x0, y0, x1, y1 = (v * U for v in (o[2:] or (0, 0, 796, 796))); a[y0:y1, x0:x1, :3] *= o[1]
        elif o[0] == 'fill':
            x0, y0, x1, y1 = (v * U for v in o[1:5]); b = a[y0:y1, x0:x1]; m = b[..., 3:] / 255
            b[..., :3] = b[..., :3] * m + np.array(o[5:]) * (1 - m); b[..., 3] = 255
        elif o[0] == 'erase':
            x0, y0, x1, y1 = (v * U for v in o[1:]); a[y0:y1, x0:x1, 3] = 0
        elif o[0] == 'scale':
            x0, y0, x1, y1 = (v * U for v in o[1:5]); c = a[y0:y1, x0:x1].copy(); a[y0:y1, x0:x1, 3] = 0
            c = resize(c, round((x1 - x0) * o[5]), round((y1 - y0) * o[5])); h, w = c.shape[:2]
            pad = 200 * U; a = np.pad(a, ((pad, pad), (pad, pad), (0, 0))); px += pad; py += pad
            X, Y = pad + o[6] * U - w // 2, pad + o[7] * U - h // 2
            t = a[Y:Y + h, X:X + w]; on = c[..., 3] > t[..., 3]; t[on] = c[on]
        else:                                        # run strips from the far end to the near one
            ax = 1 if o[0] == 'x' else 0; s, e = o[1] * U, o[2] * U; b = a if ax else a.swapaxes(0, 1)
            mid = resize(b[:, s:e], max(1, round((e - s) * o[3])), b.shape[0])
            b = np.concatenate([b[:, :s], mid, b[:, e:]], 1); d = mid.shape[1] - (e - s)
            if ax: px += d if px >= e else 0
            else: py += d if py >= e else 0
            a = b if ax else b.swapaxes(0, 1)
    return a, px, py, (span[1] - span[0]) * U / (length * k)       # px per cell


def finish(a, px, py, ppc, top):
    ys, xs = np.nonzero(a[..., 3] > 30)
    r = max(px - xs.min(), xs.max() - px, py - ys.min(), ys.max() - py) / ppc + (.09 if top else .17)
    cells = math.ceil(2 * r * 20) / 20
    out = 512 if cells <= 3 else 1024
    ss = 2; W = out * ss; q = W / cells
    P = int(cells * ppc); a = np.pad(a, ((P, P), (P, P), (0, 0))); h = cells * ppc / 2
    x0, y0 = round(P + px - h), round(P + py - h); s = round(2 * h)
    a = resize(a[y0:y0 + s, x0:x0 + s], W, W); m = a[..., 3] / 255
    w = .0135 * q; o = np.clip(w + .5 - nd.distance_transform_edt(m < .5), 0, 1)
    rgb = np.clip((a[..., :3] - 20) * 1.10 + 24, 0, 255) * m[..., None] + INK * (1 - m[..., None])
    im = Image.fromarray(resize(np.dstack([rgb, np.maximum(o, m) * 255]), out, out).astype('uint8'))
    q /= ss; dx, dy, sg, op = (.02, .028, .018, .38) if top else (.045, .055, .035, .5)
    sh = nd.gaussian_filter(nd.shift(np.asarray(im)[..., 3] / 255., (dy * q, dx * q), order=1), sg * q) * op
    res = Image.fromarray(np.dstack([np.zeros((out, out, 3)), sh * 255]).astype('uint8')); res.alpha_composite(im)
    return res, cells, (xs.max() - px) / ppc


def compose(base, bc, top, tc, ppc=128, angle=0):
    """Base + top at the same scale, as in game. The gun points right at angle 0."""
    C = max(bc, tc); W = round(C * ppc); im = Image.new('RGBA', (W, W))
    for i, c in ((base, bc), (top.rotate(angle, Image.BICUBIC), tc)):
        n = round(c * ppc); im.alpha_composite(i.resize((n, n), Image.LANCZOS), ((W - n) // 2,) * 2)
    return im


def item(raw, f, out=256):
    a = key(f'{raw}/{f}.jpeg'); ys, xs = np.nonzero(a[..., 3] > 30)
    im = Image.fromarray(a[ys.min():ys.max() + 1, xs.min():xs.max() + 1].astype('uint8'))
    pad = Image.new('RGBA', (N, N)); pad.alpha_composite(im, ((N - im.width) // 2, (N - im.height) // 2))
    a = np.asarray(pad.rotate(45, Image.BICUBIC)).astype(float); ys, xs = np.nonzero(a[..., 3] > 30)
    r = max(N / 2 - xs.min(), xs.max() - N / 2, N / 2 - ys.min(), ys.max() - N / 2)
    return finish(a, N / 2, N / 2, r / .8, True)[0].resize((out, out), Image.LANCZOS)


def icon(im, size=128):
    im = im.crop(im.getbbox()); s = max(im.size) + 8; o = Image.new('RGBA', (s, s)); o.alpha_composite(im, ((s - im.width) // 2, (s - im.height) // 2))
    return o.resize((size, size), Image.LANCZOS)


if __name__ == '__main__':
    raw, out = sys.argv[1:3]; os.makedirs(out, exist_ok=True)
    for n in sys.argv[3:] or [*GUNS, *ITEMS]:
        if n in ITEMS:
            item(raw, ITEMS[n]).save(f'{out}/{n}.png'); print(n, flush=True); continue
        g = GUNS[n]; b = GUNS[g['base']] if isinstance(g['base'], str) else g
        top, tc, muzzle = finish(*build(raw, g['top'], g['k']), True); base, bc, _ = finish(*build(raw, b['base'], b['k']), False)
        top.save(f'{out}/{n}_Top.png'); base.save(f'{out}/{n}_Base.png')
        icon(compose(base, bc, top, tc, angle=90)).save(f'{out}/{n}_Icon.png')
        print(f'{n:8} turretTopDrawSize {tc:.2f}  base drawSize {bc:.2f}  muzzle {muzzle:.2f}', flush=True)
