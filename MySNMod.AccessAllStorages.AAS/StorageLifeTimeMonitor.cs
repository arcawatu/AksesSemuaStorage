using System;
using System.Collections;
using BepInEx.Logging;
using MySNMod.Core;
using UnityEngine;

namespace MySNMod.AccessAllStorages.AAS;

public class StorageLifeTimeMonitor : MonoBehaviour
{
	private StorageData _StorageData;

	public MonoBehaviour RefStorageMB { get; set; }

	private void Start()
	{
		StartCoroutine(DelayRegister());
	}

	private void OnDestroy()
	{
		if (_StorageData == null)
		{
			return;
		}
		try
		{
			StorageCollector.Instance.Unregister(_StorageData);
		}
		catch (Exception ex)
		{
			MainPlugin.Logger.Log(ex.Message, "Default", LogLevel.Error);
		}
	}

	private IEnumerator DelayRegister()
	{
		yield return null;
		yield return null;
		yield return null;
		yield return null;
		yield return null;
		_StorageData = StorageCollector.Instance.Register(RefStorageMB);
		if (_StorageData == null)
		{
			MainPlugin.Logger.Log("Fail to register to StorageCollector: " + RefStorageMB.gameObject.name);
			UnityEngine.Object.Destroy(this);
		}
	}
}
