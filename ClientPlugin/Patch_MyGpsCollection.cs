using HarmonyLib;
using Sandbox.Game.Multiplayer;
using Sandbox.Game.Screens.Helpers;
using Sandbox.Game.World;
using VRage.Platform.Windows.Forms;

namespace Gps2Clipboard
{
    [HarmonyPatch(typeof(MyGpsCollection))]
    // ReSharper disable once UnusedType.Global
    public static class Patch_MyGpsCollection
    {
        // The game has two overloads now. The shorter one only forwards to this one,
        // so patching this one catches every GPS added, whichever overload the caller used.
        [HarmonyPatch(
            "SendAddGpsRequest",
            new[] { typeof(long), typeof(MyGps), typeof(long), typeof(bool), typeof(int) },
            new[] { ArgumentType.Normal, ArgumentType.Ref, ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Normal }
        )]
        [HarmonyPostfix]
        // ReSharper disable once UnusedMember.Global
        public static void Postfix_SendAddGpsRequest(long identityId, ref MyGps gps)
        {
            // only copy GPS if the player created it
            if (MySession.Static.LocalPlayerId == identityId)
            {
                var gpsString = gps.ToString();
                MyClipboardHelper.SetClipboard(gpsString);
            }
        }
    }
}
