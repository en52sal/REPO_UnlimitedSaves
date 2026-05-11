namespace UnlimitedSaves;
using HarmonyLib;

[HarmonyPatch(typeof(StatsManager), nameof(StatsManager.SaveFileDelete))]
public static class PreventAutoSaveDelete
{
    public static bool Prefix(string saveFileName)
    {
        if (!UnlimitedSaves.AllowManualDelete)
        {
            UnlimitedSaves.Logger.LogInfo("Blocked auto delete '" + saveFileName + "'");
            return false;
        }
        return true;
    }

    public static void Postfix()
    {
        if (UnlimitedSaves.AllowManualDelete)
        {
            UnlimitedSaves.AllowManualDelete = false;
        }
    }
}