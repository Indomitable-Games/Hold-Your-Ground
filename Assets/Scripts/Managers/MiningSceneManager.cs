using Assets.Scripts;
using Assets.Scripts.Objects;
using System.Collections.Generic;
using Unity.Cinemachine;

using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class MiningSceneManager : SceneManagerBase
{

    public GameObject CameraPrefab;
    public GameObject HUDPrefab;
    public GameObject PlayerPrefab;
    public GameObject WorldThreadPrefab;
    public GameObject EventSystemPrefab;

    public Button HudButtonPrefab;
    public Sprite WallButtonSprite;

    private GameObject Camera;
    private GameObject HUD;
    private GameObject Player;
    private GameObject WorldThread;
    private GameObject EventSystem;
    private GameObject Grid;
    private GameObject TileMap;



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
        Init(10);
    }

    public void Init(int size)
    {
        ClearPreview();

        Globals.LoadEverything();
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
        TileMap = new GameObject();
        TileMap.AddComponent<Tilemap>();
        TileMap.AddComponent<TilemapRenderer>();
        TileMap.transform.parent = Grid.transform;

        var hud = HUD.GetComponentInChildren<MiningHUDController>();
        var canvas = hud.GetComponentInChildren<Canvas>();

        hud.Init(
            defaultButtons: new List<HUDButtonConfig>
            {
                new HUDButtonConfig { prefab = HudButtonPrefab, sprite = WallButtonSprite, onClick = () => Debug.Log("Default1") },
                new HUDButtonConfig { prefab = HudButtonPrefab, sprite = WallButtonSprite, onClick = () => Debug.Log("Default2") },
                new HUDButtonConfig { prefab = HudButtonPrefab, sprite = WallButtonSprite, onClick = () => Debug.Log("Default3") },
                new HUDButtonConfig { prefab = HudButtonPrefab, sprite = WallButtonSprite, onClick = () => Debug.Log("Default4") },
            },
            canvas
        );

        var worldGen = WorldThread.GetComponent<GenWorld>();
        worldGen.Init(TileMap.GetComponent<Tilemap>(), Player, 20, size);
        var player = Player.GetComponent<PlayerController>();
        player.Init(TileMap);

        Camera.GetComponentInChildren<CinemachineCamera>().Target.TrackingTarget = Player.transform;
        
    }

    void Start()
    {
        Init(5);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
