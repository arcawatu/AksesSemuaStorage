using HarmonyLib;
using MySNMod.AccessAllStorages.AAS;

namespace MySNMod.AccessAllStorages;

[HarmonyPatch(typeof(uGUI_CraftingMenu))]
internal class uGUI_CraftingMenuPatcher
{
	[HarmonyPatch("Action")]
	[HarmonyPrefix]
	private static bool Action_Prefix(uGUI_CraftingMenu __instance, ref uGUI_CraftingMenu.Node sender)
	{
		if (!uGUI_CraftingMenuPatcherHelper.HasAASControllerAsClient(__instance) || sender.action == TreeAction.Expand)
		{
			return true;
		}
		(__instance._client as AASController).NodeAction(sender);
		return false;
	}

	[HarmonyPatch("CreateIcon")]
	[HarmonyPostfix]
	private static void CreateIcon_Postfix(uGUI_CraftingMenu __instance, object[] __args)
	{
		if (uGUI_CraftingMenuPatcherHelper.HasAASControllerAsClient(__instance))
		{
			uGUI_CraftingMenu.Node node = (uGUI_CraftingMenu.Node)__args[0];
			(__instance._client as AASController).PostCreateIcon(node);
		}
	}

	[HarmonyPatch("OnSelect")]
	[HarmonyPostfix]
	private static void OnSelect_Postfix(uGUI_CraftingMenu __instance)
	{
		if (uGUI_CraftingMenuPatcherHelper.HasAASControllerAsClient(__instance))
		{
			(__instance._client as AASController).PostOnSelect();
		}
	}

	[HarmonyPatch("OnDeselect")]
	[HarmonyPrefix]
	private static void OnDeselect_Prefix(uGUI_CraftingMenu __instance)
	{
		if (uGUI_CraftingMenuPatcherHelper.HasAASControllerAsClient(__instance))
		{
			(__instance._client as AASController).PreOnDeselect();
		}
	}
}
