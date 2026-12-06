using System;
using StardewModdingAPI;
using SpiderCore.Common.Integration;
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

        public ModConfig()
        {
            Reset();
        }

        private void Reset()
        {
            foreach (var property in GetType().GetProperties())
            {
                property.SetValue(this, true);
            }
        }

        public void CreateConfigMenu(IGenericModConfigMenuApi config, IManifest ModManifest, IModHelper Helper)
        {
            config.Register(
                mod: ModManifest,
                reset: Reset,
                save: () => Helper.WriteConfig(this)
            );

            config.AddSectionTitle(
                mod: ModManifest,
                text: () => "Which skills should be shared?"
            );

            for (var i = 0; i < GetType().GetProperties().Length; i++)
            {
                var propertyIndex = i;
                var property = GetType().GetProperties()[propertyIndex];

                if (property.Name is "Luck") continue; // TODO
                
                config.AddBoolOption(
                    mod: ModManifest,
                    name: () => Game1.content.LoadStringReturnNullIfNotFound($"Strings\\StringsFromCSFiles:Farmer.cs.{1991 + propertyIndex}") ?? property.Name,
                    getValue: () => (bool)property.GetValue(this)!,
                    setValue: value => property.SetValue(this, value)
                );
            }
        }
    }
}