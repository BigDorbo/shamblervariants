using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using RimWorld;
using UnityEngine;
using Verse;

namespace ShamblerVariants
{
    [StaticConstructorOnStartup]
    public static class SVVariantKit
    {
        public static readonly HashSet<HediffDef> Hediffs = new HashSet<HediffDef>();
        public static readonly HashSet<AbilityDef> Abilities = new HashSet<AbilityDef>();

        private static readonly MutantDef[] marked;
        private static readonly MutantDef[] alphaDefs;
        private static readonly float[] alphaValues;
        private static readonly MutantDef[] tintDefs;
        private static readonly Color[] tintValues;
        private static readonly HediffDef[] primed;
        private static readonly Assembly Ours = typeof(SVVariantKit).Assembly;

        static SVVariantKit()
        {
            List<MutantDef> mutants = DefDatabase<MutantDef>.AllDefsListForReading;
            List<MutantDef> ours = new List<MutantDef>();
            List<MutantDef> faded = new List<MutantDef>();
            List<float> fades = new List<float>();
            List<MutantDef> tinted = new List<MutantDef>();
            List<Color> tints = new List<Color>();
            for (int i = 0; i < mutants.Count; i++)
            {
                MutantDef def = mutants[i];
                if (def.HasModExtension<SVShamblerMutant>())
                {
                    ours.Add(def);
                    if (def.skinColorOverride != null)
                    {
                        tinted.Add(def);
                        tints.Add(MutantUtility.GetShamblerColor(def.skinColorOverride.Value));
                    }
                }
                SVMutantSkin skin = def.GetModExtension<SVMutantSkin>();
                if (skin != null && skin.alpha < 1f)
                {
                    faded.Add(def);
                    fades.Add(skin.alpha);
                }
            }
            marked = ours.ToArray();
            alphaDefs = faded.ToArray();
            alphaValues = fades.ToArray();
            tintDefs = tinted.ToArray();
            tintValues = tints.ToArray();
            List<HediffDef> hediffs = DefDatabase<HediffDef>.AllDefsListForReading;
            List<HediffDef> fuses = new List<HediffDef>();
            for (int i = 0; i < hediffs.Count; i++)
            {
                HediffDef def = hediffs[i];
                if (IsOurs(def.hediffClass) || AnyOurs(def.comps, delegate(HediffCompProperties c) { return c.compClass; }))
                {
                    Hediffs.Add(def);
                }
                if (def.HasComp(typeof(HediffComp_SVPrimed)))
                {
                    fuses.Add(def);
                }
            }
            primed = fuses.ToArray();
            List<AbilityDef> abilities = DefDatabase<AbilityDef>.AllDefsListForReading;
            for (int i = 0; i < abilities.Count; i++)
            {
                AbilityDef def = abilities[i];
                if (IsOurs(def.abilityClass) || AnyOurs(def.comps, delegate(AbilityCompProperties c) { return c.compClass; }))
                {
                    Abilities.Add(def);
                }
            }
            List<PawnKindDef> kinds = DefDatabase<PawnKindDef>.AllDefsListForReading;
            for (int i = 0; i < kinds.Count; i++)
            {
                PawnKindDef kind = kinds[i];
                if (!Marks(kind.mutant) || kind.abilities == null)
                {
                    continue;
                }
                List<AbilityDef> whitelist = kind.mutant.abilityWhitelist;
                for (int j = 0; j < kind.abilities.Count; j++)
                {
                    if (!whitelist.Contains(kind.abilities[j]))
                    {
                        whitelist.Add(kind.abilities[j]);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int IndexOf(Def[] defs, Def def)
        {
            for (int i = 0; i < defs.Length; i++)
            {
                if (defs[i] == def)
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Marks(MutantDef def)
        {
            return def != null && def.modExtensions != null && IndexOf(marked, def) >= 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static MutantDef OurDef(Pawn p)
        {
            Pawn_MutantTracker mutant = p.mutant;
            if (mutant == null)
            {
                return null;
            }
            MutantDef def = mutant.Def;
            return Marks(def) ? def : null;
        }

        public static bool VariantOrRising(Pawn p)
        {
            Pawn_MutantTracker mutant = p.mutant;
            return mutant != null && (Marks(mutant.Def) || (!mutant.HasTurned && Marks(p.kindDef.mutant)));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Primes(HediffDef def)
        {
            return IndexOf(primed, def) >= 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryGetAlpha(MutantDef def, out float alpha)
        {
            int i = IndexOf(alphaDefs, def);
            alpha = i >= 0 ? alphaValues[i] : 1f;
            return i >= 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryGetTint(MutantDef def, out Color tint)
        {
            int i = IndexOf(tintDefs, def);
            tint = i >= 0 ? tintValues[i] : default(Color);
            return i >= 0;
        }

        private static bool IsOurs(Type type)
        {
            return type != null && type.Assembly == Ours;
        }

        private static bool AnyOurs<T>(List<T> comps, Func<T, Type> compClass)
        {
            if (comps == null)
            {
                return false;
            }
            for (int i = 0; i < comps.Count; i++)
            {
                if (IsOurs(compClass(comps[i])))
                {
                    return true;
                }
            }
            return false;
        }

        public static void Strip(Pawn pawn)
        {
            List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
            for (int i = hediffs.Count - 1; i >= 0; i--)
            {
                if (Hediffs.Contains(hediffs[i].def))
                {
                    pawn.health.RemoveHediff(hediffs[i]);
                }
            }
            if (pawn.abilities == null)
            {
                return;
            }
            List<Ability> abilities = pawn.abilities.abilities;
            for (int i = abilities.Count - 1; i >= 0; i--)
            {
                if (Abilities.Contains(abilities[i].def))
                {
                    pawn.abilities.RemoveAbility(abilities[i].def);
                }
            }
        }
    }
}
