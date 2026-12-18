using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HoldYourGround.Shared.UI;

[RequireComponent(typeof(Image))]
public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private static readonly List<RaycastResult> RaycastResults = new();

    private RectTransform rectTransform;
    private Image image;
    private Canvas canvas;
    private Color originalColor;
    private Vector2 dragOffset;
    private bool isInitialized;

    private bool isFromShop;
    private Transform originalParent;
    private Vector2Int originalHome;

    // The content id of what this tile stands for; Shared can't reference Items, so the phase maps it back.
    public string ContentId { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }
    // Bottom-left cell; set by the InventoryGrid holding the item.
    public Vector2Int Home { get; set; }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
    }

    public void Init(string contentId, Vector2Int size, Color color)
    {
        var parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas == null)
        {
            Debug.LogError($"{name}: Init called outside a Canvas");
            return;
        }
        // The root canvas, so a dragged item draws over every panel and any nested canvas.
        canvas = parentCanvas.rootCanvas;
        ContentId = contentId;
        Width = size.x;
        Height = size.y;
        originalColor = color;
        image.color = color;
        isInitialized = true;
    }

    #region Dragging
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!isInitialized)
        {
            Debug.LogError($"{name}: dragged before Init");
            eventData.pointerDrag = null;
            return;
        }

        var grid = transform.parent.GetComponentInParent<InventoryGrid>();
        if (grid == null)
        {
            Debug.LogError($"{name}: not inside an InventoryGrid");
            eventData.pointerDrag = null;
            return;
        }

        if (grid.IsShop)
        {
            if (!TryBuy())
            {
                eventData.pointerDrag = null;
                return;
            }
            isFromShop = true;
        }

        originalParent = transform.parent;
        originalHome = Home;
        grid.RemoveItem(this);
        image.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.2f);
        // Off while dragged, so the drop raycast sees what is under the item rather than the item itself.
        image.raycastTarget = false;
        // Out of its panel while dragged, so neither panel draws over it.
        transform.SetParent(canvas.transform, true);

        if (TryLocalPoint(eventData.position, out Vector2 local))
            dragOffset = rectTransform.anchoredPosition - local;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (TryLocalPoint(eventData.position, out Vector2 local))
            rectTransform.anchoredPosition = local + dragOffset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        image.color = originalColor;
        image.raycastTarget = true;

        InventoryGrid target = GridUnderPointer(eventData);
        if (target == null || target.IsShop)
        {
            if (isFromShop) RestoreOriginal();
            Sell();
            return;
        }

        if (target.TryAddItem(this, target.CellFor(this)) == null)
        {
            if (isFromShop)
            {
                RestoreOriginal();
                Destroy(gameObject);
            }
            else if (originalParent.GetComponentInParent<InventoryGrid>().TryAddItem(this, originalHome) == null)
            {
                Debug.LogError($"{name}: could not return to cell {originalHome}");
            }
            return;
        }

        if (isFromShop)
        {
            RestoreOriginal();
            isFromShop = false;
        }
    }
    #endregion

    #region Shop
    /// <summary>
    /// TODO: buying and selling are stubs. TryBuy should check RunState.Current.MinedResources against the item's
    /// cost and deduct it; Sell should refund. Both belong to the phase that owns the shop, which can look the
    /// item up by ContentId.
    /// </summary>
    private bool TryBuy() => true;

    private void Sell() => Destroy(gameObject);

    /// <summary>Puts a fresh copy back in the shop slot this item was taken from, so the shop never runs out.</summary>
    private void RestoreOriginal()
    {
        if (originalParent == null)
        {
            Debug.LogError($"{name}: nothing to restore");
            return;
        }

        var replacement = Instantiate(gameObject, originalParent).GetComponent<DraggableItem>();
        replacement.name = name;
        replacement.Init(ContentId, new Vector2Int(Width, Height), originalColor);

        var grid = originalParent.GetComponentInParent<InventoryGrid>();
        if (grid.TryAddItem(replacement, originalHome) != originalHome)
            Debug.LogError($"{name}: could not restore to cell {originalHome}");
    }
    #endregion

    private bool TryLocalPoint(Vector2 screenPoint, out Vector2 local) =>
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform, screenPoint, canvas.worldCamera, out local);

    private static InventoryGrid GridUnderPointer(PointerEventData eventData)
    {
        EventSystem.current.RaycastAll(eventData, RaycastResults);
        InventoryGrid found = null;
        foreach (var result in RaycastResults)
        {
            found = result.gameObject.GetComponentInParent<InventoryGrid>();
            if (found != null) break;
        }
        RaycastResults.Clear();
        return found;
    }
}
