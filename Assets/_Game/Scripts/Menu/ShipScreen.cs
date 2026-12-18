using System.Linq;
using HoldYourGround.Content;
using HoldYourGround.Core;
using HoldYourGround.Items;
using HoldYourGround.Shared.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HoldYourGround.Menu;

[RequireComponent(typeof(RectTransform))]
public class ShipScreen : MonoBehaviour
{
    private const int InventoryWidth = 7;
    private const int InventoryHeight = 7;
    private static readonly Color ItemColor = new(0.13f, 0.35f, 0.6f);

    [Header("Bobbing")]
    [SerializeField] private float bobSpeed = 1f;
    [SerializeField] private float bobHeight = 10f;
    [SerializeField] private float maxOffset = 20f;

    private RectTransform rectTransform;
    private Vector2 startPosition;
    private float currentBobHeight;
    private float timeOffset;
    private bool wasAbove;

    private GameObject planetSelect;
    private GameObject dropShipInventory;
    private InventoryGrid cargoGrid; // null until the shop is first opened; until then RunState.Loadout is left as it was

    public void Init(GameObject planetSelect, GameObject dropShipInventory)
    {
        this.planetSelect = planetSelect;
        this.dropShipInventory = dropShipInventory;
    }

    #region Bobbing
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startPosition = rectTransform.anchoredPosition;
        timeOffset = Random.Range(0f, Mathf.PI * 2f);
        currentBobHeight = Random.Range(bobHeight * 0.5f, bobHeight);
    }

    private void Update()
    {
        float phase = Mathf.Sin(Time.time * bobSpeed + timeOffset);
        float bob = Mathf.Clamp(phase * currentBobHeight, -bobHeight, maxOffset);
        rectTransform.anchoredPosition = new Vector2(startPosition.x, startPosition.y + bob);

        // A new height only as the bob passes its rest position, once per cycle, so the change never shows as a jump.
        bool above = phase >= 0f;
        if (above && !wasAbove)
            currentBobHeight = Random.Range(bobHeight * 0.5f, bobHeight);
        wasAbove = above;
    }
    #endregion

    #region Button targets (referenced by name from the Ship prefab's UnityEvents; do not rename)
    public void LaunchShip()
    {
        if (cargoGrid != null && RunState.Current != null)
        {
            var loadout = RunState.Current.Loadout;
            loadout.Clear();
            foreach (var placed in cargoGrid.PlacedItems)
            {
                if (ItemCatalog.Items.TryGetValue(placed.ContentId, out Item item))
                    loadout.Add(item);
                else
                    Debug.LogError($"{name}: cargo item '{placed.ContentId}' is not in the ItemCatalog");
            }
        }
        SceneFlow.Load(GameScene.Mining);
    }

    public void LoadPlanetSelect() => planetSelect.SetActive(true);

    public void LoadShop()
    {
        dropShipInventory.SetActive(true);
        if (cargoGrid != null) return;

        InventoryGrid playerGrid = null;
        InventoryGrid shopGrid = null;
        foreach (var grid in dropShipInventory.GetComponentsInChildren<InventoryGrid>(true))
        {
            if (grid.IsShop) shopGrid = grid;
            else playerGrid = grid;
        }
        if (playerGrid == null || shopGrid == null)
        {
            Debug.LogError($"{name}: dropship inventory prefab needs one InventoryGrid marked isShop and one that isn't");
            return;
        }

        playerGrid.Init(InventoryWidth, InventoryHeight);
        shopGrid.Init(InventoryWidth, InventoryHeight);

        // TODO: the shop shows the first faction only; faction tabs come with the research tree.
        var faction = ContentDatabase.Factions.Values.First();
        foreach (Item item in ItemCatalog.ForFaction(faction.Id))
            AddItemTile(item, shopGrid);
        if (RunState.Current != null)
            foreach (Item item in RunState.Current.Loadout)
                AddItemTile(item, playerGrid);

        cargoGrid = playerGrid;
    }
    #endregion

    private void AddItemTile(Item item, InventoryGrid grid)
    {
        var draggable = new GameObject(item.Name, typeof(RectTransform), typeof(Image), typeof(DraggableItem)).GetComponent<DraggableItem>();
        draggable.transform.SetParent(grid.transform, false);
        draggable.Init(item.Id, item.Size, ItemColor);

        var label = new GameObject("Name", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        label.transform.SetParent(draggable.transform, false);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.sizeDelta = new Vector2(-20f, -20f);
        label.raycastTarget = false;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 10f;
        label.fontSizeMax = 72f;
        label.text = item.Name;

        if (grid.TryAddItem(draggable, Vector2Int.zero) == null)
        {
            Debug.LogWarning($"{name}: {grid.name} is full, '{item.Id}' not shown");
            Destroy(draggable.gameObject);
        }
    }
}
