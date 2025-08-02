using System;
using System.Collections;
using UnityEngine;

namespace MySNMod.Core;

public static class ModUtils
{
	public static IEnumerator GetPrefab(TechType techType, Action<GameObject> callback)
	{
		yield return null;
		TaskResult<GameObject> currentResult = new TaskResult<GameObject>();
		yield return CraftData.GetPrefabForTechTypeAsync(techType, verbose: false, (IOut<GameObject>)currentResult);
		callback?.Invoke(currentResult.Get());
	}

	public static float MapRangeInputToOutput(float input, float inputStart, float inputEnd, float outputStart, float outputEnd)
	{
		float num = (outputEnd - outputStart) / (inputEnd - inputStart);
		return outputStart + num * (input - inputStart);
	}
}
