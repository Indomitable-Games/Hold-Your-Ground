using System.Collections.Generic;
using System.Linq;
using HoldYourGround.Battle.RTS;
using HoldYourGround.Content;
using HoldYourGround.Content.Defs;
using HoldYourGround.Content.Runtime;
using HoldYourGround.Core;
using HoldYourGround.Shared.UI;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace HoldYourGround.Battle
{
    public class BattleScene : SceneControllerBase
    {
        #region Prefab references
        [SerializeField, FormerlySerializedAs("CameraPrefab")] private GameObject cameraPrefab;
        [SerializeField, FormerlySerializedAs("GridPrefab")] private GameObject gridPrefab;
        [SerializeField, FormerlySerializedAs("PlayerPrefab")] private GameObject shipPrefab;
        [SerializeField, FormerlySerializedAs("WorldThreadPrefab")] private GameObject caveBuilderPrefab;
        [SerializeField, FormerlySerializedAs("CanvasObjectPrefab")] private GameObject canvasPrefab;
        [SerializeField, FormerlySerializedAs("RTSControllerPrefab")] private GameObject rtsCommanderPrefab;
        [SerializeField, FormerlySerializedAs("HudButtonPrefab")] private Button hudButtonPrefab;
        // What a selected miner can build, in HUD order; each carries a Buildable.
        [SerializeField] private List<GameObject> buildablePrefabs = new();
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private List<EnemyPrefabEntry> enemyPrefabs = new();

        [Header("Backdrop")]
        [SerializeField, FormerlySerializedAs("CaveBackground")] private Sprite caveBackground;
        [SerializeField, FormerlySerializedAs("silohets")] private List<Sprite> silhouettes = new();
        #endregion

        protected override void Build(Transform parent)
        {
            if (Missing(cameraPrefab, nameof(cameraPrefab)) | Missing(gridPrefab, nameof(gridPrefab)) | Missing(shipPrefab, nameof(shipPrefab))
                | Missing(caveBuilderPrefab, nameof(caveBuilderPrefab)) | Missing(canvasPrefab, nameof(canvasPrefab))
                | Missing(rtsCommanderPrefab, nameof(rtsCommanderPrefab)) | Missing(hudButtonPrefab, nameof(hudButtonPrefab))
                | Missing(inputActions, nameof(inputActions)))
                return;

            RunState run = RunState.Current;
            Planet planet = run.SelectedPlanet;
            BattleDef battle = ResolveBattle(run);
            int seed = planet.Seed + run.BattleIndex;

            var camera = Instantiate(cameraPrefab, parent);
            var grid = Instantiate(gridPrefab, parent);
            var ship = Instantiate(shipPrefab, parent);
            var caveBuilder = Instantiate(caveBuilderPrefab, parent).GetComponent<CaveBuilder>();
            var canvasRoot = Instantiate(canvasPrefab, parent);
            var commander = Instantiate(rtsCommanderPrefab, parent).GetComponent<RtsCommander>();
            var input = gameObject.AddComponent<BattleInput>();
            input.Init(inputActions);

            var tilemap = grid.GetComponentInChildren<Tilemap>();
            var canvas = canvasRoot.GetComponentInChildren<Canvas>();

            #region Cave and ship
            CaveLayout cave = caveBuilder.Build(tilemap, planet, battle, seed);
            ship.transform.position = caveBuilder.CarveSpawnArea(cave, battle);
            ship.GetComponent<SpriteRenderer>().sortingOrder = 999;
            caveBuilder.SpawnWaves(battle, ship.transform.position, enemyPrefabs.ToDictionary(e => e.key, e => e.prefab));
            #endregion

            #region Camera and HUD
            var backdrop = canvasRoot.GetComponentInChildren<CaveBackdrop>();
            backdrop.Init(caveBackground, silhouettes, canvas);
            camera.GetComponentInChildren<BattleCamera>()
                .Init(camera.GetComponentInChildren<CinemachineCamera>(), ContentDatabase.Settings.BattleCamera, cave, backdrop, input);

            commander.Init(input, Camera.main, tilemap, cave, battle.Cave.CaveHeight);

            // TODO: buildables come from the loadout's battle-phase items; for now they are wired on this controller.
            var defaultButtons = new List<HudButtonConfig>();
            var minerButtons = new List<HudButtonConfig>();
            foreach (GameObject prefab in buildablePrefabs)
            {
                var buildable = prefab.GetComponent<Buildable>();
                if (!buildable)
                {
                    Debug.LogError($"{name}: {nameof(buildablePrefabs)} entry '{prefab.name}' has no {nameof(Buildable)}");
                    continue;
                }
                minerButtons.Add(new HudButtonConfig
                {
                    Sprite = buildable.Icon,
                    OnClick = () => commander.EnterBuildMode(prefab),
                    Enabled = buildable.RequiresMount ? commander.HasFreeMount : null,
                });
            }
            canvasRoot.GetComponentInChildren<BattleHud>().Init(canvas, hudButtonPrefab, commander, defaultButtons, minerButtons);
            #endregion
        }

        private BattleDef ResolveBattle(RunState run)
        {
            PlanetBattle? next = run.NextBattle;
            if (next != null)
                return next.Value.Battle;

            Debug.LogError($"{name}: planet '{run.SelectedPlanet.Id}' has no battle at index {run.BattleIndex}; falling back to the first battle def");
            return ContentDatabase.Battles.Values.First();
        }
    }
}
