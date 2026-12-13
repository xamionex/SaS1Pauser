namespace SaS1Pauser
{
    /// <summary>
    /// Public entry point for other mods. SaSTogether syncs a machine-wide pause through
    /// <see cref="NetworkPaused"/> and reads this player's own menu/dialog state through
    /// <see cref="IsLocallyPaused"/>.
    /// </summary>
    public static class PauserBridge
    {
        /// <summary>Set by another mod to pause this game while the group is paused.</summary>
        public static bool NetworkPaused;

        /// <summary>Set while an online group pause is coordinating. Local menus wait for everyone.</summary>
        public static bool SyncActive;

        public static bool IsLocallyPaused() => PauserPatches.IsLocallyPaused();
    }
}
