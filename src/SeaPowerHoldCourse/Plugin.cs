using System.Runtime.CompilerServices;
using AnchorChain;

namespace SeaPowerHoldCourse;

/// <summary>Entry point, run by Keel. The start itself is R.A.T.S. Rigging's, which Keel starts first (the dependency).</summary>
[ACPlugin(Guid, Name, Version)]
[ACDependency("dev.sewerlabs.seapowerrigging", "1.0.0", null)]
public class Plugin : IAnchorChainMod
{
    public const string Guid = "dev.sewerlabs.seapowerholdcourse";
    public const string Name = "R.A.T.S. Hold Course";
    public const string Version = "0.1.0";

    public void TriggerEntryPoint() => Start();

    // Apart from the entry point, so this class has no Rigging type in it and loads on its own.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Start() => Rig.Start<Host>(Settings.Bind, Declare);

    private static void Declare()
    {
        FiringTurn.Declare();
        Rig.Options.Declare("Hold Course", Settings.Rows);
    }
}
