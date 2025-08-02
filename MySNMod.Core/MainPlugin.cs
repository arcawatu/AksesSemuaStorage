using BepInEx;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Json;

namespace MySNMod.Core;

public abstract class MainPlugin : BaseUnityPlugin
{
	protected Harmony HarmonyInstance;

	public new static ModLogger Logger { get; private set; }

	public static LogLimiter LogLimiter { get; private set; }

	public new static ConfigFile Config { get; private set; }

	protected void Initialize<T>(string guid) where T : ConfigFile, new()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		Logger = new ModLogger(base.Logger);
		LogLimiter = new LogLimiter(Logger);
		Config = OptionsPanelHandler.RegisterModOptions<T>();
		HarmonyInstance = new Harmony(guid);
	}

	public static void LogAndMessage(string message)
	{
		ErrorMessage.AddMessage(message);
		Logger.Log(message);
	}
}
