using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NANDTweaks.Patches
{
    [HarmonyPatch(typeof(PlayerCrouching))]
    internal class PlayerCrouchingPatch
    {
        const float colHeight = 0.5f;
        const float camHeight = 0.5f;

        [HarmonyPatch("Update")]
        [HarmonyPostfix]
        public static void Patch2(bool ___crouching, float ___initialHeight)
        {
            if (GameState.playing)
            {
                if (___crouching && Plugin.crouchPatch.Value)
                {
                    Refs.charController.height = colHeight;
                }
                else
                {
                    Refs.charController.height = ___initialHeight;
                }
            }
        }

        [HarmonyPatch("GetCurrentHeadHeight")]
        [HarmonyPostfix]
        public static void Patch1(float ___currentHeadHeight, ref float __result)
        {
            if (!Plugin.crouchPatch.Value) return;
            if (___currentHeadHeight < camHeight)
            {
                __result = camHeight;
            }
        }
        
    }
}
