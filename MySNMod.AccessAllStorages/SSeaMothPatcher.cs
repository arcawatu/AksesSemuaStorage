using HarmonyLib;
using MySNMod.AccessAllStorages.AAS;
using MySNMod.Core;

namespace MySNMod.AccessAllStorages;

[HarmonyPatch(typeof(SeaMoth))]
public class SSeaMothPatcher
{
	[HarmonyPatch("OnUpgradeModuleChange")]
	[HarmonyPrefix]
	private static void OnUpgradeModuleChange_Postfix(SeaMoth __instance, object[] __args)
	{
		int num = (int)__args[0];
		TechType techType = (TechType)__args[1];
		bool flag = (bool)__args[2];
		MainPlugin.Logger.Log($"{num}, {techType}, {flag}");
		if (techType == TechType.VehicleStorageModule)
		{
			if (flag)
			{
				StorageCollectorSeamothHelper.Instance.RegisterStorageAdded(__instance, num);
			}
			else
			{
				StorageCollectorSeamothHelper.Instance.UnregisterStorageRemoved(__instance, num);
			}
		}
	}
}
