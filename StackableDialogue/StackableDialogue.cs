using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SpiderCore.Common.Integration;
using SpiderCore.Common.Logging;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StackableDialogue.Config;
using StackableDialogue.Interfaces;
using StackableDialogue.Patches;
using StardewValley;
using StardewValley.GameData.Characters;

// ReSharper disable MemberCanBePrivate.Global

namespace StackableDialogue
{
    internal sealed class StackableDialogue : Mod
    {
        internal static string UNIQUE_ID => Manifest.UniqueID;

        internal static IManifest Manifest { get; set; } = null!;
        internal static IModHelper ModHelper { get; set; } = null!;
        internal static ModConfig Config { get; set; } = null!;
        internal static Harmony Harmony { get; set; } = null!;
        
        internal static IStackableDialogueApi StackableDialogueApi { get; private set; } = null!;

        public override void Entry(IModHelper helper)
        {
            Log.Monitor = Monitor;
            Manifest = ModManifest;
            ModHelper = helper;
            i18n.Init(ModHelper.Translation);
            Config = ModHelper.ReadConfig<ModConfig>();
            StackableDialogueApi = new StackableDialogueApi();

            Harmony = new Harmony(ModManifest.UniqueID);
            Harmony.Patch(
                original: AccessTools.Method(
                    type: typeof(AssetRequestedEventArgs),
                    name: nameof(AssetRequestedEventArgs.Edit)
                ),
                prefix: new HarmonyMethod(
                    methodType: typeof(AssetEditWrapper),
                    methodName: nameof(AssetEditWrapper.AssetRequestedEventArgs_Edit_Prefix)
                )
            );
            Harmony.Patch(
                original: AccessTools.Method("ContentPatcher.Framework.Patches.EditData.KeyValueEditorFactory:TryGetConstructorWithoutCache"),
                prefix: new HarmonyMethod(
                    methodType: typeof(StackableDialogue),
                    methodName: nameof(ContentPatcher_TryGetConstructorWithoutCache_Prefix)
                )
            );
            DialoguePatches.Patch(Harmony);

            Helper.Events.GameLoop.GameLaunched += OnGameLaunched;
            Helper.Events.Input.ButtonPressed += OnButtonPressed;
            Helper.Events.Content.AssetRequested += OnAssetRequested;
        }

        public override object? GetApi()
        {
            return StackableDialogueApi;
        }

        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            var configMenu = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu != null) Config.CreateConfigMenu(configMenu, ModManifest, Helper);
        }

        private static void ContentPatcher_TryGetConstructorWithoutCache_Prefix(ref Type type)
        {
            // Relying on Content Patcher internal implementation details... scawy
            if (type == typeof(StackingDictionary<string,string>)) type = typeof(Dictionary<string,string>);
        }
        
        [EventPriority(EventPriority.High)]
        private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
        {
            if (!e.NameWithoutLocale.IsEquivalentTo("Characters/Dialogue/Vinilla.Honeyfuggle_Honeyfuggle") &&
                !e.NameWithoutLocale.IsEquivalentTo("Characters/Dialogue/Haley")) return;
            
            e.Edit(asset =>
            {
                var dict = asset.AsDictionary<string, string>().Data;
                dict["Sun"] = "Test dialogue";
                dict["Sun4444"] = "Hello there!";
            });
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (e.Button is SButton.F5)
            {
                var characters = Game1.content.Load<Dictionary<string, CharacterData>>(@"Data/Characters").Keys
                    .ToList();
                
                var haleyNpc = Game1.getCharacterFromName("Haley");
                if (haleyNpc is null) return;
                
                StackableDialogueApi.TryGetRandomEntryFromBaseKey(haleyNpc.Dialogue, "Sun4", out var dialogue);
                if (dialogue is null) return;
                Log.Success($"Random dialogue for Sun4: {dialogue}");
                
                StackableDialogueApi.TryGetAllPossibleEntriesFromBaseKey(haleyNpc.Dialogue, "Sun4", out var dialogues);
                if (dialogues is null) return;
                Log.Success($"All possible dialogues for Sun4:");
                foreach (var dialogueEntry in dialogues)
                {
                    Log.Debug($"\e[31m{dialogueEntry.Key}\e[0m: \e[36m{dialogueEntry}\e[0m");
                }
            }
            
            if (e.Button is SButton.F2)
            {


                // var characters = Game1.content.Load<Dictionary<string, CharacterData>>(@"Data/Characters").Keys
                //     .ToList();
                //
                // foreach (var characterName in characters)
                // {
                //     string dialogueAsset = $@"Characters\Dialogue\{characterName}";
                //     IAssetName asset = Helper.GameContent.ParseAssetName(dialogueAsset);
                //     if (!Helper.GameContent.DoesAssetExist<Dictionary<string, string>>(asset))
                //     {
                //         continue;
                //     }
                //     
                //     Helper.GameContent.InvalidateCache(dialogueAsset);
                //     var dial = Game1.content.Load<Dictionary<string, string>>(dialogueAsset);
                //     Log.Success($"Dialogue for {characterName} has {dial.Count} entries.");
                //
                //     if (characterName is not "Haley") continue;
                //     
                //     var sortedDictionary = new SortedDictionary<string, string>(dial);
                //     foreach (var (key, value) in sortedDictionary)
                //     {
                //         Log.Debug($"\e[33m{key}\e[0m: \e[36m{value}\e[0m");
                //     }
                // }
            }
            
            if (!Context.IsWorldReady)
                return;
        }
    }
}