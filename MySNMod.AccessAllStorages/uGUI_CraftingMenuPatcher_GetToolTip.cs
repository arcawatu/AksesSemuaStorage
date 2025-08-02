using System.Reflection;
using HarmonyLib;
using MySNMod.AccessAllStorages.AAS;

namespace MySNMod.AccessAllStorages;

[HarmonyPatch]
internal static class uGUI_CraftingMenuPatcher_GetToolTip
{
	private static MethodBase TargetMethod()
	{
		return uGUI_CraftingMenuPatcherHelper.GetMethodBase("GetTooltip");
	}

	[HarmonyPrefix]
	private static bool GetTooltip_Prefix(uGUI_CraftingMenu __instance, object[] __args)
	{
		if (!uGUI_CraftingMenuPatcherHelper.HasAASControllerAsClient(__instance))
		{
			return true;
		}
		AASController obj = (AASController)__instance._client;
		uGUI_ItemIcon icon = (uGUI_ItemIcon)__args[0];
		TooltipData data = (TooltipData)__args[1];
		uGUI_CraftingMenu.Node node = __instance.GetNode(icon);
		obj.CreateToolTip(node, data);
		return false;
	}
}
