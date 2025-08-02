using System;
using System.Linq;
using System.Reflection;
using MySNMod.AccessAllStorages.AAS;

namespace MySNMod.AccessAllStorages;

internal static class uGUI_CraftingMenuPatcherHelper
{
	public static bool HasAASControllerAsClient(uGUI_CraftingMenu __instance)
	{
		return __instance._client as AASController;
	}

	public static MethodBase GetMethodBase(string methodName)
	{
		return typeof(uGUI_CraftingMenu).GetMethods(BindingFlags.Instance | BindingFlags.NonPublic).FirstOrDefault((MethodInfo m) => m.Name.EndsWith(methodName, StringComparison.Ordinal));
	}
}
