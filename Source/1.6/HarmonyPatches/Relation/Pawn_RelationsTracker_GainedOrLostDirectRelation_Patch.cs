using HarmonyLib;
using RimWorld;
using Verse;

namespace Maux36.RimPsyche.Sexuality
{
    //Relationship has the same patch.
    [HarmonyPatchCategory("RPS_No_RPR")]
    [HarmonyPatch(typeof(Pawn_RelationsTracker), "GainedOrLostDirectRelation")]
    public static class Pawn_RelationsTracker_GainedOrLostDirectRelation_Patch
    {
        public static void Postfix(Pawn ___pawn)
        {
            ___pawn.compPsyche()?.DirtyLoversCache();
        }
    }
}
