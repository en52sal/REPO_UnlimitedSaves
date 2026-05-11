using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UnlimitedSaves;

[BepInPlugin("endersaltz.UnlimitedSaves", "UnlimitedSaves", "1.0")]
public class UnlimitedSaves : BaseUnityPlugin
{
    internal static bool AllowManualDelete { get; set; } = false;
    internal static UnlimitedSaves Instance { get; private set; } = null!;
    internal new static ManualLogSource Logger => Instance._logger;
    private ManualLogSource _logger => base.Logger;
    internal Harmony? Harmony { get; set; }

    private void Awake()
    {
        Instance = this;

        // Prevent the plugin from being deleted
        this.gameObject.transform.parent = null;
        this.gameObject.hideFlags = HideFlags.HideAndDontSave;

        Harmony.CreateAndPatchAll(typeof(RemoveSaves).Assembly);

        Logger.LogInfo($"{Info.Metadata.GUID} v{Info.Metadata.Version} has loaded!");
    }
}
    