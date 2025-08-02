using Nautilus.Json;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace MySNMod.AccessAllStorages;

[Menu("AccessAllStorages")]
internal class Config : ConfigFile
{
	[Keybind("Button to Access Storage")]
	public KeyCode KeyAccessStorage = KeyCode.Equals;

	[Slider("Access Range", Min = 0f, Max = 300f, Step = 10f, DefaultValue = 100f, Tooltip = "0 is disable, meaning your access won't be limited by range. If not, then only those within this range will show up for accessing.")]
	public float AccessRange = 100f;

	[Toggle("Allow Access Anywhere?", Tooltip = "If disable, you would be able to access storage only in base or cyclops.")]
	public bool AllowAccessAnywhere = true;

	[Toggle("Include Unknown?", Tooltip = "If enable, other type of storage that are not the main one or not recognized the this mod will be included.")]
	public bool ShouldIncludeUnknown = true;

	[Toggle("Should Auto Close?", Tooltip = "The Storage Access Menu will automatically close when you move away.")]
	public bool ShouldAutoClose = true;

	[Slider("Expand Node Item Icon Size", Min = 1f, Max = 10f, Step = 1f, DefaultValue = 5f)]
	public float ExpandNodeItemIconSize = 5f;

	[Slider("Expand Node Tooltip Scale", Min = 1f, Max = 10f, Step = 1f, DefaultValue = 5f)]
	public float ExpandNodeTooltipScale = 5f;

	[Slider("Storage Node Item Icon Size", Min = 1f, Max = 10f, Step = 1f, DefaultValue = 5f)]
	public float StorageNodeItemIconSize = 5f;

	[Slider("Storage Node Tooltip Scale", Min = 1f, Max = 10f, Step = 1f, DefaultValue = 5f)]
	public float StorageNodeTooltipScale = 5f;

	[Toggle("Should Show Item Name in Storage Node Tooltip?")]
	public bool ShouldShowNameStorageNoodTooltip = true;
}
