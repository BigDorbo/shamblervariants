using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ShamblerVariants
{
    [HarmonyPatch(typeof(MutantUtility), "ResurrectAsShambler")]
    public static class MutantUtility_ResurrectAsShambler_Patch
    {
        public struct Rise
        {
            public PawnKindDef kind;
            public Pawn_MutantTracker tracker;
        }

        public static void Prefix(Pawn pawn, out Rise __state)
        {
            __state = default(Rise);
            PawnKindDef kind = pawn.kindDef;
            if (SVVariantKit.Marks(kind.mutant))
            {
                __state.kind = kind;
                __state.tracker = new Pawn_MutantTracker(pawn, kind.mutant, RotStage.Fresh);
            }
        }

        public static void Postfix(Pawn pawn, Rise __state)
        {
            PawnKindDef kind = __state.kind;
            Pawn_MutantTracker risen = pawn.mutant;
            if (kind == null || risen == null || risen.Def == kind.mutant)
            {
                return;
            }
            Pawn_MutantTracker ours = __state.tracker;
            ours.rotStage = risen.rotStage;
            pawn.mutant = ours;
            pawn.ChangeKind(kind);
            List<StartingHediff> starting = kind.startingHediffs;
            if (starting != null)
            {
                for (int i = 0; i < starting.Count; i++)
                {
                    HediffDef def = starting[i].def;
                    if (!pawn.health.hediffSet.HasHediff(def, false))
                    {
                        pawn.health.AddHediff(def, null, null, null);
                    }
                }
            }
            List<AbilityDef> abilities = kind.abilities;
            if (abilities != null && pawn.abilities != null)
            {
                for (int i = 0; i < abilities.Count; i++)
                {
                    pawn.abilities.GainAbility(abilities[i]);
                }
            }
        }
    }
}
