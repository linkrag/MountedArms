using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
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

    /// <summary>
    /// While the round is still inside the barrel it is drawn coming out of the muzzle. It must not be hidden instead:
    /// a bullet flies 2-3 cells per tick, so the first visible frame would already be far from the gun.
    /// CE itself skips the first frame of manned turrets (the launcher is a pawn); this one draws it.
    /// </summary>
    [HarmonyPatch(typeof(ProjectileCE), "DrawAt")]
    public static class Patch_ProjectileCE_DrawFromMuzzle
    {
        private const float HalfRound = 0.25f;

        public static bool Prefix(ProjectileCE __instance, Vector3 drawLoc)
        {
            ProjectileCE p = __instance;
            if (!MuzzleCE.InsideBarrel(p, HalfRound))
            {
                return true;
            }
            Vector3 dir = p.ExactRotation * Vector3.forward;
            Vector3 at = new Vector3(p.origin.x, drawLoc.y, p.origin.y) + dir * (MuzzleCE.Ahead(p.equipmentDef) + HalfRound);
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
            float muzzle = turret?.top == null ? 0f : MuzzleCE.Distance(turret.def.building.turretGunDef);
            if (muzzle <= 0f)
            {
                FleckMaker.Static(cell, map, fleck, scale);
                return;
            }
            // CE copies the slewing angle to the top only when it draws
            float angle = turret.def.HasModExtension<NonSnapTurretExtension>() ? turret.NonSnapTurretRot : turret.top.CurRotation;
            Vector3 tip = turret.TrueCenter().Yto0() + Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward * muzzle;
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
