global using Rats.Rigging;
using System;
using BepInEx.Configuration;

namespace SeaPowerHoldCourse;

/// <summary>This mod's R.A.T.S. Rigging object and its parts, for the code that is not handed one.</summary>
internal static class Rig
{
    public static RigMod Mod { get; private set; }

    public static RigLog Log => Mod.Log;

    public static RigHooks Hooks => Mod.Hooks;

    public static RigOptions Options => Mod.Options;

    /// <summary>The mod's start, from Plugin: makes the mod's Rigging object, then starts the mod.</summary>
    public static void Start<THost>(Action<ConfigFile> bindSettings, Action declareHooks) where THost : RigHost
    {
        Mod = RigMod.Create(new RigInfo(Plugin.Guid, Plugin.Name, Plugin.Version, "SeaPowerHoldCourse", typeof(Plugin).Assembly));
        Mod.Start<THost>(bindSettings, declareHooks);
    }
}
