using UnityEngine;

public class ShipSceneManager : SceneManagerBase
{
    
    public GameObject CameraPrefab;
    public GameObject CanvasPrefab;
    public GameObject ShipPrefab;
    public GameObject DropShipInventoryPrefab;
    public GameObject PlanetSelectionPrefab;
    public GameObject EventSystemPrefab;

    private GameObject Camera;
    private GameObject Canvas;
    private GameObject Ship;
    private GameObject DropShipInventory;
    private GameObject PlanetSelection;
    private GameObject EventSystem;



    public override void ClearPreview()
    {

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i).gameObject;
            DestroyImmediate(child);
        }


    }

    public override void PreviewSetup()
    {
        ClearPreview();

        if (CameraPrefab == null) Debug.LogError("Camera Null");
        if (CanvasPrefab == null) Debug.LogError("Canvas Null");
        if (ShipPrefab == null) Debug.LogError("Ship Null");
        if (DropShipInventoryPrefab == null) Debug.LogError("Dropship inventroy null");
        if (PlanetSelectionPrefab == null) Debug.LogError("PlanetSelection null");
        if (EventSystemPrefab == null) Debug.LogError("Event System Null");

        Camera = Instantiate(CameraPrefab, transform);

        Canvas = Instantiate(CanvasPrefab, transform);
        Ship = Instantiate(ShipPrefab, Canvas.transform);
        DropShipInventory = Instantiate(DropShipInventoryPrefab, Ship.transform);
        DropShipInventory.SetActive(false);
        PlanetSelection = Instantiate(PlanetSelectionPrefab, Ship.transform);
        PlanetSelection.SetActive(false);

        EventSystem = Instantiate(EventSystemPrefab, transform);

    }

    void Start()
    {


        // Always validate — this will still log errors if you forgot references
        if (CameraPrefab == null) Debug.LogError("Camera Null");
        if (CanvasPrefab == null) Debug.LogError("Canvas Null");
        if (ShipPrefab == null) Debug.LogError("Ship Null");
        if (DropShipInventoryPrefab == null) Debug.LogError("Dropship inventroy null");
        if (PlanetSelectionPrefab == null) Debug.LogError("PlanetSelection null");
        if (EventSystemPrefab == null) Debug.LogError("Event System Null");

        // Only spawn the real objects when actually playing
        if (Application.isPlaying)
        {
            Camera = Instantiate(CameraPrefab);
            Canvas = Instantiate(CanvasPrefab);
            Ship = Instantiate(ShipPrefab, Canvas.transform);
            DropShipInventory = Instantiate(DropShipInventoryPrefab, Canvas.transform);
            DropShipInventory.SetActive(false);
            PlanetSelection = Instantiate(PlanetSelectionPrefab, Canvas.transform);
            PlanetSelection.SetActive(false);
            EventSystem = Instantiate(EventSystemPrefab);

            Ship.GetComponent<ShipManager>().Init(PlanetSelection, DropShipInventory);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
