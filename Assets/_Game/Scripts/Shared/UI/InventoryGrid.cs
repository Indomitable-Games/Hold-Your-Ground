using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace HoldYourGround.Shared.UI;

[RequireComponent(typeof(RectTransform))]
public class InventoryGrid : MonoBehaviour
{
    [SerializeField] private float thickness = 2f;
    [SerializeField] private Color lineColor = Color.black;
    [SerializeField, FormerlySerializedAs("shop")] private bool isShop;

    // The part of the panel art that holds slots; the frame around it stays clear.
    [SerializeField] private RectTransform slotArea;

    private Transform itemsRoot;
    private int width;
    private int height;
    private bool[,] occupied;
    private readonly Dictionary<DraggableItem, Vector2Int> placements = new();
    private float cellWidth;
    private float cellHeight;
    private static readonly Vector3[] Corners = new Vector3[4];

    public bool IsShop => isShop;
    public IReadOnlyCollection<DraggableItem> PlacedItems => placements.Keys;

    public void Init(int width, int height)
    {
        if (slotArea == null)
        {
            Debug.LogError($"{name}: slotArea is not assigned");
            return;
        }

        this.width = width;
        this.height = height;

        occupied = new bool[width, height];
        placements.Clear();
        cellWidth = slotArea.rect.width / width;
        cellHeight = slotArea.rect.height / height;

        DrawGridLines();
        itemsRoot = CreateLayer("Items");
    }

    private RectTransform CreateLayer(string layerName)
    {
        var layer = new GameObject(layerName, typeof(RectTransform)).GetComponent<RectTransform>();
        layer.SetParent(slotArea, false);
        return layer;
    }

    #region Grid lines
    private void DrawGridLines()
    {
        Transform linesRoot = CreateLayer("GridLines");

        Vector2 offset = new(-slotArea.rect.width / 2f, -slotArea.rect.height / 2f);
        for (int x = 0; x <= width; x++)
            DrawLine(new Vector2(x * cellWidth, slotArea.rect.height / 2f) + offset, new Vector2(thickness, slotArea.rect.height), linesRoot);
        for (int y = 0; y <= height; y++)
            DrawLine(new Vector2(slotArea.rect.width / 2f, y * cellHeight) + offset, new Vector2(slotArea.rect.width, thickness), linesRoot);
    }

    private void DrawLine(Vector2 center, Vector2 size, Transform parent)
    {
        var line = new GameObject("GridLine").AddComponent<Image>();
        line.transform.SetParent(parent, false);
        line.color = lineColor;
        line.raycastTarget = false;
        line.rectTransform.sizeDelta = size;
        line.rectTransform.anchoredPosition = center;
    }
    #endregion

    #region Placement
    public Vector2Int? TryAddItem(DraggableItem item, Vector2Int preferred)
    {
        Vector2Int? found = FindFreeCellNear(preferred, item.Width, item.Height);
        if (found == null)
            return null;

        Vector2Int cell = found.Value;
        item.transform.SetParent(itemsRoot, false);

        var itemRect = (RectTransform)item.transform;
        itemRect.sizeDelta = new Vector2(item.Width * cellWidth, item.Height * cellHeight);
        itemRect.anchoredPosition = new Vector2(
            -slotArea.rect.width / 2f + (cell.x + item.Width / 2f) * cellWidth,
            -slotArea.rect.height / 2f + (cell.y + item.Height / 2f) * cellHeight);

        SetOccupied(cell, item.Width, item.Height, true);
        placements[item] = cell;
        item.Home = cell;
        return cell;
    }

    public void RemoveItem(DraggableItem item)
    {
        if (!placements.TryGetValue(item, out Vector2Int cell))
        {
            Debug.LogError($"{name}: '{item.name}' is not in this inventory");
            return;
        }
        SetOccupied(cell, item.Width, item.Height, false);
        placements.Remove(item);
    }

    /// <returns>The cell nearest the item's bottom-left corner where it is drawn now, so a drop lands where the item was shown, not under the pointer.</returns>
    public Vector2Int CellFor(DraggableItem item)
    {
        ((RectTransform)item.transform).GetWorldCorners(Corners);
        Vector3 bottomLeft = slotArea.InverseTransformPoint(Corners[0]);
        Rect area = slotArea.rect;
        int x = Mathf.RoundToInt((bottomLeft.x - area.xMin) / cellWidth);
        int y = Mathf.RoundToInt((bottomLeft.y - area.yMin) / cellHeight);
        return new Vector2Int(Mathf.Clamp(x, 0, Mathf.Max(0, width - item.Width)), Mathf.Clamp(y, 0, Mathf.Max(0, height - item.Height)));
    }

    private Vector2Int? FindFreeCellNear(Vector2Int origin, int boxWidth, int boxHeight)
    {
        if (Fits(origin.x, origin.y, boxWidth, boxHeight))
            return origin;

        int maxRadius = Mathf.Max(width, height);
        for (int r = 1; r <= maxRadius; r++)
        {
            for (int dx = -r; dx <= r; dx++)
            {
                int dy = r - Mathf.Abs(dx);
                if (Fits(origin.x + dx, origin.y + dy, boxWidth, boxHeight)) return new Vector2Int(origin.x + dx, origin.y + dy);
                if (Fits(origin.x + dx, origin.y - dy, boxWidth, boxHeight)) return new Vector2Int(origin.x + dx, origin.y - dy);
            }
        }
        return null;
    }

    private bool Fits(int x, int y, int boxWidth, int boxHeight)
    {
        if (x < 0 || y < 0 || x + boxWidth > width || y + boxHeight > height)
            return false;
        for (int i = x; i < x + boxWidth; i++)
            for (int j = y; j < y + boxHeight; j++)
                if (occupied[i, j])
                    return false;
        return true;
    }

    private void SetOccupied(Vector2Int cell, int boxWidth, int boxHeight, bool value)
    {
        for (int x = cell.x; x < cell.x + boxWidth; x++)
            for (int y = cell.y; y < cell.y + boxHeight; y++)
                occupied[x, y] = value;
    }
    #endregion
}
