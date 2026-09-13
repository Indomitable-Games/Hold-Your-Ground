using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Battle.RTS
{
    public class RtsCommander : MonoBehaviour
    {
        [SerializeField] private LayerMask unitLayer;

        private BattleInput input;
        private Camera worldCamera;
        private Tilemap tilemap;
        private CaveLayout cave;
        private int caveHeight;

        private readonly List<MinerUnit> selectedUnits = new();
        private MinerUnit lastNotifiedUnit;

        private GameObject buildPrefab;
        private Buildable ghost;
        // How long the ghost must sit still before its build-up preview plays.
        private const float PreviewDelay = 0.3f;
        // How close the pointer must be to a mount for a turret ghost to snap onto it.
        private const float MountSnapDistance = 2f;
        private Vector3 ghostRestPosition;
        private float ghostRestTime;
        private bool ghostPreviewPlaying;
        private int buildModeEnteredFrame;

        public event Action<MinerUnit> SelectionChanged;

        public void Init(BattleInput input, Camera worldCamera, Tilemap tilemap, CaveLayout cave, int caveHeight)
        {
            this.input = input;
            this.worldCamera = worldCamera;
            this.tilemap = tilemap;
            this.cave = cave;
            this.caveHeight = caveHeight;
        }

        private void Update()
        {
            if (input == null) return;

            if (ghost != null)
            {
                UpdateBuildMode();
                return;
            }
            HandleSelection();
            HandleCommand();
        }

        // IsPointerOverGameObject() answers for the previous frame's pointer position, so a fast move-and-click
        // onto a HUD button reads as a world click. Raycasting the UI at the current position avoids that.
        private bool PointerOverUI()
        {
            if (EventSystem.current == null) return false;
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = input.PointerScreenPosition }, results);
            return results.Count > 0;
        }

        private Vector3 PointerWorld()
        {
            Vector3 world = worldCamera.ScreenToWorldPoint(input.PointerScreenPosition);
            world.z = 0f;
            return world;
        }

        #region Build mode
        public bool HasFreeMount()
        {
            foreach (Buildable structure in FindObjectsByType<Buildable>(FindObjectsSortMode.None))
                if (structure.AcceptsMount) return true;
            return false;
        }

        public void EnterBuildMode(GameObject prefab)
        {
            buildPrefab = prefab;
            ghost = Instantiate(prefab).GetComponent<Buildable>();
            foreach (var collider in ghost.GetComponentsInChildren<Collider2D>())
                collider.enabled = false;
            ghost.ShowPreviewCube();
            ghostRestPosition = ghost.transform.position;
            buildModeEnteredFrame = Time.frameCount;
        }

        private void UpdateBuildMode()
        {
            Placement? placement = ghost.RequiresMount
                ? BuildPlacement.FindMount(FindObjectsByType<Buildable>(FindObjectsSortMode.None), PointerWorld(), MountSnapDistance)
                : BuildPlacement.FindGround(tilemap, cave, caveHeight, PointerWorld().x);
            if (placement != null)
            {
                ghost.transform.position = placement.Value.WorldPosition;
                TintGhost(placement.Value.CanBuild);
            }

            // Cube while the pointer drags it around; the build-up plays once it comes to rest.
            if (ghost.transform.position != ghostRestPosition)
            {
                ghost.ShowPreviewCube();
                ghostRestPosition = ghost.transform.position;
                ghostRestTime = 0f;
                ghostPreviewPlaying = false;
            }
            else if (!ghostPreviewPlaying && (ghostRestTime += Time.deltaTime) >= PreviewDelay)
            {
                ghost.PlayPreviewBuild();
                ghostPreviewPlaying = true;
            }

            // The HUD click that opened build mode is still "pressed this frame"; don't let it place the structure.
            bool selectPressed = input.SelectPressed && Time.frameCount != buildModeEnteredFrame;
            if (selectPressed && placement is { CanBuild: true })
            {
                if (selectedUnits.Count > 0)
                    selectedUnits[0].StartBuilding(buildPrefab, ghost.transform.position, placement.Value.Mount);
                ExitBuildMode();
            }
            else if (input.CancelPressed)
            {
                ExitBuildMode();
            }
        }

        private void ExitBuildMode()
        {
            Destroy(ghost.gameObject);
            ghost = null;
            buildPrefab = null;
        }

        private void TintGhost(bool canBuild)
        {
            // A turret with nowhere to go is greyed rather than red: it's not a bad spot, there's just no base.
            Color tint = canBuild ? Color.white : ghost.RequiresMount ? Color.grey : Color.red;
            tint.a = 0.5f;
            foreach (var renderer in ghost.GetComponentsInChildren<SpriteRenderer>())
                renderer.color = tint;
        }
        #endregion

        #region Selection and commands
        private void HandleSelection()
        {
            if (!input.SelectPressed || PointerOverUI()) return;

            Collider2D hit = Physics2D.OverlapPoint(PointerWorld(), unitLayer);
            MinerUnit unit = hit ? hit.GetComponent<MinerUnit>() : null;
            if (unit == null)
            {
                ClearSelection();
                return;
            }
            if (unit == lastNotifiedUnit) return;

            foreach (var selected in selectedUnits)
                selected.SetSelected(false);
            selectedUnits.Clear();
            selectedUnits.Add(unit);
            unit.SetSelected(true);
            Notify(unit);
        }

        private void HandleCommand()
        {
            if (!input.CommandPressed || selectedUnits.Count == 0) return;

            Vector3 target = PointerWorld();
            Collider2D enemy = Physics2D.OverlapPoint(target, LayerMask.GetMask("Enemy"));
            Collider2D structure = Physics2D.OverlapPoint(target, LayerMask.GetMask("Structure"));
            Buildable unfinished = structure ? structure.GetComponent<Buildable>() : null;
            foreach (var unit in selectedUnits)
            {
                if (enemy != null)
                    unit.SetTarget(enemy.gameObject);
                else if (unfinished && !unfinished.IsBuilt)
                    unit.ResumeBuilding(unfinished);
                else
                    unit.MoveTo(new Vector3(target.x, unit.transform.position.y, unit.transform.position.z));
            }
        }

        private void ClearSelection()
        {
            foreach (var unit in selectedUnits)
                unit.SetSelected(false);
            selectedUnits.Clear();
            if (lastNotifiedUnit != null)
                Notify(null);
        }

        private void Notify(MinerUnit unit)
        {
            lastNotifiedUnit = unit;
            SelectionChanged?.Invoke(unit);
        }
        #endregion
    }
}
