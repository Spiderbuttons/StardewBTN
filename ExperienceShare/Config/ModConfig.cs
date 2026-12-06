using System;
using System.Collections.Generic;
using System.Linq;
using StardewModdingAPI;
using SpiderCore.Common.Integration;
using SpiderCore.Common.Logging;
using StardewValley;

// ReSharper disable MemberCanBePrivate.Global

namespace ExperienceShare.Config
{
    public sealed class ModConfig
    {
        public bool Farming { get; set; } = true;
        public bool Mining { get; set; } = true;
        public bool Fishing { get; set; } = true;
        public bool Foraging { get; set; } = true;
        public bool Luck { get; set; } = true;
        public bool Combat { get; set; } = true;
        
        public Dictionary<string, bool> CustomSkills { get; set; } = new();

        public ModConfig()
        {
            Reset();
        }

        private void Reset()
        {
            foreach (var property in GetType().GetProperties().Where(p => p.PropertyType == typeof(bool)))
            {
                property.SetValue(this, true);
            }
            
            CustomSkills.Clear();
            CheckForSpaceCoreSkills();
        }

        public void CheckForSpaceCoreSkills()
        {
            if (ModEntry.SpaceCoreApi is null) return;
            
            foreach (var skill in ModEntry.SpaceCoreApi.GetCustomSkills())
            {
                CustomSkills.TryAdd(skill, true);
            }
        }
        
        // One day I might account for the various luck skill mods/unofficial updates/etc. But for now, I'll just tell people to use the one that ports it to a SpaceCore skill.
        public bool ShouldSerializeLuck() => false;

        public void CreateConfigMenu(IGenericModConfigMenuApi config, IManifest ModManifest, IModHelper Helper)
        {
            CheckForSpaceCoreSkills();
            
            config.Register(
                mod: ModManifest,
                reset: Reset,
                save: () => Helper.WriteConfig(this)
            );
            
            config.AddParagraph(
                mod: ModManifest,
                text: () => "These settings control whether you accept shared experience from other players, NOT whether you share your own experience to them. All experience gains are always sent to every player, but each individual player can choose whether they want to receive that experience or not. If you want to level a skill without help from others, you should disable that skill in this settings menu."
            );

            var boolProperties = GetType().GetProperties().Where(p => p.PropertyType == typeof(bool)).ToList();
            for (var i = 0; i < boolProperties.Count; i++)
            {
                var propertyIndex = i;
                var property = boolProperties[propertyIndex];

                // One day I might account for the various luck skill mods/unofficial updates/etc. But for now, I'll just tell people to use the one that ports it to a SpaceCore skill.
                if (property.Name is "Luck") continue;
                
                config.AddBoolOption(
                    mod: ModManifest,
                    name: () => Game1.content.LoadStringReturnNullIfNotFound($"Strings\\StringsFromCSFiles:Farmer.cs.{1991 + propertyIndex}") ?? property.Name,
                    getValue: () => (bool)property.GetValue(this)!,
                    setValue: value => property.SetValue(this, value)
                );
            }
            
            foreach (var (skill, enabled) in CustomSkills)
            {
                var skillName = ModEntry.SpaceCoreApi?.GetDisplayNameOfCustomSkill(skill) ?? skill;
                config.AddBoolOption(
                    mod: ModManifest,
                    name: () => skillName,
                    getValue: () => enabled,
                    setValue: value => CustomSkills[skill] = value
                );
            }
        }
    }
}