using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SeaPower;
using UnityEngine;

namespace SeaPowerHoldCourse;

/// <summary>
/// The turn a ship makes for a missile attack. The game steers to a heading at which every launcher of the missile can reach the
/// target, also when one launcher has the order and could fire already. Here only the launchers that have the order count.
/// The ship then keeps its ordered course while that course is good enough, and turns as little as possible when it is not.
/// </summary>
internal static class FiringTurn
{
    /// <summary>
    /// Mission seconds the same launchers may keep an order without firing. After that something the arcs do not show holds the
    /// missile back, and the game's own turn may clear it.
    /// </summary>
    private const double Patience = 60.0;

    private sealed class Turn
    {
        public List<Vector2> GameArcs, GameFullArcs;
        public readonly List<WeaponSystem> Launchers = new List<WeaponSystem>();
        public double Since;
        public bool Ours;
    }

    // Goes away with the game's own object.
    private static readonly ConditionalWeakTable<AlignUnitToTarget, Turn> turns = new ConditionalWeakTable<AlignUnitToTarget, Turn>();
    private static readonly List<WeaponSystem> holders = new List<WeaponSystem>();
    private static bool failed;

    public static HookFeature Declare() => Rig.Hooks.Add("FiringTurn", HookStage.Load, "ships turn the game's own way")
        .Hook("SeaPower.AlignUnitToTarget", "GetValidHeadingArcs", Type.EmptyTypes, typeof(FiringTurn), prefix: nameof(BeforeHeadings));

    /// <summary>The game asks for the headings to fire from, for each attack of a turning ship.</summary>
    private static void BeforeHeadings(AlignUnitToTarget __instance, ObjectBase ____baseObject)
    {
        if (failed) return;
        try
        {
            if (Applies(__instance, ____baseObject)) Narrow(__instance, ____baseObject);
            else if (turns.TryGetValue(__instance, out Turn turn)) GiveBack(__instance, turn);
        }
        catch (Exception e)
        {
            failed = true;
            Rig.Log.Error("Off until the next start, ships turn the game's own way: " + e);
        }
    }

    // A ship that waits to come into range has no launcher on the order yet: the game's turn stays.
    private static bool Applies(AlignUnitToTarget task, ObjectBase unit) =>
        Settings.Active.Value && !task._isPrep && unit is Vessel ship && (ship.IsPlayerObject || !Settings.OwnShipsOnly.Value)
        && task._ap != null && task._ap._type == Ammunition.Type.Missile && task._firingArcs != null;

    private static void Narrow(AlignUnitToTarget task, ObjectBase ship)
    {
        FindHolders(ship, task._uid);
        // Between two missiles of one order no launcher has it: the last answer stays.
        if (holders.Count == 0) return;
        double now = GameTime.missionElapsedTime;
        Turn turn = turns.GetValue(task, Remember);
        if (!Same(turn.Launchers, holders))
        {
            turn.Launchers.Clear();
            turn.Launchers.AddRange(holders);
            turn.Since = now;
            turn.Ours = false;
        }
        if (now - turn.Since > Patience)
        {
            if (turn.Ours) Rig.Log.Debug(ship.getUIDAndName() + ": no missile left in time, turning the game's own way");
            GiveBack(task, turn);
        }
        else if (!turn.Ours)
        {
            turn.Ours = true;
            UseArcsOf(task, holders);
            Rig.Log.Debug(ship.getUIDAndName() + ": turning only for " + Names(holders));
        }
    }

    private static void FindHolders(ObjectBase ship, int order)
    {
        holders.Clear();
        foreach (WeaponSystemLauncher launcher in ship._obp._launcherWeapons)
            if (launcher._executingEngageTask && launcher._alignmentUID == order && !launcher._isOffline) holders.Add(launcher);
    }

    /// <summary>The game's own sum of arcs, over these launchers only.</summary>
    internal static void UseArcsOf(AlignUnitToTarget task, List<WeaponSystem> launchers)
    {
        // Only written when both sides are free, and then preferred: an old one would win over the new arcs.
        task._fullFiringArcs = null;
        task.CalculateFiringArcs(launchers);
    }

    private static Turn Remember(AlignUnitToTarget task) => new Turn { GameArcs = task._firingArcs, GameFullArcs = task._fullFiringArcs };

    private static void GiveBack(AlignUnitToTarget task, Turn turn)
    {
        if (!turn.Ours) return;
        turn.Ours = false;
        task._firingArcs = turn.GameArcs;
        task._fullFiringArcs = turn.GameFullArcs;
    }

    private static bool Same(List<WeaponSystem> a, List<WeaponSystem> b)
    {
        if (a.Count != b.Count) return false;
        for (int i = 0; i < a.Count; i++)
            if (!ReferenceEquals(a[i], b[i])) return false;
        return true;
    }

    private static string Names(List<WeaponSystem> systems) => string.Join(", ", systems.ConvertAll(s => s._vwp._sectionName));
}
