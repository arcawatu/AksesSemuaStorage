using MySNMod.Core;
using UnityEngine;

namespace MySNMod.AccessAllStorages.AAS;

internal class AASController : MonoBehaviour, ITreeActionReceiver
{
	private const float _DISTANCE_MOVE_AWAY = 3f;

	private static readonly Color _COLOR_STORAGE_EMPTY = Color.green;

	private static readonly Color _COLOR_STORAGE_FULL = Color.red;

	private uGUI_CraftingMenu _StorageMenu;

	private PDA _PDA;

	private Vector3 _StartAccessPosition;

	public bool IsStorageMenuOpened => _StorageMenu.selected;

	private static KeyCode KeyAccessStorage => ModPlugin.Config.KeyAccessStorage;

	private static bool AllowAccessAnywhere => ModPlugin.Config.AllowAccessAnywhere;

	private static bool ShouldAutoClose => ModPlugin.Config.ShouldAutoClose;

	public bool inProgress { get; }

	public float progress { get; }

	public void NodeAction(uGUI_CraftingMenu.Node node)
	{
		if (node.action != TreeAction.Expand)
		{
			_StorageMenu.Deselect();
			StorageData storageData = LookupStorage(node.id);
			if (storageData != null)
			{
				OpenStorage(storageData);
				MainPlugin.Logger.Log("NodeAction: " + node.id);
			}
		}
	}

	public void PostCreateIcon(uGUI_CraftingMenu.Node node)
	{
		Atlas.Sprite foregroundSprite = SpriteManager.Get(node.techType);
		node.icon.SetForegroundSprite(foregroundSprite);
		if (node.action == TreeAction.None)
		{
			node.icon.SetBackgroundSprite(uGUI_CraftingMenu.craftNormal);
			Capacity capacity = LookupStorage(node.id).CalculateCapacity();
			if (capacity.IsEmpty)
			{
				node.icon.SetBackgroundColors(_COLOR_STORAGE_EMPTY, _COLOR_STORAGE_EMPTY, _COLOR_STORAGE_EMPTY);
			}
			if (capacity.IsFull)
			{
				node.icon.SetBackgroundColors(_COLOR_STORAGE_FULL, _COLOR_STORAGE_FULL, _COLOR_STORAGE_FULL);
			}
		}
	}

	public void CreateToolTip(uGUI_CraftingMenu.Node node, TooltipData data)
	{
		if (node != null)
		{
			AASTooltipFactory.CreateToolTip(node, data);
		}
	}

	public void PostOnSelect()
	{
		GUITooltipController.EnsureIcons();
	}

	public void PreOnDeselect()
	{
		GUITooltipController.Reset();
	}

	private void Awake()
	{
		_PDA = Player.main.GetPDA();
		_StorageMenu = Object.Instantiate(uGUI.main.craftingMenu);
	}

	private void OnDestroy()
	{
		Object.Destroy(_StorageMenu);
		StorageCollector.Instance?.Dispose();
		StorageCollector.Instance = null;
		StorageCollectorSeamothHelper.Instance?.Dispose();
		StorageCollectorSeamothHelper.Instance = null;
	}

	private void Update()
	{
		if (DetectInput() && IsInAllowCondition())
		{
			Accessing();
		}
	}

	private void LateUpdate()
	{
		HandlePlayerMoveAwayFromAccessing();
	}

	private void Accessing()
	{
		if (!_StorageMenu.selected)
		{
			CraftTree tree = StorageTreeBuilder.BuildFromCollector();
			if (StorageTreeBuilder.IsAnyStorageFound)
			{
				_StartAccessPosition = Player.main.transform.position;
				OpenFoundStorageUI(tree);
			}
			else
			{
				ErrorMessage.AddWarning("No storage is found.");
			}
		}
	}

	private void OpenFoundStorageUI(CraftTree tree)
	{
		_StorageMenu._client = this;
		_StorageMenu.UpdateTree(tree.nodes, ref _StorageMenu.tree, available: true);
		_StorageMenu.Expand(_StorageMenu.tree);
		_StorageMenu.Select();
	}

	private static StorageData LookupStorage(string nodeID)
	{
		return StorageCollector.Instance.Lookup(nodeID);
	}

	private static void OpenStorage(StorageData storageData)
	{
		if (storageData != null)
		{
			Inventory.main.SetUsedStorage(storageData.ItemsContainer);
			Player.main.GetPDA().Open(PDATab.Inventory, null, delegate
			{
				MainPlugin.Logger.Log("Closing Inventory: " + storageData.StorageGameObject.name);
			});
		}
	}

	private static bool DetectInput()
	{
		if (KeyAccessStorage != KeyCode.None)
		{
			return GameInput.GetKeyDown(KeyAccessStorage);
		}
		return false;
	}

	private bool IsInAllowCondition()
	{
		bool num = !_PDA.isOpen && _PDA.state != PDA.State.Opening && Time.timeScale != 0f;
		bool flag = (Player.main.IsInBase() || Player.main.IsInsideWalkable() || Player.main.IsInSubmarine()) && Player.main.IsFreeToInteract();
		bool flag2 = AllowAccessAnywhere || flag;
		return num && flag2;
	}

	private void HandlePlayerMoveAwayFromAccessing()
	{
		if (ShouldAutoClose && _StorageMenu.selected && Vector3.Distance(_StartAccessPosition, Player.main.transform.position) > 3f)
		{
			_StorageMenu.Deselect();
		}
	}

	public bool PerformAction(TechType techType)
	{
		return false;
	}
}
