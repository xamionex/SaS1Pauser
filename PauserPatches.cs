using System;
using HarmonyLib;
using ProjectTower.character;
using ProjectTower.director;
using ProjectTower.gameservices;
using ProjectTower.gamestate;
using ProjectTower.hud;
using ProjectTower.map;
using ProjectTower.map.pickups;
using ProjectTower.particles;
using ProjectTower.player;

namespace SaS1Pauser
{
    [HarmonyPatch]
    internal static class PauserPatches
    {
        private static DateTime _unpauseUntil = DateTime.MinValue;

        internal static void RequestUnpause()
        {
            if (SaS1Pauser.UnpauseWhenEquipping == null || !SaS1Pauser.UnpauseWhenEquipping.Value)
                return;

            _unpauseUntil = DateTime.UtcNow.AddSeconds(1.0);
        }

        private static bool IsSettingsLevel(int level)
        {
            switch (level)
            {
                case 19:
                case 20:
                case 21:
                case 28:
                case 30:
                case 31:
                case 32:
                case 34:
                case 35:
                case 36:
                case 37:
                case 38:
                case 39:
                    return true;
                default:
                    return false;
            }
        }

        internal static bool IsPaused()
        {
            if (SaS1Pauser.Instance == null || GameStateManager.gameState != 1)
                return false;

            // An online group pause waits for everyone. While the group is coordinating, a local
            // menu is an input to the group decision, not an immediate pause of this game.
            if (PauserBridge.SyncActive)
                return PauserBridge.NetworkPaused;

            return IsLocallyPaused();
        }

        internal static bool IsLocallyPaused()
        {
            if (SaS1Pauser.Instance == null || GameStateManager.gameState != 1)
                return false;

            if (SaS1Pauser.UnpauseWhenEquipping.Value && DateTime.UtcNow < _unpauseUntil)
                return false;

            Player[] players = PlayerMgr.player;
            if (players == null)
                return false;

            for (int i = 0; i < players.Length; i++)
            {
                Player p = players[i];
                if (p == null || !p.active)
                    continue;

                if (SaS1Pauser.PauseInDialogs.Value)
                {
                    if (p.dialog != null && p.dialog.active)
                        return true;

                    if (p.dialog != null && p.dialog.menuMgr != null && p.dialog.menuMgr.active)
                        return true;

                    if (HUD.IsDialogActive(p))
                        return true;
                }

                if (p.playerInv == null || !p.playerInv.active)
                    continue;

                // The pause menu is hosted by the inventory at selCategory 9. Settings and other
                // MenuLevel submenus share that host, so map them by curLev.
                bool pauseMenu = p.playerInv.selCategory == 9 &&
                                 p.menuMgr != null && p.menuMgr.curLev == 17;
                bool settings = p.playerInv.selCategory == 9 &&
                                p.menuMgr != null && IsSettingsLevel(p.menuMgr.curLev);

                if (SaS1Pauser.PauseInMenu.Value && pauseMenu)
                    return true;

                if (SaS1Pauser.PauseInSettings.Value && settings)
                    return true;

                if (SaS1Pauser.PauseInMenuSubmenus.Value && !pauseMenu && !settings)
                    return true;

                if (SaS1Pauser.PauseInAllMenus.Value)
                    return true;
            }

            return false;
        }

        [HarmonyPatch(typeof(CharEquipment.EquippedLoot), "SetFromInventory")]
        [HarmonyPostfix]
        private static void EquippedLoot_SetFromInventory_Postfix(Character c)
        {
            if (c == null || c.playerIdx < 0)
                return;

            Player[] players = PlayerMgr.player;
            if (players == null || c.playerIdx >= players.Length)
                return;

            Player p = players[c.playerIdx];
            if (p == null || p.playerInv == null || !p.playerInv.active)
                return;

            if (p.dialog != null && p.dialog.active)
                return;

            RequestUnpause();
        }

        [HarmonyPatch(typeof(CharMgr), "Update", typeof(float))]
        [HarmonyPrefix]
        private static bool CharMgr_Update_Prefix()
        {
            if (!IsPaused())
                return true;

            // The inventory toggle uses CharKeys.keyInv. That flag is recomputed every frame by
            // CharKeys.Update, so freezing the whole character update makes the inventory open
            // and close on alternating frames. Keep player key state alive while the world pauses.
            Character[] characters = CharMgr.character;
            if (characters != null)
            {
                for (int i = 0; i < characters.Length; i++)
                {
                    Character c = characters[i];
                    if (c == null || c.playerIdx <= -1)
                        continue;

                    Player p = c.GetPlayer();
                    if (p != null)
                        c.keys.Update(p.gamepadIdx);
                }
            }

            return false;
        }

        [HarmonyPatch(typeof(MapMgr), "Update")]
        [HarmonyPrefix]
        private static bool MapMgr_Update_Prefix()
        {
            return !IsPaused();
        }

        [HarmonyPatch(typeof(GameServicesMgr), "Update")]
        [HarmonyPrefix]
        private static bool GameServicesMgr_Update_Prefix()
        {
            return !IsPaused();
        }

        [HarmonyPatch(typeof(SaltStatueMgr), "Update")]
        [HarmonyPrefix]
        private static bool SaltStatueMgr_Update_Prefix()
        {
            return !IsPaused();
        }

        [HarmonyPatch(typeof(ParticleManager), "UpdateParticles")]
        [HarmonyPrefix]
        private static bool ParticleManager_UpdateParticles_Prefix()
        {
            return !IsPaused();
        }

        [HarmonyPatch(typeof(Water), "Update", new Type[0])]
        [HarmonyPrefix]
        private static bool Water_Update_Prefix()
        {
            return !IsPaused();
        }

        [HarmonyPatch(typeof(MapBlood), "Update")]
        [HarmonyPrefix]
        private static bool MapBlood_Update_Prefix()
        {
            return !IsPaused();
        }
    }
}
