using HarmonyLib;
using UnityEngine;
using static RadRefinements.Configs;

namespace RadRefinements
{
    internal class PlayerNeedsPatches
    {
        [HarmonyPatch(typeof(PlayerNeeds), "Start")]
        internal class MovementNeedsPatches
        {
            private static float runningWaterCost;
            private static float swimmingWaterCost;
            private static float swimmingFoodCost;

            public static void Postfix(PlayerNeeds __instance)
            {
                runningWaterCost = __instance.runningWaterCost;
                swimmingWaterCost = __instance.swimmingWaterCost;
                swimmingFoodCost = __instance.swimmingFoodCost;

                __instance.runningWaterCost = runningWaterCost * (1f - runningNeedsMult.Value);
                __instance.swimmingWaterCost = swimmingWaterCost * (1f - fastSwimmingNeedsMult.Value);
                __instance.swimmingFoodCost = swimmingFoodCost * (1f - fastSwimmingNeedsMult.Value);
            }

            internal static void UpdateMovementNeeds(object sender, System.EventArgs e)
            {
                PlayerNeeds.instance.runningWaterCost = runningWaterCost * (1f - runningNeedsMult.Value);
                PlayerNeeds.instance.swimmingWaterCost = swimmingWaterCost * (1f - fastSwimmingNeedsMult.Value);
                PlayerNeeds.instance.swimmingFoodCost = swimmingFoodCost * (1f - fastSwimmingNeedsMult.Value);
            }
        }

        [HarmonyPatch(typeof(BilgePump))]
        internal class BilgePumpNeedsPatches
        {
            private static float bilgePumpWaterCost;
            private static float bilgePumpFoodCost;

            [HarmonyPostfix]
            [HarmonyPatch("Awake")]
            public static void Awake(BilgePump __instance)
            {
                bilgePumpWaterCost = __instance.waterCost;
                bilgePumpFoodCost = __instance.foodCost;

                __instance.waterCost = bilgePumpWaterCost * (1f - bilgePumpNeedsMult.Value);
                __instance.foodCost = bilgePumpFoodCost * (1f - bilgePumpNeedsMult.Value);
            }

            [HarmonyPostfix]
            [HarmonyPatch("OnActivate")]
            public static void OnActivate(BilgePump __instance)
            {
                __instance.waterCost = bilgePumpWaterCost * (1f - bilgePumpNeedsMult.Value);
                __instance.foodCost = bilgePumpFoodCost * (1f - bilgePumpNeedsMult.Value);
            }
        }

        [HarmonyPatch(typeof(ShipItemOar))]
        private class OarNeedsPatches
        {
            private static float addAmount = 0f;

            [HarmonyPrefix]
            [HarmonyPatch("ExtraLateUpdate")]
            public static void ReduceNeedsPrefix(bool ___isRowing)
            {
                if (___isRowing)
                {
                    addAmount = Time.deltaTime * rowingNeedsMult.Value;
                }
            }

            [HarmonyPostfix]
            [HarmonyPatch("ExtraLateUpdate")]
            public static void ReduceNeedsPostfix()
            {
                if (addAmount > 0f)
                {
                    PlayerNeeds.water += addAmount * 0.4f;
                    PlayerNeeds.food += addAmount * 0.6f;
                    addAmount = 0f;
                }
            }
        }
    }
}
