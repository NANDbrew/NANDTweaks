using HarmonyLib;
using NANDTweaks.Scripts;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace NANDTweaks.Patches
{
    internal class PortOfficePatches
    {
        internal static readonly GameObject refTrigger = new GameObject { name = "interior trigger", layer = 2 };
        static bool initialized = false;

        [HarmonyPatch(typeof(PortDude), "Awake")]
        private static class PortDudePatch
        {
            [HarmonyPostfix]
            public static void AddInteriorEffectsTrigger(PortDude __instance, Port ___port)
            {

                int portIndex = ___port.portIndex;

                if (AssetTools.bundle2)
                {
                    var prefab = AssetTools.bundle2.LoadAsset<GameObject>("triggers " + portIndex + ".prefab");
                    if (prefab != null)
                    {
                        UnityEngine.Object.Instantiate(prefab, ___port.transform, false).transform.parent = ___port.transform.parent;
                        Debug.Log("NANDtweaks: loaded triggers for port " + portIndex);
                        return;
                    }
                    else { Debug.LogWarning("nandtweaks: no triggers in asset bundle for port " + portIndex); }
                }
                // skip 5 and 24 because they're outdoors
                if (portIndex < PortOfficeTriggers.colSizes.Length && portIndex != 5 && portIndex != 24)
                {
                    if (!initialized)
                    {
                        var trigger = refTrigger.AddComponent<InteriorEffectsTrigger>();
                        trigger.doors = new GPButtonTrapdoor[0];
                        trigger.semiIndoor = true;
                        refTrigger.AddComponent<BoxCollider>().isTrigger = true;
                        initialized = true;
                    }

                    if (PortOfficeTriggers.colSizes[portIndex] == Vector3.zero)
                    {
                        return;
                    }
                    GameObject interiorTrigger = UnityEngine.Object.Instantiate(refTrigger, __instance.transform.position, PortOfficeTriggers.triggerRotations[portIndex], __instance.transform.parent);
                    interiorTrigger.name = "port interior trigger " + portIndex;

                    interiorTrigger.transform.localPosition = PortOfficeTriggers.triggerLocs[portIndex];
                    interiorTrigger.GetComponent<BoxCollider>().size = PortOfficeTriggers.colSizes[portIndex];
                }
            }
        }

    }
}
