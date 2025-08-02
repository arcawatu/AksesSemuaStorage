using System.Reflection;
using HarmonyLib;

namespace MySNMod.AccessAllStorages;

[HarmonyPatch]
internal static class uGUI_CraftingMenuPatcher_OnPointerEnter
{
	private static MethodBase TargetMethod()
	{
		return uGUI_CraftingMenuPatcherHelper.GetMethodBase("OnPointerEnter");
	}

	[HarmonyPostfix]
	private static void OnPointerEnter_Postfix(uGUI_CraftingMenu __instance, object[] __args)
	{
		if (uGUI_CraftingMenuPatcherHelper.HasAASControllerAsClient(__instance))
		{
			uGUI_ItemIcon uGUI_ItemIcon = (uGUI_ItemIcon)__args[0];
			uGUI_CraftingMenu.Node node = __instance.GetNode(uGUI_ItemIcon);
			if (node != null && node.action == TreeAction.None)
			{
				uGUI_ItemIcon.SetBackgroundSprite(uGUI_CraftingMenu.craftHovered);
			}
		}
	}
}
