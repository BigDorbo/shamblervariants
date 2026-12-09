using HarmonyLib;
using RimWorld;
using Verse;

namespace ShamblerVariants
{
    [HarmonyPatch(typeof(InvisibilityUtility), "GetAlpha")]
    public static class InvisibilityUtility_GetAlpha_Patch
    {
        public static void Postfix(Pawn pawn, ref float __result)
        {
            Pawn_MutantTracker mutant = pawn.mutant;
            float alpha;
            if (__result >= 1f && mutant != null && SVVariantKit.TryGetAlpha(mutant.Def, out alpha))
            {
                __result = alpha;
            }
        }
    }
}
