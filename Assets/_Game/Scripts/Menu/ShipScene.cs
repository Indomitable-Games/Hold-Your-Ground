using HoldYourGround.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace HoldYourGround.Menu
{
    public class ShipScene : SceneControllerBase
    {
        [SerializeField, FormerlySerializedAs("CameraPrefab")] private GameObject cameraPrefab;
        [SerializeField, FormerlySerializedAs("CanvasPrefab")] private GameObject canvasPrefab;
        [SerializeField, FormerlySerializedAs("ShipPrefab")] private GameObject shipPrefab;
        [SerializeField, FormerlySerializedAs("DropShipInventoryPrefab")] private GameObject dropShipInventoryPrefab;
        [SerializeField, FormerlySerializedAs("PlanetSelectionPrefab")] private GameObject planetSelectionPrefab;
        [SerializeField, FormerlySerializedAs("EventSystemPrefab")] private GameObject eventSystemPrefab;

        protected override void Build(Transform parent)
        {
            if (Missing(cameraPrefab, nameof(cameraPrefab)) | Missing(canvasPrefab, nameof(canvasPrefab))
                | Missing(shipPrefab, nameof(shipPrefab)) | Missing(dropShipInventoryPrefab, nameof(dropShipInventoryPrefab))
                | Missing(planetSelectionPrefab, nameof(planetSelectionPrefab)) | Missing(eventSystemPrefab, nameof(eventSystemPrefab)))
                return;

            Instantiate(cameraPrefab, parent);
            var canvas = Instantiate(canvasPrefab, parent);
            var ship = Instantiate(shipPrefab, canvas.transform);
            var inventory = Instantiate(dropShipInventoryPrefab, canvas.transform);
            inventory.SetActive(false);
            var planetSelection = Instantiate(planetSelectionPrefab, canvas.transform);
            planetSelection.SetActive(false);
            Instantiate(eventSystemPrefab, parent);

            ship.GetComponent<ShipScreen>().Init(planetSelection, inventory);
        }
    }
}
