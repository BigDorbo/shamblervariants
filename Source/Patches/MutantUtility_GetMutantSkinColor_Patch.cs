using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ShamblerVariants
{
    [HarmonyPatch(typeof(MutantUtility), "GetMutantSkinColor")]
    public static class MutantUtility_GetMutantSkinColor_Patch
    {
        public static void Postfix(Pawn pawn, ref Color __result)
        {
            MutantDef def = SVVariantKit.OurDef(pawn);
            Color tint;
            if (def != null && pawn.mutant.HasTurned && SVVariantKit.TryGetTint(def, out tint))
            {
                __result = tint;
            }
        }
    }
}
