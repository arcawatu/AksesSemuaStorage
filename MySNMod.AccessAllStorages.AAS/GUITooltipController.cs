namespace MySNMod.AccessAllStorages.AAS;

internal static class GUITooltipController
{
	public const float DEFAULT_SCALE_FACTOR = 0.00116f;

	public const float DEFAULT_ICON_SIZE = 110f;

	private static bool _HasEnsured;

	public static void EnsureIcons()
	{
		if (!_HasEnsured)
		{
			_HasEnsured = true;
			uGUI_Tooltip.main.EnsureIconsCount(100);
		}
	}

	public static void SetIconSize(float iconSize = 110f)
	{
		EnsureIcons();
		foreach (uGUI_TooltipIcon icon in uGUI_Tooltip.main.icons)
		{
			icon.SetSize(iconSize, iconSize);
		}
	}

	public static void SetScaleFactor(float scaleFactor = 0.00116f)
	{
		uGUI_Tooltip.main.scaleFactor = scaleFactor;
	}

	public static void Reset()
	{
		SetScaleFactor();
		SetIconSize();
	}
}
