using System.IO;
using System.Linq;
using HoldYourGround.Battle.RTS;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace HoldYourGround.Editor;

/// <summary>
/// Builds the structures a miner places from Art/Sprites/Battle/&lt;Name&gt;/{Build,Broken}: the prefab
/// (rebuilt in place so scene references survive) with a Buildable, its cube-to-structure Build clip
/// and Broken clip, plus the miner's PlaceBlock clip and the PlaceBlock/Fixing states on
/// Miner.controller. Rerunnable.
/// </summary>
public static class StructurePrefabBuilder
{
    private const string SpriteRoot = "Assets/_Game/Art/Sprites/Battle";
    private const string AnimationRoot = "Assets/_Game/Art/Animations/Battle";
    private const string PrefabRoot = "Assets/_Game/Prefabs/Battle";
    private const int FrameRate = 15;
    // World size the starting cube is shown at; the pack draws it much smaller than the finished structure.
    private const float CubeUnits = 1f;

    private const string MinerSprites = "Assets/_Game/Art/Sprites/Miner/PlacingBlock";
    private const string MinerAnimations = "Assets/_Game/Art/Animations/Miner";
    private const string MinerController = MinerAnimations + "/Miner.controller";
    private const string PlaceBlockState = "PlaceBlock";
    private const string FixingState = "Fixing";
    // Matches the miner's other clips (Idle is 356x999 at 500 PPU, centre pivot: pivot sits 1 unit above the feet).
    private const float MinerPixelsPerUnit = 500f;
    private const float MinerFeetToPivot = 1f;
    private const int MinerFrameRate = 24;

    private sealed class Recipe
    {
        public string Name;
        // Existing prefab file name; the wall predates the naming convention.
        public string PrefabName;
        // Width of the finished art in pixels per world unit: the wall fills one tile, the base sits a bit wider.
        public float PixelsPerUnit;
        public float BuildSeconds;
        public bool Targetable = true;
        public bool IsMount;
        public bool RequiresMount;
        // Each frame pivots on its own bulk (turret: the body, not the barrel) instead of frame 0's cube centre.
        public bool PivotOnBulk;
        public bool Tracks;
    }

    private static readonly Recipe Wall = new() { Name = "Wall", PrefabName = "wall", PixelsPerUnit = 229f, BuildSeconds = 6f };
    private static readonly Recipe TurretBase = new() { Name = "TurretBase", PrefabName = "TurretBase", PixelsPerUnit = 300f, BuildSeconds = 8f, Targetable = false, IsMount = true };
    // The gun art is a wide strip; 500 PPU keeps it about as wide as the base it sits on.
    private static readonly Recipe Turret = new() { Name = "Turret", PrefabName = "Turret", PixelsPerUnit = 500f, BuildSeconds = 8f, RequiresMount = true, PivotOnBulk = true, Tracks = true };

    [MenuItem("Hold Your Ground/Build/Wall Prefab")]
    public static void BuildWall() => Build(Wall);

    [MenuItem("Hold Your Ground/Build/Turret Base Prefab")]
    public static void BuildTurretBase() => Build(TurretBase);

    [MenuItem("Hold Your Ground/Build/Turret Prefab")]
    public static void BuildTurret() => Build(Turret);

    [MenuItem("Hold Your Ground/Build/All Structure Prefabs")]
    public static void BuildAll()
    {
        Build(Wall);
        Build(TurretBase);
        Build(Turret);
    }

    private static void Build(Recipe recipe)
    {
        Directory.CreateDirectory($"{AnimationRoot}/{recipe.Name}");
        BuildStructurePrefab(recipe);
        WireMinerBuildStates();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"{nameof(StructurePrefabBuilder)}: built {PrefabRoot}/{recipe.PrefabName}.prefab");
    }

    #region Structure
    private static void BuildStructurePrefab(Recipe recipe)
    {
        AnimationClip build = StructureClip(recipe, "Build", out float cubeUnits);
        AnimationClip broken = StructureClip(recipe, "Broken", out _);
        Sprite[] buildFrames = AnimationUtility.GetObjectReferenceCurve(build, AnimationUtility.GetObjectReferenceCurveBindings(build)[0]).Select(k => (Sprite)k.value).ToArray();

        string controllerPath = $"{AnimationRoot}/{recipe.Name}/{recipe.Name}.controller";
        AssetDatabase.DeleteAsset(controllerPath);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.AddParameter("Broken", AnimatorControllerParameterType.Trigger);
        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState buildState = machine.AddState(Buildable.BuildState, new Vector3(280, 120));
        buildState.motion = build;
        AnimatorState brokenState = machine.AddState("Broken", new Vector3(560, 120));
        brokenState.motion = broken;
        machine.defaultState = buildState;
        AnimatorStateTransition toBroken = machine.AddAnyStateTransition(brokenState);
        toBroken.hasExitTime = false;
        toBroken.duration = 0f;
        toBroken.AddCondition(AnimatorConditionMode.If, 0, "Broken");

        var go = new GameObject(recipe.PrefabName) { layer = LayerMask.NameToLayer("Structure") };
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = buildFrames[0];
        renderer.sharedMaterial = SpriteClipTools.ReferenceSpriteMaterial();
        go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;

        // Pivot is at the base; the box covers the finished structure's footprint.
        Sprite finished = buildFrames[^1];
        var box = go.AddComponent<BoxCollider2D>();
        box.size = new Vector2(finished.bounds.size.x * 0.9f, finished.bounds.size.y);
        box.offset = new Vector2(0f, finished.bounds.size.y * 0.5f);

        go.AddComponent<Animator>().runtimeAnimatorController = controller;

        var buildable = go.AddComponent<Buildable>();
        var serialized = new SerializedObject(buildable);
        serialized.FindProperty("icon").objectReferenceValue = finished;
        SerializedProperty frames = serialized.FindProperty("buildFrames");
        frames.arraySize = buildFrames.Length;
        for (int i = 0; i < buildFrames.Length; i++)
            frames.GetArrayElementAtIndex(i).objectReferenceValue = buildFrames[i];
        serialized.FindProperty("cubeScale").floatValue = CubeUnits / cubeUnits;
        serialized.FindProperty("buildSeconds").floatValue = recipe.BuildSeconds;
        serialized.FindProperty("targetable").boolValue = recipe.Targetable;
        serialized.FindProperty("isMount").boolValue = recipe.IsMount;
        serialized.FindProperty("requiresMount").boolValue = recipe.RequiresMount;
        // The finished sprite's top edge is where a mounted structure's pivot lands.
        serialized.FindProperty("mountOffset").vector2Value = recipe.IsMount ? new Vector2(0f, finished.bounds.max.y) : Vector2.zero;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        if (recipe.Tracks)
        {
            var tracker = go.AddComponent<TurretTracker>();
            var trackerSerialized = new SerializedObject(tracker);
            trackerSerialized.FindProperty("enemyLayer").intValue = LayerMask.GetMask("Enemy");
            trackerSerialized.ApplyModifiedPropertiesWithoutUndo();
        }

        PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabRoot}/{recipe.PrefabName}.prefab");
        Object.DestroyImmediate(go);
    }

    /// <param name="cubeUnits">World height of frame 0's cube at the recipe's PPU.</param>
    private static AnimationClip StructureClip(Recipe recipe, string folder, out float cubeUnits)
    {
        // Blank flash frames are dropped: a scrubbed build would otherwise hold an invisible structure.
        (string path, SpriteClipTools.Frame frame)[] usable = SpriteClipTools.FramePaths($"{SpriteRoot}/{recipe.Name}/{folder}")
            .Select(p => (p, SpriteClipTools.ReadFrame(p))).Where(f => !f.Item2.IsEmpty).ToArray();
        string[] paths = usable.Select(f => f.path).ToArray();
        SpriteClipTools.Frame[] frames = usable.Select(f => f.frame).ToArray();
        cubeUnits = frames[0].Opaque.height / recipe.PixelsPerUnit;

        Sprite[] sprites;
        if (recipe.PivotOnBulk)
        {
            for (int i = 0; i < paths.Length; i++)
                SpriteClipTools.ConfigureSpriteImporter(paths[i], recipe.PixelsPerUnit, SpriteClipTools.BulkPivot(frames[i]));
            sprites = paths.Select(AssetDatabase.LoadAssetAtPath<Sprite>).ToArray();
        }
        else
        {
            sprites = SpriteClipTools.ImportFrames(paths, recipe.PixelsPerUnit, SpriteClipTools.FeetPivot(frames[0], recipe.PixelsPerUnit));
        }
        return SpriteClipTools.WriteClip($"{AnimationRoot}/{recipe.Name}/{folder}.anim", sprites, FrameRate, loop: false);
    }
    #endregion

    #region Miner
    private static void WireMinerBuildStates()
    {
        string[] paths = SpriteClipTools.FramePaths(MinerSprites);
        Vector2 pivot = SpriteClipTools.FeetPivot(SpriteClipTools.ReadFrame(paths[0]), MinerPixelsPerUnit, MinerFeetToPivot);
        Sprite[] frames = SpriteClipTools.ImportFrames(paths, MinerPixelsPerUnit, pivot);
        // The cube touches the ground on the last frame.
        AnimationClip placeClip = SpriteClipTools.WriteClip($"{MinerAnimations}/{PlaceBlockState}.anim", frames, MinerFrameRate, loop: false,
            SpriteClipTools.EventAtFrame(nameof(MinerUnit.PlaceBuilding), frames.Length - 1, MinerFrameRate));

        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(MinerController);
        if (controller.parameters.All(p => p.name != MinerUnit.BuildTrigger))
            controller.AddParameter(MinerUnit.BuildTrigger, AnimatorControllerParameterType.Trigger);
        if (controller.parameters.All(p => p.name != MinerUnit.FixingParam))
            controller.AddParameter(MinerUnit.FixingParam, AnimatorControllerParameterType.Bool);

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState idle = machine.states.Select(s => s.state).First(s => s.name == "Idle");

        AnimatorState existing = machine.states.Select(s => s.state).FirstOrDefault(s => s.name == PlaceBlockState);
        if (existing)
            machine.RemoveState(existing);
        AnimatorState place = machine.AddState(PlaceBlockState, new Vector3(560, 360));
        place.motion = placeClip;
        AnimatorStateTransition enterPlace = idle.AddTransition(place);
        enterPlace.hasExitTime = false;
        enterPlace.duration = 0f;
        enterPlace.AddCondition(AnimatorConditionMode.If, 0, MinerUnit.BuildTrigger);
        AnimatorStateTransition exitPlace = place.AddTransition(idle);
        exitPlace.hasExitTime = true;
        exitPlace.exitTime = 1f;
        exitPlace.duration = 0f;

        // Fixing (the wrench loop) already exists on the controller with no way in; MinerUnit holds it while constructing.
        AnimatorState fixing = machine.states.Select(s => s.state).First(s => s.name == FixingState);
        foreach (AnimatorStateTransition stale in fixing.transitions)
            fixing.RemoveTransition(stale);
        foreach (AnimatorStateTransition stale in idle.transitions.Where(t => t.destinationState == fixing).ToArray())
            idle.RemoveTransition(stale);
        AnimationClipSettings fixingSettings = AnimationUtility.GetAnimationClipSettings((AnimationClip)fixing.motion);
        fixingSettings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings((AnimationClip)fixing.motion, fixingSettings);
        AnimatorStateTransition enterFixing = idle.AddTransition(fixing);
        enterFixing.hasExitTime = false;
        enterFixing.duration = 0.1f;
        enterFixing.AddCondition(AnimatorConditionMode.If, 0, MinerUnit.FixingParam);
        AnimatorStateTransition exitFixing = fixing.AddTransition(idle);
        exitFixing.hasExitTime = false;
        exitFixing.duration = 0.1f;
        exitFixing.AddCondition(AnimatorConditionMode.IfNot, 0, MinerUnit.FixingParam);

        EditorUtility.SetDirty(controller);
    }
    #endregion
}
