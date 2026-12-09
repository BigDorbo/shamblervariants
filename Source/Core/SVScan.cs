using System.Runtime.CompilerServices;
using RimWorld;
using Verse;
using Verse.AI;

namespace ShamblerVariants
{
    public static class SVScan
    {
        public static bool ValidVariantTarget(Pawn other)
        {
            return other != null && !other.RaceProps.Animal;
        }

        public static bool Victim(Pawn v)
        {
            return v != null && v.Spawned && !v.IsMutant;
        }

        public static bool HostileNear(Pawn p, float radius)
        {
            return NearestHostile(p, radius) != null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Within(IntVec3 a, IntVec3 b, float limitSquared, out float distSquared)
        {
            distSquared = (a - b).LengthHorizontalSquared;
            return distSquared < limitSquared;
        }

        public static Pawn NearestHostile(Pawn p, float radius, HediffDef skip = null)
        {
            Map map = p.Map;
            if (map == null || p.Faction == null)
            {
                return null;
            }
            IntVec3 at = p.Position;
            Pawn best = null;
            float bestDist = radius * radius;
            float d;
            foreach (IAttackTarget target in map.attackTargetsCache.TargetsHostileToFaction(p.Faction))
            {
                Pawn other = target.Thing as Pawn;
                if (other != null && other != p && Within(other.Position, at, bestDist, out d)
                    && !other.Downed && ValidVariantTarget(other) && other.HostileTo(p)
                    && (skip == null || !other.health.hediffSet.HasHediff(skip, false)))
                {
                    bestDist = d;
                    best = other;
                }
            }
            return best;
        }
    }
}
