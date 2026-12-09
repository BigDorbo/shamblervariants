using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ShamblerVariants
{
    [HarmonyPatch(typeof(Hediff_Shambler), "PostMake")]
    [HarmonyAfter("com.alphagenes")]
    [HarmonyPriority(Priority.Low)]
    public static class Hediff_Shambler_PostMake_Patch
    {
        private static readonly Type foreignGene = GenTypes.GetTypeInAnyAssembly("VEF.Genes.Gene_Shambler", null);

        public static bool Prepare()
        {
            return foreignGene != null;
        }

        public static void Postfix(Hediff_Shambler __instance)
        {
            Pawn pawn = __instance.pawn;
            Pawn_GeneTracker tracker = pawn.genes;
            if (tracker == null || !SVVariantKit.VariantOrRising(pawn))
            {
                return;
            }
            List<Gene> genes = tracker.GenesListForReading;
            List<Gene> strip = null;
            for (int i = 0; i < genes.Count; i++)
            {
                if (genes[i].def.geneClass == foreignGene)
                {
                    if (strip == null)
                    {
                        strip = new List<Gene>();
                    }
                    strip.Add(genes[i]);
                }
            }
            if (strip == null)
            {
                return;
            }
            for (int i = 0; i < strip.Count; i++)
            {
                tracker.RemoveGene(strip[i]);
            }
        }
    }
}
