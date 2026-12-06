using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SpiderCore.Common.Integration;
using SpiderCore.Common.Logging;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using ExperienceShare.Config;
using StardewModdingAPI.Framework;
using StardewValley;

// ReSharper disable MemberCanBePrivate.Global

namespace ExperienceShare
{
    internal sealed class ModEntry : Mod
    {
        // Skill is a string so we can also handle SpaceCore skills. Whether it's a vanilla skill
        // or a SpaceCore skill is determined by whether the Skill can be parsed as an integer.
        // If it can be parsed as an integer, it's a vanilla skill. If it can't, it's a SpaceCore skill.
        public record ExperiencePacket(string Skill, int Amount);
        
        internal static string UNIQUE_ID => Manifest.UniqueID;
        internal static IManifest Manifest { get; set; } = null!;
        internal static IModHelper ModHelper { get; set; } = null!;
        internal static ModConfig Config { get; set; } = null!;
        internal static Harmony Harmony { get; set; } = null!;
        
        internal static IGenericModConfigMenuApi? GenericModConfigMenuApi { get; set; }
        internal static ISpaceCoreApi? SpaceCoreApi { get; set; }
        internal static List<string> SpaceCoreSkills { get; set; } = [];
        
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
        }

        private static void Farmer_gainExperience_Postfix(Farmer __instance, int which, int howMuch)
        {
            if (CurrentPacket is not null) return;
            
            // One day I might account for the various luck skill mods/unofficial updates/etc. But for now, I'll just tell people to use the one that ports it to a SpaceCore skill.
            if (which is 5 || howMuch <= 0) return;
            if (!__instance.IsLocalPlayer && Game1.IsServer) return;
            
            var packet = new ExperiencePacket(which.ToString(), howMuch);
            ModHelper.Multiplayer.SendMessage(packet, $"ExperienceShare", [UNIQUE_ID]);
        }
        
        private static void SpaceCore_AddExperience_Postfix(string skillName, int amt)
        {
            if (CurrentPacket is not null || !SpaceCoreSkills.Contains(skillName)) return;
            
            var packet = new ExperiencePacket(skillName, amt);
            ModHelper.Multiplayer.SendMessage(packet, $"ExperienceShare", [UNIQUE_ID]);
        }

        private void OnModMessageReceived(object? sender, ModMessageReceivedEventArgs e)
        {
            if (e.FromModID != UNIQUE_ID ||
                e.FromPlayerID == Game1.player.UniqueMultiplayerID ||
                !Context.IsWorldReady
               ) return;

            CurrentPacket = e.ReadAs<ExperiencePacket>();
            
            if (int.TryParse(CurrentPacket.Skill, out var skillInt))
            {
                bool isValidByConfig = Farmer.getSkillNameFromIndex(skillInt) switch 
                {
                    "Farming" => Config.Farming,
                    "Mining" => Config.Mining,
                    "Fishing" => Config.Fishing,
                    "Foraging" => Config.Foraging,
                    "Luck" => Config.Luck,
                    "Combat" => Config.Combat,
                    _ => false
                };
                
                if (!isValidByConfig)
                {
                    CurrentPacket = null;
                    return;
                }
                
                Game1.player.gainExperience(skillInt, CurrentPacket.Amount);
            }
            else if (SpaceCoreApi is not null)
            {
                if (!Config.CustomSkills.TryGetValue(CurrentPacket.Skill, out var isValidByConfig) || !isValidByConfig)
                {
                    CurrentPacket = null;
                    return;
                }
                SpaceCoreApi.AddExperienceForCustomSkill(Game1.player, CurrentPacket.Skill, CurrentPacket.Amount);
            } else {
                Log.Warn($"Received experience packet for skill '{CurrentPacket.Skill}' but SpaceCore isn't installed. What mod is this skill from?");
            }
            
            CurrentPacket = null;
            
        }
        
        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            GenericModConfigMenuApi = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (ModHelper.ModRegistry.IsLoaded("spacechase0.SpaceCore"))
            {
                SpaceCoreIntegration();
            }
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }
        
        [EventPriority((EventPriority)int.MinValue)]
        private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
        {
            if (e.Ticks <= 4) return;
            
            Helper.Events.GameLoop.UpdateTicked -= OnUpdateTicked;
            
            if (SpaceCoreApi is not null)
            {
                SpaceCoreSkills = SpaceCoreApi.GetCustomSkills().ToList();
                Config.CheckForSpaceCoreSkills();
                ModHelper.WriteConfig(Config);
            }
            
            if (GenericModConfigMenuApi != null) Config.CreateConfigMenu(GenericModConfigMenuApi, ModManifest, Helper);
        }

        private void SpaceCoreIntegration()
        {
            SpaceCoreApi = Helper.ModRegistry.GetApi<ISpaceCoreApi>("spacechase0.SpaceCore");
            if (SpaceCoreApi is null) return;

            var spacecoreAssembly = SCore.Instance.ModRegistry.Get("spacechase0.SpaceCore")?.Mod?.GetType().Assembly;
            if (spacecoreAssembly is null)
            {
                Log.Error("Unable to find SpaceCore assembly.");
                return;
            }

            var skillsType = spacecoreAssembly.GetType("SpaceCore.Skills");
            if (skillsType is null)
            {
                Log.Error("Unable to find SpaceCore skills type.");
                return;
            }
            
            var addExperienceMethod = skillsType.GetMethod("AddExperience", [typeof(Farmer), typeof(string), typeof(int)
            ]);
            if (addExperienceMethod is null)
            {
                Log.Error("Unable to find SpaceCore.Skills AddExperience method.");
                return;
            }
            
            Harmony.Patch(
                original: addExperienceMethod,
                postfix: new HarmonyMethod(typeof(ModEntry), nameof(SpaceCore_AddExperience_Postfix))
            );
        }
    }
}