"""Beam of the laser turret: the game stretches it along x, so only the profile across it matters. python tools/gen_laser_beam.py"""
import os
import numpy as np
from PIL import Image

W, H = 32, 64
OUT = os.path.join(os.path.dirname(__file__), "..", "1.6", "Textures", "MountedArms", "LaserBeam.png")
u = np.abs((np.arange(H) - (H - 1) / 2) / (H / 2))
core, glow = np.exp(-(u / 0.16) ** 2), np.exp(-(u / 0.42) ** 2) * np.clip((1 - u) / 0.25, 0, 1)
a = np.clip(core + glow * 0.55, 0, 1)
rgb = np.stack([70 + 185 * core, 225 + 30 * core, np.full(H, 255.0)], -1)      # the sprite's lens is turquoise
row = np.concatenate([rgb, a[:, None] * 255], -1)
Image.fromarray(np.repeat(row[:, None, :], W, 1).astype("uint8"), "RGBA").save(OUT)
