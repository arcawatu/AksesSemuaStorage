using UnityEngine;

namespace MySNMod.Core;

public static class GameUtils
{
	public static GameObject FindAncestorByName(GameObject childObject, string ancestorName)
	{
		Transform parent = childObject.transform.parent;
		while (parent != null)
		{
			if (parent.name == ancestorName)
			{
				return parent.gameObject;
			}
			parent = parent.parent;
		}
		return null;
	}
}
