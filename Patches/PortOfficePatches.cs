using HarmonyLib;
using NANDTweaks.Scripts;
using UnityEngine;
using System.Collections.Generic;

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
                // exclude outdoor offices
                if (portIndex != 5 && portIndex != 24)
                {
                    AddInteriorTrigger(__instance.transform, portIndex);
                }
            }
        }

        public static GameObject AddInteriorTrigger(Transform parent, int index)
        {
            if (!initialized)
            {
                var trigger = refTrigger.AddComponent<InteriorEffectsTrigger>();
                trigger.doors = new GPButtonTrapdoor[0];
                trigger.semiIndoor = true;
                refTrigger.AddComponent<BoxCollider>().isTrigger = true;
                initialized = true;
            }
            if (PortOfficeTriggers.colSizes[index] == Vector3.zero)
            {
                return null;
            }
            GameObject interiorTrigger = UnityEngine.Object.Instantiate(refTrigger, parent.position, PortOfficeTriggers.triggerRotations[index], parent.parent);
            interiorTrigger.name = "port interior trigger " + index;

            interiorTrigger.transform.localPosition = PortOfficeTriggers.triggerLocs[index];
            interiorTrigger.GetComponent<BoxCollider>().size = PortOfficeTriggers.colSizes[index];
            return interiorTrigger;
        }
    }
}
