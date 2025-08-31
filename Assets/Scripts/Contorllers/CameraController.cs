using System.Collections.Generic;

using Unity.Cinemachine;

using UnityEngine;
using UnityEngine.UI;


[System.Serializable]
public class CameraSettings
{
    public ZoomSettings zoomSettings;
    public PanningSettings panningSettings;
}

[System.Serializable]
public class ZoomSettings
{
    public float zoomSpeed;
    public float minZoom;
    public float maxZoom;
}

[System.Serializable]
public class PanningSettings
{
    public List<int> centerPos;   // Y positions of caves
    public float smoothVelocity;
    public float smoothTime;
    public float panSpeed;
    public float edgeSize;  // pixels from edge to trigger pan
    public float minX;
    public float maxX;
}



public class CameraController : MonoBehaviour
{
    private CinemachineCamera _virtualCamera;
    private CameraSettings _cameraSettings;
    private Camera mainCam;

    // --- Background ---
    private Transform background;
    private float caveWidth;
    [SerializeField] private float backgroundPanMultiplier = 200f; // MUCH stronger parallax

    // Add these serialized fields at the top of CameraController
    private float backgroundBaseScale = 3.5f; // scale of background sprite
    private float backgroundParallaxSpeed = .95f; // how strong background moves

    [SerializeField] private float stalactiteParallaxSpeed = 2f; // >1 = moves faster than camera


    // --- Foreground (UI-based) ---
    private Canvas uiCanvas;
    private RectTransform stalactiteParent;
    private List<Image> activeStalactites = new List<Image>();
    private List<Sprite> stalagmiteSprites;

    public void Init(
        CinemachineCamera virtualCamera,
        CameraSettings settings,
        Sprite backgroundSprite,
        List<Sprite> stalagmiteSprites,
        float caveWidth,
        Canvas canvas
    )
    {
        _cameraSettings = settings;
        _virtualCamera = virtualCamera;
        mainCam = Camera.main;
        this.caveWidth = caveWidth;
        this.stalagmiteSprites = stalagmiteSprites;
        this.uiCanvas = canvas;

        // --- Background ---
        GameObject bg = new GameObject("Background");
        var sr = bg.AddComponent<SpriteRenderer>();
        sr.sprite = backgroundSprite;
        sr.sortingOrder = -10;
        background = bg.transform;

        // --- Foreground UI container ---
        GameObject fgParent = new GameObject("StalactitesUI", typeof(RectTransform));
        fgParent.transform.SetParent(uiCanvas.transform);
        stalactiteParent = fgParent.GetComponent<RectTransform>();
        stalactiteParent.anchorMin = Vector2.zero;
        stalactiteParent.anchorMax = Vector2.one;
        stalactiteParent.offsetMin = Vector2.zero;
        stalactiteParent.offsetMax = Vector2.zero;

        SpawnInitialStalactites();
    }

    private Vector3 lastCamPos;

    private void Start()
    {
        if (_virtualCamera != null)
            lastCamPos = _virtualCamera.transform.position;
    }

    private void Update()
    {
        HandlePanning();
        HandleZoom();
        HandleBackgroundParallax();
        UpdateStalactiteScaling();
        UpdateStalactiteParallax();
    }

    private void UpdateStalactiteParallax()
    {
        if (_virtualCamera == null) return;

        float deltaX = _virtualCamera.transform.position.x - lastCamPos.x;

        foreach (var img in activeStalactites)
        {
            RectTransform rt = img.rectTransform;
            rt.anchoredPosition += new Vector2(deltaX * stalactiteParallaxSpeed * 50f, 0f);
        }

        lastCamPos = _virtualCamera.transform.position;
    }

    private void HandlePanning()
    {
        Vector3 pos = _virtualCamera.transform.position;

        // Keyboard input
        float moveX = 0f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            moveX = -1f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            moveX = 1f;

        // Mouse edge input
        if (Input.mousePosition.x <= _cameraSettings.panningSettings.edgeSize)
            moveX = -1f;
        if (Input.mousePosition.x >= Screen.width - _cameraSettings.panningSettings.edgeSize)
            moveX = 1f;

        // Apply X panning
        pos.x += moveX * _cameraSettings.panningSettings.panSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, _cameraSettings.panningSettings.minX, _cameraSettings.panningSettings.maxX);

        // Lookup Y from centerPos list
        int xIndex = (int)(pos.x + 0.5f);
        int len = _cameraSettings.panningSettings.centerPos.Count;
        int idx = xIndex + (len / 2);
        idx = Mathf.Clamp(idx, 0, len - 1);

        float targetY = _cameraSettings.panningSettings.centerPos[idx];

        // Smooth to targetY
        pos.y = Mathf.SmoothDamp(pos.y, targetY, ref _cameraSettings.panningSettings.smoothVelocity, _cameraSettings.panningSettings.smoothTime);

        _virtualCamera.transform.position = pos;
    }

    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            float size = _virtualCamera.Lens.OrthographicSize;
            size -= scroll * _cameraSettings.zoomSettings.zoomSpeed;
            size = Mathf.Clamp(size, _cameraSettings.zoomSettings.minZoom, _cameraSettings.zoomSettings.maxZoom);
            _virtualCamera.Lens.OrthographicSize = size;
        }
    }

    // --- Background Parallax ---
    private void HandleBackgroundParallax()
    {
        if (background == null) return;

        Vector3 camPos = _virtualCamera.transform.position;

        // Move relative to camera but slower
        float offsetX = camPos.x * backgroundParallaxSpeed;
        float offsetY = camPos.y * backgroundParallaxSpeed * 0.5f; // smaller factor so it drifts vertically

        background.position = new Vector3(offsetX, offsetY, 10f);
        background.localScale = Vector3.one * backgroundBaseScale;
    }


    // --- Foreground UI Spawning ---
    private void SpawnInitialStalactites()
    {
        for (int i = 0; i < 12; i++)
        {
            Image img = new GameObject("Stalactite", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            img.transform.SetParent(stalactiteParent);

            img.sprite = stalagmiteSprites[Random.Range(0, stalagmiteSprites.Count)];
            img.color = Color.black; // silhouette

            RectTransform rt = img.rectTransform;
            rt.sizeDelta = new Vector2(Random.Range(50, 150), Random.Range(200, 400));
            rt.anchoredPosition = new Vector2(
                Random.Range(-Screen.width / 2, Screen.width / 2),
                Random.value > 0.5f ? Screen.height / 2 : -Screen.height / 2);

            // Flip vertically if ceiling
            if (rt.anchoredPosition.y < 0)
                rt.localScale = new Vector3(1f, -1f, 1f);

            // Random horizontal flip
            if (Random.value < 0.5f)
                rt.localScale = new Vector3(rt.localScale.x * -1f, rt.localScale.y, 1f);

            activeStalactites.Add(img);
        }
    }


    // --- Scale stals with zoom ---
    private void UpdateStalactiteScaling()
    {
        float zoom = _virtualCamera.Lens.OrthographicSize;
        float scaleFactor = Mathf.Lerp(1f, 1.5f, (zoom - _cameraSettings.zoomSettings.minZoom) /
                                               (_cameraSettings.zoomSettings.maxZoom - _cameraSettings.zoomSettings.minZoom));

        foreach (var img in activeStalactites)
        {
            img.rectTransform.localScale = new Vector3(scaleFactor, img.rectTransform.localScale.y < 0 ? -scaleFactor : scaleFactor, 1f);
        }
    }
}
