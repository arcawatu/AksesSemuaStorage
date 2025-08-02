using BepInEx;
using MySNMod.Core;

namespace MySNMod.AccessAllStorages;

[BepInPlugin("AccessAllStorages.mod", "AccessAllStorages", "0.4.1")]
internal class ModPlugin : MainPlugin
{
	public const string VERSION = "0.4.1";

	public const string GUID = "AccessAllStorages.mod";

	public const string MODULE_NAME = "AccessAllStorages";

	public new static Config Config { get; private set; }

	public void Start()
	{
		Initialize<Config>("AccessAllStorages.mod");
		Config = MainPlugin.Config as Config;
		HarmonyInstance.PatchAll();
		DebugTag.Add(MainPlugin.Logger);
	}
}
