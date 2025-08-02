	using System;
	using System.Collections.Generic;
	using BepInEx.Logging;
	using MySNMod.Core;
	using UnityEngine;

	namespace MySNMod.AccessAllStorages.AAS;

	internal class StorageCollector : IDisposable
	{
		private static StorageCollector _Instance;

		private Dictionary<int, StorageData> _DictLookupStorageData = new Dictionary<int, StorageData>();

		private StorageHierarchByParentType _StorageHierarchy = new StorageHierarchByParentType();

		public static StorageCollector Instance
		{
			get
			{
				return _Instance ?? (_Instance = new StorageCollector());
			}
			set
			{
				_Instance = value;
			}
		}

		public Dictionary<ParentType, Dictionary<GameObject, List<StorageData>>> Hierarchy => _StorageHierarchy.Hierarchy;

		public StorageData Register(MonoBehaviour storageMB)
		{
			if (!storageMB)
			{
				return null;
			}
			StorageData storageData = StorageContainerCollectorDataFactory.Create(storageMB);
			if (storageData == null)
			{
				return null;
			}
			if (_DictLookupStorageData.ContainsKey(storageData.InstanceID))
			{
				MainPlugin.Logger.Log($"Attempt to add duplicated storage, Instance ID already exist: {storageData.InstanceID}", "Default", LogLevel.Warning);
				return null;
			}
			MainPlugin.Logger.Log("Register Storage: " + storageData.StorageGameObject.name + ", " + $"StorageType: {storageData.Type}, " + "Parent: " + storageData.Parent.name + ", " + $"ParentType: {storageData.ParentType}, " + "ItemsContainer: " + storageData.ItemsContainer._label + ", " + $"InstanceID: {storageData.InstanceID}, " + "Label: " + storageData.Label);
			_DictLookupStorageData.Add(storageData.InstanceID, storageData);
			_StorageHierarchy.Add(storageData);
			return storageData;
		}

		public bool Unregister(StorageData storageData)
		{
			if (storageData == null)
			{
				return false;
			}
			MainPlugin.Logger.Log("Unregister: " + storageData.StorageGameObject.name);
			_StorageHierarchy.Remove(storageData);
			_DictLookupStorageData.Remove(storageData.InstanceID);
			return true;
		}

		public bool Unregister(MonoBehaviour storageMB)
		{
			if (storageMB == null)
			{
				return false;
			}
			int instanceID = storageMB.gameObject.GetInstanceID();
			_DictLookupStorageData.TryGetValue(instanceID, out var value);
			if (value == null)
			{
				return false;
			}
			_StorageHierarchy.Remove(value);
			_DictLookupStorageData.Remove(value.InstanceID);
			return true;
		}

		public StorageData Lookup(string stringInstanceID)
		{
			if (!int.TryParse(stringInstanceID, out var result))
			{
				return null;
			}
			return Lookup(result);
		}

		public StorageData Lookup(int instanceID)
		{
			_DictLookupStorageData.TryGetValue(instanceID, out var value);
			return value;
		}

		private StorageCollector()
		{
			MainPlugin.Logger.Log("Instance of StorageCollector is created");
		}

		public void Dispose()
		{
			_StorageHierarchy?.Dispose();
			_DictLookupStorageData?.Clear();
			_StorageHierarchy = null;
			_DictLookupStorageData = null;
		}
	}
