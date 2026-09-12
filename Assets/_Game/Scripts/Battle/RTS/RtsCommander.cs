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
        private GameObject ghost;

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
        public void EnterBuildMode(GameObject prefab)
        {
            buildPrefab = prefab;
            ghost = Instantiate(prefab);
            foreach (var collider in ghost.GetComponentsInChildren<Collider2D>())
                collider.enabled = false;
        }

        private void UpdateBuildMode()
        {
            Placement? placement = BuildPlacement.FindGround(tilemap, cave, caveHeight, PointerWorld().x);
            if (placement != null)
            {
                ghost.transform.position = placement.Value.WorldPosition;
                TintGhost(placement.Value.CanBuild);
            }

            if (input.SelectPressed && placement is { CanBuild: true })
            {
                if (selectedUnits.Count > 0)
                    selectedUnits[0].StartBuilding(buildPrefab, ghost.transform.position);
                ExitBuildMode();
            }
            else if (input.CancelPressed)
            {
                ExitBuildMode();
            }
        }

        private void ExitBuildMode()
        {
            Destroy(ghost);
            ghost = null;
            buildPrefab = null;
        }

        private void TintGhost(bool canBuild)
        {
            Color tint = canBuild ? Color.white : Color.red;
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
            foreach (var unit in selectedUnits)
            {
                if (enemy != null)
                    unit.SetTarget(enemy.gameObject);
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
