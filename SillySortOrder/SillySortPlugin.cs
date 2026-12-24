using BepInEx;
using BepInEx.Configuration;
using RoR2;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using System.Security;
using System.Security.Permissions;
using BepInEx.Logging;
using Survariants;
using System.Runtime.CompilerServices;
using UnityEngine.EventSystems;

[module: UnverifiableCode]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]

namespace SillyMod {
    [BepInDependency("pseudopulse.Survariants", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin("com.TheTimeSweeper.SurvivorSortOrder", "SurvivorSortOrder", "1.1.3")]
    public class SillySortPlugin : BaseUnityPlugin {            //there's really no reason to call this one silly. just branding at this point

        public static Dictionary<string, float> ClassicSurivorSortings = new Dictionary<string, float>();
        public static Dictionary<string, float> VanillaSurivorSortings = new Dictionary<string, float>();

        public static List<SurvivorDef> HackMakeSureOff = new List<SurvivorDef>();
        //public static List<string> forceOutWhitelist;

        public static ManualLogSource Log;

        public const float AFTER_VANILLA_INDEX = 30f;
        public const float NEMESES_INDEX = 31f;
        public const float AFTER_END_INDEX = 40f;

        private bool _didVariants;

        void Awake() {

            Log = Logger;

            ConFiguration.DoConfig(this);

            SetSurvivorSortings();

            On.RoR2.SurvivorCatalog.SetSurvivorDefs += SurvivorCatalog_SetSurvivorDefs;

            On.RoR2.CharacterSelectBarController.Awake += CharacterSelectBarController_Awake;
        }

        /*
 [Before Sort]
 CommandoBody sort position: 1
 HuntressBody sort position: 2
 Bandit2Body sort position: 3
 ToolbotBody sort position: 4
            HANDOverclockedBody sort position: 100
 EngiBody sort position: 5
            EnforcerBody sort position: 5.1
            NemesisEnforcerBody sort position: 5.101
 MageBody sort position: 6
 MercBody sort position: 7
            SniperClassicBody sort position: 5.5
 RobPaladinBody sort position: 7.001
 TreebotBody sort position: 8
 LoaderBody sort position: 9
            MinerBody sort position: 17
 CrocoBody sort position: 10
 CaptainBody sort position: 11
 HereticBody sort position: 13
 RailgunnerBody sort position: 14
 VoidSurvivorBody sort position: 15
 SeekerBody sort position: 16
 FalseSonBody sort position: 17
 ChefBody sort position: 18
            GnomeChefBody sort position: 99
 DroneTechBody sort position: 20
 DrifterBody sort position: 21
 HenryBody sort position: 100 
        */

        private void SetSurvivorSortings() {

            VanillaSurivorSortings = new Dictionary<string, float>();

            VanillaSurivorSortings["CommandoBody"] = 1f;
            VanillaSurivorSortings["HuntressBody"] = 2f;
            VanillaSurivorSortings["Bandit2Body"] = 3f;
            VanillaSurivorSortings["ToolbotBody"] = 4f;
            VanillaSurivorSortings["EngiBody"] = 5f;
            VanillaSurivorSortings["MageBody"] = 6f;
            VanillaSurivorSortings["MercBody"] = 7f;
            VanillaSurivorSortings["TreebotBody"] = 8f;
            VanillaSurivorSortings["LoaderBody"] = 9f;
            VanillaSurivorSortings["CrocoBody"] = 10f;
            VanillaSurivorSortings["CaptainBody"] = 11f;
            VanillaSurivorSortings["HereticBody"] = 13f;
            VanillaSurivorSortings["RailgunnerBody"] = 14f;
            VanillaSurivorSortings["VoidSurvivorBody"] = 15f;
            VanillaSurivorSortings["SeekerBody"] = 16f;
            VanillaSurivorSortings["FalseSonBody"] = 17f;
            VanillaSurivorSortings["ChefBody"] = 18f;
            VanillaSurivorSortings["DroneTechBody"] = 20f;
            VanillaSurivorSortings["DrifterBody"] = 21f;
            //todo: check vanilla content packs if you wanna be legit about it

            if (ConFiguration.MixRor1Survivors) {
                ClassicSurivorSortings["HANDOverclockedBody"] = 4.1f;
                ClassicSurivorSortings["EnforcerBody"] = 5.1f;
                ClassicSurivorSortings["SniperClassicBody"] = 7.1f;
                ClassicSurivorSortings["GnomeChefBody"] = 18.1f;
                ClassicSurivorSortings["MinerBody"] = 9.1f;
                ClassicSurivorSortings["MoffeinPilotBody"] = 10.1f;
                ClassicSurivorSortings["RocketSurvivorBody"] = 11.1f;
                ClassicSurivorSortings["RobomandoBody"] = 13.1f; ;
            } else {
                ClassicSurivorSortings["EnforcerBody"] = AFTER_VANILLA_INDEX + 0.1f;
                ClassicSurivorSortings["SniperClassicBody"] = AFTER_VANILLA_INDEX + 0.2f;
                ClassicSurivorSortings["HANDOverclockedBody"] = AFTER_VANILLA_INDEX + 0.3f;
                ClassicSurivorSortings["GnomeChefBody"] = AFTER_VANILLA_INDEX + 0.4f;
                ClassicSurivorSortings["MinerBody"] = AFTER_VANILLA_INDEX + 0.5f;
                ClassicSurivorSortings["MoffeinPilotBody"] = AFTER_VANILLA_INDEX + 0.6f;
                ClassicSurivorSortings["RobomandoBody"] = AFTER_VANILLA_INDEX + 0.7f;
                ClassicSurivorSortings["RocketSurvivorBody"] = AFTER_VANILLA_INDEX + 0.8f;
            }
        }

        private void SurvivorCatalog_SetSurvivorDefs(On.RoR2.SurvivorCatalog.orig_SetSurvivorDefs orig, SurvivorDef[] newSurvivorDefs) {
            //i have accepted failure
            try
            {
                Log.LogMessage("[Before Sort]");
                PrintOrder(newSurvivorDefs);
                Dictionary<string, float> fullNamePositions = new Dictionary<string, float>();
                Dictionary<string, string> fullNameBodies = new Dictionary<string, string>();

                //sort modded survivors
                for (int i = newSurvivorDefs.Length - 1; i >= 0; i--)
                {
                    string BodyPrefabName = newSurvivorDefs[i].bodyPrefab.name;

                    //force other modded characters
                    if (ConFiguration.ForceModdedCharactersOut)
                    {
                        if (!ClassicSurivorSortings.ContainsKey(BodyPrefabName) && !VanillaSurivorSortings.ContainsKey(BodyPrefabName))
                        {
                            newSurvivorDefs[i].desiredSortPosition = AFTER_END_INDEX + newSurvivorDefs[i].desiredSortPosition * 0.001f;
                        }
                    }

                    //is new survivor (ror1)
                    if (ClassicSurivorSortings.ContainsKey(BodyPrefabName))
                    {
                        newSurvivorDefs[i].desiredSortPosition = ClassicSurivorSortings[BodyPrefabName];
                    }

                    if (string.IsNullOrEmpty(newSurvivorDefs[i].displayNameToken))
                        continue;
                    string fullName = RoR2.Language.GetString(newSurvivorDefs[i].displayNameToken, "en").ToLowerInvariant();
                    fullNamePositions[fullName] = newSurvivorDefs[i].desiredSortPosition;
                    fullNameBodies[fullName] = newSurvivorDefs[i].bodyPrefab.name;
                }

                //handle nemeses
                for (int i = 0; i < newSurvivorDefs.Length; i++)
                {
                    if (string.IsNullOrEmpty(newSurvivorDefs[i].displayNameToken))
                        continue;
                    string nemesisName = RoR2.Language.GetString(newSurvivorDefs[i].displayNameToken, "en").ToLowerInvariant();

                    if (nemesisName.Contains("nemesis"))
                    {
                        //say you make a nemesis faceless joe and just call it nemesis joe
                        //think I'd definitely call chrono legionnaire nemesis legionnaire
                        //idk just trying to cover some bases here
                        string[] nemesisNameWords = nemesisName.Replace("nemesis ", "").Split(' ');

                        for (int j = 0; j < nemesisNameWords.Length; j++)
                        {
                            foreach (string fullNameKey in fullNamePositions.Keys)
                            {
                                if (nemesisNameWords[j].Contains(fullNameKey.ToLowerInvariant()))
                                {
                                    if (ConFiguration.NemesesSeparate)
                                    {
                                        newSurvivorDefs[i].desiredSortPosition = NEMESES_INDEX + newSurvivorDefs[i].desiredSortPosition * 0.01f;
                                    }
                                    else
                                    {
                                        newSurvivorDefs[i].desiredSortPosition = fullNamePositions[fullNameKey] + 0.00001f;
                                    }

                                    if (ConFiguration.NemesesVariants)
                                    {
                                        if (!ConFiguration.CustomVariants.ContainsKey(newSurvivorDefs[i].bodyPrefab.name))
                                        {
                                            ConFiguration.CustomVariants[newSurvivorDefs[i].bodyPrefab.name] = fullNameBodies[fullNameKey];
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                //finally, set custom order
                for (int i = 0; i < newSurvivorDefs.Length; i++)
                {
                    string BodyPrefabName = newSurvivorDefs[i].bodyPrefab.name;
                    if (ConFiguration.CustomOrderSortings.ContainsKey(BodyPrefabName))
                    {
                        newSurvivorDefs[i].desiredSortPosition = ConFiguration.CustomOrderSortings[BodyPrefabName];
                        ConFiguration.CustomOrderSortings.Remove(BodyPrefabName);
                    }
                }

                //sort is no longer a word
                Log.LogMessage("[After Sort]");
                PrintOrder(newSurvivorDefs, true);

                string log = "";
                foreach (KeyValuePair<string, float> remainingEntry in ConFiguration.CustomOrderSortings)
                {
                    log += $"{remainingEntry.Key}, ";
                }
                if (!string.IsNullOrEmpty(log))
                {
                    Log.LogWarning($"Could not find body to sort for: {log}\nEither these characters don't exist or you messed up typing lol.");
                }

                for (int i = 0; i < ConFiguration.ParseErrorLog.Count; i++)
                {
                    Log.LogError(ConFiguration.ParseErrorLog[i]);
                }
            }
            catch (Exception e)
            {
                Log.LogError("Failed to sort survivors. Reach out to `thetimesweeper` on discord and send this error pls\n" + e);
            }

            orig(newSurvivorDefs);
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static void SetVariants(SurvivorDef[] newSurvivorDefs)
        {
            List<SurvivorDef> sortedDefs = newSurvivorDefs.ToList();
            sortedDefs.Sort((def1, def2) => {
                return def1.desiredSortPosition >= def2.desiredSortPosition ? 1 : -1;
            });
            
            LocalUser localUser = LocalUserManager.GetFirstLocalUser();

            foreach (string customVariantname in ConFiguration.CustomVariants.Keys)
            {
                SurvivorDef variantSurvivor = sortedDefs.Where((def) => def.bodyPrefab.name.ToLowerInvariant() == customVariantname.ToLowerInvariant()).FirstOrDefault();
                if(variantSurvivor == null)
                {
                    Log.LogWarning($"Could not set variant {customVariantname}. Could not find body");
                    continue;
                }
                if (string.IsNullOrEmpty(variantSurvivor.displayNameToken)) {

                    Log.LogWarning($"Could not set variant {customVariantname}. SurvivorDef displayNameToken is invalid");
                    continue;
                }

                if (SurvivorVariantCatalog.SurvivorVariantDefs.Find((variantDef) => { return variantDef.VariantSurvivor == variantSurvivor; }) != null)
                {
                    Log.LogDebug($"Did not set variant {customVariantname}. Survivor already set as a variant");
                    continue;
                }

                if (!variantSurvivor.CheckUserHasRequiredEntitlement(localUser))
                {
                    Log.LogWarning($"Could not set variant {customVariantname}. User does not have required expansion");
                    continue;
                }

                SurvivorDef variantee = sortedDefs.Where((def) => def.bodyPrefab.name.ToLowerInvariant() == ConFiguration.CustomVariants[customVariantname].ToLowerInvariant()).FirstOrDefault();
                if (variantee == null)
                {
                    Log.LogWarning($"Could not set variant {customVariantname}. Could not find target body {ConFiguration.CustomVariants[customVariantname]}");
                    continue;
                }
                try
                {
                    SurvivorVariantDef variant = ScriptableObject.CreateInstance<SurvivorVariantDef>(); // create a new variant
                    (variant as ScriptableObject).name = customVariantname + "Variant";
                    //variant.DisplayName = variantSurvivor.displayNameToken;
                    variant.VariantSurvivor = variantSurvivor; // the SurvivorDef of your variant
                    variant.TargetSurvivor = variantee;  // the survivor the variant is for
                                                         //variant.RequiredUnlock = variantSurvivor.unlockableDef; // optional: unlock requirement
                                                         //variant.Color = variantSurvivor.bodyPrefab.GetComponent<CharacterBody>().bodyColor; //woops most modded characters probably dont' have a survivor color

                    if (ConFiguration.CustomVariantDescriptions.ContainsKey(customVariantname) && !string.IsNullOrEmpty(ConFiguration.CustomVariantDescriptions[customVariantname]))
                    {
                        variant.Description = ConFiguration.CustomVariantDescriptions[customVariantname]; // the flavor text of your variant in the variants tab
                    }
                    else
                    {
                        variant.Description = variantSurvivor.bodyPrefab.GetComponent<CharacterBody>().subtitleNameToken;
                    }

                    SurvivorVariantCatalog.AddSurvivorVariant(variant); // add your variant!
                    HackMakeSureOff.Add(variantSurvivor);
                    variantSurvivor.hidden = true; // make your survivor not appear in the css bar
                }
                catch (Exception e)
                {
                    Log.LogError($"Failed to add Variant {customVariantname}\n" + e);
                }
            } 
        }

        private void CharacterSelectBarController_Awake(On.RoR2.CharacterSelectBarController.orig_Awake orig, CharacterSelectBarController self)
        {
            TrySetVariants();

            orig(self);

            //make sure nemeses are hidden because those mods will set them unhidden again
            for (int i = 0; i < HackMakeSureOff.Count; i++)
            {
                HackMakeSureOff[i].hidden = true;
            }
        }

        private void TrySetVariants()
        {
            //variants
            if (!_didVariants && BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("pseudopulse.Survariants"))
            {
                _didVariants = true;
                try
                {
                    SetVariants(SurvivorCatalog.survivorDefs);
                }
                catch (Exception ex)
                {
                    Log.LogError("catastrophic failure I guess while adding variants:\n" + ex);
                }
            }
        }

        private void PrintOrder(SurvivorDef[] newSurvivorDefs, bool toConfig = false) {

            List<SurvivorDef> sortedDefs = newSurvivorDefs.ToList();
            sortedDefs.Sort((def1, def2) => {
                return def1.desiredSortPosition >= def2.desiredSortPosition ? 1 : -1;
            });
            string configString = "Printed Sort Order:\n";
            for (int i = 0; i < sortedDefs.Count; i++) {
                //Language.GetString((newSurvivorDefs[i].displayNameToken), "en")
                Log.LogMessage(sortedDefs[i].bodyPrefab.name + " sort position: " + sortedDefs[i].desiredSortPosition);
                string comma = i == 0 ? "" : ", ";
                //decimal comma would break the entry when it's copied into Custom Order
                configString += $"{comma}{sortedDefs[i].bodyPrefab.name}:{sortedDefs[i].desiredSortPosition.ToString(CultureInfo.InvariantCulture)}";
            }

            if (toConfig) {
                Log.LogMessage(configString);
                ConFiguration.PrintSortingConfig(configString);
            }

            //PrintStats(sortedDefs);
        }

        private void PrintStats(List<SurvivorDef> newSurvivorDefs) {

            for (int i = 0; i < newSurvivorDefs.Count; i++) {
                CharacterBody survivor = newSurvivorDefs[i].bodyPrefab.GetComponent<CharacterBody>();

                Log.LogInfo($"{newSurvivorDefs[i]._cachedName}: Health {survivor.baseMaxHealth}, Regen: {survivor.baseRegen}, Armor {survivor.baseArmor}");
            }
        }
    }
}