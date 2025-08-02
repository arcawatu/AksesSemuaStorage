using System;
using System.Collections.Generic;
using BepInEx.Logging;
using UnityEngine;

namespace MySNMod.Core;

public class ModLogger
{
	public const string DEFAULT_TAG = "Default";

	private static readonly string[] _DEFAULT_ARRAY = new string[1] { "Default" };

	private static readonly Lazy<ModLogger> _INSTANCE = new Lazy<ModLogger>(() => new ModLogger());

	private readonly ManualLogSource _LogSource;

	private readonly HashSet<string> _Tags = new HashSet<string>(_DEFAULT_ARRAY);

	public static ModLogger Inst => _INSTANCE.Value;

	public ModLogger(string sourceName = "ModLogger")
	{
		_LogSource = BepInEx.Logging.Logger.CreateLogSource(sourceName);
	}

	public ModLogger(ManualLogSource logSource)
	{
		_LogSource = logSource;
	}

	public void EnableTag(string tag)
	{
	}

	public void DisableTag(string tag)
	{
	}

	public void EnableTagClass<T>()
	{
	}

	public bool IsTagEnable(string tag)
	{
		return false;
	}

	public void Log(string message, string tag = "Default", LogLevel logLevel = LogLevel.Info)
	{
	}

	public void LogComponents(GameObject gameObject, string prefix = "")
	{
	}
}
