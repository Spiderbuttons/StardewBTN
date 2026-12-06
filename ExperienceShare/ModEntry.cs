using System.Linq;
using HarmonyLib;
using SpiderCore.Common.Integration;
using SpiderCore.Common.Logging;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using ExperienceShare.Config;
using StardewValley;

// ReSharper disable MemberCanBePrivate.Global

namespace ExperienceShare
{
    internal sealed class ModEntry : Mod
    {
        public record ExperiencePacket(int Skill, int Amount);
        
        internal static string UNIQUE_ID => Manifest.UniqueID;
        internal static IManifest Manifest { get; set; } = null!;
        internal static IModHelper ModHelper { get; set; } = null!;
        internal static ModConfig Config { get; set; } = null!;
        internal static Harmony Harmony { get; set; } = null!;
        
        internal static ExperiencePacket? CurrentPacket;

        public override void Entry(IModHelper helper)
        {
            Log.Monitor = Monitor;
            Manifest = ModManifest;
            ModHelper = helper;
            i18n.Init(ModHelper.Translation);
            Config = ModHelper.ReadConfig<ModConfig>();

            Harmony = new Harmony(ModManifest.UniqueID);
            Harmony.Patch(
                original: AccessTools.Method(typeof(Farmer), nameof(Farmer.gainExperience)),
                postfix: new HarmonyMethod(typeof(ModEntry), nameof(Farmer_gainExperience_Postfix))
            );

            Helper.Events.Multiplayer.ModMessageReceived += OnModMessageReceived;
            Helper.Events.GameLoop.GameLaunched += OnGameLaunched;
            Helper.Events.Input.ButtonPressed += OnButtonPressed;
        }

        private static void Farmer_gainExperience_Postfix(Farmer __instance, int which, int howMuch)
        {
            if (CurrentPacket is not null) return;
            
            if (which is 5 || howMuch <= 0) return; // TODO: I think one of the Luck skill mods reimplements skill int 5.
            if (!__instance.IsLocalPlayer && Game1.IsServer) return;
            
            Log.Debug($"Farmer {__instance.displayName} gained {howMuch} experience in skill {which}.");
            
            var packet = new ExperiencePacket(which, howMuch);
            ModHelper.Multiplayer.SendMessage(packet, $"ExperienceShare", [UNIQUE_ID]);
        }

        private void OnModMessageReceived(object? sender, ModMessageReceivedEventArgs e)
        {
            if (e.FromModID != UNIQUE_ID ||
                e.FromPlayerID == Game1.player.UniqueMultiplayerID ||
                !Context.IsWorldReady
               ) return;

            CurrentPacket = e.ReadAs<ExperiencePacket>();
            Log.Debug($"Received experience packet from player {Game1.getOnlineFarmers().FirstOrDefault(f => f.UniqueMultiplayerID == e.FromPlayerID)?.displayName} ({e.FromPlayerID}) for skill {CurrentPacket.Skill} with amount {CurrentPacket.Amount}.");
            
            Game1.player.gainExperience(CurrentPacket.Skill, CurrentPacket.Amount);
            CurrentPacket = null;
        }

        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            var configMenu = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu != null) Config.CreateConfigMenu(configMenu, ModManifest, Helper);
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;
        }
    }
}