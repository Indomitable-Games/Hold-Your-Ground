using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems; // ⬅️ needed for UI check

public class RTSController : MonoBehaviour
{
    private List<MinerController> selectedUnits = new List<MinerController>();
    public LayerMask unitLayer;

    private bool isBuilding = false;
    private GameObject buildPrefab;
    private GameObject ghostObject;

    private int[] heights;
    private BattleSettings battleSettings;
    private Tilemap tilemap;

    public event System.Action<MinerController> OnUnitSelected;

    // Track last notified unit (null = default buttons)
    private MinerController lastSelectedUnit = null;

    public void Init(int[] caveHeights, BattleSettings settings, Tilemap tilemapRef)
    {
        heights = caveHeights;
        battleSettings = settings;
        tilemap = tilemapRef;
    }

    void Update()
    {
        if (isBuilding)
            HandleBuildMode();
        else
        {
            HandleSelection();
            HandleMovement();
        }
    }

    public void EnterBuildMode(GameObject prefab)
    {
        isBuilding = true;
        buildPrefab = prefab;
        //ClearSelection();

        ghostObject = Instantiate(buildPrefab);
    }

    bool FindGroundPlacement(Vector3 worldPos, out Vector3 placeWorld, out bool canBuild)
    {
        int halfWidth = battleSettings.battleGenSettings.width / 2;
        float mouseX = worldPos.x;
        int index = Mathf.Clamp(Mathf.FloorToInt(mouseX + halfWidth), 0, heights.Length - 1);

        placeWorld = Vector3.zero;
        canBuild = false;
        int caveCenterY = heights[index];
        int minY = caveCenterY - (battleSettings.battleGenSettings.caveHeight);

        for (int y = caveCenterY; y >= minY; y--)
        {
            int baseX = Mathf.FloorToInt(mouseX);
            Vector3Int checkPos = new Vector3Int(baseX, y, 0);

            if (tilemap.GetTile(checkPos) != null)
            {
                float fracX = mouseX - baseX;
                int neighborX = fracX < 0.5f ? baseX - 1 : baseX + 1;
                int neighbotXALT = fracX >= 0.5f ? baseX - 1 : baseX + 1;

                Vector3Int neighborPos = new Vector3Int(neighborX, y, 0);
                Vector3Int neighborALTPos = new Vector3Int(neighbotXALT, y, 0);

                bool mainSolid = tilemap.HasTile(checkPos) && !tilemap.HasTile(checkPos + Vector3Int.up);
                bool neighborSolid = tilemap.HasTile(neighborPos) && !tilemap.HasTile(neighborPos + Vector3Int.up);
                bool neighborALTSolid = tilemap.HasTile(neighborALTPos) && !tilemap.HasTile(neighborALTPos + Vector3Int.up);

                bool canBuildMouseX = mainSolid && neighborSolid;
                canBuild = canBuildMouseX || (mainSolid && neighborALTSolid);

                float groundY = y + 1f;
                placeWorld = canBuildMouseX
                    ? new Vector3(mouseX, groundY + 0.5f, 0f)
                    : new Vector3(baseX + 0.5f, groundY + 0.5f, 0f);

                return true;
            }
        }

        Debug.LogError($"No ground found at x={mouseX}");
        return false;
    }

    void SetGhostAppearance(GameObject ghost, bool canBuild)
    {
        foreach (var sr in ghost.GetComponentsInChildren<SpriteRenderer>())
        {
            Color c = sr.color;
            c.a = 0.5f; // semi-transparent

            if (!canBuild)
            {
                // Red tint if cannot build
                c.r = 1f;
                c.g = 0f;
                c.b = 0f;
            }
            else
            {
                // Reset to original color if can build
                c.r = 1f;
                c.g = 1f;
                c.b = 1f;
            }

            sr.color = c;
        }

        // Optional: red X child
        Transform existingX = ghost.transform.Find("RedX");
        if (!canBuild && existingX == null)
        {
            GameObject redX = new GameObject("RedX");
            redX.transform.parent = ghost.transform;
            redX.transform.localPosition = Vector3.zero;
            //SpriteRenderer xRenderer = redX.AddComponent<SpriteRenderer>();
            //xRenderer.sprite = redXSprite; // assign a red X sprite
            //xRenderer.sortingOrder = 1000;
        }
        else if (canBuild && existingX != null)
        {
            Destroy(existingX.gameObject);
        }

        // Disable colliders so ghost doesn't block placement
        foreach (var col in ghost.GetComponentsInChildren<Collider2D>())
            col.enabled = false;
    }


    void HandleBuildMode()
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        worldPos.z = 0f;

        Vector3 placeWorld;
        bool canBuild = false;
        if (FindGroundPlacement(worldPos, out placeWorld, out canBuild))
        {
            if (ghostObject != null)
            {
                ghostObject.transform.position = placeWorld;
                SetGhostAppearance(ghostObject, canBuild);
            }
        }

        if (Input.GetMouseButtonDown(0) && ghostObject != null && canBuild)
        {
            // pick a miner to build
            if (selectedUnits.Count > 0)
            {
                Debug.Log("miner Found, Sending build command");

                MinerController builder = selectedUnits[0];
                builder.StartBuilding(buildPrefab, ghostObject.transform.position);
            }

            Destroy(ghostObject);
            ghostObject = null;
            isBuilding = false;
        }


        if (Input.GetMouseButtonDown(1))
        {
            if (ghostObject != null)
                Destroy(ghostObject);
            ghostObject = null;
            isBuilding = false;
        }
    }

    // ... (FindGroundPlacement and SetGhostAppearance unchanged) ...

    void HandleMovement()
    {
        if (Input.GetMouseButtonDown(1) && selectedUnits.Count > 0)
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            worldPos.z = 0f;

            Collider2D enemyHit = Physics2D.OverlapPoint(worldPos, LayerMask.GetMask("Enemy"));
            if (enemyHit != null)
            {
                foreach (var unit in selectedUnits)
                    unit.SetTarget(enemyHit.gameObject);
            }
            else
            {
                foreach (var unit in selectedUnits)
                {
                    Debug.Log("move called");
                    Vector3 targetPos = new Vector3(worldPos.x, unit.transform.position.y, unit.transform.position.z);
                    unit.MoveTo(targetPos);
                }
            }
        }
    }

    void ClearSelection(bool notify = true)
    {
        foreach (var unit in selectedUnits)
            unit.SetSelected(false);
        selectedUnits.Clear();

        if (notify && lastSelectedUnit != null)
        {
            lastSelectedUnit = null;
            OnUnitSelected?.Invoke(null);
        }
    }

    void HandleSelection()
    {
        // Don’t clear selection if clicking UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            worldPos.z = 0f;
            Collider2D hit = Physics2D.OverlapPoint(worldPos, unitLayer);

            if (hit != null)
            {
                var unit = hit.GetComponent<MinerController>();
                if (unit != null && unit != lastSelectedUnit)
                {
                    ClearSelection(notify: false);
                    selectedUnits.Add(unit);
                    unit.SetSelected(true);
                    lastSelectedUnit = unit;
                    OnUnitSelected?.Invoke(unit);
                }
            }
            else
            {
                ClearSelection(); // only fires if state changes
            }
        }
    }
}
