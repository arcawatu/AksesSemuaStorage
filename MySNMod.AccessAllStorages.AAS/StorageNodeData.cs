using System.Collections.Generic;

namespace MySNMod.AccessAllStorages.AAS;

internal class StorageNodeData
{
	public readonly string Name;

	public readonly Dictionary<TechType, int> ItemGroupCount;

	public Capacity Capacity;

	public StorageNodeData(string name)
	{
		Name = name;
		ItemGroupCount = new Dictionary<TechType, int>();
		Capacity = default(Capacity);
	}

	public StorageNodeData(string name, Dictionary<TechType, int> itemGroupCount, Capacity capacity)
	{
		ItemGroupCount = itemGroupCount;
		Capacity = capacity;
		Name = name;
	}
}
