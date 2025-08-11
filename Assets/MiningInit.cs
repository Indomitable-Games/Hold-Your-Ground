using Assets.Scripts;

using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.LightTransport;
using UnityEngine.Tilemaps;

public class MiningInit : SceneInitBase
{

    public GameObject CameraPrefab;
    public GameObject HUDPrefab;
    public GameObject PlayerPrefab;
    public GameObject WorldThreadPrefab;
    public GameObject EventSystemPrefab;

    private GameObject Camera;
    private GameObject HUD;
    private GameObject Player;
    private GameObject WorldThread;
    private GameObject EventSystem;
    private GameObject Grid;
    private GameObject Tilemap;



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
        Init();
    }

    public void Init()
    {
        ClearPreview();

        Globals.LoadEverything(); //custom loading logic
        Debug.Log("GameBootstrap: Globals.LoadEverything() called");

        if (CameraPrefab == null) Debug.LogError("Camera Null");
        if (HUDPrefab == null) Debug.LogError("Canvas Null");
        if (PlayerPrefab == null) Debug.LogError("Ship Null");
        if (WorldThreadPrefab == null) Debug.LogError("Dropship inventroy null");
        if (EventSystemPrefab == null) Debug.LogError("Event System Null");

        Camera = Instantiate(CameraPrefab, transform);

        HUD = Instantiate(HUDPrefab, transform);
        Player = Instantiate(PlayerPrefab, transform);
        WorldThread = Instantiate(WorldThreadPrefab, transform);

        EventSystem = Instantiate(EventSystemPrefab, transform);


        Grid = new GameObject();
        Grid.transform.parent = transform;
        Grid.AddComponent<Grid>();
        Tilemap = new GameObject();
        Tilemap.AddComponent<Tilemap>();
        Tilemap.AddComponent<TilemapRenderer>();
        Tilemap.transform.parent = Grid.transform;


        var x = WorldThread.GetComponent<GenWorld>();
        x.Init(Tilemap.GetComponent<Tilemap>(), Player, 20);
        
    }

    void Start()
    {
        Init();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
