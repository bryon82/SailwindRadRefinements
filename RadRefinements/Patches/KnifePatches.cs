using HarmonyLib;
using static RadRefinements.Configs;

namespace RadRefinements
{
    internal class KnifePatches
    {
        [HarmonyPatch(typeof(ShipItemKnife))]
        private class ShipItemKnifePatches
        {
            [HarmonyPostfix]
            [HarmonyPatch("OnLoad")]
            public static void OnLoadPatch(ShipItemKnife __instance)
            {
                if (removeItemHints.Value && __instance.sold)
                    __instance.description = "";
            }
        }
    }
}
