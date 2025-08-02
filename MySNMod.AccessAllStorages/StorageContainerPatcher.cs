using HarmonyLib;
using MySNMod.AccessAllStorages.AAS;

namespace MySNMod.AccessAllStorages;

[HarmonyPatch(typeof(StorageContainer))]
public class StorageContainerPatcher
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	private static void Awake_Postfix(StorageContainer __instance)
	{
		__instance.gameObject.EnsureComponent<StorageLifeTimeMonitor>().RefStorageMB = __instance;
	}
}
