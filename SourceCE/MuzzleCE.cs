using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using CombatExtended;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace MountedArms.CE
{
    /// <summary>
    /// CE computes the angle from the center of the turret and launches from there plus the gun's MultiBarrelExtension
    /// (0.6 cells forward on most of ours). That real origin stays where it is: moving it to the end of a long barrel
    /// would skip nearby cover. Only what is seen moves to the muzzle: the round, its trail, the flash and the smoke.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class MuzzleCE
    {
        // by gun: a manned turret launches with the pawn as launcher and only the gun is saved with the projectile
        private static readonly Dictionary<ThingDef, (float muzzle, float forward)> byGun = new Dictionary<ThingDef, (float, float)>();
        private static readonly HashSet<ThingDef> sideBySide = new HashSet<ThingDef>();
        private static readonly FieldInfo barrelIndex = AccessTools.Field(typeof(Verb_LaunchProjectileCE), "multiBarrelIndex");

        static MuzzleCE()
        {
            CompExhaust.InsideTube = (thing, nozzle) => thing is ProjectileCE p && InsideBarrel(p, nozzle);
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                ThingDef gun = def.building?.turretGunDef;
                MuzzleExtension ext = gun == null ? null : def.GetModExtension<MuzzleExtension>();
                if (ext != null && ext.distance > 0f)
                {
                    MultiBarrelExtension barrels = gun.GetModExtension<MultiBarrelExtension>();
                    byGun[gun] = (ext.distance, barrels == null ? 0f : barrels.GetOffsetFor(0).y);
                    if (barrels != null && barrels.offsets.Any(o => Mathf.Abs(o.x) > 0.01f))
                    {
                        sideBySide.Add(gun);
                    }
                }
            }
        }

        /// <summary>Cells from the pivot to the muzzle; 0 for any gun that is not one of ours.</summary>
        public static float Distance(ThingDef gun)
        {
            return gun != null && byGun.TryGetValue(gun, out var d) ? d.muzzle : 0f;
        }

        /// <summary>Cells from the pivot to where CE launches the round (all barrels of a gun are level).</summary>
        public static float Forward(ThingDef gun)
        {
            return gun != null && byGun.TryGetValue(gun, out var d) ? d.forward : 0f;
        }

        /// <summary>Cells of barrel still ahead of the round when it is launched.</summary>
        public static float Ahead(ThingDef gun)
        {
            return Mathf.Max(0f, Distance(gun) - Forward(gun));
        }

        /// <summary>One of our guns with barrels or tubes off its axis.</summary>
        public static bool SideBySide(ThingDef gun)
        {
            return gun != null && sideBySide.Contains(gun);
        }

        /// <summary>Cells to the right of the axis of the barrel that has just fired (CE counts before each shot).</summary>
        public static float FiredBarrel(Verb verb, ThingDef gun)
        {
            if (!SideBySide(gun) || barrelIndex == null || !(verb is Verb_LaunchProjectileCE))
            {
                return 0f;
            }
            return gun.GetModExtension<MultiBarrelExtension>().GetOffsetFor((int)barrelIndex.GetValue(verb)).x;
        }

        /// <summary>Angle at which the gun is drawn. CE copies the slewing angle to the top only when it draws.</summary>
        public static float TopAngle(Building_TurretGunCE turret)
        {
            return turret.def.HasModExtension<NonSnapTurretExtension>() ? turret.NonSnapTurretRot : turret.top.CurRotation;
        }

        private static readonly ConditionalWeakTable<ProjectileCE, MuzzleStart> starts = new ConditionalWeakTable<ProjectileCE, MuzzleStart>();

        public static MuzzleStart StartOf(ProjectileCE p)
        {
            return starts.GetOrCreateValue(p);
        }

        /// <summary>Only rounds of side by side guns have one (and not after loading a save).</summary>
        public static bool TryGetStart(ProjectileCE p, out MuzzleStart start)
        {
            return starts.TryGetValue(p, out start);
        }

        public static bool InsideBarrel(ProjectileCE p, float margin)
        {
            return Distance(p.equipmentDef) > 0f && Flown(p, p.ExactPosition) < Ahead(p.equipmentDef) + margin;
        }

        /// <summary>Length flown so far, in 3D: a steep shot leaves the barrel upwards.</summary>
        public static float Flown(ProjectileCE p, Vector3 at)
        {
            return (at - new Vector3(p.origin.x, p.shotHeight, p.origin.y)).magnitude;
        }
    }

    /// <summary>Drawing only: where a round leaves the drawn barrel, and how far that is from its real path.</summary>
    public class MuzzleStart
    {
        private const float FadeTicks = 8f;

        public Vector3 tip;
        public Vector3 axis;
        public Vector3 shift;

        /// <summary>The drawn round slides from the barrel to its real path.</summary>
        public Vector3 ShiftAt(float ticks)
        {
            return shift * Mathf.Clamp01(1f - ticks / FadeTicks);
        }
    }

    /// <summary>
    /// CE moves the round to its barrel but keeps the angle taken from the center, so it flies parallel and lands off target
    /// by the barrel's distance from the axis. This one turns it so that all barrels meet at the target.
    /// </summary>
    [HarmonyPatch(typeof(ProjectileCE), "Launch", new System.Type[]
    {
        typeof(Thing), typeof(Vector2), typeof(float), typeof(float), typeof(float), typeof(float), typeof(Thing), typeof(float)
    })]
    public static class Patch_ProjectileCE_BarrelsConverge
    {
        public static void Prefix(ProjectileCE __instance, Thing launcher, Vector2 origin, ref float shotRotation, Thing equipment, float distance)
        {
            if (distance <= 0f || !MuzzleCE.SideBySide(equipment?.def))
            {
                return;
            }
            Building_TurretGunCE turret = (launcher is Pawn pawn ? pawn.MannedThing() : launcher) as Building_TurretGunCE;
            if (turret?.top == null)
            {
                return;
            }
            Vector3 center = turret.TrueCenter().Yto0();
            // CE angles are counterclockwise from north: x = right of the axis, y = forward
            Vector2 barrel = (origin - new Vector2(center.x, center.z)).RotatedBy(-shotRotation);
            shotRotation += Mathf.Atan2(barrel.x, Mathf.Max(0.5f, distance - barrel.y)) * Mathf.Rad2Deg;

            // the turret looks at where a shell is SEEN (height drawn as +z), the round leaves over the ground: up to
            // opposite directions. The flight stays as CE computed it; only the first frames are drawn from the barrel.
            float ahead = MuzzleCE.Ahead(equipment.def);
            Vector2 real = origin + Vector2.up.RotatedBy(shotRotation) * ahead;
            MuzzleStart start = MuzzleCE.StartOf(__instance);
            start.axis = Quaternion.AngleAxis(MuzzleCE.TopAngle(turret), Vector3.up) * Vector3.forward;
            start.tip = center + start.axis * MuzzleCE.Distance(equipment.def) + new Vector3(start.axis.z, 0f, -start.axis.x) * barrel.x;
            start.shift = start.tip - new Vector3(real.x, 0f, real.y);
        }
    }

    /// <summary>
    /// While the round is still inside the barrel it is drawn coming out of the muzzle. It must not be hidden instead:
    /// a bullet flies 2-3 cells per tick, so the first visible frame would already be far from the gun.
    /// CE itself skips the first frame of manned turrets (the launcher is a pawn); this one draws it.
    /// </summary>
    [HarmonyPatch(typeof(ProjectileCE), "DrawAt")]
    public static class Patch_ProjectileCE_DrawFromMuzzle
    {
        private const float HalfRound = 0.25f;

        public static bool Prefix(ProjectileCE __instance, ref Vector3 drawLoc)
        {
            ProjectileCE p = __instance;
            bool aside = MuzzleCE.TryGetStart(p, out MuzzleStart start);
            if (!MuzzleCE.InsideBarrel(p, HalfRound))
            {
                if (aside)
                {
                    drawLoc += start.ShiftAt(p.FlightTicks);
                }
                return true;
            }
            Vector3 dir = p.ExactRotation * Vector3.forward;
            Vector3 at = new Vector3(p.origin.x, drawLoc.y, p.origin.y) + dir * (MuzzleCE.Ahead(p.equipmentDef) + HalfRound);
            if (aside)
            {
                at = (start.tip + start.axis * HalfRound).WithY(drawLoc.y);
            }
            Graphics.DrawMesh(MeshPool.GridPlane(p.def.graphicData.drawSize), at, p.DrawRotation, p.def.DrawMatSingle, 0);
            return false;
        }
    }

    /// <summary>Rocket flame and smoke (TOW, S-8) come from this comp's tick, not from drawing: they wait for the muzzle too.</summary>
    [HarmonyPatch(typeof(CompProjectileFleck), "CompTick")]
    public static class Patch_CompProjectileFleck_FromMuzzle
    {
        public static bool Prefix(CompProjectileFleck __instance)
        {
            return !(__instance.parent is ProjectileCE p) || !MuzzleCE.InsideBarrel(p, 0f);
        }
    }

    [DefOf]
    public static class MuzzleFleckDefOf
    {
        public static FleckDef MA_Fleck_MuzzleFlame;

        static MuzzleFleckDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(MuzzleFleckDefOf));
        }
    }

    /// <summary>Verb puts the muzzle flash on the caster's cell: sends it to the end of the drawn barrel instead.</summary>
    [HarmonyPatch(typeof(Verb), "TryCastNextBurstShot")]
    public static class Patch_Verb_FlashAtMuzzle
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo vanilla = AccessTools.Method(typeof(FleckMaker), "Static",
                new[] { typeof(IntVec3), typeof(Map), typeof(FleckDef), typeof(float) });
            MethodInfo ours = AccessTools.Method(typeof(Patch_Verb_FlashAtMuzzle), nameof(Flash));
            bool found = false;
            foreach (CodeInstruction code in instructions)
            {
                if (!found && vanilla != null && code.Calls(vanilla))
                {
                    found = true;
                    CodeInstruction self = new CodeInstruction(OpCodes.Ldarg_0);
                    self.labels.AddRange(code.labels);
                    code.labels.Clear();
                    yield return self;
                    code.opcode = OpCodes.Call;
                    code.operand = ours;
                }
                yield return code;
            }
            if (!found)
            {
                Log.Warning("[Mounted Arms] Muzzle flash call not found in Verb.TryCastNextBurstShot; the flash stays at the turret center.");
            }
        }

        public static void Flash(IntVec3 cell, Map map, FleckDef fleck, float scale, Verb verb)
        {
            Building_TurretGunCE turret = verb.caster as Building_TurretGunCE;
            ThingDef gun = turret?.def.building.turretGunDef;
            float muzzle = turret?.top == null ? 0f : MuzzleCE.Distance(gun);
            if (muzzle <= 0f)
            {
                FleckMaker.Static(cell, map, fleck, scale);
                return;
            }
            float angle = MuzzleCE.TopAngle(turret);
            Vector3 tip = turret.TrueCenter().Yto0()
                + Quaternion.AngleAxis(angle, Vector3.up) * new Vector3(MuzzleCE.FiredBarrel(verb, gun), 0f, muzzle);
            if (!tip.InBounds(map))
            {
                FleckMaker.Static(cell, map, fleck, scale);
                return;
            }
            FleckMaker.Static(tip, map, fleck, scale);
            // the vanilla flash is a wide faint glow, hard to see by day: a small flame marks the muzzle
            float length = (0.35f + 0.05f * scale) * Rand.Range(0.85f, 1.15f);
            Vector3 forward = Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward;
            FleckCreationData flame = FleckMaker.GetDataStatic(tip + forward * length * 0.45f, map, MuzzleFleckDefOf.MA_Fleck_MuzzleFlame, length);
            flame.rotation = angle;
            map.flecks.CreateFleck(flame);
        }
    }
}
