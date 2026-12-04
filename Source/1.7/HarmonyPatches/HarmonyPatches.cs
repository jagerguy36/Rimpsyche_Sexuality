using HarmonyLib;
using System.Reflection;
using Verse;

namespace Maux36.RimPsyche.Sexuality
{
    [StaticConstructorOnStartup]
    public static class HarmonyPatches
    {
        static HarmonyPatches()
        {
            var harmony = new Harmony("rimworld.mod.Maux.RimPsyche.Sexuality");
            harmony.PatchAllUncategorized(Assembly.GetExecutingAssembly());

            //Relationship's own patches do these (plus their own work) when that module is loaded.
            if (!Rimpsyche.RelationshipModuleLoaded)
                harmony.PatchCategory(Assembly.GetExecutingAssembly(), "RPS_No_RPR");

            if (RimpsycheSexualitySettings.usePreferenceSystem)
                harmony.PatchCategory(Assembly.GetExecutingAssembly(), "RPS_Preference");
        }
    }
}
