using System;
using System.Linq;
using CommandSystem;
using CommandSystem.Commands.RemoteAdmin.Inventory;
using HarmonyLib;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;

namespace CustomKeycardPatch;

[HarmonyPatch(typeof(CommandSystem.Commands.RemoteAdmin.Inventory.CustomKeycardCommand), nameof(CustomKeycardCommand.Execute))]
public static class Patch
{
    [HarmonyPrefix]
    public static bool Prefix(CustomKeycardCommand __instance, ArraySegment<string> arguments, ICommandSender sender, out string response, ref bool __result)
    {
        var totalLength = arguments.Sum(arg => arg.Length);

        if (totalLength > Plugin.Instance.Config.MaximumCommandLength)
        {
            if (Plugin.Instance.Config.BanUsersOnAttemptedAbuse)
            {
                Player.Get(sender)?.Ban("Attempted bug exploitation.", (long)Plugin.Instance.Config.BanTime);
                Logger.Warn("Banned player.");
            }
            
            Logger.Warn($"Prevented an attack. Attempted to get player name: \"{Player.Get(sender)?.Nickname}\" + \"{Player.Get(sender)?.UserId}\"");
            response = string.Empty;
            __result = false;
            return false;
        }

        response = string.Empty;
        return true;
    }
}