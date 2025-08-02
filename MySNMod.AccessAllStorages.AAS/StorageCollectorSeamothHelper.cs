using System;
using System.Collections.Generic;

namespace MySNMod.AccessAllStorages.AAS;

internal class StorageCollectorSeamothHelper : IDisposable
{
	private struct LookUpKey
	{
		public SeaMoth RefSeaMoth;

		public int SlotIDStorage;

		public LookUpKey(SeaMoth refSeaMoth, int slotIDStorage)
		{
			RefSeaMoth = refSeaMoth;
			SlotIDStorage = slotIDStorage;
		}
	}

	private static StorageCollectorSeamothHelper _Instance;

	private Dictionary<LookUpKey, StorageData> _DictLookupStorage = new Dictionary<LookUpKey, StorageData>();

	public static StorageCollectorSeamothHelper Instance
	{
		get
		{
			return _Instance ?? (_Instance = new StorageCollectorSeamothHelper());
		}
		set
		{
			_Instance = value;
		}
	}

	public void Dispose()
	{
		_DictLookupStorage?.Clear();
		_DictLookupStorage = null;
	}

	public void RegisterStorageAdded(SeaMoth seamoth, int slotID)
	{
		InventoryItem slotItem = seamoth.GetSlotItem(slotID);
		if (slotItem == null)
		{
			return;
		}
		Pickupable item = slotItem.item;
		if (item.GetTechType() == TechType.VehicleStorageModule)
		{
			SeamothStorageContainer component = item.GetComponent<SeamothStorageContainer>();
			StorageData storageData = StorageCollector.Instance.Register(component);
			if (storageData != null)
			{
				LookUpKey key = new LookUpKey(seamoth, slotID);
				_DictLookupStorage.Add(key, storageData);
			}
		}
	}

	public void UnregisterStorageRemoved(SeaMoth seamoth, int slotID)
	{
		LookUpKey key = new LookUpKey(seamoth, slotID);
		_DictLookupStorage.TryGetValue(key, out var value);
		StorageCollector.Instance.Unregister(value);
		_DictLookupStorage.Remove(key);
	}
}
