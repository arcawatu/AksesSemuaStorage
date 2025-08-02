using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MySNMod.AccessAllStorages.AAS;

internal static class StorageTreeBuilder
{
	public static bool IsAnyStorageFound;

	private static bool ShouldIncludeUnknown => ModPlugin.Config.ShouldIncludeUnknown;

	private static float AccessRange => ModPlugin.Config.AccessRange;

	private static bool AccessRangeEnable => AccessRange > 0f;

	public static CraftTree BuildFromCollector()
	{
		Dictionary<ParentType, Dictionary<GameObject, List<StorageData>>> hierarchy = StorageCollector.Instance.Hierarchy;
		IsAnyStorageFound = false;
		StorageNodeBuilder.Clear();
		CraftNode craftNode = new CraftNode("Root");
		CraftNode craftNode2 = StorageNodeBuilder.CreateNodeExpand("Base", TechType.BaseRoom);
		CraftNode craftNode3 = StorageNodeBuilder.CreateNodeExpand("Seamoth", TechType.Seamoth);
		CraftNode craftNode4 = StorageNodeBuilder.CreateNodeExpand("Exosuit", TechType.Exosuit);
		CraftNode craftNode5 = StorageNodeBuilder.CreateNodeExpand("Cyclops", TechType.Cyclops);
		CraftNode craftNode6 = StorageNodeBuilder.CreateNodeExpand("Others", TechType.Signal);
		CraftNode craftNode7 = StorageNodeBuilder.CreateNodeExpand("Unknown");
		foreach (KeyValuePair<ParentType, Dictionary<GameObject, List<StorageData>>> item in hierarchy)
		{
			CraftNode craftNode8 = item.Key switch
			{
				ParentType.World => craftNode6, 
				ParentType.Base => craftNode2, 
				ParentType.Seamoth => craftNode3, 
				ParentType.Exosuit => craftNode4, 
				ParentType.Cyclops => craftNode5, 
				_ => craftNode7, 
			};
			int num = 0;
			List<CraftNode> list = new List<CraftNode>();
			foreach (KeyValuePair<GameObject, List<StorageData>> item2 in item.Value)
			{
				num++;
				_ = item2.Key;
				CraftNode craftNode9 = StorageNodeBuilder.CreateNodeExpand($"{num}", craftNode8.techType0);
				foreach (CraftNode item3 in CreateListEXNodeStorageTypeFlat(CreateListEXNodeStorageType(item2.Value)))
				{
					StorageNodeBuilder.AddNode(craftNode9, item3);
				}
				if (((TreeNode)craftNode9).nodes.Any())
				{
					list.Add(craftNode9);
				}
			}
			if (list.Count == 1)
			{
				foreach (CraftNode item4 in list.First())
				{
					StorageNodeBuilder.AddNode(craftNode8, item4);
				}
				continue;
			}
			foreach (CraftNode item5 in list)
			{
				StorageNodeBuilder.AddNode(craftNode8, item5);
			}
		}
		craftNode.AddNode(craftNode2);
		craftNode.AddNode(craftNode3);
		craftNode.AddNode(craftNode4);
		craftNode.AddNode(craftNode5);
		craftNode.AddNode(craftNode6);
		craftNode.AddNode(craftNode7);
		return new CraftTree("Found Storages", craftNode);
	}

	private static List<CraftNode> CreateListEXNodeStorageType(List<StorageData> listStorageData)
	{
		List<CraftNode> list = new List<CraftNode>();
		CraftNode craftNode = StorageNodeBuilder.CreateNodeExpand("Locker", TechType.Locker);
		CraftNode craftNode2 = StorageNodeBuilder.CreateNodeExpand("Wall Locker", TechType.SmallLocker);
		CraftNode craftNode3 = StorageNodeBuilder.CreateNodeExpand("Waterproof Locker", TechType.SmallStorage);
		CraftNode craftNode4 = StorageNodeBuilder.CreateNodeExpand("Locker Cyclops", TechType.BasePartitionDoor);
		CraftNode craftNode5 = StorageNodeBuilder.CreateNodeExpand("Storage Module", TechType.VehicleStorageModule);
		CraftNode craftNode6 = StorageNodeBuilder.CreateNodeExpand("Unknown");
		foreach (StorageData listStorageDatum in listStorageData)
		{
			if (IsStorageInRange(listStorageDatum))
			{
				CraftNode craftNode7 = craftNode6;
				CraftNode craftNode8 = StorageNodeBuilder.CreateNodeStorage(listStorageDatum);
				craftNode7 = craftNode8.techType0 switch
				{
					TechType.Locker => craftNode, 
					TechType.SmallLocker => craftNode2, 
					TechType.SmallStorage => craftNode3, 
					TechType.BasePartitionDoor => craftNode4, 
					TechType.VehicleStorageModule => craftNode5, 
					_ => craftNode7, 
				};
				if (craftNode7 != craftNode6 || ShouldIncludeUnknown)
				{
					IsAnyStorageFound = true;
					StorageNodeBuilder.AddNode(craftNode7, craftNode8);
				}
			}
		}
		list.Add(craftNode);
		list.Add(craftNode2);
		list.Add(craftNode3);
		list.Add(craftNode4);
		list.Add(craftNode5);
		list.Add(craftNode6);
		return list;
	}

	private static List<CraftNode> CreateListEXNodeStorageTypeFlat(List<CraftNode> nodeStorageTypes)
	{
		List<CraftNode> list = new List<CraftNode>();
		CraftNode craftNode = nodeStorageTypes.Last();
		if (craftNode.childCount > 0)
		{
			CraftNode craftNode2 = StorageNodeBuilder.CreateNodeExpand("Main", TechType.Locker);
			foreach (CraftNode nodeStorageType in nodeStorageTypes)
			{
				if (nodeStorageType == craftNode)
				{
					continue;
				}
				foreach (CraftNode item in nodeStorageType)
				{
					StorageNodeBuilder.AddNode(craftNode2, item);
				}
			}
			if (((TreeNode)craftNode2).nodes.Any())
			{
				craftNode2.techType0 = (((TreeNode)craftNode2).nodes.First() as CraftNode)?.techType0 ?? craftNode2.techType0;
			}
			list.Add(craftNode2);
			list.Add(craftNode);
		}
		else
		{
			foreach (CraftNode nodeStorageType2 in nodeStorageTypes)
			{
				foreach (CraftNode item2 in nodeStorageType2)
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	private static bool IsStorageInRange(StorageData storageData)
	{
		if (!AccessRangeEnable)
		{
			return true;
		}
		Vector3 position = Player.main.transform.position;
		Vector3 position2 = storageData.StorageGameObject.transform.position;
		return Vector3.Distance(position, position2) <= AccessRange;
	}
}
