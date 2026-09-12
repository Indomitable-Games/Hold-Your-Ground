using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HoldYourGround.Battle
{
    public class CaveBackdrop : MonoBehaviour
    {
        private const float BackgroundScale = 3.5f;
        private const float BackgroundParallax = 0.95f;
        private const float StalactiteParallax = 0.1f;
        private const float SpawnBuffer = 12000f;
        private const int MinSpacing = 200;
        private const int MaxSpacing = 400;

        private Transform background;
        private RectTransform stalactiteParent;
        private List<Sprite> silhouettes;
        private readonly List<Image> stalactites = new();
        private float leftmostSpawnX;
        private float rightmostSpawnX;
        private float lastCameraX;

        public void Init(Sprite backgroundSprite, List<Sprite> silhouettes, Canvas canvas)
        {
            this.silhouettes = silhouettes;

            var bg = new GameObject("Background", typeof(SpriteRenderer));
            bg.transform.SetParent(canvas.transform);
            var renderer = bg.GetComponent<SpriteRenderer>();
            renderer.sprite = backgroundSprite;
            renderer.sortingOrder = -10;
            background = bg.transform;

            stalactiteParent = new GameObject("Stalactites", typeof(RectTransform)).GetComponent<RectTransform>();
            stalactiteParent.SetParent(canvas.transform);
            stalactiteParent.anchorMin = Vector2.zero;
            stalactiteParent.anchorMax = Vector2.one;
            stalactiteParent.offsetMin = Vector2.zero;
            stalactiteParent.offsetMax = Vector2.zero;
            // Behind the HUD in draw order; the silhouettes are decoration and must never swallow button clicks.
            stalactiteParent.SetAsFirstSibling();

            leftmostSpawnX = -Screen.width / 2f - SpawnBuffer;
            rightmostSpawnX = Screen.width / 2f + SpawnBuffer;
            for (float x = leftmostSpawnX; x < rightmostSpawnX; x += Random.Range(MinSpacing, MaxSpacing))
                SpawnStalactite(x);
        }

        public void Follow(Vector3 cameraPosition)
        {
            if (background != null)
            {
                background.position = new Vector3(cameraPosition.x * BackgroundParallax, cameraPosition.y * BackgroundParallax * 0.5f, 10f);
                background.localScale = Vector3.one * BackgroundScale;
            }

            float deltaX = cameraPosition.x - lastCameraX;
            foreach (var stalactite in stalactites)
                stalactite.rectTransform.anchoredPosition += new Vector2(deltaX * StalactiteParallax * 50f, 0f);

            if (cameraPosition.x + Screen.width / 2f + SpawnBuffer > rightmostSpawnX)
            {
                rightmostSpawnX += Random.Range(MinSpacing, MaxSpacing);
                SpawnStalactite(rightmostSpawnX);
            }
            if (cameraPosition.x - Screen.width / 2f - SpawnBuffer < leftmostSpawnX)
            {
                leftmostSpawnX -= Random.Range(MinSpacing, MaxSpacing);
                SpawnStalactite(leftmostSpawnX);
            }

            lastCameraX = cameraPosition.x;
        }

        private void SpawnStalactite(float x)
        {
            var image = new GameObject("Stalactite", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(stalactiteParent);
            image.sprite = silhouettes[Random.Range(0, silhouettes.Count)];
            image.color = Color.black;
            image.raycastTarget = false;

            float width = Random.Range(50, 150);
            float aspect = (float)image.sprite.texture.height / image.sprite.texture.width;
            image.rectTransform.sizeDelta = new Vector2(width, width * aspect);

            bool onCeiling = Random.value > 0.5f;
            float inset = image.sprite.texture.height / 6f;
            image.rectTransform.anchoredPosition = new Vector2(x, onCeiling ? Screen.height / 2f - inset : -Screen.height / 2f + inset);

            float flipX = Random.value < 0.5f ? -1f : 1f;
            float flipY = onCeiling ? 1f : -1f;
            image.rectTransform.localScale = new Vector3(flipX, flipY, 1f);

            stalactites.Add(image);
        }
    }
}
