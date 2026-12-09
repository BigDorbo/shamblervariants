using System.Runtime.CompilerServices;
using Verse;

namespace ShamblerVariants
{
    public abstract class HediffComp_SV<T> : HediffComp where T : HediffCompProperties
    {
        public T Props
        {
            get { return (T)props; }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected static bool Ours(Pawn p)
        {
            return p.Spawned && SVVariantKit.OurDef(p) != null;
        }
    }
}
