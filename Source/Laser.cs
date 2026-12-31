using RimWorld;
using UnityEngine;
using Verse;

namespace MountedArms
{
    [DefOf]
    public static class LaserDefOf
    {
        public static FleckDef MA_Fleck_LaserBeam;

        static LaserDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(LaserDefOf));
        }
    }

    /// <summary>What a laser pulse looks like, with and without CE. Pulses of a burst overlap into one steady beam.</summary>
    public static class LaserFx
    {
        private const float Width = 0.35f;

        public static void Beam(Map map, Vector3 from, Vector3 to, bool hit)
        {
            if (map == null)
            {
                return;
            }
            from.y = 0f;
            to.y = 0f;
            if ((to - from).sqrMagnitude < 0.01f)
            {
                return;
            }
            FleckMaker.ConnectingLine(from, to, LaserDefOf.MA_Fleck_LaserBeam, map, Width);
            if (hit)
            {
                FleckMaker.ThrowMicroSparks(to, map);
                FleckMaker.ThrowLightningGlow(to, map, 0.7f);
            }
        }
    }

    /// <summary>
    /// Vanilla laser pulse: with a huge speed in its def it arrives on the next tick through the normal flight code (cover,
    /// intercepts and shields still count). Only the beam is drawn, never the projectile.
    /// </summary>
    public class Bullet_Laser : Bullet
    {
        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }

        public override void Launch(Thing launcher, Vector3 origin, LocalTargetInfo usedTarget, LocalTargetInfo intendedTarget,
            ProjectileHitFlags hitFlags, bool preventFriendlyFire = false, Thing equipment = null, ThingDef targetCoverDef = null)
        {
            base.Launch(launcher, origin, usedTarget, intendedTarget, hitFlags, preventFriendlyFire, equipment, targetCoverDef);
            // a wide miss can aim outside the map, and a projectile that lands there in one tick just vanishes
            if (Map != null && !destination.InBounds(Map))
            {
                Vector3 step = (destination - this.origin).Yto0().normalized * 0.5f;
                Vector3 last = this.origin;
                while ((last + step).InBounds(Map))
                {
                    last += step;
                }
                destination = last;
            }
        }

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            // on an intercept ExactPosition is already the destination, past what was hit
            Vector3 end = hitThing != null ? hitThing.DrawPos : blockedByShield ? ShieldEdge() : ExactPosition;
            LaserFx.Beam(Map, origin, end, true);
            base.Impact(hitThing, blockedByShield);
        }

        /// <summary>First edge of a projectile shield on the way; the game does not say which one stopped the shot.</summary>
        private Vector3 ShieldEdge()
        {
            Vector3 path = (destination - origin).Yto0();
            Vector3 dir = path.normalized;
            float nearest = path.magnitude;
            foreach (Thing shield in Map.listerThings.ThingsInGroup(ThingRequestGroup.ProjectileInterceptor))
            {
                CompProperties_ProjectileInterceptor props = shield.TryGetComp<CompProjectileInterceptor>()?.Props;
                if (props == null || !props.interceptGroundProjectiles)
                {
                    continue;
                }
                if (shield.Faction != null && launcher != null && !launcher.HostileTo(shield.Faction))
                {
                    continue;
                }
                Vector3 toCenter = (shield.Position.ToVector3Shifted() - origin).Yto0();
                if (!props.interceptOutgoingProjectiles && toCenter.sqrMagnitude <= props.radius * props.radius)
                {
                    continue;
                }
                float along = Vector3.Dot(toCenter, dir);
                float half = props.radius * props.radius - (toCenter.sqrMagnitude - along * along);
                if (half <= 0f)
                {
                    continue;
                }
                half = Mathf.Sqrt(half);
                float edge = along - half > 0f ? along - half : along + half;
                if (edge > 0f && edge < nearest)
                {
                    nearest = edge;
                }
            }
            return origin + dir * nearest;
        }
    }
}
