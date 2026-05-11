namespace UnlimitedSaves;
using HarmonyLib;

[HarmonyPatch(typeof(MenuPageSaves), nameof(MenuPageSaves.OnDeleteGame))]
public static class AllowManualSaveDelete
{
    public static void Prefix()
    {
        if (!UnlimitedSaves.AllowManualDelete)
        {
            UnlimitedSaves.AllowManualDelete = true;
        }
    }
}