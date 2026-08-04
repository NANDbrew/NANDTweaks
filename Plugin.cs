using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using NANDTweaks.Scripts;
using System.Reflection;
using UnityEngine;

namespace NANDTweaks
{
    [BepInPlugin(PLUGIN_ID, PLUGIN_NAME, PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PLUGIN_ID = "com.nandbrew.nandtweaks";
        public const string PLUGIN_NAME = "NANDTweaks";
        public const string PLUGIN_VERSION = "1.7.5";

        internal static ManualLogSource logSource;
        public static Plugin instance;
        internal static StartMenu startMenu;

        //- settings -
        internal static ConfigEntry<bool> offMapMissionPatch;
        internal static ConfigEntry<bool> drunkenSleep;
        internal static ConfigEntry<bool> elixirText;
        internal static ConfigEntry<bool> compatMode;
        internal static ConfigEntry<bool> saveLoadThumbs;
        internal static ConfigEntry<DecalType> cargoDecal;
        internal static ConfigEntry<Color> decalColor;
        internal static ConfigEntry<bool> alternateMiles;
        internal static ConfigEntry<bool> wideShipyardUI;
        internal static ConfigEntry<bool> boxLabels;
        internal static ConfigEntry<bool> shipyardInfo;
        internal static ConfigEntry<int> milesPerDegree;
        internal static ConfigEntry<bool> wheelCenter;
        internal static ConfigEntry<bool> noOutlines;
        //internal static ConfigEntry<bool> ladderPatch;
        //internal static ConfigEntry<float> embarkDist;
        //internal static ConfigEntry<float> embarkHeight;
        internal static ConfigEntry<bool> skipDisclaimer;
        internal static ConfigEntry<bool> saveLoadState;
        internal static ConfigEntry<bool> hideLoading;
        internal static ConfigEntry<bool> toggleDoors;
        internal static ConfigEntry<bool> mooringColor;
        internal static ConfigEntry<bool> camPatches;
        internal static ConfigEntry<bool> albacoreArea;
        internal static ConfigEntry<bool> bailingTweaks;
        internal static ConfigEntry<WaterText> waterText;
        internal static ConfigEntry<KeyboardShortcut> rotateItemKey;
        internal static ConfigEntry<KeyboardShortcut> pushItemKey;
        internal static ConfigEntry<bool> crouchPatch;
        //internal static ConfigEntry<bool> anchorThrow;

        private void Awake()
        {
            logSource = Logger;
            instance = this;

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PLUGIN_ID);

            drunkenSleep = Config.Bind("--------- Sleep ---------", "Drunken Sleep", true, new ConfigDescription("Alcohol affects you while sleeping. (Taken from Raha's QoL mod)"));
            compatMode = Config.Bind("---- Save Thumbnails ----", "Thumbnail Compatibility mode", false, new ConfigDescription("Enable if save slot thumbnails don't save properly", null, new ConfigurationManagerAttributes { IsAdvanced = true }));
            saveLoadThumbs = Config.Bind("---- Save Thumbnails ----", "Save and load thumbnails", true, new ConfigDescription("Enable/disable save slot thumbnails entirely (requires a restart to take effect)"));
            
            cargoDecal = Config.Bind("------ Cargo Decal ------", "Mission goods decal", DecalType.CompanyLogo, new ConfigDescription("Add a decal to mission goods to make them easier to identify", null, new ConfigurationManagerAttributes { Order = 1}));
            decalColor = Config.Bind("------ Cargo Decal ------", "Decal color", new Color(0.12f, 0.10f, 0.10f));

            elixirText = Config.Bind("--------- Info ----------", "Elixir Text", true, new ConfigDescription("Show text labels on Energy Elixir and Snake Oil"));
            boxLabels = Config.Bind("--------- Info ----------", "Box labels", true, new ConfigDescription("Add pictograms to tobacco and candle boxes\nREQUIRES A RELOAD TO TAKE EFFECT"));
            milesPerDegree = Config.Bind("--------- Info ----------", "Miles per degree", 90, new ConfigDescription("Changes the chiplog's new alternate mode and the mission ui\n60 is irl nautical mile equivalent, 90 matches old mission miles", new AcceptableValueList<int>(new int[2] { 60, 90 })));
            alternateMiles = Config.Bind("--------- Info ----------", "Alternate miles", false, new ConfigDescription("Allow alternate chiplog mode (alt + right-click)\nand change mission ui miles to match"));

            offMapMissionPatch = Config.Bind("----- Miscellaneous -----", "Off-Map mission display", true, new ConfigDescription("Show map and red circle for missions FROM off-map origins TO on-map destinations", null, new ConfigurationManagerAttributes { IsAdvanced = false }));
            wheelCenter = Config.Bind("----- Miscellaneous -----", "Wheel centering", false, new ConfigDescription("Press 'Q' (or whatever you have that control bound to) while using the helm to center it"));
            noOutlines = Config.Bind("----- Miscellaneous -----", "No outlines", false, new ConfigDescription("Removes outlines on all interactable stuff, except for new mission goods"));
            skipDisclaimer = Config.Bind("----- Miscellaneous -----", "Skip disclaimer", true, new ConfigDescription("Skip the Early Access disclaimer"));
            hideLoading = Config.Bind("----- Miscellaneous -----", "Hide loading", false, new ConfigDescription("Keep the screen black until the physics engine has settled", null, new ConfigurationManagerAttributes { IsAdvanced = true }));
            mooringColor = Config.Bind("----- Miscellaneous -----", "Recovery moorings color", false, new ConfigDescription("Paint dock moorings red at recovery locations\nREQUIRES A RELOAD TO TAKE EFFECT"));
            camPatches = Config.Bind("----- Miscellaneous -----", "Camera tweaks", true, new ConfigDescription("Allow vertical camera movement in shipyard, adjust external boat camera to improve visibility of large ships"));
            albacoreArea = Config.Bind("----- Miscellaneous -----", "Albacore Area", true, new ConfigDescription("Add a region SouthEast of Albacore Town where Gold Albacore can be caught wild"));
            crouchPatch = Config.Bind("----- Miscellaneous -----", "Crouch patch", false, new ConfigDescription("Change the player's hitbox when crouching"));
            //anchorThrow = Config.Bind("----- Miscellaneous -----", "AnchorThrow", true, new ConfigDescription("Makes anchors throwable"));

            bailingTweaks = Config.Bind("---- Water & Bailing ----", "Bailing Tweaks", true, new ConfigDescription("Adjust the minimum water level at which the bailing bucket works.\nAdjust the displayed water level in vanilla boats to be easier to interpret\nREQUIRES A RELOAD TO TAKE EFFECT"));
            waterText = Config.Bind("---- Water & Bailing ----", "Water Text", WaterText.None, new ConfigDescription("Show numeric water level when bailing"));

            rotateItemKey = Config.Bind("--------- Item ----------", "Rotate held item", new KeyboardShortcut(KeyCode.E), new ConfigDescription("Hold this key and scroll to rotate held items around the third axis"));
            pushItemKey = Config.Bind("--------- Item ----------", "Push/pull held item", new KeyboardShortcut(KeyCode.Z), new ConfigDescription("Hold this key and scroll to move held items closer or farther"));

            saveLoadState = Config.Bind("------- Ship State -------", "Save and load ship state", true, new ConfigDescription("Saves the ship's speed, which sails are furled, and whether the steering is locked"));
            toggleDoors = Config.Bind("------- Ship State -------", "Include doors", true, new ConfigDescription("", null, new ConfigurationManagerAttributes { IsAdvanced = true }));

            wideShipyardUI = Config.Bind("------- Shipyard --------", "Wide UI", true, new ConfigDescription("Adjust shipyard UI to better fit wide and ultrawide screens"));
            shipyardInfo = Config.Bind("------- Shipyard --------", "Shipyard Info", true, new ConfigDescription("Show sail and part weight in shipyard ui"));

            //ladderPatch = Config.Bind("-------- Embark ---------", "Ladder improvements", true, new ConfigDescription("Use ladders from nearby boats (also move non instantly)"));
            //embarkDist = Config.Bind("-------- Embark ---------", "Embark distance", 0.1f, new ConfigDescription("How far into boat after ladder (only applies if \"Ladder improvements\" is enabled", new AcceptableValueRange<float>(0.1f, 2f), new ConfigurationManagerAttributes { IsAdvanced = true }));
            //embarkHeight = Config.Bind("-------- Embark ---------", "Embark height", 1.25f, new ConfigDescription("How far up after ladder (only applies if \"Ladder improvements\" is enabled", new AcceptableValueRange<float>(0.25f, 2f), new ConfigurationManagerAttributes { IsAdvanced = true }));

            decalColor.SettingChanged += (sender, args) => MatLoader.UpdateColor();
            wideShipyardUI.SettingChanged += (sender, args) => ShipyardUITweaks.UpdatePositions();
            shipyardInfo.SettingChanged += (sender, args) => ShipyardUI.instance.UpdateDescriptionText();
            AssetTools.LoadAssetBundles();
            MatLoader.Start();
        }

        [HarmonyPatch(typeof(StartMenu), "Awake")]
        private static class GameStartPatch
        {
            [HarmonyPostfix]
            public static void Postfix(StartMenu __instance)
            {
                startMenu = __instance;
            }
        }
    }
    public enum DecalType
    {
        None,
        CompanyLogo,
        Origin
    }
    public enum WaterText
    {
        None,
        Units,
        Percent
    }
}
