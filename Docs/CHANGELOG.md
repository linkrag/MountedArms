# Changelog - Mounted Arms

Versioning: SemVer. 1.0.0 = first Steam Workshop publication (2026-11-07). MINOR = new feature, PATCH = fixes/tweaks. Before each Workshop upload, bump `<modVersion>` in `About/About.xml`, this file and the Changelog section of `Docs/WORKSHOP_DESCRIPTION.txt` together (player-facing text, English).

## 1.1.3 (2026-12-31)
- New sprites for the air-defense turrets, redrawn from the real weapons at real proportions: Phalanx, Goalkeeper, Bofors twin and quad, ZU-23-2, Avenger, Iron Beam and Leonidas, plus the Stinger missile item. Long barrels may reach past the base; the space a turret takes up is unchanged.
- Shots and muzzle flashes of these turrets now appear at the tip of the new barrels, one barrel at a time on the Bofors and the ZU-23-2.
- The Avenger's missiles leave from its two pods in turn, not from the middle of the turret.
- The Iron Beam now fires an actual laser beam: it hits instantly and leaves burns.
- Combat Extended: guns with several barrels aim each one at the target, so the outer barrels no longer shoot to the side of it.
- Corrected descriptions: the Bofors twin's operators sit on either side of the guns, and the Leonidas emitter disables electronics instead of burning them out.
- Every weapon now carries its real name, in the research tab and on ammunition too: Rafael Iron Beam laser, Epirus Leonidas, Colt M1883 Gatling gun, SGE-30 Goalkeeper, AGR-20 APKWS, FIM-92 Stinger. Research projects are named after the weapon they unlock.

## 1.1.2 (2026-12-30)
- The railguns now carry their real names: ATLA 40mm railgun (light) and GA Blitzer railgun (medium).
- New sprites for ten turrets, redrawn from the real weapons at real proportions: Gatling, M240, M134, M2, Mk 19, Mk44, TOW, M252, B-8 and APKWS. Long barrels may reach past the base; the space a turret takes up is unchanged.
- The APKWS battery has its own launcher instead of sharing the B-8 pod.
- Shots, muzzle flashes and launch smoke now appear at the tip of the barrel, with and without Combat Extended.
- Combat Extended: all turrets now shoot over sandbags and similar low barriers, and guns show a visible flame at the muzzle.

## 1.1.1 (2026-12-29)
- Light and medium railguns: fixed aiming without firing under Combat Extended. They now shoot from a higher mount, over sandbags and other turrets, and tell you when something blocks the shot.
- Combat Extended: railgun shots no longer pass through targets close to the edge of the map without hitting them.
- Railguns must now touch a power conduit or battery; they no longer connect by wire from a distance.
- Railguns turn faster and have new sprites, each modeled on its real prototype.
- The light railgun's dart now goes through up to two targets in a line (the medium one still goes through four).
- Combat Extended: light and medium railguns deal less damage, and a dart that comes out the other side of a small or unarmored target leaves only part of it there.

## 1.1.0 (2026-12-28)
- Two railgun turrets based on real prototypes: a light one, and a medium one whose dart goes through several targets in a line. Every shot draws energy from the batteries of the power net and wears the rails.
- Leonidas microwave emitter: an electromagnetic pulse over a wide cone that stuns hostile mechanoids and turrets and collapses shields, without harming people.
- Combat Extended: 30 mm ion rounds for the Mk44 Bushmaster and the Goalkeeper, effective against mechanoids.
- Built for the RimWorld 1.7 release of Combat Extended (17.8).

## 1.0.1 (2026-11-13)
- Combat Extended: the Stinger missile recipe's "Until X" now steps by 4, one craft's output, instead of 20.

## 1.0.0 (2026-11-07)
- 17 real-world turrets, from a hand-cranked Gatling gun to the Phalanx, Goalkeeper and Iron Beam laser.
- Own research tab and a dedicated Military tab in the Architect menu for all turrets.
- Barrels overheat and need cooling; without Combat Extended, turrets traverse gradually and sustained fire spreads more.
- Rockets and missiles launch with backblast, motor ignition and muzzle effects; damaged turrets may explode.
- Optional Combat Extended support: real CE ammunition, ranges and aiming, plus an Unload button to swap ammo.
- With CE's CIWS option on, air-defense guns intercept shells and missiles, and some also shoot down drop pods.
- Supports RimWorld 1.6 and 1.7; partial Portuguese (Brazil) translation of interface messages.
