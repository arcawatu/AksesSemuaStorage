using System.Collections.Generic;
using System.Text;
using MySNMod.Core;

namespace MySNMod.AccessAllStorages.AAS;

internal static class AASTooltipFactory
{
	private static float ExpandNodeItemIconSize => ModUtils.MapRangeInputToOutput(ModPlugin.Config.ExpandNodeItemIconSize, 1f, 10f, 25f, 50f);

	private static float ExpandNodeTooltipScale => ModUtils.MapRangeInputToOutput(ModPlugin.Config.ExpandNodeTooltipScale, 1f, 10f, 0.0012f, 0.0023f);

	private static float StorageNodeItemIconSize => ModUtils.MapRangeInputToOutput(ModPlugin.Config.StorageNodeItemIconSize, 1f, 10f, 70f, 120f);

	private static float StorageNodeTooltipScale => ModUtils.MapRangeInputToOutput(ModPlugin.Config.StorageNodeTooltipScale, 1f, 10f, 0.0009f, 0.0015f);

	private static bool ShouldShowNameStorageNoodTooltip => ModPlugin.Config.ShouldShowNameStorageNoodTooltip;

	public static void CreateToolTip(uGUI_CraftingMenu.Node node, TooltipData data)
	{
		StorageNodeData storageNodeData = StorageNodeBuilder.GetStorageNodeData(node.id);
		if (storageNodeData != null)
		{
			if (node.action == TreeAction.Expand)
			{
				TooltipFactory.CraftNode(storageNodeData.Name, node.expanded, data);
				WriteCapacity(storageNodeData.Capacity, data.prefix);
				WriteContainItems(storageNodeData.ItemGroupCount, data.icons);
				GUITooltipController.SetIconSize(ExpandNodeItemIconSize);
				GUITooltipController.SetScaleFactor(ExpandNodeTooltipScale);
			}
			else
			{
				TooltipFactory.WriteTitle(data.prefix, storageNodeData.Name);
				WriteCapacity(storageNodeData.Capacity, data.prefix);
				WriteContainItems(storageNodeData.ItemGroupCount, data.icons, ShouldShowNameStorageNoodTooltip);
				TooltipFactory.WriteAction(data.postfix, TooltipFactory.stringButton0, "Open");
				GUITooltipController.SetIconSize(StorageNodeItemIconSize);
				GUITooltipController.SetScaleFactor(StorageNodeTooltipScale);
			}
		}
	}

	private static void WriteCapacity(Capacity capacity, StringBuilder sb)
	{
		if (sb.Length > 0)
		{
			sb.Append('\n');
		}
		string arg = $"{capacity.Use} / {capacity.Total}";
		string arg2 = (capacity.IsFull ? "#E43B38FF" : "#54D670FF");
		sb.AppendFormat("<size=20><color={0}>{1}</color></size>", arg2, arg);
	}

	private static void WriteContainItems(Dictionary<TechType, int> dictItemCount, List<TooltipIcon> icons, bool shouldWriteName = false)
	{
		if (dictItemCount == null || icons == null)
		{
			return;
		}
		CraftData.TechData techData = new CraftData.TechData
		{
			_ingredients = new CraftData.Ingredients()
		};
		foreach (KeyValuePair<TechType, int> item in dictItemCount)
		{
			techData._ingredients.Add(item.Key, item.Value);
		}
		int ingredientCount = techData.ingredientCount;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < ingredientCount; i++)
		{
			stringBuilder.Length = 0;
			IIngredient ingredient = techData.GetIngredient(i);
			TechType techType = ingredient.techType;
			int amount = ingredient.amount;
			Atlas.Sprite sprite = SpriteManager.Get(techType);
			stringBuilder.Append("<color=#94DE00FF>");
			if (shouldWriteName)
			{
				string orFallback = Language.main.GetOrFallback(TooltipFactory.techTypeIngredientStrings.Get(techType), techType);
				stringBuilder.Append(orFallback + " ");
			}
			if (amount > 0)
			{
				stringBuilder.Append("x");
				stringBuilder.Append(amount);
			}
			stringBuilder.Append("</color>");
			icons.Add(new TooltipIcon(sprite, stringBuilder.ToString()));
		}
	}
}
