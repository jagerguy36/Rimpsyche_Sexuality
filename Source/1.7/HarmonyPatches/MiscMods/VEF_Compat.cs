using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Verse;

namespace Maux36.RimPsyche.Sexuality
{
    public class VEF_Compat
    {
        [HarmonyPatch]
        public static class VEF_ApplyGeneEffects_Patch
        {
            public static bool Prepare()
            {
                if (Rimpsyche_Utility.IsModActive("OskarPotocki.VanillaFactionsExpanded.Core"))
                {
                    return true;
                }
                return false;
            }
            static MethodBase TargetMethod()
            {
                var type = AccessTools.TypeByName("VEF.Genes.GeneUtils");
                return AccessTools.Method(type, "ApplyGeneEffects");
            }

            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var genderField = AccessTools.Field(typeof(Pawn), nameof(Pawn.gender));
                var methodForceGender = AccessTools.Method(typeof(VEF_ApplyGeneEffects_Patch), nameof(ForceGender));
                bool patched = false;
                foreach (var code in instructions)
                {
                    if (code.StoresField(genderField))
                    {
                        yield return new CodeInstruction(OpCodes.Call, methodForceGender);
                        patched = true;
                        continue;
                    }
                    yield return code;
                }
                if (!patched)
                    Log.Error("[Rimpsyche - Sexuality] Rimpsyche failed to patch VEF.Genes.GeneUtils.ApplyGeneEffects (pattern not found)");
            }
            private static void ForceGender(Pawn pawn, Gender futureGender)
            {
                if (pawn.gender == futureGender)
                    return;
                pawn.gender = futureGender;
                var compPsyche = pawn.compPsyche();
                if (compPsyche == null)
                    return;
                if (!PawnGenerator.IsBeingGenerated(pawn))
                {
                    compPsyche.Sexuality.Notify_Sexchange();
                }
                else if (compPsyche.Sexuality.MKinsey >= 0f)
                {
                    //Pawn gender was reversed during generation. Reverse Direction of the Sexual Orientation
                    //Children have no sexuality yet (mKinsey -1); theirs is generated with the new gender when they come of age
                    compPsyche.Sexuality.SetmKinsey(1f - compPsyche.Sexuality.MKinsey);
                }
            }
        }
    }
}
