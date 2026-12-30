using System.Collections.Generic;
using CombatExtended;
using RimWorld;
using UnityEngine;
using Verse;

namespace MountedArms.CE
{
    /// <summary>
    /// Flat flight of the very fast rounds. CE's own worker lets the rounded-up last tick land cells past the target, and
    /// a step that would leave the map is never checked for hits: whoever stood in the last cells was flown past.
    /// </summary>
    public class RailDirectTrajectoryWorker : LerpedTrajectoryWorker
    {
        private const float Edge = 0.05f;

        public override Vector3 MoveForward(ProjectileCE p)
        {
            float ticks = Mathf.Min(p.FlightTicks, p.startingTicksToImpact);
            float seconds = ticks / 60f;
            Vector2 flat = Vector2.Lerp(p.origin, p.Destination, ticks / Mathf.Max(0.01f, p.startingTicksToImpact));
            float height = p.shotHeight + p.shotSpeed * Mathf.Sin(p.shotAngle) * seconds - p.GravityPerWidth * seconds * seconds / 2f;
            Vector3 next = new Vector3(flat.x, Mathf.Max(0f, height), flat.y);
            Map map = p.Map;
            if (map == null || next.InBounds(map))
            {
                return next;
            }
            // stop at the border first, so that this stretch is checked too; the next tick leaves the map
            Vector3 from = p.ExactPosition;
            float part = Mathf.Min(Part(from.x, next.x, map.Size.x), Part(from.z, next.z, map.Size.z));
            Vector3 border = Vector3.Lerp(from, next, part);
            return (border - from).sqrMagnitude > 0.04f && border.InBounds(map) ? border : next;
        }

        private static float Part(float from, float to, float size)
        {
            float limit = to < Edge ? Edge : to > size - Edge ? size - Edge : to;
            return Mathf.Abs(to - from) < 0.001f ? 1f : Mathf.Clamp01((limit - from) / (to - from));
        }
    }

    /// <summary>
    /// CE railgun dart. With RailPierceExtension it keeps flying through pawns: each one costs penetration (its sharp
    /// armor + 15 mm per body size) and damage falls in the same proportion. It stops on anything that is not a pawn,
    /// when the armor deflects it, below the minimum penetration or after maxTargets.
    /// A dart that comes out the other side leaves only part of its damage: softDamage in a small unarmored body, all of
    /// it from fullDamageLoss up. One that stops inside, or in a building, deals full damage.
    /// CE sets landed = true at the hit point before calling Impact; clearing it lets the next Tick go on from there.
    /// The idea of going on after Impact is the one used by Combat Effects for CE (CalaveraLoca, MIT); own code.
    /// </summary>
    public class ProjectileCE_Railgun : BulletCE
    {
        private List<Thing> pierced = new List<Thing>();
        private float lost;
        private float deposit = 1f;     // share of the damage left in the current target, only during Impact

        private float BasePenetration => base.PenetrationAmount;

        public override float PenetrationAmount => Mathf.Max(0f, BasePenetration - lost);

        public override float DamageAmount
        {
            get => deposit * (lost <= 0f ? base.DamageAmount : base.DamageAmount * PenetrationAmount / Mathf.Max(1f, BasePenetration));
            set => base.DamageAmount = value;
        }

        protected override bool CanCollideWith(Thing thing, out float dist)
        {
            if (pierced.Contains(thing))
            {
                dist = -1f;
                return false;
            }
            return base.CanCollideWith(thing, out dist);
        }

        public override void Tick()
        {
            Map map = Map;
            Vector3 from = ExactPosition;
            base.Tick();
            Vector3 to = ExactPosition;
            // the streak starts at the end of the rails, not at the center of the turret
            float inside = MuzzleCE.Ahead(equipmentDef) - MuzzleCE.Flown(this, from);
            if (inside > 0f)
            {
                from = Vector3.MoveTowards(from, to, inside);
            }
            if (map != null && (to - from).sqrMagnitude > 0.01f)
            {
                FleckMaker.ConnectingLine(OnScreen(from), OnScreen(to), FleckDefOf.LineEMP, map, 0.4f);
            }
        }

        /// <summary>CE draws height as +0.84 x height on z.</summary>
        private static Vector3 OnScreen(Vector3 v)
        {
            return new Vector3(v.x, 0f, v.z + 0.84f * Mathf.Max(0f, v.y));
        }

        /// <summary>
        /// Natural armor (mechanoids, animals) plus the average of what is worn, in mm RHA. AverageSharpArmor covers
        /// only apparel and throws on pawns that cannot wear any.
        /// </summary>
        private static float SharpArmor(Pawn pawn)
        {
            float armor = pawn.GetStatValue(StatDefOf.ArmorRating_Sharp);
            if (pawn.apparel != null)
            {
                armor += pawn.GetStatValue(CE_StatDefOf.AverageSharpArmor);
            }
            return armor;
        }

        public override void Impact(Thing hitThing)
        {
            RailPierceExtension ext = def.GetModExtension<RailPierceExtension>();
            Pawn pawn = hitThing as Pawn;
            if (ext == null || pawn == null)
            {
                base.Impact(hitThing);
                return;
            }
            // measured before the hit: a dead or stripped pawn has other values
            float loss = SharpArmor(pawn) + ext.lossPerBodySize * pawn.BodySize;
            bool exits = PenetrationAmount - loss >= ext.minPenetration;
            deposit = exits ? Mathf.Lerp(ext.softDamage, 1f, Mathf.InverseLerp(ext.lossPerBodySize, ext.fullDamageLoss, loss)) : 1f;
            if (!exits || pierced.Count + 1 >= ext.maxTargets)
            {
                base.Impact(hitThing);
                return;
            }

            DamageInfo dinfo = DamageInfo;
            deposit = 1f;
            dinfo.SetBodyRegion(new CollisionVertical(pawn).GetCollisionBodyHeight(ExactPosition.y));
            LogEntry_DamageResult log = null;
            if (launcher != null)
            {
                log = new BattleLogEntry_RangedImpact(launcher, pawn, intendedTargetThing, equipmentDef ?? def, def, null);
                Find.BattleLog.Add(log);
            }
            GenClamor.DoClamor(this, 12f, ClamorDefOf.Impact);
            DamageWorker.DamageResult result = pawn.TakeDamage(dinfo);
            if (log != null)
            {
                result.AssociateWithLog(log);
            }
            if (!Spawned)
            {
                return;
            }
            if (result.deflected || result.totalDamageDealt <= 0f)
            {
                base.Impact(null);      // damage already done: only end the flight
                return;
            }
            pierced.Add(pawn);
            lost += loss;
            landed = false;
            ticksToImpact = Mathf.Max(1, ticksToImpact);   // below 0 CE skips the rest of this stretch
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lost, "mountedArmsRailLost", 0f);
            Scribe_Collections.Look(ref pierced, "mountedArmsRailPierced", LookMode.Reference);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                pierced = pierced ?? new List<Thing>();
                pierced.RemoveAll(t => t == null);
            }
        }
    }
}
