using System.Collections.Generic;

using Unity.Cinemachine;

using UnityEngine;
using UnityEngine.UI;

using static UnityEditor.SceneView;

public class BackgroundController : MonoBehaviour
{
    // --- Background ---
    private Transform background;
    private float caveWidth;
    [SerializeField] private float backgroundPanMultiplier = 200f; // MUCH stronger parallax

    // Add these serialized fields at the top of CameraController
    private float backgroundBaseScale = 3.5f; // scale of background sprite
    private float backgroundParallaxSpeed = .95f; // how strong background moves

    private float stalactiteParallaxSpeed = .1f; // >1 = moves faster than camera


    // --- Foreground (UI-based) ---
    private Canvas uiCanvas;
    private RectTransform stalactiteParent;
    private List<Image> activeStalactites = new List<Image>();
    private List<Sprite> stalagmiteSprites;

    // --- Foreground UI Spawning ---
    private float stalSpawnBuffer = 12000f; // how far past screen edge to spawn
    private float lastSpawnXLeft;
    private float lastSpawnXRight;

    private Vector3 lastCamPos;


    public void Init(
        Sprite backgroundSprite,
        List<Sprite> stalagmiteSprites,
        float caveWidth,
        Canvas canvas
    )
    {
        this.caveWidth = caveWidth;
        this.stalagmiteSprites = stalagmiteSprites;
        this.uiCanvas = canvas;

        // --- Background ---
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(canvas.transform);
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

        SpawnInitialStalactites(new Vector3(0,0,0));
    }


    // Update is called once per frame
    public void UpdateBacgrkound(Vector3 cameraPos)
    {
        HandleBackgroundParallax(cameraPos);
        UpdateStalactiteParallax(cameraPos);
    }

    // --- Background Parallax ---
    private void HandleBackgroundParallax(Vector3 cameraPos)
    {
        if (background == null) return;

        Vector3 camPos = cameraPos;

        // Move relative to camera but slower
        float offsetX = camPos.x * backgroundParallaxSpeed;
        float offsetY = camPos.y * backgroundParallaxSpeed * 0.5f; // smaller factor so it drifts vertically

        background.position = new Vector3(offsetX, offsetY, 10f);
        background.localScale = Vector3.one * backgroundBaseScale;
    }




    private void SpawnInitialStalactites(Vector3 cameraPos)
    {
        float camX = cameraPos.x;

        lastSpawnXLeft = camX - Screen.width / 2 - stalSpawnBuffer;
        lastSpawnXRight = camX + Screen.width / 2 + stalSpawnBuffer;

        // Fill initial range
        for (float x = lastSpawnXLeft; x < lastSpawnXRight; x += Random.Range(200, 400))
        {
            SpawnStalactiteAt(x);
        }
    }

    private void UpdateStalactiteParallax(Vector3 cameraPos)
    {

        float deltaX = cameraPos.x - lastCamPos.x;

        foreach (var img in activeStalactites)
        {
            RectTransform rt = img.rectTransform;
            rt.anchoredPosition += new Vector2(deltaX * stalactiteParallaxSpeed * 50f, 0f);
        }

        // Check if we need to spawn more as the camera pans
        float camX = cameraPos.x;

        // Spawn to the right
        if (camX + Screen.width / 2 + stalSpawnBuffer > lastSpawnXRight)
        {
            float spawnX = lastSpawnXRight + Random.Range(200, 400);
            SpawnStalactiteAt(spawnX);
            lastSpawnXRight = spawnX;
        }

        // Spawn to the left
        if (camX - Screen.width / 2 - stalSpawnBuffer < lastSpawnXLeft)
        {
            float spawnX = lastSpawnXLeft - Random.Range(200, 400);
            SpawnStalactiteAt(spawnX);
            lastSpawnXLeft = spawnX;
        }

        lastCamPos.x = camX;
    }

    private void SpawnStalactiteAt(float xPos)
    {
        Image img = new GameObject("Stalactite", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        img.transform.SetParent(stalactiteParent);

        img.sprite = stalagmiteSprites[Random.Range(0, stalagmiteSprites.Count)];
        img.color = Color.black; // silhouette

        RectTransform rt = img.rectTransform;

        // Random size, preserve aspect ratio instead of just stretching tall
        float baseWidth = Random.Range(50, 150);
        float aspect = (float)img.sprite.texture.height / img.sprite.texture.width;
        rt.sizeDelta = new Vector2(baseWidth, baseWidth * aspect);

        // Position top or bottom
        bool ceiling = Random.value > 0.5f;
        float yPos = ceiling ? Screen.height / 2 - img.sprite.texture.height / 6 : -Screen.height / 2 + img.sprite.texture.height / 6;
        rt.anchoredPosition = new Vector2(xPos, yPos);

        // Flip vertically if ceiling
        if (!ceiling)
            rt.localScale = new Vector3(1f, -1f, 1f);

        // Random horizontal flip
        if (Random.value < 0.5f)
            rt.localScale = new Vector3(rt.localScale.x * -1f, rt.localScale.y, 1f);

        activeStalactites.Add(img);
    }


    
}
