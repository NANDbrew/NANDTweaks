using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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
                    Refs.charController.height = Mathf.Max(colHeight, Refs.charController.stepOffset + 0.1f);
                }
                else
                {
                    Refs.charController.height = 1.1f;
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
