# Hold Your Ground — Game Design

Living design doc, merged from the team's notes and decisions. Points marked **(Q#)** are still open; see the list at the end. "Built" says what the game has today.

## Pitch
A reverse *Learn to Fly 3*. You ride a drill ship that drills straight down through a planet toward its core, gathering resources. The drill ship wears down and eventually breaks, you go back to the hub, upgrade, and drop again — further each time.

Inspirations: *Learn to Fly 3* (run pacing), *Motherload* (mining and selling), *Dome Keeper* (mining phase, then a defense phase), *Deep Rock Galactic* (holding out while something finishes).

**Story:** you've just bought the mining rights to a planet, and an assistant shows you the ropes. A bigger hook for why can come later.

Like *Dome Keeper*, the game alternates between two phases: mining, then defending in a cave. Matter Eaters get stronger the deeper you go, and on every planet a boss sits by the core, eating it.

## Names
- **Drill ship** — the vehicle that drills (the code still says dropship / drill ship in places).
- **Spaceship** or **hub** — the ship between drops, depending on context.
- **Crew** — the little workers (the code says MinerUnit).
- **Matter Eaters** — the enemies.

## Release plan
| Release | Content |
|---|---|
| MVP | Planet 1 (Earth-like), no boss |
| 1.0 | Planet 1 with its boss |
| 2.0 | All five planets, each with a boss |

## Planets and progression
A playthrough goes: **starting planet → one faction planet of your choice → the Molten planet** (final). Every planet has a boss defending its core. You can visit every faction planet if you want.

- The **core** is a prestige material you can only get once per planet, by beating that planet's boss.
- A core is needed to upgrade the engine (to reach the next planet), and also buys a strong reward from the faction of your choice — something that feels like a real power jump, not just access to another planet. Not needed for MVP.
- On the final planet, the Matter Eater has fully consumed the core and *is* the planet — the final boss.

| | 1 Earth-like (start) | 2 Desert | 3 Lush | 4 Icy | 5 Molten (final) |
|---|---|---|---|---|---|
| Faction planet for | — | Dwarves | Elves | Lattice | — |
| Rock | Gray | Sandy | Green mossy | Blue-purple | Dark grey/black with lava |
| Base resource | Coal | Coal | Coal | Coal | Platinum |
| Money | Gold, Diamond | Diamond | Gold | Gold | Gold, Topaz (blue crystal) |
| Dwarven | Iron | Iron, Titanium, Adamantine (dark blue-purple crystal) | Iron | Iron | Vulcanite (flaming steel) |
| Elven | Lapis | Lapis | Lapis, Orichalcum (bronze/blue-green), Mithril (light blue-green) | Lapis | Arcanite (vibrant red/gold) |
| Lattice | Copper | Copper | Copper | Copper, Cobalt, Quartz | Nanoferrite (dark green) |

Each planet's tile set needs base rock, bedrock, a soft sand-like rock (faster to mine, fewer ores), ores, and the core.

**Built:** one sample planet with stone, coal, copper, diamond, gold, iron and lapis, with caves at depths 10 000 / 20 000 / 30 000 and no core.

## Core loop
1. **Hub**
   - Research items with ores; buy the items for this run with money; upgrade the drill ship; pick a planet and a scanned ore (see Hub rooms).
   - Pack the drill ship's cargo grid. **Every item takes cargo space, crew included** — deciding what to bring is the challenge.
2. **Mining**
   - Steer left and right. The Speed upgrade unlocks W/S (faster/slower) at tier 1 and a throttle at max tier.
   - Mine ore veins; use mining items (missiles, satchels, …).
   - Deeper down, small leech-like Matter Eaters attach and hurt the drill ship; shoot them off with the **sound cannon** on top of the drill ship (see Battle).
   - Also deep down: some resources harm the drill ship, and you can drill into environmental hazards.
3. **Battle**
   - At set depths the drill ship breaks into a cave. Crew repair it while you build defenses and protect the crew and ship, RTS-style.
   - Dead Matter Eaters dissolve into a pile of a random mineral; a crew member has to go and collect it.
   - The drill ship's **sound cannon** works here too: in caves it fires slower and hits harder than in mining.
   - When the repair finishes, drilling continues.
4. **End of a run**
   - Every ending costs part of what you mined, so "should I go deeper?" is a real decision:

     | How the run ends | Lose |
     |---|---|
     | Drill ship breaks (HP reaches 0) | 25% |
     | Out of fuel (you survived) | 15% |
     | **Return Home** from the pause screen, ship still has HP | 15% |
     | Return Home right after a battle | Nothing, like a goal achieved |

   - After every run, a **run summary**: depth reached, ore gained, items used, best depth.
   - Items you didn't use are kept, and can be sold back to the shop for part of their price (ratio set by playtesting).
   - Items you used are gone. Crew come back unless they died.

**Built:** hub → ship screen (shop with a packing grid, planet carousel, launch) → mining (constant descent, steering, ore pickup; fuel and sharpness don't drain yet) → battle (crew build walls and turrets; enemies approach). No damage, health, win/lose, Return Home or return to the hub yet.

## Economy
- **Money ores** (gold, diamond, topaz) are only for selling.
- **Base resources** (coal; platinum on the Molten planet) pay for Miners Guild upgrades, the way faction ores pay for that faction's.
- **Faction ores** pay for that faction's research and upgrades.
- Any ore except money ores can also be sold for money. Research and upgrades are paid in ores, never money.
- **Money** only buys items in the shop for a run.

## Factions
| Faction | Focus | Ores |
|---|---|---|
| Miners Guild | No faction: general drill ship upgrades and basic gear | Coal, Platinum |
| Dwarves | Mining | Iron, Titanium, Adamantine, Vulcanite |
| Elves | Mixed: items that can be upgraded toward mining or combat | Lapis, Orichalcum, Mithril, Arcanite |
| Lattice (a hive of ancient machine minds) | Combat | Copper, Cobalt, Quartz, Nanoferrite |

- Each faction has a contact in the coms bay. For now that's story, so the world doesn't feel empty.
- Target: each of the three factions has **3 items**, each with **at least 2 upgrade paths that change the item fundamentally**.
- **Upgrade paths** change how an item fundamentally works. Once you take one, you're locked into it for the playthrough (a save is one playthrough), so replays can try different builds. You can always still use the base version.
- **Cross-overs:** each faction has one item that crosses into the other phase — the Dwarven Satchel can be a combat bomb, the Lattice Matter Compressor has a mining upgrade, and Elven items lean either way.
- **Research** unlocks items. The **shop** sells them for a run.
- Most items are single-use. Missiles are the exception, with several charges.

**Built:** two placeholder factions (Engineers, Military) with sample items; to be replaced by the four above.

## Items

### Miners Guild
- **Drill ship upgrades:**

  | Upgrade | Effect | Icon |
  |---|---|---|
  | Speed | Tier 1: W/S; max tier: throttle | Ship with three arrows |
  | Fuel | More fuel | Jerry can |
  | Sharpness | Drill dulls slower | White star on drill |
  | Inventory size | Bigger cargo grid: room for more tools and crew. Mined ore doesn't take grid space. | Backpack with + |
  | Hull armor | More HP | Shield |
  | Turn radius | Tighter turns | Double arrows pointing in |

- **Basic items:** Wall, Turret, Crew member, Sonar (pings nearby ores while mining). These get stat upgrades (shot speed, wall HP) rather than paths. They may get paths later, like thorns on walls, or a big cannon shot instead of fast fire.

### Dwarves (mining)
| Item | What it does | Upgrade paths | Art |
|---|---|---|---|
| Micro Missiles | Pick a spot far away; 3–5 missiles fly there and mine it. Several charges. | **Mega Missile**: one big, precise missile. **Many**: far more missiles, no aiming, area around the ship. | HUD holder showing charges, missile, targeting icon |
| Explosive Satchel | The drill ship drops a satchel behind it that blows a large hole. Usable in battle. | **Combat Fragments**: worse at mining, damages enemies. **Fortune blast**: higher yields. (Also noted: Bigger Satchel.) | HUD icon, satchel (top and side view), explosion |
| Reinforced Drill Armor | Faster mining, tighter turns, **caves further down** (more mining before a fight). | **Larger Drill Head**: wider tunnel, slower (art may need a change). **Lubricated Drill Head**: even faster, caves even further down. | HUD icon, sparkle effect |

Pushing caves deeper is the dwarven build for players who want more mining and ore; less of it suits players who prefer the RTS side.

### Elves (mixed)
| Item | What it does | Upgrade paths | Art |
|---|---|---|---|
| Drilling Runes | Faster repair (in caves, and passive repair while mining) plus some fortune (bonus ore). | **More fortune**, loses repair speed. **Faster repair**, loses fortune. | HUD icon (recolored drill armor), recolored drill |
| Necro Rock | A rune-carved rock that engulfs the first thing it touches: an enemy becomes an ally, an ore becomes a different resource. | Better odds of rarer ores. The converted enemy loses less HP. | Ally tint on enemies, angry-rock icon, thrown rock |
| Spell Tome | Three spells: Slowing Bubble, Explosive Rune, Haste Bubble (allies). | **Wild Magic**: full freeze, nuke, double speed, but random. **Ship Rewind**: becomes a mining item that sends the drill ship back a few seconds to grab more resources. | Bubble, ground rune tile, hourglass, tome, freeze/explosion/haste icons |

### Lattice (combat)
| Item | What it does | Upgrade paths | Art |
|---|---|---|---|
| Plasma Wall | A floor-to-ceiling wall that goes up instantly, with limited HP. Tanks break it instantly. | **Shocking Gate**: not a wall, an offensive tool. **Enraging Wall**: pulls enemies in (they run faster and stay angry), big HP pool, lasts until destroyed. | Energy shield icon, plasma wall |
| Enemy Scanner | Shows which side has more enemies about to spawn. | Enemy breakdown by type. Next cave's strength. | Scanner icon |
| Matter Compressor | A toggle inside the ship: tougher enemies that drop more minerals. | **Matter Disperser**: the reverse. **Stone yield**: bonus resources from mining stone (Lattice cross-over). | Compression toggle icon |

## Hub rooms
The ship screen shows the hub; hovering a room tints the rest grey, and clicking opens it. Each screen uses whatever layout works best.
| Room | Does | Built |
|---|---|---|
| Launch | Starts the drop | Yes |
| Shop and cargo | Buy items with money; pack the cargo grid; sell leftovers back | Shop and grid |
| Drill ship bay | Miners Guild drill ship upgrades | |
| Research bays (faction, drill ship) | Unlock items and upgrades with ores | |
| Sonar / scanner | Scan the planet for one ore; the whole run lands in a region rich in it | |
| Engines | Travel to the next planet (needs a core) | |
| Coms bay | Talk to faction contacts (story) | |
| Command center | Choose planet | Yes (carousel) |
| Later | Farming module, troops against pirates | |

## Onboarding
- The assistant from the story walks you through the first run.
- Never forced: either skippable, or subtle (a button flashes until you click it). Figuring it out is part of the fun.

## New Game+
After beating the final planet, start a new playthrough that keeps some unlocks, so trying a different build doesn't mean starting from zero.

## Enemies — Matter Eaters
They get stronger the deeper you go and dissolve into a mineral pile when they die. Names:
| Role | Name | Built as |
|---|---|---|
| Base walker | Gnawer | Zombie |
| Ground ranged | Spitter | Shooter Zombie |
| Tank | Hulk | Giant |
| Flying melee | Stinger | Flyer |
| Flying ranged | Lobber | — |
| Assassin | Stalker | — |
| Swarmer | Mite | Swarmer |
| Mining pest | Leech | — |

Animations: walk, idle, attack, stunned, special attack (maybe), death (dissolve into minerals).

**Boss:** a Matter Eater at each planet's core, eating it. It looks like the others, has three special attacks and a death animation. The boss fight replaces one cave; what it looks like is still open.

## Pacing
- Drilling to the first cave: about 15 minutes on a fresh drill ship, 8–10 with speed upgrades (may still be long; playtest).
- About 30 minutes from launch to the boss, then a 5–10 minute boss fight.
- Finishing planet 1, all runs included: most of 15 hours for a casual player.

**Built:** the first cave is at depth 10 000, about 17 minutes of drilling at the default speed.

## Crew
Crew take cargo space. In battle they repair the drill ship, build, fight, and collect mineral piles. Numbers and costs get settled during balancing. Animations: gathering, mining, climbing, jumping.

## UI and art list
- HUD: ship HP, time, abilities (with charges), resource pop-ups.
- Pause screen: **Return Home**.
- Run summary screen.
- A best-depth marker you pass on the way down.
- Audio: later.
- Loading screens: ship → planet, mining → battle, battle → mining, broken ship → hub, return to hub.
- Chat with faction contacts and an AI character portrait ("little guy" with a speech bubble).
- Faction icons: Miners Guild, Dwarven, Elven, Lattice.
- Hub windows: tech, crew list, module interaction, planet selector.
- Item art: see the item tables.

## Task list (from the notes)
**This week**
- Compile the UI art list.
- Required: crew spawning, crew attacking enemies, crew repair, crew building walls.
- Ideal: turret, rework enemy AI and spawn AI.

**Backlog**
- Shop: every item above, item upgrades, research, drill ship upgrades, sonar.
- HUD overhaul; Return Home on the pause screen.
- Battle: proper enemies, crew, buildings, items, mineral piles.
- Combat MVP: transition into the cave (fade, then a screen wipe), enemy spawning, a ship that takes damage, weapons and targeting, a repair timer scaled by the number of crew repairing, ship health.
- Mining: world generation (done), tiles deleted as the ship moves (done), reading tile info and acting on it, generation polish and optimization, leeches.

## Ideas for later
- **Ore modifiers in caves:** spend ore mined this run while building, e.g. 10 platinum gives a turret armor piercing.
- **Ore in the cargo grid**, so you choose mid-run between ore and tools.
- **Crew Ejectors:** when you blow open a vein but drill past it, send a crew member out to mine some of it and run back. Maybe a Miners Guild item. Complex, so out of scope for now.

## Open questions
- What the boss fight looks like.
- How many caves come before the boss, and whether "30 minutes to the boss" includes the cave battles.
- Which resources and hazards hurt the drill ship.
- Sell-back ratio and all costs: playtesting.
