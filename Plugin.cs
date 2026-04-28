using System;
using HarmonyLib;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace CustomKeycardPatch;

public class Plugin : Plugin<Config>
{
    public override string Name => "CustomKeycardPatch";
    public override string Description => "Quick harmony patch to disable the CKeycard exploit.";
    public override string Author => "z5tm";
    public override Version Version => new Version(1, 0, 0);
    public override Version RequiredApiVersion => new(LabApiProperties.CompiledVersion);
    private static Harmony Harmony;
    
    public static Plugin Instance { get; private set; }

    public override void Enable()
    {
        Instance = this;
        Harmony = new Harmony("com.customkeycardpatch.main");
        Harmony.PatchAll();
    }

    public override void Disable()
    {
        Harmony.UnpatchAll();
        Instance = null!;
    }
}