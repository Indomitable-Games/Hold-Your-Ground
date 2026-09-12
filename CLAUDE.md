# Project Conventions

Team reads code fluently. Optimize for that — not for explaining the obvious.

Written for *Hold Your Ground*, a Unity 6 (URP 2D) game with three phases — **Menu** (base/loadout/shop),
**Mining** (drill ship descending through procedurally generated rock), **Battle** (RTS defense in a cave
while the ship is repaired). Almost all content (items, resources, planets, factions, enemies, battles,
generation settings) is JSON so the game is moddable. Package choices are the project's actual ones
(Newtonsoft.Json, Cinemachine 3, new Input System, TextMesh Pro).

## String formatting
- Interpolate: `$"{variable} rest of string"`. No `string.Format`, no `+` concatenation, no structured-logging placeholders — this applies to `Debug.Log*` calls too.

## Comments & naming
- Default: no comment. If a function's purpose isn't obvious, the fix is a better name — not a comment. This applies to XML `///` summaries too: a `/// <summary>` that restates what a method does on a method with a vague name means the name is wrong. Rename it and delete the comment.
- The narrow exception: behavior with multiple branches/outcomes that no single verb phrase can cover. A short `/// <summary>` earns its place there.
- `/// <param>` is fine for a parameter's *valid values or source* when that isn't obvious from its type (a string that must be a JSON `id`; a layer mask that must include the ship's layer).
- A brief `//` line inside a method body for a non-obvious *why* (a Unity footgun, a workaround, a physics/ordering rationale) is fine.
- TODOs are the exception to "keep it short": a multi-line `/// <summary>` laying out what's left on a stub (an item behaviour that isn't wired up yet) is fine.
- A class-level `/// <summary>` restating the class name is the same mistake — delete it. Keep one only when it points somewhere non-obvious or states a real constraint ("this method name is called by an Animation Event on the Miner prefab and must not change").
- Names that are part of a Unity contract — Animation Event targets, `SendMessage` targets, Input Action names, JSON keys — get a `//` line saying so, because renaming them silently breaks something outside the compiler's view.
- Typos in identifiers, folder names, and JSON keys are bugs. Fix them when touched.
- AI-generated responses in chat/PRs: brief. No restating the task, no "Summary" essays.

## Namespaces
- File-scoped for every plain class: `namespace HoldYourGround.Battle.RTS;` (each assembly's `csc.rsp` sets `-langversion:10` to allow this).
- **Exception, forced by Unity:** any file containing a `MonoBehaviour`/`ScriptableObject`/`Editor` subclass uses the block form. Unity's editor-side script parser (not the C# compiler) maps a script asset to its class, and it does not understand file-scoped namespaces — the code compiles, but the inspector shows "No MonoBehaviour scripts in the file" and every prefab/scene reference to that script breaks. Verified on 6000.0.40f1.
- Root namespace `HoldYourGround` maps to `Assets/_Game/Scripts/`. Below that the namespace must exactly mirror the physical folder path — no exceptions for hand-written code. `Assets/_Game/Scripts/Battle/RTS/BuildPlacement.cs` is `HoldYourGround.Battle.RTS`. If a namespace doesn't match its folder, that's a bug: fix it.
- Third-party code under `Assets/ThirdParty/` is exempt — it isn't hand-edited to match.

## Regions
- Wrap large logical groupings in `#region WhatThisGroupIs` / `#endregion`, named for the concern (not "Setup", "Stuff"). Applies to any large class — a scene controller groups into `Prefab references`, `Scene build`, `Spawn area`; a unit into `Movement`, `Combat`, `RTS commands`.

## Folder structure
```
Assets/
  _Game/                    everything we own; sorts to the top of the Project window
    Scripts/
      Content/              JSON definitions, the ContentDatabase that loads them, and the runtime objects built from them
        Defs/               one file per JSON shape: ResourceDef, PlanetDef, ItemDef, FactionDef, EnemyDef, BattleDef, ...
        Runtime/            objects gameplay actually uses (Resource, Planet, ...) — built from Defs, never a Def itself
      Items/                the cross-phase item system: IItemBehaviour, the behaviour registry, one folder per behaviour family
      Core/                 RunState (what carries between scenes), SceneFlow (typed scene loading), GameBootstrap
      Shared/               cross-cutting code not tied to one phase
        UI/                 reusable widgets: DynamicButtonBar, ResourceSlider, InventoryGrid, DraggableItem, PlanetCarousel
        Utilities/          plain static helpers with no relationship to an existing type
        Extensions/         `this`-parameter extension methods on existing types
      Menu/                 phase 1 — main menu, ship screen (shop, planet select, loadout), settings, pause
      Mining/               phase 2 — drill ship, chunked world generation, mining HUD
      Battle/               phase 3 — cave generation, RTS (selection, build placement, miner units), enemies, health/damage
      Editor/               editor-only tooling (sample JSON generators, custom inspectors)
    Prefabs/<Phase>/        prefabs grouped by the phase that spawns them; Menu/Ship/ for the ship screen
    Scenes/
    Art/                    Sprites/, Animations/, Tiles/, UI/
    Settings/               URP assets, input actions
  ThirdParty/               asset packs, FastNoiseLite, TextMesh Pro essentials — never edited
  Resources/                ONLY what is loaded by string path at runtime. Nothing else — everything under
                            Resources/ ships in every build whether referenced or not.
    Content/<Type>/         the JSON files — the modder-facing surface. One subfolder per Def type, files are JSON arrays.
    Tile/                   tile assets referenced by path from resource JSON
```
- Each phase folder is self-contained: its scene controller, its HUD, its gameplay. A phase never references another phase. Anything two phases need moves to `Shared/`, `Items/`, or `Core/`.
- Items live in their own top-level folder, not under a phase, because an item can be bought in Menu, act in Mining, and be built in Battle.
- Every top-level `Scripts/` folder is its own assembly (see Assembly definitions).

## Assembly definitions
- One `.asmdef` per top-level `Scripts/` folder, named `HoldYourGround.<Folder>`, `rootNamespace` set to match. `Editor/` is editor-only (`includePlatforms: ["Editor"]`). Each folder also carries its own `csc.rsp` (`-langversion:10`) — rsp files are per-assembly, one at `Assets/` root would only affect `Assembly-CSharp`.
- Dependency direction is enforced by references, lowest first:
  `Content` → nothing · `Items` → Content · `Core` → Content, Items · `Shared` → nothing · phases (`Menu`, `Mining`, `Battle`) → Content, Items, Core, Shared · `Editor` → everything.
- A phase never references another phase. If the compiler says it needs to, the code belongs in a lower layer.
- Unity package references (`Unity.InputSystem`, `Unity.Cinemachine`, `Unity.TextMeshPro`, `Newtonsoft.Json`) are declared per asmdef, only where used.

## MonoBehaviours vs plain classes
- A `MonoBehaviour` is scene glue: it holds Inspector references, reads input, drives a `Update`/`FixedUpdate` loop, and calls into plain C# for anything that is a rule. It does not own the rules.
- Gameplay rules — what a tile is worth when mined, which miner gets a build order, how a cave profile is generated, what an item does — live in plain C# classes that never touch `GameObject`/`Transform`/`Resources`. They take data in and return data out, so they can run off the main thread, in the editor, or in a test.
- The split is the same as the Blazor controller/service split: the MonoBehaviour is the controller, the plain class is the service.
- Don't reach for `MonoBehaviour` because Unity's "Create > C# Script" template gives you one. A class that is never attached to a GameObject is a plain class.
- Constructors of plain classes never call Unity APIs (`Resources.Load`, `Instantiate`, `Sprite.Create`, `new Texture2D`). Anything that needs the engine happens in a factory or the MonoBehaviour that owns the scene.
- No empty `Start()`/`Update()`/`Awake()` — Unity still calls them. Delete them.
- Serialized fields: `[SerializeField] private` with a `[Header]` when there's more than a handful. Public fields only when another script genuinely sets them at runtime.
- `[RequireComponent]` for every component a script `GetComponent`s in `Awake`. Cache component lookups in `Awake`, never in `Update`.
- A `MonoBehaviour` that spawns a scene from prefabs (a scene controller) exposes one `Build(Transform parent)` used by both `Start()` and the editor preview button — never two copies of the spawn list.

## State between scenes
- `Core/RunState` is the *only* thing that carries between scenes: chosen planet, loadout, ship inventory, resources mined, current depth, battle index. It is a plain class, created once at bootstrap, and it is mutable game state — nothing else is.
- `Content/ContentDatabase` is the *only* thing that holds loaded JSON content. It is immutable after load. Nothing ever writes into a loaded Def or a runtime object built from one.
- Never a static "Globals" grab-bag. Static classes that hold shared state get that state set exactly once from `GameBootstrap`, at the startup step where the class becomes usable — a `Initialize(...)` pattern. Don't let a static run with a null database because nobody wired it up.
- Scenes are loaded through `Core/SceneFlow` with a `GameScene` enum — never `SceneManager.LoadScene("Mining")` with a string in a phase script.

## Content & JSON (modding surface)
- One Def type per JSON shape, one file per Def under `Content/Defs/`, suffix `Def`. Defs are plain settable properties with sensible defaults — **no constructors**, so adding a field never breaks existing JSON or requires a signature change. `[JsonProperty("camelCaseKey")]` on every property; keys are camelCase everywhere.
- Every Def has a string `id` (snake_case, stable, what other JSON references). Display `name` is separate and free to change.
- A Def never references a Unity type (`Vector2Int`, `Sprite`, `GameObject`). Sizes are `{ "width": 2, "height": 2 }` via a small `GridSizeDef`; assets are referenced by string path or key and resolved by `ContentDatabase`/a factory after load.
- Anything a designer or modder should be able to tune — enemy stats, battle waves, cave generation, camera limits, spawn area shape — is a Def, not an Inspector field and not a literal in code. Inspector fields are for wiring prefabs, not for balance.
- `ContentDatabase.Load()` reads `Resources/Content/<Folder>/*.json` first, then `Application.streamingAssetsPath/Mods/<mod>/**`; later files override earlier ones by `id`. Then it **validates** — every cross-reference (`item.faction`, `planet.tiles[].resource`, `battle.enemies[].enemy`) must resolve, and a failure names the file, the id, and the bad key. A modder should never see a `KeyNotFoundException`.
- A Def that needs engine assets baked (a `ResourceDef`'s tiles, a `PlanetDef`'s ore sprites) is converted to a runtime object (`Resource`, `Planet`) once, inside `ContentDatabase`. A pure-data Def (`EnemyDef`, `BattleDef`, `GameSettingsDef`) is used as-is — it is immutable after load, so wrapping it would only add a file. Gameplay never sees a Def that has a runtime counterpart.
- `Editor/` sample generators produce the shipped JSON from code so the shape is always in sync with the Defs. Regenerate, don't hand-edit, when a Def changes.

## Items
- An item is data (`ItemDef`) plus a list of behaviours: `"behaviours": [ { "type": "fuelTank", "capacity": 200 }, { "type": "turret", "range": 5 } ]`.
- Each behaviour `type` maps to one C# class implementing `IItemBehaviour` via a registry in `Items/`. Modders compose from existing behaviours; new behaviours are new classes, registered once.
- A behaviour declares which phases it participates in. The phase asks the item for its behaviours; the item never knows about the phase.

## Input
- New Input System only. All bindings live in `Settings/InputSystem_Actions.inputactions`; scripts read actions by reference or by name from that asset. Never `Input.GetKey`, `Input.mousePosition`, `Input.GetAxis`, `Input.GetMouseButtonDown`.
- One input reader per phase; other scripts in the phase read state from it rather than subscribing to actions themselves.

## Logging
- `Debug.LogError` for anything broken that someone must act on — a missing prefab reference, an unresolvable content id, a state that "can't happen". Include what was expected and what was found: `$"{name}: prefab '{key}' not found in ContentDatabase"`.
- `Debug.LogWarning` for recoverable oddities the player won't notice.
- No `Debug.Log` left in committed gameplay code. Trace logging while debugging is fine; remove it before commit. `Console.WriteLine` prints nothing in Unity — never use it.
- A missing Inspector reference is checked once, in `Awake`/`Build`, with `LogError` naming the field — not a null check scattered through `Update`.

## Interfaces, models, enums
- An interface with exactly one implementation lives in the *same file* as that implementation. Split into separate files only once a second real implementation exists.
- One type per file for Defs, runtime objects, and anything shared. Small related enums may share one `Enums.cs` in the folder that owns them.
- An enum isn't a model just because a method needs to communicate an outcome. Return `bool` for pass/fail; reach for an enum only when a caller genuinely branches on more than that.
- Prefer `readonly struct`/`record` for small value types passed between layers (a `TileHit`, a `SpawnPoint`).

## Editor tooling
- Anything that references `UnityEditor` lives under `Editor/` (its own editor-only asmdef). A `using UnityEditor.*` in a runtime script breaks the player build — the compiler won't catch it until you build.
- Custom inspectors are for workflow (the "Preview Setup" button), not for hiding fields that should be JSON.

## Dead code & optionality
- Delete commented-out code, unused fields, and second code paths nothing selects (a legacy-input fallback, an alternate loader). If it isn't reachable, it's noise that still has to be read.
- Don't extract a private helper for something called exactly once just to give it a name; keep it inline in the method that reads top-to-bottom. Extract when it's genuinely called from more than one place.
