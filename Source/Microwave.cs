using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace MountedArms
{
    /// <summary>
    /// High-power microwave emitter: an EMP pulse over a cone, no projectile. The turret stays a vanilla
    /// Building_TurretGun even with Combat Extended (CE's turret class reads the gun's projectile and would throw).
    /// </summary>
    public class VerbProperties_MicrowaveCone : VerbProperties
    {
        /// <summary>Full cone angle in degrees.</summary>
        public float coneAngle = 50f;
        /// <summary>EMP amount next to the emitter.</summary>
        public float empDamage = 40f;
        /// <summary>Share of empDamage left at maximum range.</summary>
        public float edgeFactor = 0.5f;
    }

    public class Verb_MicrowaveCone : Verb
    {
        private const float ShieldBreakAmount = 500f;

        private static FleckDef blastFleck;

        private VerbProperties_MicrowaveCone Props => (VerbProperties_MicrowaveCone)verbProps;

        public override bool Available()
        {
            if (!base.Available())
            {
                return false;
            }
            CompPulseEnergy energy = caster.TryGetComp<CompPulseEnergy>();
            return energy == null || energy.HasCharge;
        }

        protected override bool TryCastShot()
        {
            Map map = caster.Map;
            if (!TryFindShootLineFromTo(caster.Position, currentTarget, out ShootLine line))
            {
                return false;
            }
            CompPulseEnergy energy = caster.TryGetComp<CompPulseEnergy>();
            if (energy != null && !energy.TryConsume())
            {
                return false;
            }
            Vector3 center = caster.TrueCenter().Yto0();
            Vector3 aim = currentTarget.CenterVector3.Yto0() - center;
            float range = verbProps.range;
            float half = Props.coneAngle / 2f;
            IntVec3 source = line.Source;
            HashSet<Thing> found = new HashSet<Thing>();
            FleckDef fleck = blastFleck ?? (blastFleck = DefDatabase<FleckDef>.GetNamedSilentFail("BlastEMP"));
            foreach (IntVec3 c in GenRadial.RadialCellsAround(caster.Position, range, false))
            {
                if (!c.InBounds(map) || Vector3.Angle(aim, c.ToVector3Shifted().Yto0() - center) > half)
                {
                    continue;
                }
                List<Thing> things = c.GetThingList(map);
                for (int i = 0; i < things.Count; i++)
                {
                    if (things[i] != caster && things[i].HostileTo(caster) && EmpAmount(things[i], 1f) > 0f)
                    {
                        found.Add(things[i]);
                    }
                }
                if (fleck != null && Rand.Chance(0.3f) && GenSight.LineOfSight(source, c, map, true))
                {
                    FleckMaker.Static(c, map, fleck);
                }
            }
            foreach (Thing t in new List<Thing>(found))
            {
                // full walls and closed doors block the beam; same rule the verb aims with, so a pawn leaning out of
                // a corner that the turret can target is also hit
                if (t.Destroyed || !t.Spawned || (t != currentTarget.Thing && !TryFindShootLineFromTo(caster.Position, t, out _)))
                {
                    continue;
                }
                float dist = (t.TrueCenter().Yto0() - center).magnitude;
                float amount = EmpAmount(t, Props.empDamage * Mathf.Lerp(1f, Props.edgeFactor, dist / range));
                FleckMaker.ThrowMicroSparks(t.DrawPos, map);
                t.TakeDamage(new DamageInfo(DamageDefOf.EMP, amount, 0f, (t.TrueCenter() - center).AngleFlat(), caster, null, caster.def));
            }
            FleckMaker.ThrowLightningGlow(center + aim.normalized * 0.6f, map, 1.5f);
            FleckMaker.ConnectingLine(center, center + aim.normalized.RotatedBy(-half) * range, FleckDefOf.LineEMP, map, 1.5f);
            FleckMaker.ConnectingLine(center, center + aim.normalized.RotatedBy(half) * range, FleckDefOf.LineEMP, map, 1.5f);
            return true;
        }

        /// <summary>EMP a thing takes from a pulse of the given strength; 0 = not affected.</summary>
        private static float EmpAmount(Thing t, float amount)
        {
            if (t is Pawn p)
            {
                if (p.Dead || p.Downed || IsDormant(p))
                {
                    return 0f;
                }
                if (!p.RaceProps.IsFlesh || HasElectronicBody(p))
                {
                    return amount;
                }
                // people are unharmed, but a personal shield still collapses. Vanilla breaks it with any EMP; CE takes
                // energy in proportion to the amount, so the amount is far above any shield. The active shield absorbs
                // the whole hit in both, nothing reaches the wearer.
                return HasActiveShield(p) ? ShieldBreakAmount : 0f;
            }
            if (t is Building && !IsDormant(t) && (t.TryGetComp<CompStunnable>() != null || t.TryGetComp<CompProjectileInterceptor>() != null))
            {
                return amount;
            }
            return 0f;
        }

        /// <summary>Targets the turret picks by itself (CE turns off the game's "EMP only aims at machines" filter).</summary>
        public static bool WorthAiming(Thing t)
        {
            if (t is Pawn p)
            {
                return !p.RaceProps.IsFlesh || HasElectronicBody(p);
            }
            return EmpAmount(t, 1f) > 0f;   // not insect hives and other targets without electronics
        }

        private static bool IsDormant(Thing t)
        {
            CompCanBeDormant comp = t.TryGetComp<CompCanBeDormant>();
            return comp != null && !comp.Awake;
        }

        private static bool HasActiveShield(Pawn p)
        {
            if (p.apparel == null)
            {
                return false;
            }
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++)
            {
                CompShield shield = worn[i].GetComp<CompShield>();
                if (shield != null && shield.ShieldState == ShieldState.Active)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool vreaLooked;
        private static GeneDef vreaGene;

        /// <summary>Vanilla Races Expanded - Android, when present: androids count as flesh for the game.</summary>
        private static bool HasElectronicBody(Pawn p)
        {
            if (!vreaLooked)
            {
                vreaLooked = true;
                vreaGene = DefDatabase<GeneDef>.GetNamedSilentFail("VREA_EMPVulnerability");
            }
            return vreaGene != null && p.genes != null && p.genes.HasActiveGene(vreaGene);
        }
    }

    public class CompProperties_PulseEnergy : CompProperties
    {
        /// <summary>Wd drawn from the batteries for each pulse.</summary>
        public float energyPerPulse = 25f;

        public CompProperties_PulseEnergy()
        {
            compClass = typeof(CompPulseEnergy);
        }
    }

    public class CompPulseEnergy : ThingComp
    {
        public CompProperties_PulseEnergy Props => (CompProperties_PulseEnergy)props;

        private PowerNet Net => parent.GetComp<CompPowerTrader>()?.PowerNet;

        public bool HasCharge => NetBatteries.Usable(Net) >= Props.energyPerPulse;

        public bool TryConsume()
        {
            if (!HasCharge)
            {
                return false;
            }
            NetBatteries.Draw(Net, Props.energyPerPulse);
            return true;
        }

        public override string CompInspectStringExtra()
        {
            string s = "MA_PulseEnergy".Translate(Props.energyPerPulse.ToString("F0"));
            if (parent.Spawned && !HasCharge)
            {
                s += " (" + "MA_RailNoBattery".Translate() + ")";
            }
            return s;
        }
    }

    /// <summary>PlaceWorker_ShowTurretRadius only knows Verb_Shoot/Verb_Spray guns and throws on any other verb.</summary>
    public class PlaceWorker_ShowGunRange : PlaceWorker
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            List<VerbProperties> verbs = (checkingDef as ThingDef)?.building?.turretGunDef?.Verbs;
            if (!verbs.NullOrEmpty())
            {
                GenDraw.DrawRadiusRing(loc, verbs[0].range);
            }
            return true;
        }
    }
}
