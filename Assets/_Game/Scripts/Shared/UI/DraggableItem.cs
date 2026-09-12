using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HoldYourGround.Shared.UI
{
    [RequireComponent(typeof(Image))]
    public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private RectTransform rectTransform;
        private Image image;
        private Canvas canvas;
        private Color originalColor;
        private Vector2 dragOffset;
        private Vector2Int home;
        private bool isInitialized;

        private bool isFromShop;
        private Transform originalParent;
        private Vector2Int originalHome;

        public int Width { get; private set; }
        public int Height { get; private set; }

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            image = GetComponent<Image>();
        }

        public void Init(Vector2Int size, Color color, Vector2Int home)
        {
            canvas = GetComponentInParent<Canvas>();
            Width = size.x;
            Height = size.y;
            originalColor = color;
            image.color = color;
            this.home = home;
            isInitialized = true;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!isInitialized)
            {
                Debug.LogError($"{name}: dragged before Init");
                return;
            }

            var grid = transform.parent.GetComponentInParent<InventoryGrid>();
            if (grid == null)
            {
                Debug.LogError($"{name}: not inside an InventoryGrid");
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
            originalHome = home;
            grid.RemoveItem(this);
            image.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.2f);

            if (TryLocalPoint(canvas.transform as RectTransform, eventData.position, out Vector2 local))
                dragOffset = rectTransform.anchoredPosition - local;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (TryLocalPoint(canvas.transform as RectTransform, eventData.position, out Vector2 local))
                rectTransform.anchoredPosition = local + dragOffset;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            image.color = originalColor;

            InventoryGrid target = GridUnderPointer(eventData.position);
            if (target == null || target.IsShop)
            {
                if (isFromShop) RestoreOriginal();
                Sell();
                return;
            }

            if (!TryLocalPoint(target.GetComponent<RectTransform>(), eventData.position, out Vector2 local))
            {
                RestoreOriginal();
                Destroy(gameObject);
                return;
            }

            Vector2Int? placed = target.TryAddItem(this, target.CellFromLocalPoint(local));
            if (placed == null)
            {
                RestoreOriginal();
                Destroy(gameObject);
                return;
            }

            home = placed.Value;
            if (isFromShop)
            {
                RestoreOriginal();
                isFromShop = false;
            }
        }

        /// <summary>
        /// TODO: buying and selling are stubs. TryBuy should check RunState.Current.MinedResources against the item's
        /// cost and deduct it; Sell should refund. Both need this component to know its Item, which Init doesn't take
        /// yet because the shop builds placeholder squares rather than items with sprites.
        /// </summary>
        private bool TryBuy() => true;

        private void Sell() => Destroy(gameObject);

        private void RestoreOriginal()
        {
            if (originalParent == null)
            {
                Debug.LogError($"{name}: nothing to restore");
                return;
            }

            var replacement = Instantiate(gameObject, originalParent).GetComponent<DraggableItem>();
            replacement.name = name;
            replacement.Init(new Vector2Int(Width, Height), originalColor, originalHome);
            replacement.isFromShop = false;

            var grid = originalParent.GetComponentInParent<InventoryGrid>();
            if (grid.TryAddItem(replacement, originalHome) != originalHome)
                Debug.LogError($"{name}: could not restore to cell {originalHome}");
        }

        private bool TryLocalPoint(RectTransform rect, Vector2 screenPoint, out Vector2 local) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screenPoint, canvas.worldCamera, out local);

        private static InventoryGrid GridUnderPointer(Vector2 screenPoint)
        {
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = screenPoint }, results);
            foreach (var result in results)
            {
                var grid = result.gameObject.GetComponent<InventoryGrid>();
                if (grid != null) return grid;
            }
            return null;
        }
    }
}
