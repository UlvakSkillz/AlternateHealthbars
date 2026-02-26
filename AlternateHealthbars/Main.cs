using HarmonyLib;
using Il2CppRUMBLE.Managers;
using Il2CppRUMBLE.Players;
using Il2CppTMPro;
using MelonLoader;
using RumbleModdingAPI.RMAPI;
using RumbleModUI;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace AlternateHealthbars
{
    //information containment for the mod
    public static class BuildInfo
    {
        public const string ModName = "AlternateHealthbars";
        public const string ModVersion = "1.1.0";
        public const string Author = "UlvakSkillz";
    }

    //entry class for the Mod is determined by " : MelonMod"
    public class Main : MelonMod
    {
        private const int VARIETYCOUNT = 6;
        public static Mod AlternateHealthbars = new Mod();
        private static bool enabled = true;
        private static bool changeSelf = true;
        private static bool changeOthers = true;
        private static int varietySelf = 0;
        private static int varietyOthers = 0;
        private static bool randomSelf = false;
        private static bool randomOthers = false;
        private List<ModSetting> settings = new List<ModSetting>();
        private static GameObject storedHealthbars = null;
        private static List<GameObject> healthbars = new List<GameObject>();
        private static System.Random random = new System.Random();
        private static string primaryColorChange = "";
        private static string secondaryColorChange = "";
        private static string thirdColorChange = "";
        //private static bool tf2Init = false;
        private static bool debug = false;

        private static void Log(string msg)
        {
            if (debug)
            {
                MelonLogger.Msg(msg);
            }
        }

        //runs when Melonloader Loads this mod
        public override void OnLateInitializeMelon()
        {
            //loads an asset into DDOL
            LoadAssets();
            //Setup Mod Info
            AlternateHealthbars.ModName = BuildInfo.ModName;
            AlternateHealthbars.ModVersion = BuildInfo.ModVersion;
            AlternateHealthbars.SetFolder(BuildInfo.ModName);
            //Setup Mod Settings
            settings.Add(AlternateHealthbars.AddToList("Enabled", true, 0, "Toggles Mod On/Off", new Tags { }));
            settings.Add(AlternateHealthbars.AddToList("Show on Own", true, 0, "Toggles Own Healthbar Customization", new Tags { }));
            settings.Add(AlternateHealthbars.AddToList("Show on Others", true, 0, "Toggles Others Healthbar Customization", new Tags { }));
            settings.Add(AlternateHealthbars.AddToList("Style of Own Healthbar", 0, $"Changes Your Own Healthbar Customization: {Environment.NewLine}0 : Classic{Environment.NewLine}1 : Minecraft{Environment.NewLine}2 : Zelda Quarters{Environment.NewLine}3 : Zelda Shrinking{Environment.NewLine}4 : Heart Bar{Environment.NewLine}5 : Skyrim", new Tags { })); //{Environment.NewLine}6 : Team Fortress 2
            settings.Add(AlternateHealthbars.AddToList("Style of Others Healthbar", 0, $"Changes Others Healthbar Customization: {Environment.NewLine}0 : Classic{Environment.NewLine}1 : Minecraft{Environment.NewLine}2 : Zelda Quarters{Environment.NewLine}3 : Zelda Shrinking{Environment.NewLine}4 : Heart Bar{Environment.NewLine}5 : Skyrim", new Tags { })); //{Environment.NewLine}6 : Team Fortress 2
            settings.Add(AlternateHealthbars.AddToList("Random Healthbar for Self", false, 0, "Randomizes the Customization of Your Own Healthbar", new Tags { }));
            settings.Add(AlternateHealthbars.AddToList("Random Healthbar for Others", false, 0, "Randomizes the Customization of Others Healthbar", new Tags { }));
            settings.Add(AlternateHealthbars.AddToList("Primary Color Change", "FFFFFF", $"Colorblind Accessability{Environment.NewLine}Changes Main Health Color{Environment.NewLine}Starts Colors at FFFFFF then Edit from there (Color won't be the same as you see on Google)", new Tags { }));
            settings.Add(AlternateHealthbars.AddToList("Secondary Color Change", "FFFFFF", $"Colorblind Accessability{Environment.NewLine}Changes Main Health Color (Red on Heartbar){Environment.NewLine}Starts Colors at FFFFFF then Edit from there (Color won't be the same as you see on Google)", new Tags { }));
            settings.Add(AlternateHealthbars.AddToList("Third Color Change", "FFFFFF", $"Colorblind Accessability{Environment.NewLine}Changes 3rd Health Color (Yellow on Heartbar){Environment.NewLine}Starts Colors at FFFFFF then Edit from there (Color won't be the same as you see on Google)", new Tags { }));
            //Grab Existing Settings from File
            AlternateHealthbars.GetFromFile();
            //Hooking(wrong word?) to actions so they run when the action is run
            UI.instance.UI_Initialized += UIInit;
            AlternateHealthbars.ModSaved += Save;
            //updates Variables with Grabbed Settings
            SaveInit();
            Log("ModUI Setup");
        }

        private void LoadAssets()
        {
            //Calls.LoadAssetFromStream<GameObject>(blah) will deload the object eventually (this is because the bundle is deloaded) so I instatiate the returned object right away
            storedHealthbars = GameObject.Instantiate(AssetBundles.LoadAssetFromStream<GameObject>(this, "AlternateHealthbars.healthbars", "Healthbars"));
            //set name and transform info for storing
            storedHealthbars.name = "AlternateHealthbars";
            storedHealthbars.transform.localPosition = Vector3.zero;
            storedHealthbars.transform.rotation = Quaternion.identity;
            storedHealthbars.transform.localScale = Vector3.one;
            //turn object off so it's unseen
            storedHealthbars.SetActive(false);
            //store object in DDOL (DontDestroyOnLoad)
            GameObject.DontDestroyOnLoad(storedHealthbars);
            Log("Assets Loaded");
        }

        private void UIInit()
        {
            //adds mod to ModUI
            UI.instance.AddMod(AlternateHealthbars);
            Log("Mod Added to ModUI");
        }

        private void SaveInit()
        {
            //update existing values
            enabled = (bool)settings[0].SavedValue;
            changeSelf = (bool)settings[1].SavedValue;
            changeOthers = (bool)settings[2].SavedValue;
            varietySelf = (int)settings[3].SavedValue;
            varietyOthers = (int)settings[4].SavedValue;
            randomSelf = (bool)settings[5].SavedValue;
            randomOthers = (bool)settings[6].SavedValue;
            primaryColorChange = (string)settings[7].SavedValue;
            secondaryColorChange = (string)settings[8].SavedValue;
            thirdColorChange = (string)settings[9].SavedValue;
            //check if values have acceptable inputs
            if (0 > varietySelf || varietySelf >= VARIETYCOUNT)
            {
                Log("varietySelf Clamped");
                int i = Math.Clamp(varietySelf, 0, VARIETYCOUNT - 1);
                varietySelf = i;
                settings[3].SavedValue = i;
                settings[3].Value = i;
            }
            if (0 > varietyOthers || varietyOthers >= VARIETYCOUNT)
            {
                Log("varietyOters Clamped");
                int i = Math.Clamp(varietyOthers, 0, VARIETYCOUNT - 1);
                varietyOthers = i;
                settings[4].SavedValue = i;
                settings[4].Value = i;
            }
            if (primaryColorChange.Length < 6)
            {
                Log("Primary Color too Short!");
                primaryColorChange = "FFFFFF";
                settings[7].SavedValue = "FFFFFF";
                settings[7].Value = "FFFFFF";
            }
            if (secondaryColorChange.Length < 6)
            {
                Log("Secondary Color too Short!");
                secondaryColorChange = "FFFFFF";
                settings[8].SavedValue = "FFFFFF";
                settings[8].Value = "FFFFFF";
            }
            if (thirdColorChange.Length < 6)
            {
                Log("Third Color too Short!");
                thirdColorChange = "FFFFFF";
                settings[9].SavedValue = "FFFFFF";
                settings[9].Value = "FFFFFF";
            }
            //Setup Colorblind Settings to go live in the stored healths
            SetupColorblindColors();
            Log("Initialized ModUI Stored Values");
        }

        private void Save()
        {
            Log("Saving");
            //store old values and update existing values
            bool oldEnabled = enabled;
            enabled = (bool)settings[0].SavedValue;
            bool oldChangeSelf = changeSelf;
            changeSelf = (bool)settings[1].SavedValue;
            bool oldChangeOthers = changeOthers;
            changeOthers = (bool)settings[2].SavedValue;
            int oldVarietySelf = varietySelf;
            varietySelf = (int)settings[3].SavedValue;
            int oldVarietyOthers = varietyOthers;
            varietyOthers = (int)settings[4].SavedValue;
            randomSelf = (bool)settings[5].SavedValue;
            randomOthers = (bool)settings[6].SavedValue;
            string oldPrimaryColorChange = primaryColorChange;
            primaryColorChange = (string)settings[7].SavedValue;
            string oldSecondaryColorChange = secondaryColorChange;
            secondaryColorChange = (string)settings[8].SavedValue;
            string oldThirdColorChange = thirdColorChange;
            thirdColorChange = (string)settings[9].SavedValue;
            //check if values have acceptable inputs
            if (0 > varietySelf || varietySelf >= VARIETYCOUNT)
            {
                Log("varietySelf Clamped");
                int i = Math.Clamp(varietySelf, 0, VARIETYCOUNT - 1);
                varietySelf = i;
                settings[3].SavedValue = i;
                settings[3].Value = i;
            }
            if (0 > varietyOthers || varietyOthers >= VARIETYCOUNT)
            {
                Log("varietyOters Clamped");
                int i = Math.Clamp(varietyOthers, 0, VARIETYCOUNT - 1);
                varietyOthers = i;
                settings[4].SavedValue = i;
                settings[4].Value = i;
            }
            if (primaryColorChange.Length < 6)
            {
                Log("Primary Color too Short!");
                primaryColorChange = "FFFFFF";
                settings[7].SavedValue = "FFFFFF";
                settings[7].Value = "FFFFFF";
            }
            if (secondaryColorChange.Length < 6)
            {
                Log("Secondary Color too Short!");
                secondaryColorChange = "FFFFFF";
                settings[8].SavedValue = "FFFFFF";
                settings[8].Value = "FFFFFF";
            }
            if (thirdColorChange.Length < 6)
            {
                Log("Third Color too Short!");
                thirdColorChange = "FFFFFF";
                settings[9].SavedValue = "FFFFFF";
                settings[9].Value = "FFFFFF";
            }
            //if Colorblind Settings Changed
            if ((oldPrimaryColorChange != primaryColorChange) || (oldSecondaryColorChange != secondaryColorChange) || (oldThirdColorChange != thirdColorChange))
            {
                Log("Colorblind Setting Changed");
                SetupColorblindColors();
            }
            //if enabled was changed
            if (enabled != oldEnabled)
            {
                Log("Toggled Enabled");
                if (enabled) { CreateHealthBars(); }
                else { RemoveHealthbars(); }
            }
            //if stylation changes were made
            if ((oldPrimaryColorChange != primaryColorChange) || (oldSecondaryColorChange != secondaryColorChange) || (oldThirdColorChange != thirdColorChange) || (changeSelf != oldChangeSelf) || (changeOthers != oldChangeOthers) || (varietySelf != oldVarietySelf) || (varietyOthers != oldVarietyOthers))
            {
                Log("Changed Customizations, Destroying and Recreating Healthbars");
                //destroy and recreate healthbars
                RemoveHealthbars();
                CreateHealthBars();
            }
        }

        #region Colorblind Accessibility
        private void SetupColorblindColors()
        {
            //recolors stored healthbars to be ready for use as correct colors
            Color primaryColor = hexToColor(primaryColorChange);
            Color secondaryColor = hexToColor(secondaryColorChange);
            Color thirdColor = hexToColor(thirdColorChange);
            Recolor_BG_20PRI(storedHealthbars.transform.GetChild(0).gameObject, primaryColor, secondaryColor);              //Classic
            Recolor_BG_20PRI_BG(storedHealthbars.transform.GetChild(1).gameObject, primaryColor, secondaryColor);           //Minecraft
            Recolor_BG_20PRI(storedHealthbars.transform.GetChild(2).gameObject, primaryColor, secondaryColor);              //Zelda Quarters
            Recolor_BG_20PRI(storedHealthbars.transform.GetChild(3).gameObject, primaryColor, secondaryColor);              //Zelda Shrinking
            Recolor_Heartbar(storedHealthbars.transform.GetChild(4).gameObject, primaryColor, secondaryColor, thirdColor);  //Heartbar
            Recolor_BG_PRI(storedHealthbars.transform.GetChild(5).gameObject, primaryColor, secondaryColor);                //Skyrim
        }

        private void Recolor_Heartbar(GameObject healthbar, Color primaryColor, Color secondaryColor, Color thirdColor)
        {
            for (int i = 1; i <= 7; i++)
            {
                healthbar.transform.GetChild(i).GetComponent<RawImage>().color = secondaryColor;
            }
            for (int i = 8; i <= 14; i++)
            {
                healthbar.transform.GetChild(i).GetComponent<RawImage>().color = thirdColor;
            }
            for (int i = 15; i <= 20; i++)
            {
                healthbar.transform.GetChild(i).GetComponent<RawImage>().color = primaryColor;
            }
            healthbar.transform.GetChild(22).GetComponent<RawImage>().color = secondaryColor;
        }

        private void Recolor_BG_PRI(GameObject healthbar, Color primaryColor, Color secondaryColor)
        {
            healthbar.transform.GetChild(0).GetComponent<RawImage>().color = secondaryColor;
            healthbar.transform.GetChild(1).GetComponent<RawImage>().color = primaryColor;
        }

        private void Recolor_BG_20PRI(GameObject healthbar, Color primaryColor, Color secondaryColor)
        {
            healthbar.transform.GetChild(0).GetComponent<RawImage>().color = secondaryColor;
            for (int i = 1; i < 21; i++)
            {
                healthbar.transform.GetChild(i).GetComponent<RawImage>().color = primaryColor;
            }
        }

        private void Recolor_BG_20PRI_BG(GameObject healthbar, Color primaryColor, Color secondaryColor)
        {
            Recolor_BG_20PRI(healthbar, primaryColor, secondaryColor);
            RecolorAllChildren(healthbar.transform.GetChild(21).gameObject, secondaryColor);
        }

        private void RecolorAllChildren(GameObject parent, Color color)
        {
            for(int i = 0; i < parent.transform.childCount; i++)
            {
                parent.transform.GetChild(i).GetComponent<RawImage>().color = color;
            }
        }

        public static Color hexToColor(string hex)
        {
            try
            {
                hex = hex.Replace("0x", "");//in case the string is formatted 0xFFFFFF
                hex = hex.Replace("#", "");//in case the string is formatted #FFFFFF
                byte a = 255;//assume fully visible
                byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
                byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
                byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
                return new Color32(r, g, b, a);
            }
            catch
            {
                //return full color (for normal image shown) if there's a conversion issue
                return Color.white;
            }
        }
        #endregion

        [HarmonyPatch(typeof(PlayerController), "Initialize", new Type[] { typeof(Player) })]
        public static class playerspawn
        {
            //runs right after PlayerController.Initialize() runs, aka player spawned
            private static void Postfix(ref PlayerController __instance, ref Player player)
            {
                //if mod is on
                if ((enabled) && ((Calls.Scene.GetSceneName() != "Park") || ((Calls.Scene.GetSceneName() == "Park") && (__instance.controllerType == ControllerType.Local))))
                {
                    MelonCoroutines.Start(PlayerSpawned(__instance));
                }
                /*if (!tf2Init)
                {
                    //loads tf2 text because assetbundles and TextMeshProUGUI dont mix
                    MelonCoroutines.Start(LoadTF2Text(__instance));
                }
                else
                {
                    //if mod is on
                    if (enabled)
                    {
                        MelonCoroutines.Start(PlayerSpawned(__instance));
                    }
                }*/
            }
        }

        private static IEnumerator PlayerSpawned(PlayerController playerController)
        {
            GameObject newHealthbar = null;
            try
            {
                //if local player
                if (playerController.controllerType == ControllerType.Local)
                {
                    if (!changeSelf) { yield break; }
                    //Create new Healthbar from stored one
                    newHealthbar = GameObject.Instantiate(storedHealthbars);
                    //rescales each healthbar as needed because scaling differences
                    newHealthbar.transform.GetChild(2).localScale = new Vector3(1, 1.5f, 1);
                    newHealthbar.transform.GetChild(3).localScale = new Vector3(1, 1.5f, 1);
                    newHealthbar.transform.GetChild(4).localScale = new Vector3(1, 1.1f, 1);
                    //newHealthbar.transform.GetChild(6).GetChild(1).localPosition = new Vector3(0, -0.1f, -3.7999f);
                    newHealthbar.transform.parent = playerController.transform.FindChild("UI/LocalUI/Local UI Bar");
                    newHealthbar.transform.localScale = new Vector3(0.0075f, 0.001f, 0.01f);
                    newHealthbar.transform.localPosition = new Vector3(-0.98f, 0, 0);
                    newHealthbar.transform.localRotation = Quaternion.Euler(60, 270, 0);
                }
                else //if remote player
                {
                    if (!changeOthers) { yield break; }
                    //Create new Healthbar from stored one
                    newHealthbar = GameObject.Instantiate(storedHealthbars);
                    //rescales each healthbar as needed because scaling differences
                    newHealthbar.transform.localScale = new Vector3(0.02f, 0.35f, 1f);
                    newHealthbar.transform.GetChild(0).localScale = new Vector3(1, 0.5f, 1);  //classic
                    newHealthbar.transform.GetChild(1).localScale = new Vector3(1, 0.5f, 1);  //minecraft
                    newHealthbar.transform.GetChild(2).localScale = new Vector3(1, 0.75f, 1);  //zelda quarters
                    newHealthbar.transform.GetChild(3).localScale = new Vector3(1, 0.75f, 1); //zelda shrinking
                    newHealthbar.transform.GetChild(4).localScale = new Vector3(1, 0.5f, 1);   //heartbar
                    newHealthbar.transform.GetChild(5).localScale = new Vector3(10, 2.5f, 1);  //skyrim
                    //newHealthbar.transform.GetChild(6).localScale = new Vector3(10, 5f, 1);  //tf2
                    newHealthbar.transform.parent = playerController.transform.FindChild("UI/RemoteUI/Remote UI Bar");
                    newHealthbar.transform.localScale = new Vector3(0.015f, 0.3f, 0);
                    newHealthbar.transform.localPosition = Vector3.zero;
                    newHealthbar.transform.localRotation = Quaternion.identity;
                }
            }
            catch (Exception e){ MelonLogger.Error(e); /*If this spot is reached, the Player wasn't Fully Loaded Maybe*/ }
            //if a new healthbar exists
            if (newHealthbar != null)
            {
                //turn on and add to active healthbar lists
                newHealthbar.SetActive(true);
                healthbars.Add(newHealthbar);
                //turns on the correct varient and starts health watcher
                TurnOnCorrectHealthbar(newHealthbar, playerController);
            }
            yield break;
        }

        private static void TurnOnCorrectHealthbar(GameObject healthbar, PlayerController playerController)
        {
            //grabs chosen variety
            int variety = playerController.controllerType == ControllerType.Local ? varietySelf : varietyOthers;
            //randomizes variety if chosen
            if ((playerController.controllerType == ControllerType.Local && randomSelf) || (playerController.controllerType == ControllerType.Remote && randomOthers))
            {
                variety = random.Next(VARIETYCOUNT);
            }
            GameObject chosenVariety = healthbar.transform.GetChild(variety).gameObject;
            //turns on variety and off every other one (in case something is weird)
            for (int i = 0; i < healthbar.transform.childCount; i++)
            {
                if (i == variety)
                {
                    healthbar.transform.GetChild(variety).gameObject.SetActive(true);
                    //turns off the existing healthbar via renderer disable
                    playerController.transform.FindChild("UI/" + (playerController.controllerType == ControllerType.Local ? "LocalUI/Local UI Bar" : "RemoteUI/Remote UI Bar")).GetComponent<MeshRenderer>().enabled = false;
                }
                healthbar.transform.GetChild(i).gameObject.SetActive(false);
            }
            //turn on chosen variety
            chosenVariety.SetActive(true);
            //starts health watcher
            MelonCoroutines.Start(WatchHealthWhileActive(chosenVariety, playerController));
        }

        private static IEnumerator WatchHealthWhileActive(GameObject objectToWatch, PlayerController playerController)
        {
            //starts -1 to instant run
            int storedHealth = -1;
            //keeps track of existing damage coroutine if Minecraft Varient
            object FlashHealthCoroutine = null;
            //continue while GameObject exists and turned on
            while ((objectToWatch != null) && (objectToWatch.activeSelf))
            {
                //grab player's health
                int health = playerController.AssignedPlayer.Data.HealthPoints;
                //if past/current health changed
                if (storedHealth != health)
                {
                    //turn on/ohh each Health Part as needed
                    FixHealth(objectToWatch, health);
                    //if Minecraft Varient
                    if (objectToWatch.name == "Minecraft")
                    {
                        //If Damage Coroutine is Running
                        if (FlashHealthCoroutine != null)
                        {
                            //Stop Coroutine and Turn Off Damage Object
                            MelonCoroutines.Stop(FlashHealthCoroutine);
                            FlashHealthCoroutine = null;
                            objectToWatch.transform.GetChild(21).gameObject.SetActive(false);
                        }
                        //if Health Loss, start Damage Coroutine
                        if (health < storedHealth)
                        {
                            FlashHealthCoroutine = MelonCoroutines.Start(FlashHealth(objectToWatch, storedHealth, health));
                        }
                    }
                    //update stored health
                    storedHealth = health;
                }
                yield return new WaitForFixedUpdate();
            }
            yield break;
        }

        private static void FixHealth(GameObject healthbar, int health)
        {
            //Skyrim works with 1 object scaling it dependent on health amount
            if (healthbar.name == "Skyrim")
            {
                healthbar.transform.GetChild(1).localScale = new Vector3(0.005f * ((float)health), 0.025f, 0.1f);
            }
            else if (healthbar.name == "TeamFortress2") //Team Fortress 2 works with a Text Number
            {
                healthbar.transform.GetChild(1).GetComponent<TextMeshPro>().text = (health * 10).ToString();
            }
            else //otherwise:
            {
                //turn off health objects higher than current health
                for (int i = 20; i > health; i--)
                {
                    healthbar.transform.GetChild(i).gameObject.SetActive(false);
                }
                //turn on health objects at or lower than current health
                for (int i = health; i > 0; i--)
                {
                    healthbar.transform.GetChild(i).gameObject.SetActive(true);
                }
            }
        }

        public static IEnumerator FlashHealth(GameObject healthVarientObject, int storedHealth, int health)
        {
            Transform damageFlash = healthVarientObject.transform.GetChild(21);
            //turn on damage outline in case it got turned off
            damageFlash.GetChild(0).gameObject.SetActive(true);
            //turn off damage objects less than or equal to current health
            for (int i = 0; i <= health; i++)
            {
                damageFlash.GetChild(i).gameObject.SetActive(false);
            }
            //turn on damage objects between current health and past health
            for (int i = health + 1; i <= storedHealth; i++)
            {
                damageFlash.GetChild(i).gameObject.SetActive(true);
            }
            //turn off damagte objects above past health
            for (int i = storedHealth + 1; i <= 20; i++)
            {
                damageFlash.GetChild(i).gameObject.SetActive(false);
            }
            //turn on/off to flash. try/catch in case scene changes/player leaves
            try { damageFlash.gameObject.SetActive(true); }
            catch { yield break; }
            yield return new WaitForSeconds(0.15f);
            try { damageFlash.gameObject.SetActive(false); }
            catch { yield break; }
            yield return new WaitForSeconds(0.15f);
            try { damageFlash.gameObject.SetActive(true); }
            catch { yield break; }
            yield return new WaitForSeconds(0.15f);
            try { damageFlash.gameObject.SetActive(false); }
            catch { yield break; }
            yield return new WaitForSeconds(0.15f);
            try { damageFlash.gameObject.SetActive(true); }
            catch { yield break; }
            yield return new WaitForSeconds(0.15f);
            try { damageFlash.gameObject.SetActive(false); }
            catch { yield break; }
            //totals 0.75 Seconds
            yield break;
        }

        private static void CreateHealthBars()
        {
            //Creates Custom Healthbars for each player
            for (int i = 0; i < PlayerManager.instance.AllPlayers.Count; i++)
            {
                MelonCoroutines.Start(PlayerSpawned(PlayerManager.instance.AllPlayers[i].Controller));
            }
        }

        private static void RemoveHealthbars()
        {
            //loop while existing healthbars list has contents
            while (healthbars.Count > 0)
            {
                //if Healthbar GameObject exists, destroy it
                if (healthbars[0] != null)
                {
                    GameObject.Destroy(healthbars[0]);
                    Log("Destroyed a Healthbar");
                }
                //remove destroyed/null object from list
                healthbars.RemoveAt(0);
                Log("Removed Destroyed or Null Healthbar from List");
            }
            //turn on original healthbars
            foreach (Player player in PlayerManager.instance.AllPlayers)
            {
                player.Controller.transform.FindChild("UI/" + (player.Controller.controllerType == ControllerType.Local ? "LocalUI/Local UI Bar" : "RemoteUI/Remote UI Bar")).GetComponent<MeshRenderer>().enabled = true;
            }
            Log("Turned On All Players Original Healthbars");
        }
    }
}
