using System.Collections.Generic;
using CombatExtended;
using CombatExtended.Compatibility;
using CombatExtended.Lasers;
using RimWorld;
using UnityEngine;
using Verse;

namespace MountedArms.CE
{
    /// <summary>CE laser against ground targets: CE's own instant ray and damage, with our beam from the lens.</summary>
    public class ProjectileCE_Laser : LaserBeamCE
    {
        public override void SpawnBeam(Vector3 a, Vector3 b)
        {
            LaserFx.Beam(Map, LaserCE.Lens(this, b), b, true);
        }

        /// <summary>CE's instant ray skips projectile shields; the beam walks to the target first, like a round would.</summary>
        public override void RayCast(Thing launcher, VerbProperties verbProps, Vector2 origin, float shotAngle, float shotRotation,
            float shotHeight = 0f, float shotSpeed = -1f, float spreadDegrees = 0f, float aperatureSize = 0.03f, Thing equipment = null,
#if NET472 // CE for RimWorld 1.6
            bool useSameHeight = false)
#else
            bool useSameHeight = false, float effectiveRange = 0f)
#endif
        {
            this.launcher = launcher;
            this.origin = origin;
            OriginIV3 = new IntVec3(origin);
            this.shotAngle = shotAngle;
            this.shotRotation = shotRotation;   // other mods' shields read ExactRotation
            this.shotHeight = shotHeight;
            this.equipment = equipment;
            equipmentDef = equipment?.def;
            if (StoppedByShield(shotRotation, shotHeight))
            {
                return;
            }
#if NET472
            base.RayCast(launcher, verbProps, origin, shotAngle, shotRotation, shotHeight, shotSpeed, spreadDegrees, aperatureSize,
                equipment, useSameHeight);
#else
            base.RayCast(launcher, verbProps, origin, shotAngle, shotRotation, shotHeight, shotSpeed, spreadDegrees, aperatureSize,
                equipment, useSameHeight, effectiveRange);
#endif
        }

        private bool StoppedByShield(float shotRotation, float shotHeight)
        {
            const float step = 3f;      // below the radius of any shield: CheckIntercept only looks near both ends
            Map map = Map;
            Vector3 from = new Vector3(origin.x, shotHeight, origin.y);
            Vector2 flat = Vector2.up.RotatedBy(shotRotation);
            Vector3 dir = new Vector3(flat.x, 0f, flat.y);
            float length = (intendedTarget.CenterVector3 - from).MagnitudeHorizontal();
            List<Thing> shields = map.listerThings.ThingsInGroup(ThingRequestGroup.ProjectileInterceptor);
            for (float done = 0f; done < length; done += step)
            {
                Vector3 a = from + dir * done;
                Vector3 b = from + dir * Mathf.Min(length, done + step);
                if (!b.InBounds(map))
                {
                    break;
                }
                LastPos = a;
                ExactPosition = b;
                bool stopped = false;
                for (int i = 0; i < shields.Count && !stopped; i++)
                {
                    stopped = CheckIntercept(shields[i], shields[i].TryGetComp<CompProjectileInterceptor>());
                }
                if (stopped || BlockerRegistry.CheckForCollisionBetweenCallback(this, a, b))
                {
                    Vector3 end = stopped ? ExactPosition : b;
                    LaserFx.Beam(map, LaserCE.Lens(this, end), end, true);
                    if (!Destroyed)
                    {
                        Destroy();
                    }
                    return true;
                }
            }
            return false;
        }
    }

    /// <summary>
    /// CE's CIWS verb goes on with the burst after the target is gone, and on 1.6 its instant branch can accept a shell that
    /// lands before the shot. With a beam those are shots at nothing.
    /// </summary>
    public class Verb_LaserCIWS : VerbCIWSProjectile
    {
        public override bool TryFindCEShootLineFromTo(IntVec3 root, LocalTargetInfo targetInfo, out ShootLine resultingLine, out Vector3 targetPos)
        {
            if (targetInfo.Thing == null || !targetInfo.Thing.Spawned)
            {
                resultingLine = default(ShootLine);
                targetPos = default(Vector3);
                return false;
            }
            return base.TryFindCEShootLineFromTo(root, targetInfo, out resultingLine, out targetPos)
                && !float.IsInfinity(targetPos.x) && !float.IsNaN(targetPos.x);
        }
    }

    /// <summary>
    /// CE laser against shells and missiles. CE's CIWS verb only takes ProjectileCE_CIWS, and its instant ray only takes
    /// LaserBeamCE, so the ray is replaced: the pulse reaches its target at once, with the def's impactChance.
    /// </summary>
    public class ProjectileCE_LaserCIWS : ProjectileCE_CIWS
    {
        // the base one comes from the flight, which this projectile never has
        public override Quaternion ExactRotation => Quaternion.AngleAxis(shotRotation, Vector3.down);

        public override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }

        public override void RayCast(Thing launcher, VerbProperties verbProps, Vector2 origin, float shotAngle, float shotRotation,
            float shotHeight = 0f, float shotSpeed = -1f, float spreadDegrees = 0f, float aperatureSize = 0.03f, Thing equipment = null,
#if NET472 // CE for RimWorld 1.6
            bool useSameHeight = false)
#else
            bool useSameHeight = false, float effectiveRange = 0f)
#endif
        {
            this.launcher = launcher;
            this.origin = origin;
            OriginIV3 = new IntVec3(origin);
            this.shotAngle = shotAngle;
            this.shotRotation = shotRotation;
            this.shotHeight = shotHeight;
            this.equipment = equipment;
            equipmentDef = equipment?.def;
            landed = true;
            Thing target = intendedTargetThing;
            if (target != null && target.Spawned && target.Map == Map)
            {
                bool hit = Rand.Chance(ImpactChance);
                // where it is seen: CE draws height as +z
                Vector3 end = target.DrawPos;
                if (!hit)
                {
                    end += new Vector3(Rand.Range(-0.6f, 0.6f), 0f, Rand.Range(-0.6f, 0.6f));
                }
                LaserFx.Beam(Map, LaserCE.Lens(this, end), end, hit);
                if (hit)
                {
                    target.TryGetComp<CompCIWSImpactHandler>()?.OnImpact(this, DamageInfo);
                }
            }
            if (!Destroyed)
            {
                Destroy();
            }
        }
    }

    public static class LaserCE
    {
        /// <summary>The end of the drawn gun, on the line to the point given.</summary>
        public static Vector3 Lens(ProjectileCE p, Vector3 to)
        {
            Vector3 from = new Vector3(p.origin.x, 0f, p.origin.y);
            return from + (to - from).Yto0().normalized * MuzzleCE.Ahead(p.equipmentDef);
        }
    }
}
