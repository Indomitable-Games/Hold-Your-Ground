using UnityEngine;

namespace HoldYourGround.Battle.RTS
{
    /// <summary>
    /// A structure a miner places as a cube and then builds up over time. The Build frames are scrubbed
    /// by progress instead of played by wall-clock time, so a half-built wall stays half-built if the
    /// miner walks away. Sits on the Structure layer (enemies collide but don't target it) until it is
    /// finished and <see cref="targetable"/>, then moves to Defense.
    /// </summary>
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public class Buildable : MonoBehaviour
    {
        // State names on the controller written by StructurePrefabBuilder; do not rename.
        public const string BuildState = "Build";
        private const string DefenseLayer = "Defense";
        private const string StructureLayer = "Structure";
        // How long the placement ghost takes to preview the full build-up.
        private const float PreviewSeconds = 1.5f;

        [SerializeField] private Sprite icon;
        // The Build frames in order; scrubbed by progress so a paused build holds its frame.
        [SerializeField] private Sprite[] buildFrames;
        // The pack draws the starting cube tiny next to the finished structure; it is shown this many times
        // larger and shrinks back to art scale as the build completes.
        [SerializeField] private float cubeScale = 1f;
        // TODO: build time belongs on the item's battle behaviour once buildables come from the loadout.
        [SerializeField] private float buildSeconds = 6f;
        // False for a bare turret base: enemies ignore it until a turret is mounted.
        [SerializeField] private bool targetable = true;
        [Header("Mounting")]
        // A base: something else can be placed on top of it, at mountOffset from its pivot.
        [SerializeField] private bool isMount;
        [SerializeField] private Vector2 mountOffset;
        // A turret: can only be placed on a finished, empty mount.
        [SerializeField] private bool requiresMount;

        private Animator animator;
        private SpriteRenderer spriteRenderer;
        private Buildable mount;
        private float previewProgress = -1f;

        public Sprite Icon => icon;
        public float Progress { get; private set; }
        public bool IsBuilt => Progress >= 1f;
        public bool RequiresMount => requiresMount;
        public bool IsMount => isMount;
        public Vector3 MountPoint => transform.position + (Vector3)mountOffset;
        public Buildable Mounted { get; private set; }
        public bool AcceptsMount => isMount && IsBuilt && !Mounted;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            // The controller's Build state would overwrite the scrubbed frame every update; it is only for Broken later.
            animator.enabled = false;
            gameObject.layer = LayerMask.NameToLayer(StructureLayer);
            if (buildFrames == null || buildFrames.Length == 0)
                Debug.LogError($"{name}: {nameof(buildFrames)} is empty; rebuild it from Hold Your Ground > Build");
            Scrub(Progress);
        }

        private void Update()
        {
            if (previewProgress < 0f) return;
            previewProgress = Mathf.Min(1f, previewProgress + Time.deltaTime / PreviewSeconds);
            Scrub(previewProgress);
        }

        public void AdvanceBuild(float deltaTime)
        {
            if (IsBuilt) return;
            Progress = Mathf.Min(1f, Progress + deltaTime / buildSeconds);
            Scrub(Progress);
            if (!IsBuilt) return;
            RefreshLayer();
            if (mount)
                mount.RefreshLayer();
        }

        // A base only becomes worth attacking once what it carries is finished.
        public void Mount(Buildable turret)
        {
            Mounted = turret;
            turret.mount = this;
            turret.transform.SetParent(transform, worldPositionStays: true);
        }

        private void RefreshLayer()
        {
            bool defended = IsBuilt && (targetable || (Mounted && Mounted.IsBuilt));
            gameObject.layer = LayerMask.NameToLayer(defended ? DefenseLayer : StructureLayer);
        }

        #region Placement preview
        // The ghost in build mode: a cube while the pointer moves, the full build-up once it rests.
        public void ShowPreviewCube()
        {
            previewProgress = -1f;
            Scrub(0f);
        }

        public void PlayPreviewBuild() => previewProgress = 0f;
        #endregion

        private void Scrub(float progress)
        {
            if (buildFrames == null || buildFrames.Length == 0) return;
            int frame = Mathf.Clamp(Mathf.RoundToInt(progress * (buildFrames.Length - 1)), 0, buildFrames.Length - 1);
            spriteRenderer.sprite = buildFrames[frame];
            transform.localScale = Vector3.one * Mathf.Lerp(cubeScale, 1f, progress);
        }
    }
}
