using HarmonyLib;
using Verse;

namespace MyRimWorldMod;

[StaticConstructorOnStartup]
public static class ModInit
{
    static ModInit()
    {
        // The Harmony id only needs to be unique; convention is the mod's packageId.
        // The assembly is named through a type of ours: Harmony 3 obsoletes the
        // parameterless PatchAll() (its caller detection can fail after inlining or tail
        // calls), and Assembly.GetExecutingAssembly() has returned Harmony's own assembly
        // from a constructor another mod patched (HarmonyRimWorld #52).
        new Harmony("yourname.myrimworldmod").PatchAll(typeof(ModInit).Assembly);
        Log.Message("[MyRimWorldMod] Mod loaded.");
    }
}
