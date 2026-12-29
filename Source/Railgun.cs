using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace MountedArms
{
    /// <summary>Energy taken straight from the batteries of a turret's power net (railguns, microwave emitter).</summary>
    public static class NetBatteries
    {
        /// <summary>Weapons never draw a battery below this share, so a long fight does not black out the colony.</summary>
        public const float Reserve = 0.10f;

        /// <summary>Wd that can be drawn now. EMP-stunned batteries give nothing.</summary>
        public static float Usable(PowerNet net)
        {
            float sum = 0f;
            if (net != null)
            {
                List<CompPowerBattery> bats = net.batteryComps;
                for (int i = 0; i < bats.Count; i++)
                {
                    sum += Usable(bats[i]);
                }
            }
            return sum;
        }

        private static float Usable(CompPowerBattery b)
        {
            return b.StunnedByEMP ? 0f : Mathf.Max(0f, b.StoredEnergy - b.Props.storedEnergyMax * Reserve);
        }

        /// <summary>Draws up to amount, shared in proportion to what each battery can give. Returns the Wd drawn.</summary>
        public static float Draw(PowerNet net, float amount)
        {
            float usable = Usable(net);
            if (usable <= 0f || amount <= 0f)
            {
                return 0f;
            }
            float share = Mathf.Min(1f, amount / usable);
            float drawn = 0f;
            List<CompPowerBattery> bats = net.batteryComps;
            for (int i = 0; i < bats.Count; i++)
            {
                // DrawPower logs an error on overdraw: always clamped to what is stored
                float d = Mathf.Min(Usable(bats[i]) * share, bats[i].StoredEnergy);
                if (d > 0f)
                {
                    bats[i].DrawPower(d);
                    drawn += d;
                }
            }
            return drawn;
        }
    }

    /// <summary>
    /// Railgun pulse supply for any Building_Turret (vanilla and CE). Charges from the net's batteries, holds the
    /// turret's burst cooldown until full, empties on every shot and wears the rails; worn rails break the turret
    /// down, and the normal repair job fits new ones. No CE reference (same shared fields as CompBarrelHeat).
    /// </summary>
    public class CompProperties_RailCapacitor : CompProperties
    {
        /// <summary>Wd drawn from the batteries for each shot.</summary>
        public float energyPerShot = 60f;
        /// <summary>Fastest full charge.</summary>
        public int chargeTicks = 240;
        /// <summary>Shots until the rails are worn out.</summary>
        public int railLife = 200;

        public CompProperties_RailCapacitor()
        {
            compClass = typeof(CompRailCapacitor);
        }
    }

    public class CompRailCapacitor : ThingComp
    {
        private const int ChargeInterval = 10;

        private float stored;
        private int railShots;
        private int lastSeenShot = -999999;
        private bool railsWorn;
        private bool starved;

        private CompPowerTrader power;
        private CompBreakdownable breakdown;
        private FieldInfo cooldownField;
        private FieldInfo warmupField;
        private MethodInfo resetTargetMethod;

        public CompProperties_RailCapacitor Props => (CompProperties_RailCapacitor)props;

        public bool Charged => stored >= Props.energyPerShot - 0.01f;

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            power = parent.GetComp<CompPowerTrader>();
            if (power != null && power.Props.transmitsPower && power.connectParent != null)
            {
                PowerConnectionMaker.DisconnectFromPowerNet(power);   // wire kept by a save from before 1.1.1
            }
            breakdown = parent.GetComp<CompBreakdownable>();
            Type t = parent.GetType();
            cooldownField = AccessTools.Field(t, "burstCooldownTicksLeft");
            warmupField = AccessTools.Field(t, "burstWarmupTicksLeft");
            resetTargetMethod = AccessTools.Method(t, "ResetCurrentTarget");
            if (cooldownField == null)
            {
                Log.ErrorOnce("[Mounted Arms] Rail capacitor could not hook " + t.FullName + "; the gun fires without charge.", 7281933);
            }
        }

        public override void CompTick()
        {
            base.CompTick();
            Building_Turret turret = parent as Building_Turret;
            if (turret == null || !parent.Spawned)
            {
                return;
            }

            // 1. Shot fired since the last tick. Verb.LastShotTick is saved by the game and so is lastSeenShot,
            //    otherwise loading a save would count a phantom shot. (burstShotsLeft is useless with burst 1.)
            Verb verb = turret.AttackVerb;
            if (verb != null && verb.LastShotTick > lastSeenShot)
            {
                lastSeenShot = verb.LastShotTick;
                stored = 0f;
                railShots++;
                if (railShots >= Props.railLife && !railsWorn)
                {
                    railsWorn = true;
                    breakdown?.DoBreakdown();
                }
            }
            if (railsWorn && (breakdown == null || !breakdown.BrokenDown))
            {
                railsWorn = false;      // repaired: new rails
                railShots = 0;
            }

            // 2. Charge.
            if (!Charged && parent.IsHashIntervalTick(ChargeInterval) && (power == null || power.PowerOn))
            {
                float want = Mathf.Min(Props.energyPerShot * ChargeInterval / Mathf.Max(ChargeInterval, Props.chargeTicks),
                    Props.energyPerShot - stored);
                float got = power == null ? want : NetBatteries.Draw(power.PowerNet, want);
                stored += got;
                starved = got < want * 0.5f;
            }

            // 3. Hold fire. The cooldown alone stops new bursts; the target is only dropped when a warmup is
            //    already running, or the gun would drift back to idle and re-acquire on every recharge.
            if (!Charged && cooldownField != null && (verb == null || verb.state != VerbState.Bursting))
            {
                if ((int)cooldownField.GetValue(parent) < 3)
                {
                    cooldownField.SetValue(parent, 3);
                }
                if (warmupField != null && resetTargetMethod != null && (int)warmupField.GetValue(parent) > 0)
                {
                    resetTargetMethod.Invoke(parent, null);
                }
            }
        }

        public override string CompInspectStringExtra()
        {
            string s = "MA_RailCharge".Translate(Mathf.Clamp01(stored / Props.energyPerShot).ToStringPercent("F0"), Props.energyPerShot.ToString("F0"));
            if (!Charged && starved)
            {
                s += " (" + "MA_RailNoBattery".Translate() + ")";
            }
            s += "\n" + "MA_RailWear".Translate(railShots, Props.railLife);
            // a forced target behind cover is aimed at forever without a word from the game
            Building_Turret turret = parent as Building_Turret;
            if (turret != null && Charged && InReach(turret) && !turret.AttackVerb.CanHitTarget(turret.CurrentTarget))
            {
                s += "\n" + "MA_RailNoLine".Translate();
            }
            return s;
        }

        /// <summary>A living target within range: if the verb still refuses it, something is in the way.</summary>
        private bool InReach(Building_Turret turret)
        {
            LocalTargetInfo target = turret.CurrentTarget;
            Verb verb = turret.AttackVerb;
            if (verb == null || !target.IsValid || (target.HasThing && (!target.Thing.Spawned || target.Thing.Map != parent.Map)))
            {
                return false;
            }
            float distance = target.Cell.DistanceTo(parent.Position);
            return distance >= verb.verbProps.minRange && distance <= verb.verbProps.range;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref stored, "mountedArmsRailStored", 0f);
            Scribe_Values.Look(ref railShots, "mountedArmsRailShots", 0);
            Scribe_Values.Look(ref lastSeenShot, "mountedArmsRailLastShot", -999999);
            Scribe_Values.Look(ref railsWorn, "mountedArmsRailsWorn", false);
        }
    }

    /// <summary>On a railgun projectile: how it goes through a line of targets (vanilla and CE projectile classes).</summary>
    public class RailPierceExtension : DefModExtension
    {
        /// <summary>Pawns the dart can hit, the first one included.</summary>
        public int maxTargets = 4;
        /// <summary>Vanilla: damage kept after each pawn.</summary>
        public float falloff = 0.75f;
        /// <summary>Vanilla: cells flown past the first hit.</summary>
        public float extraRange = 20f;
        /// <summary>CE: penetration lost per pawn = its sharp armor + this x body size (mm RHA).</summary>
        public float lossPerBodySize = 15f;
        /// <summary>CE: below this penetration (mm RHA) the dart stops.</summary>
        public float minPenetration = 25f;
        /// <summary>CE: share of the damage left in a small unarmored body when the dart comes out the other side.</summary>
        public float softDamage = 0.5f;
        /// <summary>CE: penetration lost in one pawn (mm RHA) from which it takes the full damage.</summary>
        public float fullDamageLoss = 75f;
    }

    /// <summary>Vanilla railgun dart: straight tracer and, with RailPierceExtension, a walk through the pawns behind the target.</summary>
    public class Bullet_Railgun : Bullet
    {
        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            // everything below is read before base.Impact, which destroys the projectile
            Map map = Map;
            Vector3 from = origin;
            Vector3 dir = destination - origin;
            dir.y = 0f;
            RailPierceExtension ext = def.GetModExtension<RailPierceExtension>();
            Pawn first = hitThing as Pawn;
            // the pawn's cell, not ExactPosition: on an intercept the projectile is already at the end of its step,
            // which can be far past the pawn when the shot is off screen
            Vector3 start = first != null ? first.Position.ToVector3Shifted() : ExactPosition;
            bool pierce = ext != null && first != null && !blockedByShield && map != null && dir.sqrMagnitude > 0.01f;
            float healthBefore = pierce ? first.health.summaryHealth.SummaryHealthPercent : 0f;
            int missingBefore = pierce ? MissingParts(first) : 0;
            float damage = DamageAmount;
            float penetration = ArmorPenetration;
            float angle = ExactRotation.eulerAngles.y;
            DamageDef damageDef = DamageDef;
            Thing shooter = launcher;
            ThingDef gun = equipmentDef;
            Thing intended = intendedTarget.Thing;

            base.Impact(hitThing, blockedByShield);

            Vector3 end = start;
            // nothing lost = deflected by armor or absorbed by a shield belt: the dart stops there. A destroyed solid
            // part (any mechanoid limb) does not lower the health percentage, so missing parts count too.
            if (pierce && (first.Dead || first.Destroyed || first.health.summaryHealth.SummaryHealthPercent < healthBefore
                || MissingParts(first) > missingBefore))
            {
                end = PassThrough(map, start, dir.normalized, ext, first, damage, penetration, angle, damageDef, shooter, gun, intended);
            }
            if (map != null)
            {
                FleckMaker.ConnectingLine(from.Yto0(), end.Yto0(), FleckDefOf.LineEMP, map, 0.4f);
            }
        }

        private static int MissingParts(Pawn p)
        {
            int n = 0;
            List<Hediff> hediffs = p.health.hediffSet.hediffs;
            for (int i = 0; i < hediffs.Count; i++)
            {
                if (hediffs[i] is Hediff_MissingPart)
                {
                    n++;
                }
            }
            return n;
        }

        private Vector3 PassThrough(Map map, Vector3 start, Vector3 dir, RailPierceExtension ext, Pawn first, float damage,
            float penetration, float angle, DamageDef damageDef, Thing shooter, ThingDef gun, Thing intended)
        {
            IntVec3 startCell = start.ToIntVec3();
            List<IntVec3> cells = GenSight.BresenhamCellsBetween(startCell, (start + dir * ext.extraRange).ToIntVec3());
            int hits = 1;
            Vector3 end = start;
            for (int i = 1; i < cells.Count; i++)
            {
                IntVec3 c = cells[i];
                if (!c.InBounds(map) || EntersHostileField(map, startCell, c, shooter))
                {
                    break;
                }
                end = c.ToVector3Shifted();
                Building b = c.GetEdifice(map);
                if (b != null && b.def.Fillage == FillCategory.Full && !(b is Building_Door door && door.Open))
                {
                    damage *= ext.falloff;
                    b.TakeDamage(new DamageInfo(damageDef, damage, penetration, angle, shooter, null, gun));
                    break;
                }
                Pawn p = c.GetFirstPawn(map);
                if (p == null || p == first || p.Dead || p.Downed)
                {
                    continue;
                }
                damage *= ext.falloff;
                BattleLogEntry_RangedImpact log = new BattleLogEntry_RangedImpact(shooter, p, intended, gun, def, null);
                Find.BattleLog.Add(log);
                DamageWorker.DamageResult result = p.TakeDamage(new DamageInfo(damageDef, damage, penetration, angle, shooter, null, gun,
                    DamageInfo.SourceCategory.ThingOrUnknown, intended));
                result.AssociateWithLog(log);
                hits++;
                if (hits >= ext.maxTargets || result.deflected || result.totalDamageDealt <= 0f)
                {
                    break;
                }
            }
            return end;
        }

        /// <summary>The normal flight checks shields; the cells walked past the first hit must do it here.</summary>
        private static bool EntersHostileField(Map map, IntVec3 from, IntVec3 c, Thing shooter)
        {
            List<Thing> list = map.listerThings.ThingsInGroup(ThingRequestGroup.ProjectileInterceptor);
            for (int i = 0; i < list.Count; i++)
            {
                CompProjectileInterceptor comp = list[i].TryGetComp<CompProjectileInterceptor>();
                if (comp != null && comp.Active && comp.Props.interceptGroundProjectiles
                    && c.InHorDistOf(list[i].Position, comp.Props.radius) && !from.InHorDistOf(list[i].Position, comp.Props.radius)
                    && (shooter == null || list[i].HostileTo(shooter)))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
