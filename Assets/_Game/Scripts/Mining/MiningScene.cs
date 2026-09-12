using System.Collections.Generic;
using HoldYourGround.Content;
using HoldYourGround.Core;
using HoldYourGround.Shared.UI;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace HoldYourGround.Mining
{
    public class MiningScene : SceneControllerBase
    {
        [SerializeField, FormerlySerializedAs("CameraPrefab")] private GameObject cameraPrefab;
        [SerializeField, FormerlySerializedAs("HUDPrefab")] private GameObject hudPrefab;
        [SerializeField, FormerlySerializedAs("PlayerPrefab")] private GameObject drillPrefab;
        [SerializeField, FormerlySerializedAs("WorldThreadPrefab")] private GameObject worldStreamerPrefab;
        [SerializeField, FormerlySerializedAs("EventSystemPrefab")] private GameObject eventSystemPrefab;
        [SerializeField, FormerlySerializedAs("HudButtonPrefab")] private Button hudButtonPrefab;
        [SerializeField, FormerlySerializedAs("WallButtonSprite")] private Sprite placeholderButtonSprite;

        protected override void Build(Transform parent)
        {
            if (Missing(cameraPrefab, nameof(cameraPrefab)) | Missing(hudPrefab, nameof(hudPrefab))
                | Missing(drillPrefab, nameof(drillPrefab)) | Missing(worldStreamerPrefab, nameof(worldStreamerPrefab))
                | Missing(eventSystemPrefab, nameof(eventSystemPrefab)) | Missing(hudButtonPrefab, nameof(hudButtonPrefab)))
                return;

            var camera = Instantiate(cameraPrefab, parent);
            var hud = Instantiate(hudPrefab, parent);
            var drill = Instantiate(drillPrefab, parent);
            var streamer = Instantiate(worldStreamerPrefab, parent);
            Instantiate(eventSystemPrefab, parent);

            var grid = new GameObject("Grid", typeof(Grid)).transform;
            grid.SetParent(parent, false);
            var world = new GameObject("World", typeof(Tilemap), typeof(TilemapRenderer)).GetComponent<Tilemap>();
            world.transform.SetParent(grid, false);

            // TODO: mining-phase item buttons come from the loadout; these are placeholders until item behaviours exist.
            var defaultButtons = new List<HudButtonConfig>();
            for (int i = 0; i < 4; i++)
                defaultButtons.Add(new HudButtonConfig { Sprite = placeholderButtonSprite });

            hud.GetComponentInChildren<MiningHud>().Init(hud.GetComponentInChildren<Canvas>(), hudButtonPrefab, defaultButtons);
            streamer.GetComponent<WorldStreamer>().Init(world, drill.transform, RunState.Current.SelectedPlanet, ContentDatabase.Settings.Mining);
            drill.GetComponent<DrillController>().Init(world);
            camera.GetComponentInChildren<CinemachineCamera>().Target.TrackingTarget = drill.transform;
        }
    }
}
