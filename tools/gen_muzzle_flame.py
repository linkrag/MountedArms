"""Muzzle flame of the CE layer (additive, points north; the muzzle is at the bottom edge). python tools/gen_muzzle_flame.py"""
import os
import numpy as np
from PIL import Image

N = 128
OUT = os.path.join(os.path.dirname(__file__), "..", "1.6", "CE", "Textures", "MountedArms", "MuzzleFlame.png")
y, x = np.mgrid[0:N, 0:N].astype(float)
t = (N - 6 - y) / (N - 14)              # 0 at the muzzle, 1 at the tip
u = (x - (N - 1) / 2) / N


def tongue(length, width):
    s = np.clip(t / length, 0, 1)
    half = width * np.sqrt(s + 0.05) * (1 - s) ** 0.8 * 1.9 + 1e-6
    return np.where((t >= 0) & (t <= length), np.exp(-(u / half) ** 2 * 1.6) * (1 - s ** 3), 0)


glow = np.exp(-((u / 0.20) ** 2 + ((t - 0.22) / 0.22) ** 2)) * 0.45
outer, core = tongue(1.0, 0.13), tongue(0.62, 0.07)
edge = np.clip(np.minimum.reduce([x, y, N - 1 - x, N - 1 - y]) / 8, 0, 1)
a = np.clip(outer * 0.9 + core + glow, 0, 1) * edge
rgb = np.stack([np.full_like(a, 255), 150 + 100 * np.clip(core + outer * 0.35, 0, 1), 50 + 180 * core], -1)
os.makedirs(os.path.dirname(OUT), exist_ok=True)
Image.fromarray(np.dstack([np.clip(rgb, 0, 255), a * 255]).astype("uint8"), "RGBA").save(OUT)
