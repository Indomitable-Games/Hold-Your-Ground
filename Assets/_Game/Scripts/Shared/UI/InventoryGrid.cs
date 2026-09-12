using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace HoldYourGround.Shared.UI
{
    [RequireComponent(typeof(RectTransform))]
    public class InventoryGrid : MonoBehaviour
    {
        [SerializeField] private float thickness = 2f;
        [SerializeField] private Color lineColor = Color.black;
        [SerializeField, FormerlySerializedAs("shop")] private bool isShop;

        private RectTransform rectTransform;
        private Transform itemsRoot;
        private int width;
        private int height;
        private bool[,] occupied;
        private readonly Dictionary<DraggableItem, Vector2Int> placements = new();
        private float cellWidth;
        private float cellHeight;

        public bool IsShop => isShop;

        public void Init(int width, int height, bool isShop)
        {
            this.width = width;
            this.height = height;
            this.isShop = isShop;

            rectTransform = GetComponent<RectTransform>();
            occupied = new bool[width, height];
            placements.Clear();
            cellWidth = rectTransform.rect.width / width;
            cellHeight = rectTransform.rect.height / height;

            itemsRoot = new GameObject("Items").transform;
            itemsRoot.SetParent(transform, false);

            DrawGridLines();
        }

        #region Grid lines
        private void DrawGridLines()
        {
            var linesRoot = new GameObject("GridLines").transform;
            linesRoot.SetParent(transform, false);

            Vector2 offset = new(-rectTransform.rect.width / 2f, -rectTransform.rect.height / 2f);
            for (int x = 0; x <= width; x++)
                DrawLine(new Vector2(x * cellWidth, rectTransform.rect.height / 2f) + offset, new Vector2(thickness, rectTransform.rect.height), linesRoot);
            for (int y = 0; y <= height; y++)
                DrawLine(new Vector2(rectTransform.rect.width / 2f, y * cellHeight) + offset, new Vector2(rectTransform.rect.width, thickness), linesRoot);
        }

        private void DrawLine(Vector2 center, Vector2 size, Transform parent)
        {
            var line = new GameObject("GridLine").AddComponent<Image>();
            line.transform.SetParent(parent, false);
            line.color = lineColor;
            line.rectTransform.anchorMin = line.rectTransform.anchorMax = new Vector2(0f, 1f);
            line.rectTransform.pivot = new Vector2(0.5f, 0.5f);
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

            var itemRect = item.GetComponent<RectTransform>();
            item.transform.localScale = new Vector3(
                item.Width * cellWidth / itemRect.sizeDelta.x,
                item.Height * cellHeight / itemRect.sizeDelta.y,
                1f);
            item.transform.localPosition = new Vector2(
                -rectTransform.rect.width / 2f + (cell.x + item.Width / 2f) * cellWidth,
                -rectTransform.rect.height / 2f + (cell.y + item.Height / 2f) * cellHeight);

            SetOccupied(cell, item.Width, item.Height, true);
            placements[item] = cell;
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

        public Vector2Int CellFromLocalPoint(Vector2 local)
        {
            int x = Mathf.FloorToInt((local.x + rectTransform.rect.width / 2f) / cellWidth);
            int y = Mathf.FloorToInt((local.y + rectTransform.rect.height / 2f) / cellHeight);
            return new Vector2Int(Mathf.Clamp(x, 0, width - 1), Mathf.Clamp(y, 0, height - 1));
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
}
