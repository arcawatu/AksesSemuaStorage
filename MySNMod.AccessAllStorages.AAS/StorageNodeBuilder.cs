using System;
using System.Collections.Generic;

namespace MySNMod.AccessAllStorages.AAS;

internal static class StorageNodeBuilder
{
	private static readonly Dictionary<string, StorageNodeData> _STORAGE_NODE_DATA_COLLECTION = new Dictionary<string, StorageNodeData>();

	public static void Clear()
	{
		_STORAGE_NODE_DATA_COLLECTION.Clear();
	}

	public static StorageNodeData GetStorageNodeData(string id)
	{
		if (!_STORAGE_NODE_DATA_COLLECTION.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	public static void AddNode(CraftNode parentNode, CraftNode childNode)
	{
		parentNode.AddNode(childNode);
		UpdateStorageNodeDataCollection(parentNode, childNode);
	}

	public static CraftNode CreateNodeExpand(string name, TechType techType = TechType.None)
	{
		string text = Guid.NewGuid().ToString();
		CraftNode result = new CraftNode(text, TreeAction.Expand, techType);
		StorageNodeData value = new StorageNodeData(name);
		_STORAGE_NODE_DATA_COLLECTION.Add(text, value);
		return result;
	}

	public static CraftNode CreateNodeStorage(StorageData storageData)
	{
		StorageType type = storageData.Type;
		TechType value;
		TechType techType = (StorageLookUpConstants.DICT_STORAGE_TYPE_TO_TECH_TYPE.TryGetValue(type, out value) ? value : storageData.TechType);
		UpdateStorageNodeDataCollection(storageData);
		return new CraftNode(storageData.InstanceID.ToString(), TreeAction.None, techType);
	}

	private static void UpdateStorageNodeDataCollection(StorageData storageData)
	{
		Dictionary<TechType, int> existingItems = storageData.GetExistingItems();
		Capacity capacity = storageData.CalculateCapacity();
		StorageNodeData value = new StorageNodeData(storageData.UpdateLabel(), existingItems, capacity);
		_STORAGE_NODE_DATA_COLLECTION.Add(storageData.InstanceID.ToString(), value);
	}

	private static void UpdateStorageNodeDataCollection(CraftNode parentNode, CraftNode childNode)
	{
		if (parentNode == null || childNode == null)
		{
			return;
		}
		StorageNodeData storageNodeData = GetStorageNodeData(childNode.id);
		if (storageNodeData == null)
		{
			return;
		}
		StorageNodeData storageNodeData2 = GetStorageNodeData(parentNode.id);
		if (storageNodeData2 == null)
		{
			return;
		}
		Dictionary<TechType, int> itemGroupCount = storageNodeData.ItemGroupCount;
		Dictionary<TechType, int> itemGroupCount2 = storageNodeData2.ItemGroupCount;
		foreach (KeyValuePair<TechType, int> item in itemGroupCount)
		{
			if (itemGroupCount2.ContainsKey(item.Key))
			{
				itemGroupCount2[item.Key] += item.Value;
			}
			else
			{
				itemGroupCount2[item.Key] = item.Value;
			}
		}
		storageNodeData2.Capacity += storageNodeData.Capacity;
	}
}
