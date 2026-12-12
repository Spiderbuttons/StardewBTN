using System.Collections.Generic;
using HarmonyLib;
using SpiderCore.Common.Integration;
using SpiderCore.Common.Logging;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using DontTouchThatDialogue.Config;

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
            Harmony.PatchAll();

            Helper.Events.GameLoop.GameLaunched += OnGameLaunched;
            Helper.Events.Content.AssetRequested += DialogueAddingTest;
            Helper.Events.Input.ButtonPressed += OnButtonPressed;
        }

        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            var configMenu = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu != null) Config.CreateConfigMenu(configMenu, ModManifest, Helper);
        }
        
        private void DialogueAddingTest(object? sender, AssetRequestedEventArgs e)
        {
            if (e.DataType != typeof(Dictionary<string,string>)) return;
            if (!e.NameWithoutLocale.IsDirectlyUnderPath("Characters/Dialogue")) return;
            
            e.Edit(asset =>
            {
                var data = asset.AsDictionary<string, string>().Data;
                Log.Critical($"Type of data: {data.GetType().FullName}");
                data["One"] = $"This is a test dialogue entry.";
                data["One"] = "This is a second test dialogue entry.";
                data["One"] = "This is a third test dialogue entry.";
                data["Two"] = "This is another test dialogue entry.";
                data["Introduction"] = "This is a test dialogue entry for the introduction.";
            });
            e.Edit(asset =>
            {
                var data = asset.AsDictionary<string, string>().Data;
                Log.Critical($"Type of data: {data.GetType().FullName}");
                data["One"] = $"This is a test dialogue entry.";
                data["One"] = "This is a second test dialogue entry.";
                data["One"] = "This is a third test dialogue entry.";
                data["Two"] = "This is another test dialogue entry.";
                data["Introduction"] = "This is a test dialogue entry for the introduction.";
            });
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (e.Button is SButton.F2)
            {
                Helper.GameContent.InvalidateCache("Characters/Dialogue/Haley");

                IDictionary<string, string> dial = Game1.content.Load<Dictionary<string,string>>(@"Characters\Dialogue\Haley");
                Log.Success(dial.GetType().FullName);
                foreach (var (key, value) in dial)
                {
                    Log.Debug($"{key}: {value}");
                }
            }
            
            if (!Context.IsWorldReady)
                return;
        }
    }
}