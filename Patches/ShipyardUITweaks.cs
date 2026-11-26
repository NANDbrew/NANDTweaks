using System.Linq;
using System.Security.Cryptography;
using HarmonyLib;
using UnityEngine;

namespace NANDTweaks
{
    [HarmonyPatch(typeof(ShipyardUI))]
    internal class ShipyardUITweaks
    {
        internal static Material offMat;
        internal static Material onMat;
        private const float fourByThree = 1.3333333333333333333333333333333f;
        //private const float sixteenByNine = 1.7777777777777777777777777777778f;
        private const float ratio = 0.44444444444444444444444444444448f; // difference between 16:9 and 4:3
        internal static int currentCategory = -1;

        private static Transform infoPanel;
        private static Transform[] elements;
        private static ShipyardButton[] categoryButtons;
        private static Vector3[] startPositions;
        private static readonly Vector3[] newPositions = 
        {
            new Vector3(3.5f, 0.0f, 0f), // sails menu
            new Vector3(4.35f, -2.17f, 1.6f), // parts menu
            new Vector3(-3.5f, 0.4f, 0f), // "select mast" tip
            new Vector3(8.5f, 5.45f, 9.48f), // sail type menu
            new Vector3(2.6f, -1.07f, -0.31f), // add new sail
            new Vector3(12.16f, 1.184f, 10.36f), // masts button
            new Vector3(14.64f, 1.18f, 9.8f), // 'other' button
            new Vector3(13.41f, 1.16f, 10.08f), // stays button
            new Vector3(10.9034f, 1.24f, 10.65f), // sails button
            new Vector3(-4.8f, -0.3f, -0.18f), // current order panel
            new Vector3(15.03f, 4.45f, 10.73f), //clean hull button
            new Vector3(15.0f, 3.39f, 10.69f), // repair button
            new Vector3(-15f, 10.8f, 10.15f), // exit button
            new Vector3(-15.8164f, -6.323f, 10.0311f), // money icon M
            new Vector3(-15.8164f, -6.323f, 10.0311f), // money icon A
            new Vector3(-15.8164f, -6.323f, 10.0311f), // money icon E
            new Vector3(-16.4264f, -6.42f, 8.6521f), // money light
            new Vector3(16.02f, 1.24f, 9.75f), // paint button
            new Vector3(4.36f, -2.32f, 1.6f), // paint panel
        };
        
        public static void UpdatePositions()
        {
            if (newPositions == null || startPositions == null || elements == null || newPositions.Length < elements.Length || startPositions.Length < elements.Length)
            {
                Plugin.logSource.LogError("Array issue!");
                return;
            }

            if (Plugin.wideShipyardUI.Value)
            {
                infoPanel.localScale = new Vector3(1f, 1.2f, 1.2f);
            }
            else
            {
                infoPanel.localScale = new Vector3(1f, 1.1f, 1.2f);

            }
            float w = Screen.width;
            float aspect = w / Screen.height;
            float newX;
            for (int i = 0; i < elements.Length; i++)
            {
                if (elements[i] == null) { Plugin.logSource.LogError("!!!"); break; }
                if (Plugin.wideShipyardUI.Value)
                {
                    newX = newPositions[i].x - startPositions[i].x;
                    newX *= (aspect - fourByThree) / ratio;

                    if (i > 9 && i < 12)
                    {
                        newX -= elements[9].localPosition.x - startPositions[9].x;
                    }

                    elements[i].localPosition = new Vector3(newX + startPositions[i].x, newPositions[i].y, newPositions[i].z);
                }
                else
                {
                    elements[i].localPosition = startPositions[i];
                }
            }

        }

        [HarmonyPatch("Awake")]
        [HarmonyPostfix]
        public static void AwakePatch(ShipyardUI __instance, GameObject ___paintMenu, GameObject ___partsMastsMenu, GameObject ___partsOtherMenu, GameObject ___sailMenu, GameObject ___newPartsMenu, TextMesh ___hullCleaningButtonText, TextMesh ___repairButtonText)
        {
            var firstChild = __instance.transform.GetChild(0);
            //var currentOrderPanel = firstChild.transform.Find("panel Current Order");
            infoPanel = firstChild.transform.Find("shipyard ui text box ship info").Find("bg");

            elements = new Transform[]
            {
                ___sailMenu.transform,
                ___newPartsMenu.transform,
                ___sailMenu.transform.Find("panel masts"),
                ___sailMenu.transform.Find("panel SelectSailType"),
                ___sailMenu.transform.Find("panel Add New Sail"),
                firstChild.transform.Find("mode button Parts Masts"),
                firstChild.transform.Find("mode button Parts Other"),
                firstChild.transform.Find("mode button Parts Stays"),
                firstChild.transform.Find("mode button Sails"),
                firstChild.transform.Find("panel Current Order"),
                ___hullCleaningButtonText.transform.parent,
                ___repairButtonText.transform.parent,
                firstChild.transform.Find("shipyard ui button exit"),
                firstChild.transform.Find("money icon M"),
                firstChild.transform.Find("money icon A"),
                firstChild.transform.Find("money icon E"),
                firstChild.transform.Find("money light"),
                firstChild.transform.Find("mode button Parts Paint"),
                ___paintMenu.transform,
            };

            categoryButtons = new ShipyardButton[]
            {
                firstChild.transform.Find("mode button Sails").GetComponent<ShipyardButton>(),
                firstChild.transform.Find("mode button Parts Masts").GetComponent<ShipyardButton>(),
                firstChild.transform.Find("mode button Parts Other").GetComponent<ShipyardButton>(),
                firstChild.transform.Find("mode button Parts Stays").GetComponent<ShipyardButton>(),
                firstChild.transform.Find("mode button Parts Paint").GetComponent<ShipyardButton>(),
            };

            if (elements.Contains(null) || categoryButtons.Contains(null))
            {
                Plugin.logSource.LogError("nandtweaks.shipyard: missing ui element");
                return;
            }

            startPositions = new Vector3[elements.Length];
            for (int i = 0; i < elements.Length; i++)
            {
                startPositions[i] = elements[i].localPosition;

            }

            onMat = categoryButtons.FirstOrDefault().GetComponent<Renderer>().material;
            offMat = __instance.darkParchmentMaterial;

        }

        [HarmonyPatch("ShowUI")]
        [HarmonyPostfix]
        public static void ShowUIPatch(ShipyardUI __instance)
        {
            if (elements == null || categoryButtons == null|| elements.Contains(null) || categoryButtons.Contains(null))
            {
                Plugin.logSource.LogError("shipyard missing ui element");
                return;
            }

/*            if (categoryButtons.Length == 4)
            {
                if (__instance.transform.GetChild(0).transform.Find("mode button Parts Extra") is Transform extraButton)
                {
                    categoryButtons = categoryButtons.AddToArray(extraButton.GetComponent<ShipyardButton>());
                    elements = elements.AddToArray(extraButton);
                    startPositions = startPositions.AddToArray(extraButton.localPosition);
                }
            }*/

            UpdatePositions();
            RefreshCategoryButtons();
        }

        [HarmonyPatch("ChangeMenuCategory")]
        [HarmonyPostfix]
        public static void RefreshButtonsPatch(int newCategory)
        {
            currentCategory = newCategory;
            RefreshCategoryButtons();
        }
        internal static void RefreshCategoryButtons()
        {
            if (elements == null || categoryButtons == null) return;
            for (int i = 0; i < categoryButtons.Length; i++)
            {
                if (categoryButtons[i] == null) continue;

                Renderer renderer = categoryButtons[i].GetComponent<Renderer>();
                if (currentCategory + 1 == i) renderer.material = onMat;
                else renderer.material = offMat;
            }

        }
    }
}
