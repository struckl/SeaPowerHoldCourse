using BepInEx.Configuration;

namespace SeaPowerHoldCourse;

/// <summary>BepInEx config at BepInEx/config/dev.sewerlabs.seapowerholdcourse.cfg, also on the mod's Options tab.</summary>
internal static class Settings
{
    public static ConfigEntry<bool> Active, OwnShipsOnly;

    public static void Bind(ConfigFile file)
    {
        Active = file.Bind("2. Turning", "Turn only as far as needed", true,
            "A ship attacking with missiles turns only until the launcher that has the order can fire. Off: the game's own turning. Applies at once.");
        OwnShipsOnly = file.Bind("2. Turning", "Only for your own ships", false,
            "On: ships you do not command turn the game's own way. Off: every ship does it. Applies at once.");
    }

    public static void Rows(OptionsBuilder rows)
    {
        rows.Check("Turn only as far as needed", Active,
            "Missile attacks: the ship keeps your course while the launcher that has the order can reach the target. Off: the game's own turning.");
        rows.Check("Only for your own ships", OwnShipsOnly, "Ships you do not command turn the game's own way. Off: every ship does it.");
    }
}
