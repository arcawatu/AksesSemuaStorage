using BepInEx.Logging;
using MySNMod.Core;
using UnityEngine;

namespace MySNMod.AccessAllStorages.AAS;

internal static class StorageContainerCollectorDataFactory
{
	public static StorageData Create(MonoBehaviour storageMB)
	{
		if (!storageMB)
		{
			return null;
		}
		GameObject gameObject = storageMB.gameObject;
		StorageType type = DetermineType(gameObject);
		GameObject gameObject2 = FindKnownParent(gameObject);
		ParentType parentType = DetermineParentType(gameObject2);
		int instanceID = gameObject.GetInstanceID();
		ItemsContainer itemsContainer = GettingItemsContainer(storageMB);
		if (itemsContainer == null)
		{
			return null;
		}
		TechType techType = GetTechType(gameObject);
		string label = FindDisplayLabelText(gameObject, type);
		return new StorageData(storageMB, gameObject, type, gameObject2, parentType, itemsContainer, instanceID, techType, label);
	}

	private static TechType GetTechType(GameObject storageGameObject)
	{
		TechTag component = storageGameObject.GetComponent<TechTag>();
		if (!component)
		{
			return TechType.None;
		}
		return component.type;
	}

	private static StorageType DetermineType(GameObject storageGObj)
	{
		if (!StorageLookUpConstants.DICT_NAME_TO_STORAGE_TYPE.TryGetValue(storageGObj.name, out var value))
		{
			return StorageType.Unknown;
		}
		return value;
	}

	private static GameObject FindKnownParent(GameObject storageGObj)
	{
		Transform parent = storageGObj.transform.parent;
		Transform transform = parent;
		while (transform != null)
		{
			if (StorageLookUpConstants.DICT_NAME_TO_PARENT_TYPE.ContainsKey(transform.name))
			{
				return transform.gameObject;
			}
			transform = transform.parent;
		}
		return parent.gameObject;
	}

	private static ParentType DetermineParentType(GameObject parentGObj)
	{
		if (!parentGObj)
		{
			return ParentType.Unknown;
		}
		if (!StorageLookUpConstants.DICT_NAME_TO_PARENT_TYPE.TryGetValue(parentGObj.name, out var value))
		{
			return ParentType.Unknown;
		}
		return value;
	}

	public static string FindDisplayLabelText(GameObject storageGameObject, StorageType type)
	{
		if (type != StorageType.Unknown)
		{
			return FindDisplayLabelText(storageGameObject, type, type.ToString());
		}
		string text = storageGameObject.name;
		if (text.EndsWith("(Clone)"))
		{
			text = text.Replace("(Clone)", "");
		}
		return FindDisplayLabelText(storageGameObject, type, text);
	}

	private static string FindDisplayLabelText(GameObject storageGameObject, StorageType type, string defaultName)
	{
		uGUI_SignInput uGUI_SignInput = null;
		uGUI_SignInput = ((type != StorageType.StorageSmall) ? storageGameObject.GetComponentInChildren<uGUI_SignInput>(includeInactive: true) : storageGameObject.transform.parent.GetComponentInChildren<uGUI_SignInput>(includeInactive: true));
		if (!uGUI_SignInput)
		{
			return defaultName;
		}
		return uGUI_SignInput.text;
	}

	private static ItemsContainer GettingItemsContainer(MonoBehaviour storageMB)
	{
		StorageContainer storageContainer = storageMB as StorageContainer;
		SeamothStorageContainer seamothStorageContainer = storageMB as SeamothStorageContainer;
		if ((bool)storageContainer)
		{
			return storageContainer.container;
		}
		if ((bool)seamothStorageContainer)
		{
			return seamothStorageContainer.container;
		}
		MainPlugin.Logger.Log("Can't cast to a correct storage type from " + storageMB.name, "Default", LogLevel.Error);
		return null;
	}
}
