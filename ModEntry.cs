using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using StardewModdingAPI;
using StardewValley;

namespace PetsCanTalk
{
    /// <summary>The mod entry point.</summary>
    public partial class ModEntry : Mod
    {

        public static IMonitor SMonitor;
        public static IModHelper SHelper;
        public static ModConfig Config;
        public static ModEntry context;
        public static Dictionary<Character, string> genericPortraitList = new();
        public static Dictionary<Character, string> genericDialogueList = new();

        public override void Entry(IModHelper helper)
        {
            Config = Helper.ReadConfig<ModConfig>();

            if (!Config.ModEnabled)
                return;

            context = this;

            SMonitor = Monitor;
            SHelper = helper;

            helper.Events.GameLoop.GameLaunched += GameLoop_GameLaunched;
            helper.Events.GameLoop.SaveLoaded += GameLoop_SaveLoaded;

            ApplyPatches();
        }

        private void ApplyPatches()
        {
            var harmony = new Harmony(ModManifest.UniqueID);
            string breadcrumb = System.IO.Path.Combine(Helper.DirectoryPath, "patch-debug.txt");
            try { System.IO.File.WriteAllText(breadcrumb, ""); } catch { }

            foreach (var type in typeof(ModEntry).Assembly.GetTypes())
            {
                if (!type.GetCustomAttributes<HarmonyPatch>().Any())
                    continue;

                try { System.IO.File.AppendAllText(breadcrumb, $"patching {type.Name}\n"); } catch { }
                try
                {
                    harmony.CreateClassProcessor(type).Patch();
                    try { System.IO.File.AppendAllText(breadcrumb, "  ok\n"); } catch { }
                }
                catch (Exception ex)
                {
                    try { System.IO.File.AppendAllText(breadcrumb, $"  failed: {ex.Message}\n"); } catch { }
                    Monitor.Log($"Patch failed for {type.Name}: {ex.Message}", LogLevel.Error);
                }
            }
        }

        private void GameLoop_SaveLoaded(object sender, StardewModdingAPI.Events.SaveLoadedEventArgs e)
        {
            genericPortraitList.Clear();
            genericDialogueList.Clear();
        }

        private void GameLoop_GameLaunched(object sender, StardewModdingAPI.Events.GameLaunchedEventArgs e)
        {

            // get Generic Mod Config Menu's API (if it's installed)
            var configMenu = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu is null)
                return;

            // register mod
            configMenu.Register(
                mod: ModManifest,
                reset: () => Config = new ModConfig(),
                save: () => Helper.WriteConfig(Config)
            );

            configMenu.AddBoolOption(
                mod: ModManifest,
                name: () => "Mod Enabled",
                getValue: () => Config.ModEnabled,
                setValue: value => Config.ModEnabled = value
            );

            configMenu.AddBoolOption(
                mod: ModManifest,
                name: () => "Pet Enabled",
                getValue: () => Config.PetEnabled,
                setValue: value => Config.PetEnabled = value
            );

            configMenu.AddBoolOption(
                mod: ModManifest,
                name: () => "Horse Enabled",
                getValue: () => Config.HorseEnabled,
                setValue: value => Config.HorseEnabled = value
            );

            configMenu.AddBoolOption(
                mod: ModManifest,
                name: () => "Junimo Enabled",
                getValue: () => Config.JunimoEnabled,
                setValue: value => Config.JunimoEnabled = value
            );

        }
    }
}
