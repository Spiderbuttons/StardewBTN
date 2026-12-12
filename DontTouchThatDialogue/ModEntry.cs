using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using SpiderCore.Common.Integration;
using SpiderCore.Common.Logging;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using DontTouchThatDialogue.Config;
using DontTouchThatDialogue.Patches;
using Microsoft.Xna.Framework.Content;
using StardewModdingAPI.Framework;
using StardewModdingAPI.Framework.Content;
using StardewModdingAPI.Framework.ContentManagers;
using StardewValley;

// ReSharper disable MemberCanBePrivate.Global

namespace DontTouchThatDialogue
{
    internal sealed class ModEntry : Mod
    {
        internal static string UNIQUE_ID => Manifest.UniqueID;

        internal static IManifest Manifest { get; set; } = null!;
        internal static IModHelper ModHelper { get; set; } = null!;
        internal static ModConfig Config { get; set; } = null!;
        internal static Harmony Harmony { get; set; } = null!;

        public override void Entry(IModHelper helper)
        {
            Log.Monitor = Monitor;
            Manifest = ModManifest;
            ModHelper = helper;
            i18n.Init(ModHelper.Translation);
            Config = helper.ReadConfig<ModConfig>();

            Harmony = new Harmony(ModManifest.UniqueID);
            Harmony.PatchAll();
            
            Harmony.Patch(
                original: AccessTools.Method(typeof(ContentTypeReaderManager), nameof(ContentTypeReaderManager.LoadAssetReaders)),
                postfix: new HarmonyMethod(typeof(ModEntry), nameof(LoadAssetReaders_Postfix))
            );
            
            // Harmony.Patch(
            //     original: AccessTools.Method(typeof(ContentReader), nameof(ContentReader.ReadObject)).MakeGenericMethod(typeof(Dictionary<string, string>)),
            //     postfix: new HarmonyMethod(typeof(ModEntry), nameof(ReadObject_Dictionary_Prefix))
            // );

            Helper.Events.GameLoop.GameLaunched += OnGameLaunched;
            Helper.Events.Content.AssetRequested += OnAssetRequested;
            Helper.Events.Content.AssetRequested += DialogueAddingTest;
            Helper.Events.Input.ButtonPressed += OnButtonPressed;
        }

        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            var configMenu = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu != null) Config.CreateConfigMenu(configMenu, ModManifest, Helper);
        }

        [EventPriority((EventPriority)int.MinValue)]
        private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
        {
            if (!e.NameWithoutLocale.IsDirectlyUnderPath("Characters/Dialogue")) return;
            
            Log.Debug(e.DataType.FullName);
            // e.Edit(asset =>
            // {
            //     var data = asset.AsDictionary<string, string>().Data;
            //     var newData = new StackingDictionary<string, string>(data);
            //     asset.ReplaceWith(newData);
            // }, (AssetEditPriority)int.MinValue);
        }
        
        private void DialogueAddingTest(object? sender, AssetRequestedEventArgs e)
        {
            if (!e.NameWithoutLocale.IsDirectlyUnderPath("Characters/Dialogue")) return;
            
            e.Edit(asset =>
            {
                var data = asset.AsDictionary<string, string>().Data;
                Log.Critical($"Type of data: {data.GetType().FullName}");
                data["One"] = "This is a test dialogue entry.";
                data["One"] = "This is a second test dialogue entry.";
                data["One"] = "This is a third test dialogue entry.";
                data["Two"] = "This is another test dialogue entry.";
                data["Introduction"] = "This is a test dialogue entry for the introduction.";
            });
        }
        
        private static void ReadObject_Dictionary_Prefix(ContentReader __instance, ref object? __result)
        {
            if (!__instance.AssetName.StartsWith("Characters/Dialogue")) return;

            Log.Critical("Hi!");
        }

        private static void LoadAssetReaders_Postfix(ContentTypeReaderManager __instance, ContentReader reader, ContentTypeReader[] __result)
        {
            if (!reader.AssetName.StartsWith("Characters/Dialogue")) return;
            
            Log.Success(reader.GetType().Name);
            
            int dictReaderIndex = Array.FindIndex(__result, r => r is Microsoft.Xna.Framework.Content.DictionaryReader<string, string>);
            if (dictReaderIndex != -1)
            {
                Log.Critical($"Found DictionaryReader<string, string> at index {dictReaderIndex} for asset {reader.AssetName}");
                var newReader = new StackingDictionaryReader();
                __result[dictReaderIndex] = newReader;
            }
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (e.Button is SButton.F2)
            {
                Helper.GameContent.InvalidateCache("Characters/Dialogue/Haley");

                try
                {
                    var stackingDict = Game1.content.Load<Dictionary<string, string>>("Characters/Dialogue/Haley");
                    Log.Success($"Successfully loaded StackingDictionary for Haley. Count: {stackingDict.Count}");
                    Dictionary<string, string> castedDict = stackingDict;
                    Log.Success($"Successfully casted StackingDictionary to Dictionary<string, string>. Count: {castedDict.Count}");
                } catch (Exception ex)
                {
                    Log.Error($"Failed to load StackingDictionary for Haley: {ex}");
                }

                // try
                // {
                //     string assetName = "Characters\\Dialogue\\Haley";
                //     Stream stream = Game1.content.OpenStream(assetName);
                //     using (BinaryReader xnbReader = new BinaryReader(stream))
                //     {
                //         using ContentReader reader = Game1.content.GetContentReaderFromXnb(assetName, stream, xnbReader, null);
                //         Log.Success(reader.GetType().FullName);
                //         reader.InitializeTypeReaders();
                //         foreach (var typeReader in reader.TypeReaders)
                //         {
                //             Log.Success(typeReader.GetType().FullName);
                //         }
                //     }
                // } catch (Exception ex)
                // {
                //     Log.Error(ex);
                // }

                // IDictionary<string, string> dial = Game1.content.Load<StackingDictionary>("Characters\\Dialogue\\Haley");
                // Log.Success(dial.GetType().FullName);
                // foreach (var (key, value) in dial)
                // {
                //     Log.Debug($"Key: {key}, Value: {value}");
                // }
            }
            
            if (!Context.IsWorldReady)
                return;
        }
    }
}