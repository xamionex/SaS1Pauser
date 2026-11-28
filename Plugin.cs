using System;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.NET.Common;
using HarmonyLib;

namespace SaS1Pauser
{
    [BepInPlugin(PluginInfo.PluginGuid, PluginInfo.PluginName, PluginInfo.PluginVersion)]
    [BepInDependency("amione.SaS1ModOptions", BepInDependency.DependencyFlags.SoftDependency)]
    public class SaS1Pauser : BasePlugin
    {
        internal static SaS1Pauser Instance;

        internal static ConfigEntry<bool> PauseInMenu;
        internal static ConfigEntry<bool> PauseInSettings;
        internal static ConfigEntry<bool> PauseInMenuSubmenus;
        internal static ConfigEntry<bool> PauseInAllMenus;
        internal static ConfigEntry<bool> PauseInDialogs;
        internal static ConfigEntry<bool> UnpauseWhenEquipping;

        public override void Load()
        {
            Instance = this;

            PauseInMenu = Config.Bind("Pause", "PauseInMenu", true,
                "Pause the game world while the in-game pause menu is open.");
            PauseInSettings = Config.Bind("Pause", "PauseInSettings", true,
                "Pause the game world while a settings screen opened from the pause menu is active.");
            PauseInMenuSubmenus = Config.Bind("Pause", "PauseInMenuSubmenus", true,
                "Pause the game world while an inventory tab or another submenu of the pause menu is active.");
            PauseInAllMenus = Config.Bind("Pause", "PauseInAllMenus", false,
                "Pause the game world while any inventory-hosted menu is active. NPC dialogs are controlled separately.");
            PauseInDialogs = Config.Bind("Pause", "PauseInDialogs", true,
                "Pause the game world while an NPC dialog or modal prompt is open.");
            UnpauseWhenEquipping = Config.Bind("Pause", "UnpauseWhenEquipping", false,
                "Temporarily resume the game for one real-time second when an item is equipped in the inventory, so the equip animation can play. When off, the animation waits until the menu closes.");
            Config.Remove(new ConfigDefinition("Pause", "PauseInMenus"));

            var modOptionsType = Type.GetType("SaS1ModOptions.SaS1ModOptions, amione.SaS1ModOptions");
            if (modOptionsType != null)
            {
                TryRegisterModOptions();
                Log.LogInfo("Registered configs with SaS1ModOptions.");
            }
            else
            {
                Log.LogInfo("SaS1ModOptions not present, config file only.");
            }

            HarmonyInstance.PatchAll();
            Log.LogInfo(PluginInfo.PluginName + " v" + PluginInfo.PluginVersion + " loaded.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void TryRegisterModOptions()
        {
            SaS1ModOptions.SaS1ModOptions.RegisterConfig(PauseInMenu, "Pauser", "Pause", "Pause In Menu", 1);
            SaS1ModOptions.SaS1ModOptions.RegisterConfig(PauseInSettings, "Pauser", "Pause", "Pause In Settings", 2);
            SaS1ModOptions.SaS1ModOptions.RegisterConfig(PauseInMenuSubmenus, "Pauser", "Pause",
                "Pause In Menu Submenus", 3);
            SaS1ModOptions.SaS1ModOptions.RegisterConfig(PauseInAllMenus, "Pauser", "Pause",
                "Pause In All Menus", 4);
            SaS1ModOptions.SaS1ModOptions.RegisterConfig(PauseInDialogs, "Pauser", "Pause", "Pause In Dialogs", 5);
            SaS1ModOptions.SaS1ModOptions.RegisterConfig(UnpauseWhenEquipping, "Pauser", "Pause",
                "Unpause When Equipping", 6);
        }

        public override bool Unload()
        {
            HarmonyInstance.UnpatchSelf();
            return true;
        }
    }
}
