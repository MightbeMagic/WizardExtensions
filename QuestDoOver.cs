// Some of these defo can be culled, most are left overs from fucking with a million things
using BepInEx;
using System;
using DressmakerMods;
using HarmonyLib;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Collections;
using System.Runtime.CompilerServices;
using BepInEx.Logging;


[BepInPlugin("Quest.Redo", "QuestRedoPlayer", "1.0.0")]
[BepInDependency("yuu.dressmaker.mods")]
[HarmonyPatch]

public sealed class QuestRedo : BaseUnityPlugin
{
    //These could also be changed, as the simpliest solution probs not the cleanest
    public static bool REDOneeded {get;set;}
    public static string CurrentQuestID {get;set;}

    // this was needed because the logger was getting angry with me
    internal static ManualLogSource Logger;

    private void Awake()
    {
        // REDOneeded was my varible to flag for triggering a needed redo, this could be changed very easily into a yarn triggered varible
        REDOneeded = false;
        Logger = base.Logger;
        Logger.LogInfo("The Quest ReDo Loaded.");
        var harmony = new Harmony("com.Onyx.QuestModRedo");
        harmony.PatchAll();

    }

/// This class can be deleted once this works via Yarn, this was messy AF and just done to prove shit worked
    public static class TheBaseComms // God I didn't wanna hard code these LOL, my fingers hurt now
    {
        public static HashSet<string> TheBaseCommsList = new HashSet<string> (StringComparer.OrdinalIgnoreCase){
        "AdoraArtShow","AdoraCoronation","AdoraHeist","AdoraSport","AdoraStargazing","AliceHedgeMaze","AliceSeance","AliceSport","AliceStudy",
        "AliceSummerBall","DorothyBerty","DorothyGossip","DorothyHedgeMaze","DorothyOperaGala","DorothyPetShow","EdithBiographer","EdithFirebird",
        "EdithFutureCareer","EdithMarketFair","EdithOperaGala","ExampleQuest","FionaBaking","FionaFakeInterview","FionaFlowerSale","FionaHedgeMaze",
        "FionaMarketFair","FionaOperaGala","FionaPetShow","FionaVeggieEmpire","AliceGiftQuest","DorothyGiftQuest","EdithGiftQuest","FinalQuest","FionaGiftQuest",
        "MarieGiftQuest","PrincessGiftQuest","PriyaGiftQuest","PrudenceGiftQuest","RoseGiftQuest","VivianGiftQuest","MarieCoronation","MarieDukeWedding",
        "MarieFuneral","MarieGoat","MariePoeticMuse","MarieSpringFete","PriyaArtRetreat","PriyaArtShow","PriyaDukeWedding","PriyaFuneral","PriyaOwnWedding",
        "PriyaStargazing","PrudenceDukeWedding","PrudenceFuneral","PrudenceLeaving","PrudenceModest","PrudenceOwnWedding","PrudenceSecretGalleryVisit",
        "PrudenceSpringFete","RoseConference","Quest0","RoseKnight","RoseOvertime","RoseSummerBall","RoseWork","AdoraEtiquette","AdoraTranslate","AliceFamily",
        "AliceKroq","AliceSelafie","DorothyAliens","DorothyDetective","EdithGraveVisit","EdithPigeonCat","EdithRomanceReader","MarieVistor","PriyaBrotherlyWoes",
        "PriyaNewAesthetic","PriyaUnusualCommission","PrudenceHaughtyAux","PrudenceSickNieceAux","RoseMouse","RoseTombRaider","VivianPet","VivianStain",
        "VivianArtShow","VivianCat","VivianCoronation","VivianSeance","VivianStargazing","PriyaGardenPartyDemo","PrudenceFundraiserDemo","RoseChildrenReadingDemo",
        "RoseFundraiserDemo","RoseWorkwearDemo"
    };
    }

    [HarmonyReversePatch]
    [HarmonyPatch(typeof(GameManager), "SetScene",new Type[] { typeof(GameManager.Scene) , typeof(bool) })]
    
    public static void OpenSketchBook(GameManager instance, GameManager.Scene scene,  bool instant = false){
        Logger.LogInfo("inside opening sketchbook");
        
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var codes = new List<CodeInstruction>(instructions);
            
            for (int i = 0; i < codes.Count; i++)
            {
                if (codes[i].opcode == OpCodes.Ldarg_1 ||
                   (codes[i].opcode == OpCodes.Ldarg_S && Convert.ToInt32(codes[i].operand) == 1))
                {
                    if (i + 1 < codes.Count && (codes[i + 1].opcode == OpCodes.Brfalse || codes[i + 1].opcode == OpCodes.Brfalse_S))
                    {
                        codes.RemoveRange(0, i + 2);
                        Logger.LogInfo ("patch Happened");
                        break;
                    }
                }
            }

            return codes.AsEnumerable();
        }

        _ = Transpiler(null);
        

    }

    [HarmonyPatch (typeof(Sketchbook),"OnSceneChange")]
    public class GoingtoSketchbook
    {
        static void Postfix(Sketchbook __instance)
        {
            //Logger.LogInfo("going to sketchbook triggered?");
            if(REDOneeded == true)
            {
                Logger.LogInfo("inside sketch if");
                REDOneeded = false;
            }
        }
    }


    // this can be deleted when moved to a yarn based approach, this was used to make sure I was only forcing redos on modded quests 
    [HarmonyPatch(typeof(PlayerProgress), "Current", MethodType.Getter)]
    public static class CurentQuestIDCheck
    {
        public static string  CurrentQuestID = PlayerProgress.Current.CurrentQuestDefinition.name.ToString();
        
    }

    // this checks if you failed a modded quest comm and then prefixes the complete quest method to prevent it being registered as completed
    [HarmonyPatch(typeof(FrontDesk), "CompleteQuest")]
        public class QuestRedoFromFail
        {
            [HarmonyPrefix]
            static bool Prefix(FrontDesk __instance)
            {
                REDOneeded = true;
                QuestState qs = PlayerProgress.Current.currentQuestState;

                string OutcomeCheck = qs.outcome.ToString();
                Logger.LogInfo("checking Quest Outcome");
                Logger.LogInfo(OutcomeCheck);
                if (OutcomeCheck == "Failed")
                {
                string TheQuestID = CurentQuestIDCheck.CurrentQuestID;
                Logger.LogInfo("Failed quest redo initiated");
                Logger.LogInfo(TheQuestID);

                bool isDuplicate = TheBaseComms.TheBaseCommsList.Contains(TheQuestID);
                    if (isDuplicate == true)
                    {
                        Logger.LogInfo("This is a base game Comm, no action taken");
                        REDOneeded = false;
                        return true;
                    }
                    else
                    {
                        Logger.LogInfo("This is a Mod Comm, redo started");
                        REDOneeded = true;
                        return false;
                    }

                }
                REDOneeded = false;
                return true;
                
            }
        }
// stops the relationship change pop up
        [HarmonyPatch(typeof(FrontDesk), "EnqueueRelationshipChange")]
        class NoMoreRelationship
        {
            static bool Prefix( float oldValue)
            {
                return REDOneeded == true;
            }
        }
// stops the prestige change pop up
        [HarmonyPatch(typeof(FrontDesk), "EnqueuePrestigeChange")]
        class NoMoreMoneyMrCrabs
        {
            static bool Prefix( float oldValue)
            {
                return REDOneeded == true;
            }
        }

// After the character fades out opens then sketch book automatically
        [HarmonyPatch(typeof(FrontDesk), "CharacterFadeoutAnim")]
            public static class CharacterFadeoutAnimPatch
            {
                static void Postfix(ref IEnumerator __result, FrontDesk __instance)
                {
                    __result = WrapCoroutine(__result, __instance);
                }
                private static IEnumerator WrapCoroutine(IEnumerator original, FrontDesk instance)
                {
                    while (original.MoveNext())
                    {
                        yield return original.Current;
                    }

                    if (REDOneeded == true)
                        {
                            QuestRedo.OpenSketchBook(GameManager.Instance, GameManager.Scene.Sketchbook,false);
                            Logger.LogInfo("Sketchb book opened, time to fix that dress");
                            REDOneeded = false;

                        }
                }
            }


}