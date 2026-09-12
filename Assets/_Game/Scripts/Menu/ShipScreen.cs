using System.Linq;
using HoldYourGround.Content;
using HoldYourGround.Core;
using HoldYourGround.Items;
using HoldYourGround.Shared.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HoldYourGround.Menu
{
    [RequireComponent(typeof(RectTransform))]
    public class ShipScreen : MonoBehaviour
    {
        private const int InventoryWidth = 7;
        private const int InventoryHeight = 7;

        [Header("Bobbing")]
        [SerializeField] private float bobSpeed = 1f;
        [SerializeField] private float bobHeight = 10f;
        [SerializeField] private float maxOffset = 20f;

        private RectTransform rectTransform;
        private Vector3 startPosition;
        private float currentBobHeight;
        private float timeOffset;

        private GameObject planetSelect;
        private GameObject dropShipInventory;

        public void Init(GameObject planetSelect, GameObject dropShipInventory)
        {
            this.planetSelect = planetSelect;
            this.dropShipInventory = dropShipInventory;
        }

        #region Bobbing
        private void Start()
        {
            rectTransform = GetComponent<RectTransform>();
            startPosition = rectTransform.anchoredPosition;
            timeOffset = Random.Range(0f, Mathf.PI * 2f);
            PickNewBobHeight();
        }

        private void Update()
        {
            float phase = Mathf.Sin(Time.time * bobSpeed + timeOffset);
            float bob = Mathf.Clamp(phase * currentBobHeight, -bobHeight, maxOffset);
            rectTransform.anchoredPosition = startPosition + new Vector3(0f, bob, 0f);

            if (Mathf.Abs(phase) < 0.1f)
                PickNewBobHeight();
        }

        private void PickNewBobHeight() => currentBobHeight = Random.Range(bobHeight * 0.5f, bobHeight);
        #endregion

        #region Button targets (referenced by name from the Ship prefab's UnityEvents; do not rename)
        public void LaunchShip() => SceneFlow.Load(GameScene.Mining);

        public void LoadPlanetSelect() => planetSelect.SetActive(true);

        public void LoadShop()
        {
            var grids = dropShipInventory.GetComponentsInChildren<InventoryGrid>(true);
            var playerGrid = grids.FirstOrDefault(g => g.name != "Shop");
            var shopGrid = grids.FirstOrDefault(g => g.name == "Shop");
            if (playerGrid == null || shopGrid == null)
            {
                Debug.LogError($"{name}: dropship inventory prefab needs an InventoryGrid named 'Shop' and one player grid");
                return;
            }

            playerGrid.Init(InventoryWidth, InventoryHeight, isShop: false);
            shopGrid.Init(InventoryWidth, InventoryHeight, isShop: true);

            // TODO: the shop shows the first faction only; faction tabs come with the research tree.
            var faction = ContentDatabase.Factions.Values.First();
            foreach (Item item in ItemCatalog.ForFaction(faction.Id))
            {
                var draggable = new GameObject(item.Name, typeof(RectTransform), typeof(Image), typeof(DraggableItem)).GetComponent<DraggableItem>();
                draggable.transform.SetParent(shopGrid.transform, false);
                draggable.Init(item.Size, Color.blue, Vector2Int.zero);
                if (shopGrid.TryAddItem(draggable, Vector2Int.zero) == null)
                {
                    Debug.LogWarning($"{name}: shop is full, '{item.Id}' not shown");
                    Destroy(draggable.gameObject);
                }
            }

            dropShipInventory.SetActive(true);
        }
        #endregion
    }
}
