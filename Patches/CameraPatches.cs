using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace NANDTweaks.Patches
{
    [HarmonyPatch(typeof(BoatCamera), "Update")]
    internal class ShipyardCameraPatch
    {
        static float maxY = 20f;
        static float minY = -5f;
        public static void Postfix(BoatCamera __instance, ref Vector3 ___currentPosOffset)
        {
            if (!Plugin.camPatches.Value) return;
            if (!GameState.currentShipyard) return;
            if (Input.GetMouseButton(1))
            {
                ___currentPosOffset += __instance.transform.up * Input.GetAxis("Mouse Y") * 2;
            }

            if (___currentPosOffset.y > maxY)
            {
                ___currentPosOffset = new Vector3(___currentPosOffset.x, maxY, ___currentPosOffset.z);
            }

            if (___currentPosOffset.y < minY)
            {
                ___currentPosOffset = new Vector3(___currentPosOffset.x, minY, ___currentPosOffset.z);
            }
        }
    }

    [HarmonyPatch(typeof(BoatCamera))]
    internal class CameraPatch
    {
        static Dictionary<Transform, float> camLimits = new Dictionary<Transform, float>();

        static float maxHeight = 15f;
        static float minHeight = 5f;
        static float currentLimit;
        const float minZoom = -8f;

        [HarmonyPatch("SwitchOn")]
        public static void Postfix()
        {
            if (!Plugin.camPatches.Value) return;
            if (GameState.currentShipyard) return;

            if (GameState.currentBoat && !camLimits.ContainsKey(GameState.currentBoat))
            {
                // approximate boat's size from capsule collider
                float size = 30f;
                foreach (var col in GameState.currentBoat.GetComponentsInChildren<BoatEmbarkCollider>())
                {
                    if (col.CompareTag("EmbarkColPlayer"))
                    {
                        var bounds = col.GetComponent<Collider>().bounds;
                        size = Mathf.Max(new float[] { bounds.size.x, bounds.size.y, bounds.size.z });
                        break;
                    }
                }
                camLimits[GameState.currentBoat] = Mathf.InverseLerp(15, 100, size);
            }
        }
    
        [HarmonyPatch("UpdateZoom")]
        public static bool Prefix(ref float ___camHeight, ref float ___zoomLevel, ref float ___zoomSpeed)
        {
            if (!Plugin.camPatches.Value) return true;
            if (GameState.currentShipyard) return true;
            if (!GameState.currentBoat) return true;
            //float boatMass = (float)Traverse.Create(GameState.currentBoat.parent.GetComponent<BoatMass>()).Field("selfMass").GetValue();
            if (camLimits.TryGetValue(GameState.currentBoat, out currentLimit))
            {
                minHeight = Mathf.Lerp(3f, 10, currentLimit);
                maxHeight = Mathf.Lerp(6f, 20f, currentLimit);
                // stretch range out to zoom limits (-30 is max out for small boats, -100 for large)
                currentLimit = Mathf.Lerp(-30, -100, currentLimit);
                ___zoomSpeed = GameInput.GetKey(InputName.Run) ? 20f : 10f;
                ___zoomLevel = Mathf.Clamp(___zoomLevel + GameInput.GetScrollAxis() * ___zoomSpeed, currentLimit, minZoom);

                float zoom = Mathf.InverseLerp(minZoom, currentLimit, ___zoomLevel);
                ___camHeight = Mathf.Lerp(minHeight, maxHeight, zoom);

                return false;
            }
            return true;
        }
    }
}
