using HarmonyLib;
using MySNMod.AccessAllStorages.AAS;

namespace MySNMod.AccessAllStorages;

[HarmonyPatch(typeof(Player))]
public class PlayerPatcher
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	private static void Awake_Postfix(Player __instance)
	{
		__instance.gameObject.EnsureComponent<AASController>();
	}
}
