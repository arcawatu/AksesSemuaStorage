using System.Collections.Generic;

namespace MySNMod.AccessAllStorages.AAS;

internal static class StorageLookUpConstants
{
	public const string STORAGE_GOBJ_NAME_LOCKER = "Locker(Clone)";

	public const string STORAGE_GOBJ_NAME_LOCKER_SMALL = "SmallLocker(Clone)";

	public const string STORAGE_GOBJ_NAME_STORAGE_SMALL = "StorageContainer";

	public const string STORAGE_GOBJ_NAME_LOCKER_CYCLOPS = "submarine_locker_01_door";

	public const string STORAGE_GOBJ_NAME_STORGAE_MODULE_SEAMOTH = "SeamothStorageModule(Clone)";

	public const string STORAGE_GOBJ_NAME_STORGAE_MODULE_EXOSUIT = "Storage";

	public const string STORAGE_PARENT_GOBJ_NAME_WORLD = "SerializerEmptyGameObject";

	public const string STORAGE_PARENT_GOBJ_NAME_BASE = "Base(Clone)";

	public const string STORAGE_PARENT_GOBJ_NAME_SEAMOTH = "SeaMoth(Clone)";

	public const string STORAGE_PARENT_GOBJ_NAME_EXOSUIT = "Exosuit(Clone)";

	public const string STORAGE_PARENT_GOBJ_NAME_CYCLOPS = "Cyclops-MainPrefab(Clone)";

	public static readonly Dictionary<string, StorageType> DICT_NAME_TO_STORAGE_TYPE = new Dictionary<string, StorageType>
	{
		{
			"Locker(Clone)",
			StorageType.Locker
		},
		{
			"SmallLocker(Clone)",
			StorageType.LockerSmall
		},
		{
			"StorageContainer",
			StorageType.StorageSmall
		},
		{
			"submarine_locker_01_door",
			StorageType.LockerCyclops
		},
		{
			"SeamothStorageModule(Clone)",
			StorageType.StorageModuleSeamoth
		},
		{
			"Storage",
			StorageType.StorageModuleExosuit
		}
	};

	public static readonly Dictionary<string, ParentType> DICT_NAME_TO_PARENT_TYPE = new Dictionary<string, ParentType>
	{
		{
			"SerializerEmptyGameObject",
			ParentType.World
		},
		{
			"Base(Clone)",
			ParentType.Base
		},
		{
			"SeaMoth(Clone)",
			ParentType.Seamoth
		},
		{
			"Exosuit(Clone)",
			ParentType.Exosuit
		},
		{
			"Cyclops-MainPrefab(Clone)",
			ParentType.Cyclops
		}
	};

	public static readonly Dictionary<StorageType, TechType> DICT_STORAGE_TYPE_TO_TECH_TYPE = new Dictionary<StorageType, TechType>
	{
		{
			StorageType.Locker,
			TechType.Locker
		},
		{
			StorageType.LockerSmall,
			TechType.SmallLocker
		},
		{
			StorageType.StorageSmall,
			TechType.SmallStorage
		},
		{
			StorageType.LockerCyclops,
			TechType.BasePartitionDoor
		},
		{
			StorageType.StorageModuleSeamoth,
			TechType.VehicleStorageModule
		},
		{
			StorageType.StorageModuleExosuit,
			TechType.VehicleStorageModule
		}
	};
}
