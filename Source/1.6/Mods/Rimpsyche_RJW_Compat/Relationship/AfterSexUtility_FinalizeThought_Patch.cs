using HarmonyLib;
using RimWorld;
using rjw;
using Verse;

namespace Maux36.RimPsyche.Sexuality.Rimpsyche_RJW_Compat
{
    [HarmonyPatchCategory("RPS_No_RPR")]
    [HarmonyPatch(typeof(AfterSexUtility), nameof(AfterSexUtility.FinalizeThought))]
    public static class AfterSexUtility_FinalizeThought_Patch
    {
        public static void Postfix(ThoughtDef thoughtgain, Pawn pawn, Pawn partner, SexProps props)
        {
            //Consensual, non core lovin for humanlikes. Called once per pawn.
            if (thoughtgain != ThoughtDefOf.GotSomeLovin) return;
            if (props.isWhoring) return; //A paying client gets the thought too
            var pawnPsyche = pawn.compPsyche();
            if (pawnPsyche == null) return;
            if (pawnPsyche.Enabled) pawnPsyche.Sexuality.IncrementRelationshipWith(partner, 0.01f);
        }
    }
}