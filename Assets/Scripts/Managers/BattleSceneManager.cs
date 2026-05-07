using Assets.Scripts;
using Assets.Scripts.Objects;
using System.Collections.Generic;

using Unity.Cinemachine;

using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

using static BattleHUDController;


public class BattleSceneManager : SceneManagerBase
{
    public GameObject CameraPrefab;
    public GameObject GridPrefab;
    public GameObject PlayerPrefab;
    public GameObject WorldThreadPrefab;
    public GameObject CanvasObjectPrefab;
    public GameObject RTSControllerPrefab;
    public Button HudButtonPrefab;
    public Sprite WallButtonSprite;

    public BattleSettings battleSettings;
    public CameraSettings cameraSettings;

    private GameObject Cam;
    private GameObject Grid;
    private GameObject Player;
    private GameObject WorldThread;
    private GameObject CanvasObject;
    private GameObject RTSController;

    public GameObject WallPrefab; // assign in Inspector


    public Sprite CaveBackground;
    public List<Sprite> silohets;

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
        if (GridPrefab == null) Debug.LogError("Canvas Null");
        if (PlayerPrefab == null) Debug.LogError("Ship Null");
        if (WorldThreadPrefab == null) Debug.LogError("Dropship inventroy null");
        if (CanvasObjectPrefab == null) Debug.LogError("CanvasGroup Null");
        if (RTSControllerPrefab == null) Debug.LogError("RTSController Null");

        Cam = Instantiate(CameraPrefab, transform);
        Grid = Instantiate(GridPrefab, transform);
        Player = Instantiate(PlayerPrefab, transform);
        WorldThread = Instantiate(WorldThreadPrefab, transform);
        CanvasObject = Instantiate(CanvasObjectPrefab, transform);
        RTSController = Instantiate(RTSControllerPrefab, transform);

        var battleGen = WorldThread.GetComponent<BattleGen>();
        var heights = battleGen.Init(Grid.GetComponentInChildren<Tilemap>(), Player, battleSettings);
        var tileMap = Grid.GetComponentInChildren<Tilemap>();

        var rts = RTSController.GetComponent<RTSController>();
        rts.Init(heights.ToArray(), battleSettings, tileMap);

        var hud = CanvasObject.GetComponentInChildren<BattleHUDController>();
        var canvas = CanvasObject.GetComponentInChildren<Canvas>();


        // Somewhere in your GameManager
        hud.Init(
            rts,
            defaultButtons: new List<HUDButtonConfig>
            {
                new HUDButtonConfig { prefab = HudButtonPrefab, sprite = WallButtonSprite, onClick = () => Debug.Log("Default1") },
                new HUDButtonConfig { prefab = HudButtonPrefab, sprite = WallButtonSprite, onClick = () => Debug.Log("Default2") },
                new HUDButtonConfig { prefab = HudButtonPrefab, sprite = WallButtonSprite, onClick = () => Debug.Log("Default3") },
                new HUDButtonConfig { prefab = HudButtonPrefab, sprite = WallButtonSprite, onClick = () => Debug.Log("Default4") },
            },
            minerButtons: new List<HUDButtonConfig>
            {
                new HUDButtonConfig { prefab = HudButtonPrefab, sprite = WallButtonSprite, color = Color.red, onClick = () => rts.EnterBuildMode(WallPrefab) },
                new HUDButtonConfig { prefab = HudButtonPrefab, sprite = WallButtonSprite, color = Color.green, onClick = () => Debug.Log("Miner Green") },
                new HUDButtonConfig { prefab = HudButtonPrefab, sprite = WallButtonSprite, color = Color.blue, onClick = () => Debug.Log("Miner Blue") },
            },
            canvas
        );


        cameraSettings.panningSettings.centerPos = heights;


        // Place player & carve spawn divot
        Vector3Int spawnPos = CreateSpawnArea(tileMap, heights, battleSettings);

        Player.transform.position = spawnPos + new Vector3(0.5f, 0.5f, 0); // center on tile


        BackgroundController backgroundController = CanvasObject.GetComponentInChildren<BackgroundController>();
        backgroundController.Init(CaveBackground, silohets, canvas);
        Cam.GetComponentInChildren<CameraController>()
            .Init(Cam.GetComponentInChildren<CinemachineCamera>(), cameraSettings, backgroundController);

        Player.GetComponent<SpriteRenderer>().sortingOrder = 999;
    }

    /// <summary>
    /// Clears a 7-wide divot with 2 extra tiles as ramps on each side.
    /// Returns the player spawn position (floor center).
    /// </summary>
    private Vector3Int CreateSpawnArea(Tilemap tilemap, List<int> heights, BattleSettings settings)
    {
        int width = settings.battleGenSettings.width;
        int caveHeight = settings.battleGenSettings.caveHeight;

        // CONFIGURABLE SETTINGS
        int baseWidth = 22;   // flat floor width (was 7, now 10)
        int rampLength = 4;   // how far ramps extend outward
        int clearHeight = 4;  // how high above to clear for headroom

        // deeper floor
        int floorY = heights[width / 2] - (caveHeight / 2) - 1;

        void ClearColumn(int x, int y)
        {
            // clear tile and space above
            for (int h = 0; h <= clearHeight; h++)
            {
                Vector3Int pos = new Vector3Int(x, y + h, 0);
                tilemap.SetTile(pos, null);
            }
        }

        int halfBase = baseWidth / 2;

        // main floor (flat, baseWidth wide, centered)
        for (int x = -halfBase; x <= halfBase; x++)
        {
            ClearColumn(x, floorY);
        }

        // left ramp (sloping up/out)
        for (int i = 1; i <= rampLength; i++)
        {
            int x = -halfBase - i;
            int y = floorY + i; // slope upward as it goes out
            ClearColumn(x, y);
        }

        // right ramp (sloping up/out)
        for (int i = 1; i <= rampLength; i++)
        {
            int x = halfBase + i;
            int y = floorY + i;
            ClearColumn(x, y);
        }

        return new Vector3Int(0, floorY + 4, 0); // spawn just above center of floor
    }

    void Start()
    {
        Init();
    }

    void Update()
    {

    }
}
