using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HoldYourGround.Battle.Enemies;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace HoldYourGround.Editor;

// Builds each enemy from frames under Art/Sprites/<Name>/<Clip>/: import settings (feet-centred pivots so every
// clip lines up), clips, animator controller and prefab. Rerunnable; overwrites in place and keeps GUIDs.
public static class EnemyPrefabBuilder
{
    private const string SpriteRoot = "Assets/_Game/Art/Sprites/Enemies";
    private const string AnimationRoot = "Assets/_Game/Art/Animations/Enemies";
    private const string PrefabRoot = "Assets/_Game/Prefabs/Battle";
    private const string WalkerMaterial = "Assets/_Game/Settings/Walker.physicsMaterial2D";

    private enum Role { Idle, Move, Attack, Death }

    // Which frame of an attack clip carries the hit Animation Event.
    private enum HitFrame
    {
        // First frame whose opaque area reaches well past the body on the facing side: a projectile leaving.
        FirstReachBeyondBody,
        // The frame of furthest reach on the facing side: a swing landing.
        MaxReach,
    }

    private sealed class Clip
    {
        public string Folder;
        public Role Role;
        public int FrameRate = 24;
        public string EventName;
        public HitFrame HitFrame;
        // For attack clips on a ShooterEnemy: the ShootUp value this clip answers to.
        public bool? ShootUp;
        public bool Loop => Role is Role.Idle or Role.Move;
    }

    private sealed class Recipe
    {
        public string Name;
        public Type EnemyType;
        public float PixelsPerUnit = 300f;
        public bool Flies;
        // Wider than tall (a crawler): the capsule lies on its side instead of standing up.
        public bool WideBody;
        public Clip[] Clips;
        // Shooters only: sprite under Art/Sprites/<Name>/ used for the projectile prefab.
        public string ProjectileSprite;
        public string ProjectilePrefabName;
    }

    private static readonly Recipe ShooterZombie = new()
    {
        Name = "ShooterZombie",
        EnemyType = typeof(ShooterEnemy),
        ProjectileSprite = "Spit.png",
        ProjectilePrefabName = "ZombieSpit",
        Clips = new[]
        {
            new Clip { Folder = "Idle", Role = Role.Idle },
            new Clip { Folder = "Walk", Role = Role.Move },
            new Clip { Folder = "ShootLevel", Role = Role.Attack, FrameRate = 30, EventName = nameof(ShooterEnemy.Shoot), HitFrame = HitFrame.FirstReachBeyondBody, ShootUp = false },
            new Clip { Folder = "ShootUp", Role = Role.Attack, FrameRate = 30, EventName = nameof(ShooterEnemy.Shoot), HitFrame = HitFrame.FirstReachBeyondBody, ShootUp = true },
            new Clip { Folder = "Death", Role = Role.Death },
        },
    };

    private static readonly Recipe Giant = new()
    {
        Name = "Giant",
        EnemyType = typeof(MeleeEnemy),
        // Drawn on the same canvas size as the zombies; a lower PPU is what makes it a giant.
        PixelsPerUnit = 200f,
        Clips = new[]
        {
            new Clip { Folder = "Idle", Role = Role.Idle, FrameRate = 16 },
            new Clip { Folder = "Walk", Role = Role.Move },
            new Clip { Folder = "Attack", Role = Role.Attack, FrameRate = 12, EventName = nameof(MeleeEnemy.DealDamage), HitFrame = HitFrame.MaxReach },
            new Clip { Folder = "Death", Role = Role.Death, FrameRate = 12 },
        },
    };

    private static readonly Recipe Flyer = new()
    {
        Name = "Flyer",
        EnemyType = typeof(FlyingEnemy),
        Flies = true,
        ProjectileSprite = "Shard.png",
        ProjectilePrefabName = "FlyerShard",
        Clips = new[]
        {
            new Clip { Folder = "Idle", Role = Role.Idle },
            new Clip { Folder = "Fly", Role = Role.Move },
            new Clip { Folder = "Attack", Role = Role.Attack, FrameRate = 30, EventName = nameof(ShooterEnemy.Shoot), HitFrame = HitFrame.FirstReachBeyondBody },
            new Clip { Folder = "Death", Role = Role.Death, FrameRate = 12 },
        },
    };

    private static readonly Recipe Swarmer = new()
    {
        Name = "Swarmer",
        EnemyType = typeof(MeleeEnemy),
        // Drawn large; a higher PPU keeps it knee-high next to the zombies.
        PixelsPerUnit = 450f,
        WideBody = true,
        Clips = new[]
        {
            new Clip { Folder = "Idle", Role = Role.Idle },
            new Clip { Folder = "Walk", Role = Role.Move, FrameRate = 30 },
            new Clip { Folder = "Attack", Role = Role.Attack, FrameRate = 24, EventName = nameof(MeleeEnemy.DealDamage), HitFrame = HitFrame.MaxReach },
            new Clip { Folder = "Death", Role = Role.Death, FrameRate = 12 },
        },
    };

    [MenuItem("Hold Your Ground/Build/Shooter Zombie Prefab")]
    public static void BuildShooterZombie() => Build(ShooterZombie);

    [MenuItem("Hold Your Ground/Build/Giant Prefab")]
    public static void BuildGiant() => Build(Giant);

    [MenuItem("Hold Your Ground/Build/Flyer Prefab")]
    public static void BuildFlyer() => Build(Flyer);

    [MenuItem("Hold Your Ground/Build/Swarmer Prefab")]
    public static void BuildSwarmer() => Build(Swarmer);

    [MenuItem("Hold Your Ground/Build/All Enemy Prefabs")]
    public static void BuildAll()
    {
        Build(ShooterZombie);
        Build(Giant);
        Build(Flyer);
        Build(Swarmer);
    }

    private static void Build(Recipe recipe)
    {
        Directory.CreateDirectory($"{AnimationRoot}/{recipe.Name}");

        AnimatorController controller = BuildController(recipe);
        Projectile projectile = recipe.ProjectileSprite != null ? BuildProjectilePrefab(recipe) : null;
        BuildEnemyPrefab(recipe, controller, projectile);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"{nameof(EnemyPrefabBuilder)}: built {PrefabRoot}/{recipe.Name}.prefab");
    }

    #region Sprites
    private static Sprite[] ImportClipFrames(Recipe recipe, Clip clip, out int hitFrame)
    {
        string[] paths = SpriteClipTools.FramePaths($"{SpriteRoot}/{recipe.Name}/{clip.Folder}");
        SpriteClipTools.Frame[] frames = paths.Select(SpriteClipTools.ReadFrame).ToArray();
        if (frames[0].IsEmpty)
            throw new InvalidOperationException($"{clip.Folder}: frame 0 is blank; the pivot needs a body");
        // Frame 0 is the body alone; the pivot sits between its feet so every clip stands on the same point.
        Vector2 pivot = SpriteClipTools.FeetPivot(frames[0], recipe.PixelsPerUnit);
        hitFrame = clip.EventName == null ? -1 : FindHitFrame(clip, frames);
        return SpriteClipTools.ImportFrames(paths, recipe.PixelsPerUnit, pivot);
    }

    private static int FindHitFrame(Clip clip, SpriteClipTools.Frame[] frames)
    {
        RectInt first = frames[0].Opaque;
        switch (clip.HitFrame)
        {
            case HitFrame.FirstReachBeyondBody:
                // Steps and arm swings stay well under half a body width; a projectile leaving does not.
                for (int i = 1; i < frames.Length; i++)
                    if (frames[i].Opaque.xMax - first.xMax > first.width * 0.4f)
                        return i;
                throw new InvalidOperationException($"{clip.Folder}: no frame reaches beyond the body");
            case HitFrame.MaxReach:
                int best = 0;
                for (int i = 1; i < frames.Length; i++)
                    if (frames[i].Opaque.xMax > frames[best].Opaque.xMax)
                        best = i;
                return best;
            default:
                throw new ArgumentOutOfRangeException(nameof(clip.HitFrame));
        }
    }
    #endregion

    #region Clips and controller
    private static AnimationClip BuildClip(Recipe recipe, Clip clip)
    {
        Sprite[] frames = ImportClipFrames(recipe, clip, out int hitFrame);
        AnimationEvent[] events = clip.EventName != null
            ? new[] { SpriteClipTools.EventAtFrame(clip.EventName, hitFrame, clip.FrameRate) }
            : Array.Empty<AnimationEvent>();
        return SpriteClipTools.WriteClip($"{AnimationRoot}/{recipe.Name}/{clip.Folder}.anim", frames, clip.FrameRate, clip.Loop, events);
    }

    private static AnimatorController BuildController(Recipe recipe)
    {
        string path = $"{AnimationRoot}/{recipe.Name}/{recipe.Name}.controller";
        AssetDatabase.DeleteAsset(path);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(path);

        // Same parameter names Enemy drives on the hand-built melee controller.
        controller.AddParameter("IsDead", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsWalking", AnimatorControllerParameterType.Bool);
        controller.AddParameter("isAttacking", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        bool isShooter = typeof(ShooterEnemy).IsAssignableFrom(recipe.EnemyType);
        if (isShooter)
            controller.AddParameter("ShootUp", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        var states = new Dictionary<Clip, AnimatorState>();
        int row = 0;
        foreach (Clip clip in recipe.Clips)
        {
            AnimatorState state = machine.AddState(clip.Folder, new Vector3(clip.Role == Role.Attack ? 560 : 280, 120 + 120 * row++));
            state.motion = BuildClip(recipe, clip);
            states[clip] = state;
        }

        AnimatorState idle = states.Single(s => s.Key.Role == Role.Idle).Value;
        AnimatorState move = states.Single(s => s.Key.Role == Role.Move).Value;
        AnimatorState death = states.Single(s => s.Key.Role == Role.Death).Value;
        machine.defaultState = idle;

        Instant(idle, move).AddCondition(AnimatorConditionMode.If, 0, "IsWalking");
        Instant(move, idle).AddCondition(AnimatorConditionMode.IfNot, 0, "IsWalking");
        foreach (AnimatorState from in new[] { idle, move })
        {
            foreach ((Clip clip, AnimatorState attack) in states.Where(s => s.Key.Role == Role.Attack).Select(s => (s.Key, s.Value)))
            {
                AnimatorStateTransition transition = Instant(from, attack);
                transition.AddCondition(AnimatorConditionMode.If, 0, "Attack");
                if (clip.ShootUp is bool shootUp)
                    transition.AddCondition(shootUp ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, "ShootUp");
            }
            Instant(from, death).AddCondition(AnimatorConditionMode.If, 0, "IsDead");
        }
        foreach (AnimatorState attack in states.Where(s => s.Key.Role == Role.Attack).Select(s => s.Value))
            AfterClip(attack, idle);
        return controller;
    }

    private static AnimatorStateTransition Instant(AnimatorState from, AnimatorState to)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0f;
        return transition;
    }

    private static void AfterClip(AnimatorState from, AnimatorState to)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = true;
        transition.exitTime = 1f;
        transition.duration = 0f;
    }
    #endregion

    #region Prefabs
    private static Projectile BuildProjectilePrefab(Recipe recipe)
    {
        string spritePath = $"{SpriteRoot}/{recipe.Name}/{recipe.ProjectileSprite}";
        SpriteClipTools.ConfigureSpriteImporter(spritePath, recipe.PixelsPerUnit, new Vector2(0.5f, 0.5f));

        var go = new GameObject(recipe.ProjectilePrefabName) { layer = LayerMask.NameToLayer("Enemy") };
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        renderer.sharedMaterial = SpriteClipTools.ReferenceSpriteMaterial();
        go.AddComponent<Projectile>();

        var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabRoot}/{recipe.ProjectilePrefabName}.prefab");
        UnityEngine.Object.DestroyImmediate(go);
        return prefab.GetComponent<Projectile>();
    }

    private static void BuildEnemyPrefab(Recipe recipe, AnimatorController controller, Projectile projectile)
    {
        var go = new GameObject(recipe.Name) { layer = LayerMask.NameToLayer("Enemy") };

        string idleFolder = $"{SpriteRoot}/{recipe.Name}/{recipe.Clips.Single(c => c.Role == Role.Idle).Folder}";
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteClipTools.FramePaths(idleFolder)[0]);
        renderer.sharedMaterial = SpriteClipTools.ReferenceSpriteMaterial();

        var body = go.AddComponent<Rigidbody2D>();
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        if (recipe.Flies)
            body.gravityScale = 0f;

        // Pivot is at the feet, so the capsule is lifted by half its height.
        Bounds spriteBounds = renderer.sprite.bounds;
        var capsule = go.AddComponent<CapsuleCollider2D>();
        // Frictionless: pressing into a step would otherwise drag on the hop that is meant to clear it.
        capsule.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(WalkerMaterial);
        capsule.direction = recipe.WideBody ? CapsuleDirection2D.Horizontal : CapsuleDirection2D.Vertical;
        capsule.size = recipe.WideBody
            ? new Vector2(spriteBounds.size.x * 0.8f, spriteBounds.size.y * 0.8f)
            : new Vector2(spriteBounds.size.x * 0.45f, spriteBounds.size.y);
        capsule.offset = new Vector2(0f, spriteBounds.size.y * 0.5f);

        go.AddComponent<Animator>().runtimeAnimatorController = controller;

        var enemy = (Enemy)go.AddComponent(recipe.EnemyType);
        var serialized = new SerializedObject(enemy);
        serialized.FindProperty("targetLayer").intValue = LayerMask.GetMask("Miners", "Defense", "Ship");
        serialized.FindProperty("groundLayer").intValue = LayerMask.GetMask("Ground");
        serialized.FindProperty("wallLayer").intValue = LayerMask.GetMask("Defense", "Structure", "Ground");
        if (projectile)
            serialized.FindProperty("projectilePrefab").objectReferenceValue = projectile;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabRoot}/{recipe.Name}.prefab");
        UnityEngine.Object.DestroyImmediate(go);
    }
    #endregion
}
