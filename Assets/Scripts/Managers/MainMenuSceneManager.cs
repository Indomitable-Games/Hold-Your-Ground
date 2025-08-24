using UnityEngine;

public class MainMenuSceneManager : SceneManagerBase
{
    public GameObject CameraPrefab;
    public GameObject CanvasPrefab;
    public GameObject MainMenuPrefab;
    public GameObject OptionsMenuPrefab;
    public GameObject EventSystemPrefab;


    private GameObject Camera;
    private GameObject Canvas;
    private GameObject MainMenu;
    private GameObject OptionsMenu;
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
        if (MainMenuPrefab == null) Debug.LogError("Main Menu Null");
        if (OptionsMenuPrefab == null) Debug.LogError("Options Menu Null");
        if (EventSystemPrefab == null) Debug.LogError("Event System Null");

        Camera = Instantiate(CameraPrefab, transform);
        Canvas = Instantiate(CanvasPrefab, transform);
        MainMenu = Instantiate(MainMenuPrefab, Canvas.transform);
        OptionsMenu = Instantiate(OptionsMenuPrefab, Canvas.transform);
        OptionsMenu.SetActive(false);
        EventSystem = Instantiate(EventSystemPrefab, transform);

    }

    void Start()
    {
        // Always validate — this will still log errors if you forgot references
        if (CameraPrefab == null) Debug.LogError("Camera Null");
        if (CanvasPrefab == null) Debug.LogError("Canvas Null");
        if (MainMenuPrefab == null) Debug.LogError("Main Menu Null");
        if (OptionsMenuPrefab == null) Debug.LogError("Options Menu Null");
        if (EventSystemPrefab == null) Debug.LogError("Event System Null");

        // Only spawn the real objects when actually playing
        if (Application.isPlaying)
        {
            Camera = Instantiate(CameraPrefab);
            Canvas = Instantiate(CanvasPrefab);
            MainMenu = Instantiate(MainMenuPrefab, Canvas.transform);
            OptionsMenu = Instantiate(OptionsMenuPrefab, Canvas.transform);
            OptionsMenu.SetActive(false);
            EventSystem = Instantiate(EventSystemPrefab);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
