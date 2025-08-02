using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MySNMod.AccessAllStorages.AAS;

internal class StorageHierarchByParentType : IDisposable
{
	public Dictionary<ParentType, Dictionary<GameObject, List<StorageData>>> Hierarchy { get; private set; } = new Dictionary<ParentType, Dictionary<GameObject, List<StorageData>>>();

	public void Dispose()
	{
		foreach (KeyValuePair<ParentType, Dictionary<GameObject, List<StorageData>>> item in Hierarchy)
		{
			foreach (KeyValuePair<GameObject, List<StorageData>> item2 in item.Value)
			{
				item2.Value?.Clear();
			}
			item.Value?.Clear();
		}
		Hierarchy?.Clear();
		Hierarchy = null;
	}

	public void Add(StorageData sccData)
	{
		if (!sccData.Parent)
		{
			return;
		}
		Dictionary<GameObject, List<StorageData>> value = null;
		Hierarchy.TryGetValue(sccData.ParentType, out value);
		if (value == null)
		{
			List<StorageData> value2 = new List<StorageData> { sccData };
			Dictionary<GameObject, List<StorageData>> value3 = new Dictionary<GameObject, List<StorageData>> { { sccData.Parent, value2 } };
			Hierarchy.Add(sccData.ParentType, value3);
			return;
		}
		List<StorageData> value4 = null;
		value.TryGetValue(sccData.Parent, out value4);
		if (value4 == null)
		{
			List<StorageData> value5 = new List<StorageData> { sccData };
			value.Add(sccData.Parent, value5);
		}
		else
		{
			value4.Add(sccData);
		}
	}

	public void Remove(StorageData sccData)
	{
		bool flag = false;
		ParentType parentType = ParentType.Error;
		foreach (KeyValuePair<ParentType, Dictionary<GameObject, List<StorageData>>> item in Hierarchy)
		{
			GameObject gameObject = null;
			foreach (KeyValuePair<GameObject, List<StorageData>> item2 in item.Value)
			{
				List<StorageData> value = item2.Value;
				flag = value.Remove(sccData);
				if (flag)
				{
					if (!value.Any())
					{
						gameObject = item2.Key;
					}
					break;
				}
			}
			if (gameObject != null)
			{
				item.Value.Remove(gameObject);
			}
			if (!item.Value.Any())
			{
				parentType = item.Key;
			}
			if (flag)
			{
				break;
			}
		}
		if (parentType != ParentType.Error)
		{
			Hierarchy.Remove(parentType);
		}
	}
}
