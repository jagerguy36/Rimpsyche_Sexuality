using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Maux36.RimPsyche.Sexuality
{
    [HarmonyPatchCategory("RPS_No_RPR")]
    [HarmonyPatch(typeof(InteractionWorker_MarriageProposal), nameof(InteractionWorker_MarriageProposal.RandomSelectionWeight))]
    public static class InteractionWorker_MarriageProposal_RandomSelectionWeight_Patch
    {
        public static void Postfix(ref float __result, Pawn initiator)
        {
            if (__result == 0f) return;
            var initPsyche = initiator.compPsyche();
            if (initPsyche?.Enabled != true) return;
            __result *= initPsyche.Evaluate(RimpsycheDatabase.CommitmentAskFactor);
        }
    }

    [HarmonyPatchCategory("RPS_No_RPR")]
    [HarmonyPatch(typeof(InteractionWorker_MarriageProposal), nameof(InteractionWorker_MarriageProposal.AcceptanceChance))]
    public static class InteractionWorker_MarriageProposal_AcceptanceChance_Patch
    {
        public static void Postfix(ref float __result, Pawn recipient)
        {
            if (__result == 0f) return;
            var reciPsyche = recipient.compPsyche();
            if (reciPsyche?.Enabled != true) return;
            __result = Mathf.Clamp01(__result * reciPsyche.Evaluate(RimpsycheDatabase.CommitmentAcceptFactor));
        }
    }
}
