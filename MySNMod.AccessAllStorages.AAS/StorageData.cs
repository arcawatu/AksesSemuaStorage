using System.Collections.Generic;
using UnityEngine;

namespace MySNMod.AccessAllStorages.AAS;

internal class StorageData
{
	public readonly MonoBehaviour StorageMB;

	public readonly GameObject StorageGameObject;

	public readonly StorageType Type;

	public readonly GameObject Parent;

	public readonly ParentType ParentType;

	public readonly ItemsContainer ItemsContainer;

	public readonly int InstanceID;

	public readonly TechType TechType;

	public string Label;

	public StorageData(MonoBehaviour storageMb, GameObject storageGameObject, StorageType type, GameObject parent, ParentType parentType, ItemsContainer itemsContainer, int instanceID, TechType techType, string label)
	{
		StorageMB = storageMb;
		StorageGameObject = storageGameObject;
		Type = type;
		Parent = parent;
		ParentType = parentType;
		ItemsContainer = itemsContainer;
		InstanceID = instanceID;
		Label = label;
		TechType = techType;
	}

	public string UpdateLabel()
	{
		Label = StorageContainerCollectorDataFactory.FindDisplayLabelText(StorageGameObject, Type);
		return Label;
	}

	public Capacity CalculateCapacity()
	{
		int num = 0;
		int num2 = 0;
		num2 += ItemsContainer.sizeX * ItemsContainer.sizeY;
		foreach (KeyValuePair<TechType, ItemsContainer.ItemGroup> item in ItemsContainer._items)
		{
			ItemsContainer.ItemGroup value = item.Value;
			num += value.height * value.width * value.items.Count;
		}
		return new Capacity(num, num2);
	}

	public Dictionary<TechType, int> GetExistingItems()
	{
		Dictionary<TechType, int> dictionary = new Dictionary<TechType, int>();
		foreach (KeyValuePair<TechType, ItemsContainer.ItemGroup> item in ItemsContainer._items)
		{
			dictionary.Add(item.Key, item.Value.items.Count);
		}
		return dictionary;
	}
}
