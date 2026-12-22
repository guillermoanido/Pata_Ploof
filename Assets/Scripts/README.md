# Falling Wizard — scripts

Unity 6.3, URP 2D, new Input System only. Everything reads the project-wide actions in
`Assets/Settings/InputSystem_Actions`, already bound to keyboard and gamepad, so PC and consoles work from
the same code with no branches.

## The unit everything is measured in

**One box = 32 px = 1 world unit ≈ one mage.** The art is drawn on a 32 px grid and imported at
32 pixels per unit, so a box is the same thing on the canvas, in the inspector and in the physics.

Every number in the game is expressed in boxes or boxes per second:

| | |
| --- | --- |
| Run / walk | 4 and 2 boxes per second |
| Step up | half a tile (0.5) walked up on foot, no staff needed |
| Staff climb | ledges one tile and up: about 1.6, 2.1 and 2.6 boxes above the feet for staff levels 1 to 3 - there is no jump |
| Free fall | 3 boxes |
| Fall damage | 1 heart per box past that — so 8 boxes kills a full-health wizard |
| Fall stun | 1 second flat on the floor after a fall that costs hearts (`fallStunSeconds`) |
| Staff length | 1, 1.5 and 2 boxes for staff levels 1 to 3: each upgrade is half a tile longer, so it goes half a tile further down and climbs half a tile higher |

The climb being under the damage floor is deliberate: going up something the staff can reach and
coming back down it can never hurt you.

## Project folders

Everything in `Assets` is grouped by what it is, then by where it is used:

| Folder | What lives there |
| --- | --- |
| `Animations/` | `Wizard` (the wizard's clips and `Player.controller`), `Spells` (the Fling and Star Slap hands), `Hazards`, `HUD`, `UI` |
| `Art/Sprites/` | Your sprites, by what they draw: `Wizard`, `Hazards`, `Pickups`, `Furniture`, `Effects`, `UI`, `Icons`, `Backgrounds`. Anything dropped anywhere in here is imported as pixel art (32 per unit, no blur) |
| `Art/` (the rest) | `Tilesets` (tile sheets and the `Level Tiles` atlas), `Backgrounds` (the big level backdrops), `Placeholders`, `UI Kit`, `Transition` (the wipe shaders), `Fonts` |
| `Audio/Music/` | The songs |
| `Prefabs/` | `Wizard` (PLAYER, Star Slap Hand), `Level` (exits, lanterns, doors, light, sky, hints, platforms), `Pickups`, `World 1` and `World 2` (each world's hazards and props), `Furniture`, `Effects`, `UI` |
| `Resources/` | Only what the code loads by name. Never rename or move these files |
| `Scenes/` | `Levels` (1-1 to 3-3 and Tutorial) and `Menus` (Main Menu, Level Select, Cutscene) |
| `Scripts/` | The code, this README and `Spanish Text.txt` |
| `Settings/` | Render pipeline, input actions, the wizard's physics material |
| `Spells/` | One asset per spell: costs, ranks and numbers |
| `Tilemaps/` | `Palettes` (the Tile Palette window's palettes), `Brushes`, `Sheets` (the images the tiles are cut from) and `Tiles` (one folder per sheet). The `Level Tiles` atlas packs this whole folder |
| `_Unused/` | Art, prefabs and scenes nothing in the game uses, kept so you can look before deleting. Delete the folder whenever you like |

Move things inside Unity's Project window, or move each file together with its `.meta`: the `.meta`
holds the ID every scene and prefab uses to find it, so references survive any move.

## Layout

| Folder | What lives there |
| --- | --- |
| `Core/` | `Game` (pause, scene flow, quit), `GameSettings`, `Controls` (every input lookup, plus which device is in use), `Progress` (the save: Knowledge, spells, loadout, hearts, finished levels, taken pickups), `Checkpoints` (the lanterns and the world starts to come back to), `Keepsakes` (what outlives a death: the potions and their reward), `PotionHunt` (how many there are and what they give), `SaveFile` and `GuardedSaveFile`, `MusicPlayer` (the song, from `Resources/Music Player`) and `Cheats` (from `Resources/Cheats`) |
| `Player/` | `PlayerCharacter` (the Unity side), `PlayerLogic` (everything the wizard does), `Staff`, `StaffFlight` (how it floats), `PlayerAnimator`, `RagdollBumps`, `BookString` (the books trailing the wizard) |
| `Player/Abilities/` | `Ability` and the spells, `AbilityBook` |
| `Localization/` | `Loc`, `TextBook`, `GameText` (the words), `LocalizedText` |
| `World/` | `Item` (the base of everything the wizard touches), `SaveKey` (the names the save remembers things by), with subfolders: `Hazards/` (`Hazard`, `TripHazard`, `BouncyHat`, `SteamVent`, `WaxDrop`, `WaxCandle`, `PressurePlate`), `Zones/` (`Zone`, `WindZone2D`, `WindTrap`, `SlipperyFloor`), `Pickups/` (`Pickup`, `TimedReward`), `Level/` (`WorldCheckpoint`, `WorldStart`, `CloudDrift`, `LevelExit`, `MovingPlatform`, `MagicHand`, `StaffPlatform`, `MagicDoor`, `Furniture`, `LevelCatalogue`), `Camera/` (`FollowCamera`) |
| `UI/` | `PlayerHud`, `HudSlot`, `FlingArrow`, `SelectedLook`, `ButtonPrompt`, `ButtonIcons`, `GameFonts`, `FontSwitcher` and `GrowWithText`, `PotionCounter`, `QuickReset`, `Ui` (with `BlipRow`) and the screens (`ChoiceScreen`, `SkillScreen` with its `SpellCard` and `SpellSlot`, `ControlsScreen`, `LevelCompleteScreen`) and `ScreenTransition` (the pixel wipe between screens) |
| `Menus/` | `MenuScreen`, `SettingsPanel`, the three menus and `LevelFindings` (what a level still hides) |
| `Editor/` | `LevelCatalogueBaker` and `LevelCatalogueWatcher` (see *Level Select > What is left to find*), `PixelArtImporter` (import settings for everything in `Assets/Art/Sprites`) and `PotionCountCheck` (warns when the potions in the levels and the total disagree); editor only, never in the build |

### The wizard is two scripts

- **`PlayerCharacter.cs`** is the Unity side: the component on the PLAYER prefab that reads the
  buttons, receives Unity's messages and hands everything to the logic.
- **`PlayerLogic.cs`** is everything the wizard *does*, in one file:
  - first the wizard's own fields and the state machine
  - then, in order, its parts as nested classes: `Movement` (with `ClimbRefusal` and
    `ArcSettings`), `Ragdoll`, `Health`, `Vine` (with `Hold`), `Spellbook` (with `Slot`),
    `Modifiers`, and the input structs `Intent` and `Command`

The parts are **nested classes** because they are pieces of a wizard and mean nothing on their own.
The rest of the game reaches them as `PlayerLogic.Movement`, `PlayerLogic.Spellbook` and so on.
`Staff.cs` likewise holds `Staff.Pole`. Nested `[Serializable]` classes serialize exactly like
top-level ones and show up as foldouts in the Inspector.

The file is long (Movement alone is over a thousand lines). Use your editor's outline, or search for
`public class Movement`, to jump to a part.

### Tuning the wizard in the Inspector

PLAYER ▸ Player Character shows, top to bottom:

- **Feel ▸ Logic**, the foldout with everything about how the wizard moves:
  - **Walking and Falling ▸ Movement**: Running (run and walk speed, acceleration, ground
    friction), In the Air (air control, fall gravity, top fall speed), Ground (steepest ramp, step
    height, how far ahead Walk looks for a drop), Staff (catch ledges in the air), Wind, and last
    Technical (stick deadzone and the feet probe, which Reset refits to the collider).
  - **Landing**: safe fall distance, hearts per box, stun seconds. Each level scene overrides
    Safe Fall Distance to 2.
  - **Tumbling ▸ Ragdoll**: Trip, Spin, Skid, Getting Up.
  - **Mage Hand Swing ▸ Vine**: Swinging, Catching, Climbing, Letting Go.
  - **Hearts ▸ Health**, **Spells ▸ Spellbook**, and **Console** (the hit report).
- **Hearts**, **Death**, **Looking Down**, **Events** (On Hurt, On Landed, On Died; see *Events*)
  and **Staves**.

Gravity is the Rigidbody2D's own Gravity Scale (3); the wizard remembers it on waking and gives it
back after the death hop.

### Rules that keep it working

- **Never rename `PlayerCharacter.cs`, `Staff.cs` or `FollowCamera.cs`**, or their
  classes. `1-1.unity` refers to them by GUID, and the GUID lives in the `.meta` beside the
  file. Moving a file is fine — the `.meta` travels with it. Renaming is not.
- **Never use `[SerializeReference]`.** It writes assembly, namespace and class names into the
  scene; renaming a class silently nulls every reference to it.
- **`OnValidate` does not reach nested classes.** Each block has a `Validate()` instead, chained
  from `PlayerCharacter.OnValidate`. `Staff.Pole` needs none: its limits are `[Min]` and `[Range]`
  on the fields, which the Inspector enforces by itself.
- **Public runtime state needs `[NonSerialized]`.** Inside a `[Serializable]` class a public field
  serializes by default, so a public timer would be baked into the scene at whatever value it held
  when you last saved.

## How the scripts are written

Every script follows the same six rules, so any one of them reads like the rest:

1. **No comments.** Names explain the code. A `[Tooltip]` explains an Inspector field to whoever is
   tuning it.
2. **Small, simple methods.** One job each, about 20 lines at most, early `return`s instead of deep
   nesting. Plain loops, not LINQ; `if (x != null)`, not `?.`, on anything Unity owns.
3. **Objects own their data.** Anything another script does not need is `private`, and shared
   behaviour lives in a base class: `Item`, `Zone`, `Hazard`, `Ability`, `MenuScreen`. Fewer,
   general scripts: no `partial` files, and small helpers sit beside the class that uses them
   most (`Looks`, which switches a Look child on or off, is in `Item.cs`).
4. **The same order in every class:**
   - constants
   - Inspector fields
   - private state
   - events
   - properties
   - Unity messages (`Reset`, `OnValidate`, `Awake`, `OnEnable`, `Start`, `FixedUpdate`, `Update`…)
   - public methods
   - protected methods
   - private methods, in the order they are first called
   - gizmos
   - nested types
5. **Names say what things are and do.** No abbreviations.
   - Methods start with a verb: `ShowTheRightLook`.
   - Yes/no values read as questions: `IsGrounded`, `HasPole`, `WasPausePressed`, `CanAffect`.
   - A method that may not manage it, and tells you whether it did, starts with `Try`: `TryTrip`,
     `TryUpgrade`.
   - A method named for what it gives back (`RankOf`, `CentreOf`) only looks something up.
6. **No magic numbers.** Every number in code except 0 and 1 is a named `const`, or a
   `static readonly` for colours and vectors, at the top of its class: `Half`, `BothSides`,
   `NoFixedSlot`. Layer masks come from `Layers`. An Inspector field's default (`runSpeed = 6f`) is
   already named by its field.

## Numbers

Three kinds of field, and which one a thing is decides how it is declared:

| Kind | Declared as | Examples |
| --- | --- | --- |
| **Tuning** — has a unit | `[SerializeField]` private under a `[Header]`, with one `[Tooltip]` sentence and `[Min]`/`[Range]` | `runSpeed`, `stepHeight`, `bounceHeight` |
| **Wiring** — points at something | `[SerializeField]` private under a `[Header]`, usually last ("Rig") | `hitbox`, `visual`, `book`, `ability` |
| **Fixed** — technical, nobody tunes it | a `const` at the top of the class | `GroundCheckWidthFactor`, `LipClearance`, `ScreenMargin` |
| **Runtime** — has a lifetime, not a value | `{ get; private set; }` or `[NonSerialized]` private | `IsGrounded`, `Facing`, `Current`, `Progress` |

**The Inspector shows what is worth tuning, and only that.** Each component lists its settings in
`[Header]` groups, the ones you feel in play first and the technical ones last, and the Inspector
itself keeps every number inside its `[Min]`/`[Range]`. A setting another script needs is read
through a read-only property (`RunSpeed`, `Reach`), so no script can change your tuning behind your
back; if one seems to need to, it wanted a `Modifiers` multiplier or one of the verbs below.
Numbers that are purely technical (probe skins, layer masks, margins) are `const`s, kept out of the
way.

**Never rename a serialized field.** The name is how Unity finds the stored value, so renaming
one, or moving it into another class, silently drops what you set. Making a field private with
`[SerializeField]` keeps it.

## How the world talks to the wizard

Hazards and spells never reach in and set a number. They call verbs on `PlayerLogic`, each of which
decides for itself whether it applies:

```csharp
wizard.TryTrip();                                // rocks
wizard.TryBounce(heightInBoxes, sideways, shouldResetFall);  // Bouncy Hat
wizard.TryFling(velocity);                       // the Fling spell, straight into a tumble
wizard.Push(boxesPerSecond, rampup, groundScale);    // wind, every step you are inside it
wizard.Shove(velocity, controlLockout);          // one-off knock
wizard.Hurt(hearts);  wizard.Heal(hearts);
wizard.DropFromStaff();
```

`Movement.Run` writes `linearVelocityX` absolutely every physics step, so an `AddForce` from
outside is wiped within a quarter second. That is why external force has exactly one way in: wind
is folded into `Run`'s target speed — so you can lean into it and partly win, and it self-limits —
and impulses land immediately with a short steering lockout. **Impulses must not be queued for the
next `FixedTick`:** whatever shoves you usually trips you too, and `FixedTick` never runs while
tumbling, so a queued shove would sit unspent and then fire as you stood back up.

## Events: hooking up sounds and effects without code

Some components end with an **Events** section: a list you fill in the Inspector, exactly like a
Button's On Click. Press **+**, drag in any object (an Audio Source, a particle system, an
Animator, a child to switch on) and pick what it should do (`AudioSource.Play`,
`ParticleSystem.Play`, `GameObject.SetActive`, `Animator.SetTrigger`...). No code is needed; the
game calls the list at the right moment.

| Component | Event | Runs when |
| --- | --- | --- |
| PLAYER ▸ Player Character | **On Hurt** | the wizard loses hearts |
| | **On Landed** | the wizard lands from a fall at least **Least Landing Fall** high (1 box), so small steps down never do. A cushion landing is soft and does not count |
| | **On Died** | the wizard runs out of hearts |
| PLAYER ▸ Staff Level 1, 2, 3 | **On Planted** | a floating staff plants itself |
| Every hazard (Bouncy Hat, Trip Hazard, Steam Vent, Wax Drop...) | **On Hit** | it catches the wizard |
| Pressure Plate | **On Launched** | it throws the wizard |
| Pickup | **On Taken** | the wizard takes it. The pickup is removed straight after, so point it at something outside the pickup |
| Level Exit | **On Reached** | the wizard reaches the exit |
| World Checkpoint (lantern) | **On Lit** | the wizard lights it for the first time |

Set it on the prefab (Bouncy Hat, Pickup, PLAYER...) and every copy in every level gets it; set it
on one copy in a scene and only that one does. The code side is one `UnityEvent` field per event,
invoked next to the look or the effect it belongs with.

## Spells

A spell is a `ScriptableObject` asset. They are **stateless flyweights** — every wizard shares the
one asset, so all the mutable state lives in `PlayerLogic.Spellbook.Slot`. Adding a mutable field
to an `Ability` would leak between play sessions and into the build.

**A spell does not own a button. A slot does.** There are four of them — Q, E, F, C, bound by
index to the `Player/Spell1..Spell4` actions — and what a press does depends entirely on what is
sitting in that slot. A spell you own but did not bring does nothing at all. This is the point of
the whole design: you cannot carry everything, so what you bring is a decision you make before you
go down.

The Staff is the exception, and only because it is the one spell every route assumes: `locked: 1`
and `fixedSlot: 0` pin it to the first slot, **Q**, for good, and the skill screen will not let it
out. That leaves **E, F and C** to fight over.

A spell with `passive: 1` has no button. It still takes a slot, so bringing one costs you an
active — otherwise a passive is free and there is no choice in it.

| Hook | When |
| --- | --- |
| `ModifyStats` | Every step, while OWNED. Where a passive lives. Multiply, never assign. |
| `ModifyStatsWhileLit` | Every step, only during the seconds after a cast. |
| `CanCast` | Whether the button would do anything. Greys the HUD slot. |
| `OnCast` | Do it. **Return false for "not yet"** — the press stays buffered and retries, which is what lets you press the staff button just before reaching a ledge. |
| `OnLit` / `OnEnded` | During and at the end of the lit window. |
| `OnEquipped` / `OnUnequipped` | Put into a slot; taken out of one. |
| `OnRunReset` | The wizard died. Refills `usesPerLevel`. |
| `CleanUp` | Called by both `OnUnequipped` and `OnRunReset`. Undo anything the spell left in the level or on the wizard here, once, instead of in both hooks. |

**Every spell asset reads the same way in the Inspector**: Spell (name, description, icon),
Casting (cooldown, lit seconds, charges per level), Button, Save and Slot, Upgrades (the shop),
then the spell's own section (Glide, Aim, Shove, Dive...) and **Per Rank** (its `Tier` blocks).
Fields nothing outside the spell reads are `[SerializeField] private`; each `Tier` exposes its
numbers as read-only properties (`FallSpeed`, `Speed`, `Reach`...).

**Shared pieces live in `Ability`.** `PickTier` and `ValidateTiers` handle the per-rank numbers.
`WizardEffect` finds an effect object under the wizard by name, once, and switches it on and off
(`Show`): Glide's `Glide Canopy` uses it. For a particle effect, `Play` switches it on and restarts
it, and `LetFade` stops it emitting but leaves it on, so the particles already out fade where they
are instead of vanishing. Falling Star's `Falling Star Trail` uses those two.

**Every spell keeps its own script, on purpose.** Unity only loads a spell asset whose script file
has the same name as its class. The seven spells also really do behave differently, so one shared
"spells" class would need a switch over every spell, plus Inspector fields that each mean nothing
to most spells.

`usesPerLevel` above 0 gives a spell a number of casts that only the next level brings back — for
something a cooldown alone cannot hold back. `Slot.UsesLeft` counts them and the HUD prints it.
`usesAddedPerRank` lets an upgrade buy more of them: 2 and 1 would be two casts at rank 1 and
three at rank 2 (`Ability.UsesPerLevelAt`). The charges refill on the scene load that rebuilds the
spellbook, which is what a level transition is.

A spell can count only some of its casts: `Ability.IsCountedCast` says whether this cast, right
now, spends a charge (Fling counts only its mid-air throws). `Spellbook.IsReadyToCast` lets an
uncounted cast through with no charges left, and the HUD dims the icon from the same answer. A
spell can also override `UsesPerLevelAt` to give charges only at some ranks.

A spell that needs to remember something between frames — a trail it switched on, a rope it is holding —
keeps it in `spellbook.StateOf<T>(this)`, never in a field on itself. The asset is shared; a field
on it would survive a scene load and follow you into the build.

### When a press does nothing

Every gate a spell can fail — wrong state, cooling down, out of casts, nothing in reach — used to
fail **silently**, which makes a spell that will not fire almost impossible to chase: there is no
way to tell an empty slot from a missed ledge from a cooldown.

So `Ability.WhyNot(PlayerLogic)` says, in the player's words, why the press just now came to
nothing, and `Spellbook` prints it the moment a buffered press runs out of patience without ever
going off. Not earlier than that — until the buffer expires the press is still legitimately waiting
for a ledge to arrive, which is the whole reason the buffer exists.

It is editor-only, it covers the empty-slot case too (*"there is nothing in that slot"*), and
`Spellbook.explainRefusals` turns it off. Cooldown and per-level charges are answered generically by
`Spellbook` itself, so `WhyNot` only has to speak for the spell's own conditions.

**Sorting order is the trap it exists to catch.** The vine shipped at −1 and was therefore behind
the tilemap: solid, working perfectly, and completely invisible — which reads
exactly like a spell doing nothing. Anything a spell puts into the world wants an order above the
map.

The Staff is yours from the start and welded to E; everything else fights over three buttons.

| Spell | What it is | Rank 2 / 3 |
| --- | --- | --- |
| **Staff** | Hold to float it around by magic: it plants itself at a ledge to climb up or down, and grabs books. | longer staff / longest staff |
| **Mage Hand** | A spectral hand you swing from. | wider swing / climb it |
| **Star Slap** | A magical star hand slaps a wall to shove you away from it, or knocks furniture flying. As often as you like. | slaps slow your tumble / a longer arm, slowing it more |
| **Glide** | A canopy for steering your fall. A wind catching it starts the fall over from there. | falls slower / a slow, steady sink |
| **Telekinesis** | A push of magic all round you: Magic Doors open, the moving things around you stop for a few seconds, and books fly to you. | longer sleep |
| **Falling Star** | While tumbling, dive into the ground and bounce back up on your feet. Once per level. | a second dive / a third dive |
| **Fling** | Standing on the ground, hold to aim up or down (never more than 45° up), let go to be thrown into a tumble. | harder throw / fling in mid-air, hanging still while you aim |

Each spell's picture is its asset's **Icon**, a slice of `Assets/Art/Sprites/Pickups/Skills.png`: seven
32 x 32 icons (Falling Star, Glide, Star Slap, Telekinesis, Fling, Mage Hand, Staff, left to right).
The HUD, the skill screen's slots and its cards all draw them at 64 x 64, exactly 2x, so the pixels
stay square. Redraw one in that sheet, or drag a different sprite into the asset's Icon, and every
screen follows. A new icon at another size wants its boxes resized to a whole multiple of it.

Each spell's words live in **Game Text** (see *Words: English and Spanish*): `ability.<id>.name`,
`.desc`, and per upgrade `.upgrade.<n>.title` (the upgrade button, "Longer staff - 4") and
`.upgrade.<n>.desc` (the card's Next Upgrade line). A line there wins over the text typed on the
spell asset, which is only the fallback. A card has room for about two lines of description plus
the Next Upgrade line, so keep a description near 90 characters. Anything longer shrinks to the
smallest size and then spills. For more room, raise **Cell Size Y** on `Cards` and the `Blurb`'s
**Preferred Height** by the same amount.

Two of them want level content: Mage Hand needs a `Vine`, and Telekinesis wants a `Magic Door`, a
moving platform, a trap, a rake or a Bouncy Hat nearby.

**Glide only forgives a fall through wind, and that is the design.** Every rank gives the same
steering (`airSpeed`, `airControl`, `drag`). While the canopy is out, any wind that catches the
wizard calls `PlayerLogic.RestartFall`, which moves the fall's highest point down to where they
are, every step they stay in it. The drop is measured from where they **leave the wind**, so an
updraft or a gust is a fresh start. It works in any wind, a downward one too, so keep downdrafts
short where a Glide player could ride one all the way down.

The ranks only change `fallSpeed`: 1 (no slowing) when learned, 0.6 at rank 2, and 0.2, a slow
steady sink, at rank 3. Note what that does *not* buy. Fall damage counts **boxes fallen**, not
how fast (`SenseGround` bills `highestPoint - position.y`), so a slower canopy lowers the speed
and bills you exactly the same. That is worth letting a player discover once. Away from wind, you
survive under a canopy by **going somewhere else**, not by falling softer.

`AirSpeedMultiplier`, `AirControlMultiplier` and `AirDragMultiplier` are air-only for a reason:
`MoveSpeedMultiplier` would make the wizard sprint along the floor with a wing out. They are
applied after the move multiply and **before** `targetSpeed += wind.x`, so a canopy carries you
under your own steam without also amplifying a gale.

**Steering and coasting are separate multipliers, and they must be.** `Run` picks `acceleration`
when the stick is held and `groundFriction` when it is not; one multiplier over both means a wing
that bites harder when steered *also brakes harder when released* — so letting go dropped the
wizard straight down, which is the exact opposite of gliding. `AirControlMultiplier` scales the
first, `AirDragMultiplier` the second, and Glide pushes them in opposite directions: 1.6 and 0.45.

**`foldsOnLanding` needs the spell's own memory of having flown.** An early version read a
lifetime air-time counter that only ever counted up, so it guarded exactly one cast — the first of
a session. After the first fall it was true forever, and throwing the canopy out while stood at a
ledge folded it on the next physics step, put it on cooldown, and left the wizard falling at
completely normal speed with nothing to say why. The `Wing.hasFlown` flag is set the first step the
wizard is off the ground and cleared on every cast. (The counter is gone now; nothing else read it.)

**Telekinesis is the one spell that is not about moving the wizard.** It is the "make this part
easier" button; see *Telekinesis: doors and sleeping hazards*.

### Adding spell #5

1. One `.cs` in `Player/Abilities/`, deriving from `Ability`, named the same as its class.
2. One asset via **Assets ▸ Create ▸ Falling Wizard ▸ Abilities ▸ …**, with a `cost` in Knowledge.
3. Drag it into `Assets/Resources/Spellbook.asset` → `spells`.

**No input edits, no scene edits, no HUD edits.** The buttons already exist and belong to the
slots; the skill screen lists whatever is in the catalogue. Press buffering, cooldown, per-level
charges, buying, equipping and persistence all come for free.

A spell that wants to drive the wizard itself takes over a `PlayerState` — see the vine below,
which is the worked example.

### Ranks

A spell's rank lives in `Progress.ranks` — `Dictionary<string,int>`, on disk until the wizard dies, and
it round-tripped values above 1 from the day it was written, so there was no save-format work to
do. Rank 1 is "learned"; only `Grant` hands that out (a Spell Pickup calls it) and
`Progress.TryUpgrade` deliberately **refuses to learn**, so no bug in a screen can hand rank 2 to a
spell nobody found.

The split matters: **`Ability.upgrades[]` is the shop** — a cost, a title and a sentence per rank,
read by the skill screen without it knowing what a `MageHandAbility` is. **The numbers a rank
actually changes live on the spell's own script**, as a `Tier[]` grouped by rank rather than by
stat, because "what does rank 2 give me" is the question a designer asks. There is no separate
`maxRank` field: `MaxRank => upgrades.Length + 1`, because two numbers that can disagree is a bug
waiting to be authored.

A spell reads its rank off the **slot**, not out of `Progress` — `ModifyStats` runs for every slot
every fixed step. `Reload` caches it, and it writes `slot.Rank` **above** its own early-out: below
that line, buying an upgrade would not take effect until the next level loaded, and nothing anywhere
would say why.

A spell overrides `protected override void Validate()` and **never writes its own `OnValidate`** —
Unity delivers `OnValidate` to the most-derived type only, so declaring one would hide the base's
and silently kill every clamp on the chain.

### Order and unlocking

`Assets/Resources/Spellbook.asset` is the single source of truth. `spells` lists every spell, in
the order they are found. The skill screen's own order is the order of the cards under `Cards` in
`Skill Screen` (see *The Skill Screen is laid out for real*). `known` is granted
free on a new game; the Staff belongs there and nothing else has to.

Everything else is **found in the tower**: a `Spell Pickup` standing in a level unlocks its spell
(see *Pickups*). **Knowledge only buys upgrades**, at the skill screen. A spell has no price of its
own any more; the prices are the `cost` of each entry in its **Upgrades** list.

Where each spell is found now:

| Spell | Level | Where |
| --- | --- | --- |
| Mage Hand | `1-1` | (3, -1.5), on the starting platform |
| Glide | `1-2` | (3, -1.5), on the starting platform |
| Fling | `2-1` | (-3, -1.5), on the starting platform |
| Star Slap | `2-1` | (12, -31.5), beside the Checkpoint |
| Telekinesis | `2-2` | (1.68, 33.4), in the first fall |
| Falling Star | `2-3` | (0.97, -1.4), on the first landing; 2-3's spell is not final yet |

`1-3` has no spell of its own.

Move one by dragging it in its scene. To hand out a different spell, change **Spell** on it.

`Core.Progress` holds all of it, outside the wizard, because every scene load builds a brand new
wizard.

## Knowledge, hearts and dying

There is one purse and one save, and dying empties both, unless a `Checkpoint` was touched in this
run (see *Checkpoints* below):

| What | Where it lives | Kept while alive | After a death |
| --- | --- | --- | --- |
| Knowledge | `Progress.Scrap` | yes, on disk | gone |
| Spells and their ranks | `Progress.ranks` | yes, on disk | gone (the `known` spells come back free) |
| The loadout | `Progress.equipped` | yes, on disk | gone |
| Bonus hearts | `Progress.BonusHearts` | yes, on disk | gone |
| Finished levels | `Progress.completedLevels` | yes, on disk | gone |
| Taken pickups | `Progress.taken` | yes, on disk | gone, so every pickup is back |
| Potions and their reward | `Keepsakes` | yes, in their own file | **kept** |
| Settings | `GameSettings` | yes, on disk | **kept** |
| Checkpoint lanterns and world starts | `Checkpoints` | yes, in their own file | **kept** |

**Knowledge goes straight into the purse** the moment a pickup is touched, and is spent at the
skill screen. There is no carrying and no banking: what you picked up is yours, and it is saved
straight away, so quitting halfway down and coming back carries on with everything you had.
The books trailing the wizard are only a picture of what was picked up (see *The string of books*).

**Dying rolls the run back and asks where to carry on.** The moment the last heart goes,
`PlayerCharacter.OnDied` calls `Checkpoints.RollBackTheRun()`: with a `Checkpoint` lantern touched in
this run, the save goes back to how it was at the touch; without one, it is wiped
(`Progress.ResetSave()`). Doing it at the moment of death means pausing, quitting or walking away
from the message cannot dodge it. `secondsBeforeDeathMessage` later, `ShowDeathMessage` opens a
`ChoiceScreen` (`death.title`, `death.blurb`) with one button per place the wizard can carry on
from, newest first, and the newest one picked: **Last lantern** (`death.lantern`, the last lantern
touched in this run) and **World 2**, **World 3**… (`death.world`, every world start ever reached,
see *World starts*). Then **Start again** wipes the run and goes to the first level, exactly like
Play on the Main Menu, and **Main menu** goes back there, keeping the rolled-back run.

### Checkpoints

**Worlds 2 and 3 have a lantern to come back to.** `Prefabs/Level/Checkpoint` is a lantern on the floor.
Touching it lights it and keeps the run as it is at that moment. After that, dying does **not** wipe
the run, and the death message offers **Last lantern** first: it loads the level again with the
wizard standing at the lantern, with full health, and with exactly what they had when they touched it.

- **What comes back** is everything `Progress` saves, as it was at the touch: Knowledge, spells and
  their upgrades, the loadout, bonus hearts, finished levels and taken pickups.
- **What is lost** is everything gained after the touch: Knowledge, spells, upgrades and finished
  levels. Pickups taken after it are standing there again.
- **It is the last lantern touched in this run that counts**, wherever the wizard dies. Touch one
  again to keep what was gained since.
- **Touching it delivers the string of books**: the books trailing the wizard pop, since they are
  now kept (see *The string of books*).
- **World 1 and the Tutorial have no lantern**, so a death there offers only the world starts,
  Start again and Main menu. Drop one in and that level has one too.
- **Restart** (the quick reset) and picking a level on the Level Select start at the top of the
  level, as always. Only a death brings the wizard to the lantern.
- Settings ▸ Reset Save forgets the lanterns too.

One stands in each level of worlds 2 and 3: `2-1` at (10, -32), `2-2` at (-14.2, -197), `2-3` at
(0, -61), and `3-1`, `3-2`, `3-3` at (4, -2). Put a new one **on solid ground**, with its root on
the floor.

The prefab is the `WorldCheckpoint` script with a **Wizard Spot**: the child where the wizard stands
after coming back (move it to change the spot; empty the field and the wizard stands where the
lantern stands). `Unlit Look` and `Lit Look` are the two children it switches between; the
lit one holds the bright lantern, Star Sparkles and a `Glow` point light. The art is the Lantern
furniture as a stand-in. The trigger is the Box Collider 2D on the root.

In code it is small methods in `Checkpoints`: `SaveAt` (the touch), `RollBackTheRun` (the death,
called by `PlayerCharacter.OnDied`), `PlacesToComeBackTo` and `GoBackTo` (the death message's
buttons) and `TryTakeSpot` (the level starting, called by `PlayerCharacter.Awake` before anything
measures a fall). `FollowCamera.Start` puts the camera on
the wizard straight away after a return.

### World starts

**Reaching a world for the first time saves the run, once and for good.** The first level of each
world (`1-1`, `2-1`, `3-1`) has a `World Checkpoint`: a crystal ball near the start, running the
`WorldStart` script. Its **World** field says which world the level begins (2 in `2-1`, 3 in
`3-1`). The first time a wizard arrives in that level, `Checkpoints.SaveFirstArrival` keeps
everything `Progress` saves as it is right then, and the ball lights up. Arriving again, even with
far more Knowledge, changes nothing: the first arrival is kept until Settings > Reset Save.

From then on **every death offers "World 2"** (and "World 3", and so on). Picking it puts the whole
run back as it was on that first arrival and loads the world's first level from its usual start. It
counts as a new run (a blank `runId`), so lanterns touched before are not offered again until the
wizard touches one.

- **World 1 saves nothing** (Start again already goes there), so the ball in `1-1` is decoration and
  stays unlit.
- **Nothing is saved while cheats (M) are on**, so jumping ahead to test never locks in an empty
  start.
- **They live in `Saves/checkpoints.json`** with the lanterns. Death and quitting leave them alone;
  Settings > Reset Save (`Progress.EraseEverything`) erases them. Each level keeps its 30 newest
  lanterns (`MostPerLevel`).
- **A new world** needs no code: drop `World Checkpoint` into its first level and type the world's
  number in **World**.

`World Checkpoint` switches between two children: `Unlit Look` and `Lit Look` (the bright ball, Star
Sparkles and a `Glow` light). The art is a placeholder, the Crystal Ball furniture with the unlit
one tinted dark.

### Pickups

There is **one `Pickup` script** for every collectable. Its **Gives** setting picks what it is, and
**Amount** says how much:

| Gives | What it does |
| --- | --- |
| Knowledge | Adds **Amount** Knowledge to the purse. |
| Heart | Adds **Amount** hearts to the wizard's health and heals them. |
| Potion | One potion for the hunt, kept for good. See *Potions* below. |
| Spell | Unlocks the spell in its **Spell** field and puts it on the first free button. **Amount** is not used. |

**A Spell pickup is the only way to get a spell.** Drag in `Assets/Prefabs/Pickups/Spell Pickup` and choose
its **Spell** (from `Assets/Spells`), then drag that spell's icon (a slice of
`Assets/Art/Sprites/Pickups/Skills.png`) onto the `Art` child's Sprite Renderer, or any other sprite you
like. The script never changes the art. A wizard who already has the
spell gets `knowledgeIfFull` Knowledge instead. It has a `Glow` point light and Star Sparkles as
children; delete or restyle them freely.

For all but the Potion the pickup's id goes into `Progress.taken` and `Pickup.Awake` destroys it on every later
load, so it stays taken until the wizard dies. Then the wipe empties `taken` and it is standing
there again.

To add a new kind of collectable, add a value to `Pickup.Gift` and a short `Give…` method for it.

**Starting Health** on PLAYER is what every run starts with (see Health
below) and `Health.maxBonusHearts` caps what can be added on top of it. A heart pickup that finds
the bar already at that cap pays out `knowledgeIfFull` Knowledge instead — never leave a player
standing over dead loot — and is taken all the same.

A `Pickup` remembers itself by **where it
stands** (quarter-box resolution, scene-qualified) unless you type an `id`. That survives renaming
and re-parenting; moving one makes it a new pickup. Give two pickups sharing a spot explicit ids.

The name is worked out once, in `Awake`, and kept. It has to be: the idle bob would otherwise drag
the position across a quarter-box boundary and quietly rename the pickup between being seen and
being touched. For the same reason **only the art bobs** — `FindArtToBob` refuses to bob a
`SpriteRenderer` sitting on the root, because that would walk the trigger around with it.

Drag in `Assets/Prefabs/Pickups/Knowledge` and `Assets/Prefabs/Pickups/Heart Upgrade`
and they work as they land: a trigger `CircleCollider2D`, the component, and an `Art` child to drop
a sprite onto. The code never changes that sprite — what you put there is what is drawn.

### Potions

Every level hides one **potion**, and finding all of them gives the player a golden heart for good.

- **They outlive a death.** `Keepsakes` keeps them in `Saves/keepsakes.json`, a file of its own, so
  the wipe on death does not touch them: a potion found stays found, run after run. Only Settings ▸
  Reset Save starts the hunt again. `Pickup.IsCollected(key)` answers for potions as well as for
  every other pickup.
- **Give each one its own Id** on its Pickup. With an Id you can move a potion and the game still
  knows it was found.
- **How many there are** is **Total** on `Assets/Resources/Potion Hunt` (9), and **Reward Hearts** is
  what finding them all gives (1). Add or remove a potion and change Total to match: pressing Play or
  building counts the `Potion` prefabs in the levels of the Build Settings and warns in the Console
  when the two disagree, when one has no Id, or when two in a level share one.
- **The reward** is on the spot: the heart appears full, the HUD throws its big flare, and
  **Seconds Before Message** later (1.5, on the HUD's `Potions`) a message says so (`potions.title`,
  `potions.blurb`). A wizard who dies or leaves first gets the message in the next level. The heart
  comes on top of `maxBonusHearts` and is there at the start of every run.
- **Its picture is yours to draw.** In `Assets/Prefabs/Pickups/Potion` the `Art` child has no sprite, so
  until then it shows only as a `Star Sparkles`. Drop your sprite on `Art`, delete the sparkles if
  you like, and put the same sprite on the HUD counter's `Icon` (see *HUD*).

| Level | Where its potion is |
| --- | --- |
| `1-1` | (8.55, -49.15), by the armchair at the dead end |
| `1-2` | (-5.4, -1.4), behind the bookcase in the first room |
| `1-3` | (17.3, -1.4), behind the start |
| `2-1` | (35.2, -13.4), the far right end of the corridor, past a rake |
| `2-2` | (8.5, -30), in the air: steer right during the long fall |
| `2-3` | (-12, -133.4), the bottom floor under the ledge, just before the wind |
| `3-1`, `3-2`, `3-3` | (-10, -1.4), (-9, -1.4) and (-11, -1.4), left of the start |

### Timed rewards

`Assets/Prefabs/Pickups/Timed Reward` is one Knowledge and one Heart Upgrade the wizard can only grab
within **60 seconds** of the level starting. Every level has one, on the way to its exit. Drag it to
move it: its root sits on the floor, at the middle of the pair.

```
Timed Reward    TimedReward: Seconds Allowed
├── Knowledge, Heart Upgrade    the real pickups
├── Faded Scrap, Faded Heart    switched off until time is up
└── Timer
    ├── Running Clock    white, shown while it counts up
    └── Stopped Clock    red, shown once time is up
        ├── Minutes      a child for each number, 0 to 9
        ├── Colon
        ├── Tens         0 to 5
        └── Ones         0 to 9
```

**There is no clock on the HUD.** The timer lives on the prefab, always on, counting up in white
from `0:00`, so the player reads it when they reach the rewards. At the limit it stops and turns
red, reading `1:00`, each pickup still there is switched off, and its faded copy is switched on. A
reward already taken leaves no faded copy, and once none are left the timer goes away too.

`TimedReward` reads `Time.timeSinceLevelLoad`, so the clock starts over every time a level loads and
stops while the game is paused or a menu is open.

**Nothing here is drawn by the script.** It only switches objects on and off. `Faded Scrap` and
`Faded Heart` are ordinary sprites with the alpha turned down on their Sprite Renderers, so restyle
them there. The digits are slices of `Art/Sprites/UI/Timer Digits.png`, drawn by hand because the
project has no pixel font: redraw that sheet and every timer follows. The sheet is white, and the
`Stopped Clock` digits are red because of the Color on their own Sprite Renderers, so that is where
to change the red. Changing Seconds Allowed needs no new art, up to 9:59, and the red clock always
reads it, so a level can have its own limit. To change what a reward gives, select its pickup in the
prefab, or in one level to change only that level.

### The string of books

**Every Knowledge book the wizard picks up follows them on a string**, like the strawberries in
Celeste. The first book hangs from the wizard and each next one from the book before it. They trail
along the way the wizard went: behind them on a run, above them in a fall, bobbing a little. With no
book counter on the HUD, the string is how the player sees what they found in this level; the Level
Complete tally gives the total.

**It is only a picture.** The Knowledge goes into the purse the moment the book is touched, and the
pickup is remembered as taken, exactly as before. The book on the string is the pickup's own `Art`
child: `Pickup.TryCollect` hands it over (`HangTheArtOn`) before the pickup is destroyed, so whatever
art you put on a Knowledge pickup is what trails behind. It keeps no collider and no `Pickup`, so it
can never be taken twice. Books walked into, pulled by Mage Hand or taken from a Timed Reward all
join; Knowledge paid out by a full Heart or a known Spell has no book. A Knowledge pickup with its
sprite on the root, and no `Art` child, still pays but adds nothing to the string.

**Where the books pop.** Touching a **Checkpoint lantern** or the **Level Exit** delivers the string:
the book nearest the wizard pops (spawning `Book Pop`, the wizard's Impact Stars as a one-off) and
the rest slide up and follow, one every **Seconds Between Pops**. At the exit the Level Complete
screen waits for the last one; at a lantern the wizard plays on while they pop. So the string is
always exactly the books a death would put back:
- **World 1, or before any lantern:** dying rolls the run back to a world start or wipes it, books
  and all.
- **After a lantern:** the books taken before it popped there and are kept. Those on the string are
  lost with the death: their pickups stand in the level again, and the wizard comes back to the
  lantern with an empty string.

**Tuning: PLAYER ▸ `Book String`.**

| Field | What it does |
| --- | --- |
| Spacing (0.75) | boxes from the wizard to the first book, and between books |
| Loose Books (3) | how many hang at full Spacing; the rest bunch at Bunched Spacing (0.2), so twelve books stay about 4 boxes long |
| Follow Speed (10) | higher follows tightly, lower lags and floats |
| Most Stretch (1.5) | how far a book may lag, in times its spacing, before it is dragged along; keeps a fast fall from stretching the string across the screen |
| Sway Height (0.08), Sway Speed (1) | each book's gentle bob, a little after the one before |
| Seconds Between Pops (0.2) | how fast the books are delivered |
| Pop Effect, Seconds To Keep Each Pop | what spawns where a book pops, and when it is cleared away |

The string is the `Line Renderer` on `Book String`: its width (one pixel, 1/32), colour (twine) and
sorting order (1, the books' own, drawn just behind them) are yours to change there. Keep **Use
World Space** ticked. Move `Book String` to change where the string leaves the wizard; it sits on the
PLAYER root so it neither flips nor tumbles. Its material is `Sprite-Lit-Default`, like every
sprite, so the string darkens with the books in an unlit room.

In code: `BookString`, reached as `PlayerCharacter.Books`. `Hang` is called by `Pickup.TryCollect`;
`Deliver` by `LevelExit` and `WorldCheckpoint`, and returns how many seconds the popping takes. A
book stays where it is until the one ahead gets further than its spacing, then eases after it
(`Book.Follow`), which is what makes the string trail the path.


### The storybook look

The menus share the HUD's palette, and **all of it is set in the prefabs themselves**: no script
paints a colour or swaps a sprite on a menu while the game runs, so whatever you change in a prefab
is exactly what shows. The pieces are in `Assets/Art/UI Kit`, all 9-sliced, drawn at 4 screen
units per art pixel (`Pixels Per Unit Multiplier` 0.78125 on the Image):

| Piece | Used for | Text on it |
| --- | --- | --- |
| `Panel Parchment` | every page: pause, title, settings, skill screen, controls, choices | plum ink, magenta titles |
| `Button Cloth` (hat red) | buttons, slider fill, scrollbar handles | cream, bold |
| `Card Cloth` (plum) | spell cards and slots, dropdowns, the fullscreen box, the slider track | cream |

Card Cloth is a dark plum on purpose: cream text on it reads at about 7:1, where the old mauve was
4:1 and hard to read at blurb size. The star from the wizard's Impact Stars marks checkboxes and
the slider handle. Behind every page is a `Shroud`: a see-through plum layer, opaque on the title
screen.

### Screens are prefabs

`ChoiceScreen` (the death message and the reset-save question), `SkillScreen` and `ControlsScreen`
are prefabs in `Assets/Resources`: `Choice Screen`, `Skill Screen` and `Controls Screen`. Each
`Open` loads its prefab, makes a copy and fills in the words, so to restyle a screen, open its
prefab and change it like any other UI. They sit at sorting order 200, 220 and 260, above the Pause
Menu's 100. All of them set `Ui.IsModalOpen`, and `MenuScreen.Update` checks it, so the pause
menu underneath does not eat Escape.

**The reset-save question has its own prefab, `Assets/Resources/Reset Save Screen`**, laid out for
real: the title, the blurb, the Knowledge line and the two buttons (`Confirm Button` erases,
`Cancel Button` keeps the save and is picked first). Open it and restyle anything. Each text shows
its Game Text line through a `Localized Text`, so select one to edit its English and Spanish. The
Knowledge line is the only one the game writes (`settings.resetSave.status`, `{0}` is the number).
Escape or the controller's back button cancels.

**Settings is one prefab too, `Assets/Prefabs/UI/Settings Panel.prefab`.** The Pause Menu prefab and
the Main Menu scene each hold a copy of it, so edit the prefab and both follow. Its `Page` child is
the parchment; the rows, dropdowns, toggle, slider and buttons are inside it.

**Backing out of the Pause Menu and Settings** takes Pause (Esc, Start) or Cancel (Esc, the
controller's east button, B on an Xbox pad), like every other screen. `MenuScreen` only listens for
Cancel while its panel or Settings is showing, so pressing east in play never pauses the game.

The parts that repeat in the other screens - an answer button, an upgrade pip - are **templates**:
one switched-off copy in the prefab, copied once per answer or rank and placed where the template
sits. Restyle the template and every copy follows.

**The Skill Screen is laid out for real.** Open `Skill Screen` and you see the screen as the game
shows it: four `Spell Slot`s under `Slots` and seven `Spell Card`s under `Cards`, one per spell,
each with its icon, name and description. Both are prefabs of their own in `Assets/Prefabs`:

- **Restyle every card at once** by opening `Spell Card` (fonts, colours, sizes, where the icon
  sits). The same goes for `Spell Slot`.
- **Change one spell's card** on that card inside the Skill Screen. The `Icon` sprite you place is
  the one shown, and a slot holding the spell shows the card's icon and name too.
- **The words**: select the card's `Name` or `Blurb` and its `Localized Text` shows that line's
  English and Spanish - edit them right there (they are stored in Game Text).
- **The line the game writes itself** is `Next Upgrade` (what buying the next rank gives, hidden
  when there is none), plus the button's words: the price of the next upgrade, Mastered once there
  is nothing left to buy, or **Find it in the tower** (`skill.find`) while the spell has not been
  picked up yet. Style them on the card; their words are in Game Text too.
- **A new spell** needs a card: drag `Spell Card` into `Cards` and set its **Spell**. A spell in the
  Spellbook with no card says so in the console, and a card with no Spell is hidden.
- The slots are numbered in the order they sit under `Slots`: the first is button 1.

The cards sit **two to a row** (`Cards`, a Grid Layout Group: change Cell Size to resize every
card), **in the order the spells are found**: Staff, Mage Hand, Glide, Fling, Star Slap,
Telekinesis, Falling Star. Drag a card up or down under `Cards` to move it. A card shows its states
with Look objects you can redraw:

- **Locked Look** greys the whole card out while the spell has not been found in the tower yet: a
  grey see-through cover (change its Image **Color** to make it lighter or darker) with the
  padlock, `Lock`, on the icon's corner.
- **Equipped Look** (the button's own picture, top right) while the spell sits in a slot.
- **Pips**, one per rank: the `Pip` template is the empty blip, its `Full` child the filled one.

The card itself goes dim while the spell is not found, and its button cannot be pressed: there is
nothing to buy until a Spell Pickup unlocks it. An upgrade you cannot afford, or a button that reads
Mastered, goes dim too, through each Button's **Disabled Color**. Change those tints on the Button
components. With cheats on (M) the button of a spell not found yet learns it for free, for testing.

**On a controller or the keyboard the cursor only stops on the learn buttons**, one per card, and
on Descend. Confirm (A, Enter) learns or upgrades the spell; its spell button (LB, X, RB, Y, or Q,
E, F, C) puts it on that button, and the cursor stays where it is so you can buy again straight
away. The card itself and the four slots are for the mouse only. `SkillScreen.WireTheCursor` wires
this when the screen opens, following the `Cards` grid: left and right along a row, up and down
by **Constraint Count** (keep the grid on **Fixed Column Count**), and down from the last row to
Descend. A dim button still takes the cursor - its navigation is **Explicit**, and `Controls`
leaves an Explicit button selected even when it cannot be pressed - so a spell you cannot afford
yet, or have mastered, can still be moved between buttons.

**Each card and slot draws itself.** `SpellCard.Show` switches the card's Locked and Equipped Looks,
fills its pips, writes Next Upgrade and the button's words; `SpellSlot.Show` puts the held spell's
icon and name on a slot. `SkillScreen` only finds them, wires the cursor and decides what each
press does.

**The screen fills a 1920 x 1080 frame on every monitor.** Its Canvas Scaler is set to **Expand**
(most other screens use Match 0.5), so the whole 1920 x 1080 layout is always on screen: a wider or
taller monitor only adds empty space around it. That is what lets the `Panel` be 1880 wide and
reach almost the full height, with cards of 896 x 148. Inside a card the `Heading` keeps its 32,
and `Blurb` and `Next Upgrade` share the rest of the height evenly (both have Flexible Height 1 and
Preferred Height 0), so the description takes all of it once a spell is mastered. Both shrink to
fit (Auto Size, up to 26). If you add rows to the screen, take the height from Cell Size, or the
panel runs off the top and bottom.

### Words: English and Spanish

**All the words in the game are in one file: `Assets/Resources/Language/Game Text`.** Select it and
the Inspector lists every line by its key (`menu.play`, `ability.staff.desc`...), each with an
English and a Spanish box. Change a box and the game shows the new words.

Every label has one text object, never one per language. A label shows a line through a `Localized
Text` beside its TextMeshPro text, which names the line by **Key**, and **its Inspector shows that
line's English and Spanish so you can edit them right on the label**; the edit goes into Game Text,
and the label's own text updates to the English so the prefab reads right. A key Game Text does not
have yet shows an **Add this line** button. A label with no Key is left alone, which is right for one
the game writes into itself (the volume percentage, a price).

Words the game builds while playing - "Knowledge: 5", "4 Knowledge", the hints - are lines in Game
Text too, with `{0}` where the number or name goes; keep the `{0}` when you change them.

`Assets/Scripts/Spanish Text.txt` is a plain copy of every line, English and Spanish, for reading through or
sending to someone. It is not read by the game, so it goes out of date as soon as Game Text changes.

### Fonts

**Every text is in the pixel font, BoldPixels**, and players can switch the whole game to a plain
font with **Pixel Font** in Settings (saved with the other settings). The two fonts are named in
`Assets/Resources/Game Fonts`; drag another TextMeshPro font asset in to change either everywhere.
The plain one is LiberationSans, TextMesh Pro's own copy of Arial's shapes. Switching never touches
your prefabs: `FontSwitcher` swaps the font while the game runs and scales each size so capital
letters stand as tall as before (BoldPixels draws about a quarter smaller at the same size). Build
new menus in BoldPixels and they look in the game exactly as in the editor.

**Text Size** (Settings, under Pixel Font) grows every menu and HUD text by its value, 100% to
150%, saved with the other settings (`GameSettings.TextSize`). The range is the slider's own Min
and Max Value in the `Settings Panel` prefab; the game accepts up to 200%. `FontSwitcher` does
it, on top of the font swap: an Auto Size text has its Max raised, and a fixed-size text is
switched to Auto Size between its own size and the larger one. So **no text ever grows past its
box** - it grows until it fills the room it has and stops there, and it never goes below the size
you gave it. A text with no room to spare does not grow at all, which is the price of never
spilling. Texts in the level itself (the Level Hints) stay at their size, so they keep matching
their button pictures.

**The boxes grow too, so the words have room to.** A **Grow With Text** component scales its object,
frame and all, by part of the Text Size: **Share** 0.5 (the default) makes it 25% bigger at 150%.
It never grows past what fits on screen (keeping 16 canvas pixels, `ScreenMargin`, clear of every edge), so
on a short or narrow screen it grows less or not at all, and it multiplies whatever Scale you gave
the object. It works it out again whenever its box changes size, so a panel that shows more rows
for one level than another (the Level Select's findings) stays on screen. It sits on the `Page` of
the Settings Panel and of the Pause Menu, on the `Panel` of
the Choice, Controls, Code and Reset Save screens, and on each of the five Main Menu buttons. Put one on
the outermost box of any new menu. The Skill Screen has none: it already fills the screen, so there
its words grow only inside the room the cards have.

The rule for building menus is therefore: **make every text fit at 100%, in both languages and
both fonts, with room to the edge of its box**, and it fits at every Text Size. Every button's
label has **Margins** of 14 left and right and 6 top and bottom (on its TextMeshPro, under Extra
Settings), so a label that grows to fill its button still stops short of the frame; give a new
button's label the same. The square Level Select buttons are the exception: at 48 pixels, 14 would
leave no room for a two-digit number, so theirs are 6 and 4. The five Main Menu buttons have 22, so
"Elegir nivel" at Text Size 200% still stops short of the frame, and their labels have **Auto
Size** on (Min 36, Max 50): a label too long for 22, like "Level Select", shrinks a little instead
of breaking onto two lines.

**The Main Menu column is anchored by fraction, not by pixel.** The title, its shadow and the five
buttons each have their Min and Max Anchors set to the same point, the spot on the background art
where they sit (for example 0.31, 0.51 for Play), with Pos X and Y at 0. The background stretches to
fill any screen, so they stay on the same part of the art on a 4:3 or ultra-wide monitor instead of
running off the edge, and on 16:9 they are exactly where you placed them. The buttons sit in a
`Buttons` object so the title screen can bring them in together (see *Title screen, fades and the
level ending*).

The `Menu Canvas` Canvas Scaler matches **Height** (Match 1), so the column has the same 1080 of
height on every screen shape; with Match 0.5 an ultra-wide screen would leave it only about 935.
The four buttons are 0.111 apart (Play 0.455, then 0.344, 0.233, and Exit 0.122), which at Text
Size 200% still leaves a gap between them and under the title. Moving them closer makes them
touch at 200%. There is room for a fifth: put it 0.111 above or below the others.

`BoldPixels SDF` is **Dynamic**: it only came with plain English letters, so it draws any other
letter (á, ñ, ¿...) from `BoldPixels.ttf` the first time it is needed. That is why the asset changes
by itself after playing in Spanish; commit those changes like any other.

## Falling Star: dive out of a tumble

**It only casts while the wizard is tumbling** (`PlayerState.Ragdoll`), once per level, plus one
more cast per rank (`usesPerLevel` 1 and `usesAddedPerRank` 1: one, two, then three). The press
throws them head first along a diagonal: `diveAngle` (45°) below level, at `diveSpeed` (12 boxes a
second), towards the stick if it is held, otherwise the way they were already going. The dive
lasts until they have dropped `diveDepth` boxes (5.5 at every rank, about two thirds of a second at
45° and 12). That depth **is** the window: the ground has to be within it when they cast. Tighten
or loosen it on the Falling Star asset; a shorter depth is also a shorter dive.

- **Ground inside the dive: saved.** `UpdateRagdoll` checks for ground *before* `CheckLanding`, so
  the landing is thrown away (`Movement.ForgetLanding`) instead of billed. The tumble ends on the
  spot, the wizard bounces `bounceHeight` boxes up (2) with `bounceOnward` sideways, and the fall
  is counted again from the top of the bounce. The Impact Stars burst, as for any hit.
- **No ground inside the dive: a miss.** The dive simply stops and they go on tumbling, still
  carrying its speed. The fall was being counted the whole time from the highest point before the
  dive, so the landing costs what it would have, plus the extra drop. That is the risk.

Cast while skidding along the floor, the ground is already there, so it is an instant bounce back to
your feet: the safe way to use it to stop a tumble.

The dive lives in `Ragdoll` (`BeginDive`, `Dive`, `IsDiving`) because it has to beat the landing
check, which runs inside the ragdoll update, by a step. `Ragdoll.Tick` holds the dive velocity every
step, so neither gravity, wind nor the stick bends the line. It gives up early if the wizard stops
going down at all, so wedging into a corner cannot leave them hanging in a dive forever.

**The trail** is the `Falling Star Trail` child of PLAYER, an instance of
`Prefabs/Effects/Falling Star Trail.prefab` (built from Star Sparkles, with the same star sprite). It throws
a burst of 16 stars as the dive starts, then streams them along the line in World space, about 12
per box travelled. When the dive ends it stops emitting (`WizardEffect.LetFade`), and the stars
already out shrink and fade over half a second where they are. Tune it in the prefab: Emission for
how thick, Start Lifetime for how long the streak hangs.

## Star Slap: push off walls

The spell's id is `slap`; its script is `StarSlapAbility` and its asset `Spells/Star Slap`.

**Falling Star saves you; Star Slap moves you.** It has no charges, only a 0.75 s `cooldown`, so it
can never be what stops a fall: it never pushes the wizard up and never restarts the fall count.
What it can do is put them somewhere better, such as onto the ledge they are falling past.

**From rank 2 it calms a tumble.** Every slap made while tumbling first takes `tumbleSlowdown` of
the wizard's speed away (`PlayerLogic.SlowTumble`): none when learned, a quarter at rank 2, half at
rank 3, which also reaches 4 boxes instead of 2. It slows the tumble, up and down included, but
the fall is still billed by height, so it never saves them from a drop.

The press slaps the way the stick points, snapped to the nearest of eight directions, or the way
the wizard faces with no stick held. `Aim` sweeps the wizard's own hitbox that way, up to `reach`
boxes from their edge (2, 2, then 4 at rank 3):

| The hand meets | What happens |
| --- | --- |
| A wall | The wizard is shoved straight away from it at `sidewaysShove` (9 boxes a second). |
| A ceiling | They are shoved down at `downwardShove` (6). |
| The floor | Nothing upward. Slapped diagonally, it shoves them sideways; straight down, nothing. |
| `Furniture` | Every piece in the way is knocked flying, at `furnitureKnock` for a Mass of 1. |
| Anything else | Hazards, wind, Bouncy Hat and pickups are passed straight through. |
| Nothing in reach | The hand swats the air at full stretch. Nothing moves. |

The shove only ever **tops up** speed: a wizard already flying away from the wall faster than the
shove keeps their speed. The stick is locked for `steeringLockout` (0.2 s) after it, so a slap
carries the wizard instead of being steered straight back out of. It works stood up, in the air and
while tumbling, where it steers the tumble but never ends it: getting back up is Falling Star's
job. Not on the Staff, on a Mage Hand vine, or during a Falling Star dive.

**Every press slaps.** `CanCast` only checks that the wizard is free to, so the hand always shows,
even when it only swats the air. Only walls, floors and ceilings on the **Ground** layer push the
wizard; the sweep is a skin smaller than the hitbox so the floor they stand on never counts as a
wall.

**The hand** is `Star Slap Hand.prefab`, spawned where the slap lands, turned to face it, and
removed after `handSeconds` (0.35 s):

```
Star Slap Hand      root = where the hand lands
├── Look            the hand: StarSlap.png frames 0-3, played once by Animations/Spells/Star Slap Hand.controller
└── Sparkles        a small copy of Star Sparkles, the burst on impact
```

Draw your hand **pointing right**, and set the `Look` so the fingertips sit on the root (the
placeholder is moved a quarter box left for that). Left slaps mirror the whole prefab, so the thumb
stays on top. Keep its sorting order above the wizard's (6); the placeholder uses 8.

### Furniture

`Assets/Prefabs/Furniture` holds a prefab per sprite on `Art/Sprites/Furniture/Muebles.png`: Teapot,
Armchair, Side Table, Bookcase, Chest, Crystal Ball, Sofa, Gramophone and Lantern. **Furniture is
decoration**: the wizard walks straight through it, and nothing stands on it. A Star Slap is the only
thing that moves it.

**The Lantern is the exception: it sits still.** It has no Rigidbody 2D, collider or `Furniture`,
only its `Art`, so it hangs wherever you place it, even in mid-air, and a slap passes through it.

```
Armchair        Rigidbody 2D, Box Collider 2D, Furniture    root on the floor
└── Art         Sprite Renderer, your sprite at native size
```

- **The Rigidbody 2D and the Box Collider 2D** exclude the **Player** and **Hazard** layers (Layer
  Overrides > Exclude Layers, with the collider's Layer Override Priority at 1 so it wins). That is
  what lets the wizard pass through, and keeps furniture out of hazards and wind. It still lands on
  floors and bumps into walls and other furniture.
- **How far a slap sends it is the Rigidbody 2D's Mass**: 1 for the teapot, 4 for the bookcase.
- **`Furniture`** adds a `hop` up and a `spin` the way it was slapped, so pieces tumble instead of
  sliding. Tick **Freeze Rotation** on the Rigidbody 2D to keep a piece upright.
- **A new piece:** duplicate one, drop your sprite on its `Art`, and set the collider to the
  sprite's size with its bottom on the root.

Nothing about furniture is saved: a level reload puts every piece back where you placed it.

## Fling: aim, then tumble

**Holding the button aims; letting go throws.** There is no wind-up: how hard you are thrown is
set per rank (`Tier.speed`, 9 and then 11 boxes a second), and holding only turns the arrow.

**Below rank 3 it only works standing on the ground.** In the air or in a tumble the HUD slot
greys out, so it can never stop a fall.

**At rank 3 it works in mid-air and mid-tumble too** (`Tier.canFlingWhileTumbling`), **once per
level**. The Fling asset's `usesPerLevel` (1) counts only those mid-air throws:
`FlingAbility.IsCountedCast` is false standing on the ground, so ground flings stay free, and
`UsesPerLevelAt` gives no charges at ranks that cannot fling in the air. The HUD slot shows the one
pip only at rank 3, and greys out in the air once it is spent. Aiming in the air holds the wizard
still:

- `FlingAbility.ModifyStats` sets `IsHeldStill` while you aim off the ground.
- `PlayerLogic.HoldStillWhileAsked` then stops the wizard and turns their gravity off every step,
  and gives gravity back when the aim ends. A tumble's spin and timers pause too.
- `PlayerAnimator` shows Mode 2, the ragdoll pose (each Ragdoll clip is one frame). Each tumble
  picks the next of **Ragdoll Variants** (3) poses: RagdollVariant 0, 1 and 2 enter the Ragdoll 1,
  2 and 3 states. Adding a pose means a new state, a transition for the next number, and Ragdoll
  Variants raised by one; a number with no state leaves that tumble on the sprite it had.
- Letting go throws them along the arrow. There is no limit on how long they can hang.

That redirects a fall but never saves it. `TryFling` only restarts the fall count when the wizard
was standing on the ground; in the air the fall is still counted from the highest point before it,
so a long drop still hurts.

- **Aiming on the ground.** The arrow starts at `startAngle` (20°), and holding up or down turns it at
  `aimSpeed` (90° a second) between `lowestAngle` (−45°) and `highestAngle` (45°). The sliders stop
  at 45° on purpose, so a fling is a throw across rather than a jump. Set Lowest Angle to 0 if you
  never want to be thrown downward. Left and right follow the way the wizard faces, so pushing the
  stick sideways while aiming turns them round.
- **Aiming in the air goes all the way round.** The arrow swings toward whatever direction the
  stick or the keys hold, at `airAimSpeed` (360° a second), so a throw can go any way, even
  straight down. On a keyboard, let go of the keys part-way through a swing to stop between the
  eight directions. `Aiming.worldAngle` is the one direction the throw uses either way; on the
  ground it is worked out from the clamped angle and the way the wizard faces.
- **The hand sits behind the throw.** `Fling Hand` is a child of `Fling Arrow`, at (−0.55, 0), so
  it turns with the aim: always on the far side of the wizard, pointing where they will go. When
  the arrow points left, `FlingArrow` flips its own Y scale so the hand is never upside down.
- **The throw is a ragdoll.** `PlayerLogic.TryFling` stops the wizard, puts gravity back to normal,
  starts the fall-damage count at the launch height (from the ground only) and hands the speed to
  `Ragdoll.Throw`. They
  tumble until they land and slow down, exactly like a trip, then get back up. A throw that ends
  more than `safeFallDistance` below its highest point still costs hearts.

**`IsRooted` is set from `ModifyStats`, never from `OnHeld`.** `CastReadySpells` runs before `Rebuild`, and
`Rebuild` opens with `stats.Reset()` — anything written during the hold is wiped on the next line,
and the wizard walks away while aiming with nothing in the console to say why.

**The release is latched in `Observe` and consumed before the hook runs.** `Observe` is an Update
and `CastReadySpells` is a FixedUpdate: polling `WasReleasedThisFrame` from a fixed-step hook misses the
edge on a slow frame and fires twice on a fast one.

A held spell wants **`pressBuffer: 0`**. Anything else and `WhyNot` complains to the console every
tenth of a second you spend aiming.

## Telekinesis: doors and sleeping hazards

Telekinesis is the wizard holding still the space around them, so it helps exploring more than
surviving. One press pushes magic out in a circle of `reach` boxes round the wizard (4 at every
rank; the upgrade only makes things stay stopped longer), and everything inside answers:

- **A `MagicDoor` opens for good.** Every collider on it and on its shown children switches off,
  its Closed Look hides and its Open Look shows. The Closed Look slot must hold the object that
  holds all of the shut art, or part of the shut door stays on screen. The level
  reloads on death, so there is nothing to close it again. Opening one also goes into
  `Progress.taken`, which is how the Level Select counts it as a secret found. The door itself
  is shut again the next time the level loads.
- **Anything `ISleepable` with Can Sleep ticked falls asleep** for `sleepSeconds` (3, then 5 at
  rank 2), and its `Asleep Look` shows on top of its own art: each of these prefabs ships with a
  copy of Star Sparkles there, so stars hang around it while it sleeps.

| Sleeps | While asleep |
| --- | --- |
| `MovingPlatform` | Stops where it is, then carries on along its path. |
| Rakes, Bouncy Hat (`Hazard`s) | Cannot catch the wizard. |
| `SteamVent` | Held quiet. It wakes at the start of its quiet time, so the warning always comes first. |
| `WindTrap` | Held shut. It wakes shut and winds up again, so the warning always comes first. |
| `PressurePlate` | Jammed up: it does not count or throw, so the wizard can stand on it. |

- **A Knowledge pickup flies to the wizard** and is collected when it gets there. Only Knowledge:
  hearts and potions still have to be walked to. It comes only if a straight line from the middle of
  the wizard to the book crosses nothing solid, so a book behind a wall or a shut Magic Door stays
  put. Books are looked at before doors open, so one press never opens a door and empties the room
  behind it: that takes a second cast.

Things that just lie there have **Can Sleep** unticked, because stopping them makes no sense: the
wet floor sign, stairs, broken glass and wax drops. Untick it as well on anything the level needs
to keep working, like a Bouncy Hat that is the only way across a gap.

**A new thing that should sleep** implements `ISleepable` (`World/ISleepable.cs`): `CanSleepNow`
and `TrySleep(seconds)`. Telekinesis finds it on the collider it touches or any parent of it, so
it needs no other change. Every `Hazard` already does.

**`PulledPickup` does the flying**, for Telekinesis and for the floating staff alike. It is added to
the book when something takes hold of it, carries it to the wizard in about a third of a second and
then calls `Pickup.TryCollect`. The pickup keeps its name, because that is worked out once in
`Awake`. If the wizard dies first the book goes back to where it stood; if the level unloads first
it was never taken. A `TimedReward` leaves a book that is already on its way alone, so grabbing one
on the last second counts.

The press does nothing, and greys out on the HUD, when there is no shut door, awake sleeper or book in
reach, so the 5 second `cooldown` is never spent on nothing.

**The wizard glows while a press would do something.** Two children of PLAYER are switched on while the
spell is ready and has something in reach, and off the rest of the time: `Telekinesis Aura`, stars
close around the wizard, and `Telekinesis Reach`, a ring of stars along the edge of the area. The
script sizes the ring to `reach`, so the two always match. Both are copies of Star Sparkles: restyle
them on PLAYER, but keep their names, because the spell finds them by name.

`Hazard.TrySleep` pushes the hazard's own re-arm timer out to the end of the sleep and never pulls
it in, so a steam vent that has just burned the wizard keeps its own wait if that is longer.

**Plain wind does not sleep.** A `WindZone2D` is a `Zone`, and Glide wants it. Only a `WindTrap`,
a wind on a timer, can be held shut.

## The grid line is not the floor

`mainlev_build.png` is sliced **34×35 px on a 32 px grid**, so every tile is drawn — and collides
— about a pixel proud of its cell. Read it straight off the composite collider in `1-1`: the
outline sits on `x.03125`, not on whole numbers.

That is not a rounding error to ignore. **It is the surface everything else has to line up with.**
Anything placed to sit level with a floor takes its height from the floor itself, never from a grid
line: `Movement.Footing.y`, the wizard's soles, *is* the surface they are standing on, and is the
height to use. Re-slice the sheet to 32×32 one day and anything built that way keeps working,
having never been told what the old number was.

**A block flush with the platform is the worst case, not the best.** Two box colliders whose top
faces are exactly level still meet at a vertical face, and gravity sinks the wizard about a fifth
of a pixel into the floor between solver steps — enough that the face catches them and they stop
dead at the block instead of walking onto it. The tilemap never shows this because the composite
merges its tiles and there are no internal faces at all.

So `Stone Wall`'s collider is **0.9 square with a `0.05` edge radius**: one box on the outside,
same flush top, but with rounded corners, so a wizard a fraction low rides up over the seam
instead of walking into it. Keep both numbers if you resize it — `size + 2 × edgeRadius` is what
has to come to one box.

Do **not** reach for a custom `physicsShape` on the tiles instead. `spriteMeshType` is Tight and
`physicsShape` is empty, so the slopes and half-tiles get outlines that follow their own art;
squaring all 212 of them off would wall the level in. The two stair tiles are the one exception:
they get a straight triangle (see *Stairs*), because their drawn steps are not a shape to walk on.

## Where the feet are

`Movement.Footing` is the one answer to *where are the wizard's soles*: it asks the collider itself,
`bounds.center.x` and `bounds.min.y`. The ground **probe** is not that answer. It hangs below the
boots on purpose, and it drifts further the moment the collider is resized without
`FitGroundCheckTo` being run again — it once sat almost a tenth of a box under the wizard.

`FitGroundCheckTo` measures from the collider's bottom and its own middle rather than from half
its height about the transform, so a collider carrying an offset — which is what Unity's
fit-to-sprite button writes — no longer bakes that drift in the moment someone hits Reset. The
PLAYER in `1-1` has been refitted to its collider: `groundCheckOffset` went from
`(0, -0.596875)` to `(-0.050636888, -0.5525605)`, and `groundCheckSize.x` from `0.703125` to
`0.64969389`.

Both probes hang from one `ProbeOrigin`. The ground check and the ledge check both read it —
otherwise a collider with an x offset of its own leaves the two disagreeing about which foot is
over the drop.

## The vine

The worked example of a spell owning the wizard's movement.

`PlayerState.OnVine` is a fourth state beside `Normal`, `OnStaff` and `Ragdoll` — **appended, not
inserted**, because the enum serialises as an int in scene YAML.

**The body stays Dynamic and is steered by velocity.** This is the one thing not to change. Going
kinematic and teleporting with `MovePosition` — which is exactly what the staff does — swings the
wizard *straight through the level*, because a kinematic body is not stopped by static geometry.
The staff gets away with it by standing still against a ledge it has already checked; a swing
covers ground, and the ground has walls in it.

So each step works out where the swing wants the wizard, and asks for the velocity that gets them
there: `(wanted - position) / dt`. Physics then does what physics does, and a wall stops them. The
next step reads their **actual** position back and re-derives the angle and the length from it, so
the arc always agrees with where the wizard really is rather than grinding along the inside of a
wall insisting otherwise. Ending a step more than `BlockedDistance` boxes from where the last one asked
means they hit something, and the swing is killed. That check is against **the step's own target**,
not against the arc recomputed from their position — a rope pulling taut on the first step of a
grab is not the same thing as hitting a wall, and confusing the two throws away the run they
arrived with.

**The catch reels you in.** A hand can catch the wizard from up to `graspRange` boxes off the swing,
so `TryGrab` puts the *swing* where it should be at once and leaves the *wizard* where they are. The
gap between the two is `slack`, and it is eased to nothing over `reelSeconds` while the swing is
already running. The slack is part of the step's own target, so the pull is never mistaken for a
wall, and no single step asks for more than `MaxHaulSpeed`. If something does stop them, they are
still off the swing when the reeling ends, and `TryRide` lets go.

**It is a real pendulum**, which is one line of the fixed tick:

```
spin += (-(gravity / rope) * sin(angle) + lean.x * (swingPush / rope)) * dt
spin *= 1 - damping * dt
```

Gravity always pulls the wizard back under the knot and pulls harder the further out they are, so
**letting go of the stick settles them at the bottom on its own**. Left and right are a *push*, not
a speed: you pump a swing the way you would on a real one, and how much you get out depends on when
you push. `damping` is what stops it swinging forever.

Catching a vine keeps whatever you were already doing — the run you arrived with is projected onto
the arc, and sideways speed is never lost to the angle you were caught at — and letting go leaves at
the speed you were genuinely travelling, `spin * depth`, capped by `maxReleaseSpeed` so a long vine
swung hard cannot fire the wizard across the level. The arc has been showing the player that speed
for the last second or two, which is what makes it aimable.

Two small numbers keep that promise at the edges. The swing stops dead at its limit, which is
exactly where everyone lets go, so for `lateReleaseSeconds` after that a release still throws at the
speed it was reached with. And a throw faster than a run ignores the stick for `carrySeconds`,
because steering would brake it to running speed at once.

Hitting `maxSwing` only kills the swing if it is still trying to go *further* out. A swing that
reaches the limit already on its way back keeps its speed, or every big swing stalls at the top.

### The knot is the whole mechanic

A vine hangs invisible. What the level shows is a **knot** tied to the ceiling - your own art - and
the object in `glowLook`. Press the button while it glows and the vine shoots out of the knot to
the wizard (`unrollTime`, shorter than `reelSeconds` so it reaches them before it pulls) and you are
already swinging on it.

That means a vine costs the player nothing to walk past and everything to notice — and it is why
the glow look matters more than any number here. If a player never learns what a glowing knot
means, no vine in the game ever gets used.

**The glow means exactly one thing: pressing now catches this hand.** `MagicHand` does not decide
that itself, it asks the spell in `Shown Once Learned` (`MageHandAbility.FindHandToShow`), which runs
the same search a press runs. So at most one hand glows, never the one you hang from, never one
that is still resting, and none at all until Mage Hand is found and in a slot. Leave the field
empty and that hand never glows.

### Reach

Reach is one number, `graspRange` on the Mage Hand asset, measured to **the nearest point of the
swing the hand would give you** - the whole fan between its limits, not only the line it hangs on. A
wider swing at rank 2 therefore also catches from further out. To change it for one hand only, set
**Grasp Range** on that Magic Hand in the level; 0 uses the asset's.

Being near is not enough. `Vine.TryFindHang` casts the wizard's own box along the way to the rope,
and a line up the rope to the knot, so nothing is ever caught through a floor, a wall or a shut
Magic Door. The last half box at the knot is ignored because a knot sits in its ceiling. If the
straight pull is blocked it tries a level one, for a wizard standing on a floor the rope would reach
past.

**Seeing it:** switch **Gizmos** on (Scene or Game view) and every hand draws its swing and the
outline of its reach, from the same numbers the cast uses. While playing, green is the hand a press
would catch, with a line showing where it would pull you; yellow is another hand you could catch;
red is out of reach, blocked or resting. The circle round the wizard is the asset's reach from their
side: a hand without its own Grasp Range can catch them once that circle touches its swing. Outside play mode the outline is
rank 1.

### From one hand to the next

With several hands in reach the spell takes the one you are **heading** for: the stick decides, or
your flight with the stick let go, and being straight ahead is worth `headingPull` boxes of distance.

Pressing the spell while hanging does the same search, but only for hands ahead of you. If there is
one it swings you straight across, speed and all; if there is none it lets go, as it always did. Jump
always lets go.

Only the hand you just left has to rest (`sameHandCooldown`, gone at rank 3). Any other can be
caught at once. The vine remembers which one it left, so it does not matter whether the spell, Jump
or a wall ended the swing.

### The rope

`staysDown` (on by default) leaves a called vine hanging for the rest of the level: finding it was
the achievement, not re-finding it. Turn it off and it rolls back up. Either way the hand notices
for itself whether the wizard is on it rather than waiting to be told, because letting go with Jump
never passes through the spell at all.

The drawn rope ends **at the wizard**, following their art rather than the physics step, and once let
go it swings on from where it was and settles over `settleTime`. `ropeStart` is where it comes out
below the knot, so it hangs from the hand in the lamp instead of covering it. Give the knot and the
rope a sorting order above the tilemap yourself — at −1 a vine hangs behind the wall it is tied to
and simply cannot be seen.

## Scripts never change your art

**What you place in a scene or prefab is what the game shows.** No script draws art, recolours it,
resizes it, swaps its sprite or forces its sorting order, and no script has a slot for a sprite to
paint with. When something needs to show a state - a vent about to blow, a plate being pressed, a
knot in reach - it has a **Look** slot: drag in a child object holding your own
art or animation and the script only switches that object on and off. Leave the slot empty and
nothing is shown.

Spell effects work the same way, as children of the wizard found by name: **Glide Canopy** (under
`Visual`, so it faces the right way), **Falling Star Trail** (anywhere under the wizard), and an
object with a **Fling Arrow** component (a direct child of the wizard, art pointing right). The Fling Arrow's **Hand Look** is the `Fling Hand` under the arrow itself, behind the wizard: it switches on
while you aim, its Animator (`Animations/Spells/Fling Hand.controller`) plays **Summon** (frames 0-3)
once and then loops **Hold** (frames 3-7) until you let go. Missing one just means that effect does
not show.

**Placeholder art ships in the prefabs**, so every effect shows something until the real art
arrives.

**Star Sparkles is the default for anything without art yet.** `Assets/Prefabs/Effects/Star Sparkles.prefab`
is the wizard's Impact Stars turned into a gentle loop: your star sprite (`Art/Sprites/Effects/VFX.png`),
circling slowly around a ring. Its emitter is in **Shape** scaling mode, so scaling the object
stretches the ring around whatever it sits on while the stars stay the same size. Every copy is a
nested prefab, so editing Star Sparkles itself changes them all; a copy can still override its own
numbers (the slap does). It is used for:

- **Magic Hand:** the `Glow Look`, stars around the knot while pressing Mage Hand would catch it.
- **Every hazard:** the `Asleep Look`, stars around it while Telekinesis holds it asleep.
- **PLAYER:** the `Telekinesis Aura` and `Telekinesis Reach`, shown while Telekinesis has something
  to act on.
- **Star Slap Hand:** the `Sparkles`, a small burst where the hand lands.
- **Potion:** all there is to see until its sprite is drawn.
- **Each staff:** the `Floating Sparkles`, stars around it while the wizard holds it up by magic.

The other placeholders are plain shapes in `Assets/Art/Placeholders`:

- **PLAYER:** a `Glide Canopy` under `Visual`, and a `Fling Arrow` with an `Arrow Art` child.
- **Stone Wall:** a stone block on its `Body`.

To replace one, open the prefab and put your own object in its place under the same name (or drag
your sprite onto that object's Sprite Renderer).

The only things a script still moves are the ones where the movement *is* the mechanic: the
wizard's `Visual` is flipped to face their way and spun when they tumble (and pointed head first
along a Falling Star dive), the staff sprite is flipped and bobs while it floats, a book flies to
the wizard that pulled it, the vine's rope is stretched as it unrolls
and leans with the swing, and the fling arrow is pointed along the aim.

## Getting to the loadout, and making it stick

Three separate faults made "I cannot swap abilities" true, and all three had to go.

**The screen could not target a slot.** Every equip path went through `Progress.FirstEmptySlot()`,
and the rail along the top was plain images with no `Button` on them — a read-out, not a
control. Swapping two buttons was not expressible. The verb now is **pick a spell, then press the
button you want it on** (or click the rail cell). Those four actions already exist and are already
enabled, and the glyph on the rail is the same one the HUD prints under that slot in play — so the
binding teaches the binding.

**`Progress.Equip` was a move-into, not a swap.** It cleared the key from wherever it was and
overwrote the target, so dropping one spell onto another lost the second one silently.
`Progress.Place` trades them instead. `Equip` keeps its meaning for the paths that want it.

**And you could barely reach the screen.** It used to open only from a rest site or the death
screen, both of which ended the run first. Now picking a level on the **Level Select** opens it. **Play** on the main menu and **Start again** on the death message do not: they go
straight into the game. The **Spellbook** button (`UI/Loadout`, Tab) also opens it mid-level from anywhere, **only while cheats (M) are on**, but
that one is a **debug tool** for testing loadouts, not part of the game, so like the other cheat
keys it is left off the controls sheet. The button's door is the
nested `SkillScreen.Door`, installed once when the game starts; it goes through
`SkillScreen.OpenInLevel`.

## Prefabs

**Wooden Platform** (`Assets/Prefabs/Level/Wooden Platform.prefab`) is solid planks on the Ground layer
with a `StaffPlatform` on them. **You walk on it, and the staff takes you straight down through it
from wherever you stand.**

```
Wooden Platform     Box Collider 2D (the planks, solid, on Ground) and StaffPlatform
└── Planks          your Wood Platform sprite, native size
```

Hold the staff button on the platform and push down: the staff floats down onto the planks and is
planted straight through them, and the wizard climbs down it as they would off a ledge: push down to
slide, hold down at the bottom to let go, push up at the top to step back onto the planks. There is
no spot to find - anywhere on the planks works, on one piece or a long row. If the wizard is too far
from where it was planted, it waits there for them to walk over and push down.

**How it is wired.** While the staff floats and down is pushed, `Movement.TryFindPlanksAt` takes every
`StaffPlatform` under the staff's end. `Movement.FitOverThePlanks` keeps the spot over the planks,
nudging it in until the wizard's whole body fits - so at the end of the planks, or against a wall,
they go down beside the wall instead of inside it. `Movement.FindFloorBelowPlanks` then sweeps a box the size of the
wizard straight down from where they stand, **skipping the planks they are stood on**, to find the
first real floor underneath. `Staff.Pole.TryPlantThroughFloor` plants the pole with its top flush
with the planks and lets the wizard slide as far as the staff reaches or that floor, whichever comes
first. The wizard is kinematic on the pole and slides through the solid planks, and stepping off at
the top puts them back on solid wood.

**It never leaves the wizard stuck.** The pole is only planted if the wizard can slide far enough to
be completely under the planks. If there is not that much room (less than about a box of open space
under the platform), the staff is never planted there and keeps floating. The old version measured from the bottom of the plank collider's bounds; with the rounded corners that
could start the measurement inside the wood, which planted the staff with almost no reach and left
the wizard hanging on top of the planks until they climbed back up.

**The planks have rounded corners**, for the same reason as `Stone Wall` (see *The grid line is
not the floor*): the collider is **0.9 × 0.0875 with a 0.05 edge radius**, which still comes to one
box wide and 0.1875 tall with its top flush where it was. Two plank pieces side by side, or a plank
beside a floor tile, otherwise meet at a sharp vertical face the wizard walks into and stops dead.
Keep `size + 2 × edgeRadius` at one box if you resize it.

**A platform the staff will not go down through** has something solid right under its planks.
Check the level's Composite Collider 2D first: its **Generation Type must be Synchronous**. On
Manual, the collision is only rebuilt when someone presses Regenerate Geometry, so tiles that were
painted and later erased still collide, invisibly. That is what blocked the staff under two
platforms in `1-1`.

Everything below is a plain object you drag in. All the art is Unity's built-in Square tinted a
flat colour, so each one is visible the moment it lands and is waiting for a sprite of yours.

| Prefab | What it does | Layer |
| --- | --- | --- |
| `Knowledge` | Knowledge, the currency (a book). Goes straight into the purse. Taken until the wizard dies. | Default |
| `Heart Upgrade` | +1 max HP. Taken until the wizard dies, like everything else. | Default |
| `Potion` | One of the hidden potions. Kept for good, deaths included. Give each its own Id. See *Potions*. | Default |
| `Timed Reward` | A Knowledge and a Heart Upgrade to grab within 60 seconds of the level starting, under a white timer counting up. At `1:00` the timer stops and turns red, and they fade. | Default |
| `Wet Floor Sign` | `TripHazard`: trips a runner. `minimumSpeed` 3, so a walk is safe. | Hazard |
| `Rake`, `Rake 1` | `TripHazard` aimed Left or Right: trips you BACKWARDS, the way you came. **Breaks Falls**: drop onto one from any height and it catches you, with no fall damage. | Hazard |
| `Ice` | Ground that does not hold you. Nothing else changes. | Hazard |
| `Stairs` | `TripHazard`: lay it over a staircase. Take them fast and you tumble down them. | Hazard |
| `Bouncy Hat` | `BouncyHat`: bounces you three boxes and sends you tumbling. | Hazard |
| `Cushion` | A soft landing: drop onto it from any height and take no fall damage, and a tumble ends the moment it lands - the wizard stands up still. It only catches a wizard falling into it: standing on it, a trap's launch still carries them off. A drop or a stopped tumble puffs its **Dust Look**, a `Dust Puff` (a one-shot burst of the `Dust` sprite; restyle it in `Prefabs/Effects/Dust Puff`). Pass-through, one box wide and half a box tall on the floor; resize its collider for a bigger one. | Hazard |
| `Wind` | Pushes you the way its arrows point. Rotate it to aim it; scale it or resize its collider to make it bigger, and the streaks fill the whole area. | Hazard |
| `Wind Trap` | The same push, on a timer: a wall mouth that opens and blows left. Shut, Warning and Blowing Looks. It shoves, it never hurts. | Hazard |
| `Magic Hand` | The knot Mage Hand catches. It only glows once Mage Hand is found and in a slot. | Default |
| `Button Prompt` | A button's picture floating in the level, to teach it. Set to Walk/Run; change its **Action** for any other button. See *Button prompts are pictures*. | Default |
| `Magic Door` | `MagicDoor`: a solid door, one box wide and two tall, that Telekinesis opens for good. Put your art in its Closed Look and Open Look children. | **Ground** |
| `Stone Wall` | A one-box stone block to stand on. It was the old Wall Growth spell's block; now it is a plain level piece. | **Ground** |
| `Star Slap Hand` | The hand Star Slap shows where it lands. Already wired into the spell; not for placing by hand. | Default |
| `Furniture/…` | Decoration a Star Slap knocks flying: the wizard walks through it. See *Star Slap > Furniture*. | Default |
| `Star Sparkles` | Stars hanging around whatever it sits on. The stand-in for any effect without art yet; scale it to fit. | Default |
| `World Checkpoint` | Saves the run the first time a wizard reaches its world, for the death message's "World N". One in the first level of each world; set **World**. See *World starts*. | Default |
| `Checkpoint` | A lantern. Once touched, a death offers to bring the wizard back to it instead of wiping the run. One in each level of worlds 2 and 3. See *Checkpoints*. | Default |
| `Spell Pickup` | Unlocks the spell chosen in its **Spell** field. The only way to get a spell. See *Pickups*. | Default |
| `Day Light` | The level's light: the `Midday` Global Light 2D. Two more children, switched off, are the time of day for later. One in every level. See *Light and time of day*. | Default |
| `Level Exit` | The bottom. Marks the level completed, shows its **Ending Look** and the Level Complete screen, then opens the Level Select, or the ending screen when **Is Final Exit** is ticked. | Default |

The steampunk set for the second world lives in `Assets/Prefabs/World 2`, and is set up
by hand like every other prefab. `Steam Vent`, `Pressure Plate` and `Wind Trap` already carry your
frames and animations (see [Animations > Hazards](#hazards-1)). Any coloured box left in the
others is a child called `Stand-in`: put your art beside it and delete it.

| Prefab | What it does | Layer |
| --- | --- | --- |
| `Steam Vent` | The gas trap: a floor vent that sits shut, opens over its warning, and burns anyone on it while fully open. | Hazard |
| `Wax Candle` | Drips a `Wax Drop` on a rhythm. Select it to see where drops land. | Default |
| `Wax Drop` | Hangs as a warning, falls, burns whoever it lands on. | Hazard |
| `Moving Platform` | Slides along `travel` and back, carrying the wizard. | **Ground** |
| `Pressure Plate` | Stand on it for a second and it throws you up. It sinks while it counts and springs up as it throws. | Hazard |
| `Broken Glass` | A plain `Hazard`: cuts you every second you are on it, unless you are walking across it. Standing still on it hurts, walk mode or not. | Hazard |

The ones on **Ground** are there because the wizard has to be able to stand on them, and the ground
check only looks at that layer. The ones on **Hazard** are triggers you pass straight through.
`Hazard.Awake` always makes the collider a trigger, so a hazard placed with Is Trigger off is fixed
on Play, and wind and ice are triggers in their prefabs.

`Level Exit` marks the level completed (`Progress.CompleteLevel`), plays the level's ending (see
*Level complete*) and then loads the `Level Select` scene. With **Is Final Exit** ticked it opens
the ending instead: a `ChoiceScreen` saying the wizard
made it down the tower (`end.title`, `end.blurb`) with a button to the Level Select
(`end.levelSelect`) and one back to the main menu (`end.mainMenu`). Only `2-3`'s exit has it ticked. When world 3 is built, untick it there and tick
it on `3-3`'s.

## Title screen, fades and the level ending

**All three are Unity animations.** Each has an Animator, and its clips are in
`Assets/Animations/UI`. To change how long something takes or how it moves, select the object
named below, open **Window > Animation > Animation** and move the keys. The scripts only start
them and wait for them.

### The title screen

`Main Menu.unity` opens on the background and the logo alone, with a "Press any button" line
(`title.pressAnyButton`). After 2.5 seconds, or any button, the five buttons slide in from the
left. Play then goes straight into the first level.

- **The Animator is on `Menu Canvas`** (controller `Main Menu Intro`). Its **Title** state plays
  the clip `Main Menu Title`, which keeps `Buttons` switched off and fades the line in: move its
  last keys to make the title screen longer or shorter. Its **Menu** state plays `Main Menu
  Arrives`, the slide and fade of `Buttons`.
- **To wait for a button for as long as it takes**, open the Animator window and delete the
  transition from Title to Menu that has **Has Exit Time** ticked. Keep the one with the `Skip`
  condition: that is the button press.
- **It shows once per launch.** Coming back from a level plays only the buttons sliding in.
  `MainMenuController` does those two things, the skip and the once only, and nothing else.
- **For no title screen**, clear **Intro** on the Main Menu Controller, delete the Animator and
  switch `Buttons` on.
- **The menu is on the left.** `Background` is the same drawing mirrored (Scale X is -1) so the
  tower stands on the right and the left is free. Set it back to 1 to unflip it.

### The pixel wipe between screens

Every change of scene goes through `Game.Load`, and that plays
`Assets/Resources/Screen Transition`: a canvas above everything else (order 5000). Its `Cover` is
a black Image drawn by a pixel-wipe material, and its `Loading` corner holds the wizard's running
silhouette beside `transition.loading`.

| State | Clip | What it does |
| --- | --- | --- |
| Cover | `Transition Cover` | Black blocks fill the screen from the left, over 0.5 s. |
| Covered | `Transition Covered` | The running wizard and "Loading...", for at least 0.8 s. The scene is swapped here. |
| Loading | `Transition Loading` | The same, looping until the next screen is ready. |
| Uncover | `Transition Uncover` | The blocks clear from the left, over 0.5 s. |
| Hidden | `Transition Hidden` | `Cover` is switched off. |

- **The wipe is a material**, `Assets/Art/Transition/Transition Wipe` (shader `Pataploof/Pixel
  Wipe`): **Blocks Down The Screen** sets the block size, **Jaggedness** how far blocks scatter
  ahead of the edge, **Crumble** how many half-size blocks break the edge, and **Seed** picks
  another pattern. Blocks stay square on any screen shape.
- **The cover's colour is the RGB of the `Cover` Image's Color.** Its alpha is not transparency
  but how far the wipe has got: 0 clear, 0.5 all black, 1 cleared again. The clips animate it, so
  retime or ease the wipe there, in the Animation window.
- **The silhouette is the wizard's own run frames** (`Loading Wizard Run`, copied from
  `Run.anim`), drawn flat in the `Wizard` Image's Color by `Transition Silhouette`. If the run is
  redrawn, copy the new frames into that clip too. Size it with its Layout Element (128), set its
  speed on the Run state of `Loading Wizard.controller`, and move the whole corner with `Loading`.
- **The game stands still while it plays.** Time is stopped, the wizard takes no buttons
  (`Game.IsPaused` is true) and `Cover` blocks the mouse. The same goes for a restart, a death and
  the way back to the menu.
- **The first screen clears in as well**, because the Animator starts in Loading. To skip that
  while testing levels, right-click `Hidden` in the Animator window and choose **Set as Layer
  Default State**.
- **Keep the tags**: `Covered` on Covered and Loading, `Hidden` on Hidden. `ScreenTransition`
  watches for them. If the wipe has not got there after 4 seconds (`GiveUpAfterSeconds`), the game carries on
  without it and says so in the Console, so a broken Animator cannot leave the screen dark.
  Without the prefab, scenes change at once.
- **A scene change asked for while the screen is still clearing** (a click on the Level Select
  in its first instant, say) waits for the clearing to finish and then covers again, so the
  screen never jumps from half dark to clear.

### Level complete

Reaching a `Level Exit` ends the level in three steps:

1. **The ending.** The level is marked completed, the wizard's controls are taken away, the wizard
   stops where they touched the exit (in the air too, so a fall never carries them out of the
   level), nothing can hurt them, and the exit's **Ending Look** is switched on: a copy of Star Sparkles to start
   with, so put fireworks or a flag of your own there. It lasts **Ending Seconds** (1, on the
   Level Exit), or longer while the books on the wizard's string pop one by one (see *The string
   of books*). On an exit stretched sideways (2-1, 2-2) the Ending Look has an X Scale that
   undoes the stretch (its usual 2, divided by how much wider than tall the exit is), so the
   sparkles stay round; do the same if you stretch another exit.
2. **The Level Complete screen** (`Assets/Resources/Level Complete`) comes up and the game stops.
   Its Animator plays `Level Complete Reveal` once: the `Shroud` darkens the level, the `Banner`
   (`complete.title`) flies in from the left, the `Tally` panel appears, then its rows one at a
   time, then the Continue button.
3. **Continue** (`complete.continue`) goes on to the Level Select, or to the ending on the final
   exit. The screen waits for it (**Close After Seconds** is 0); give that a number of seconds to
   have it carry on by itself.

- **The confirm button during the reveal** jumps to the end of it.
- **`Tally` is the same panel as on the Level Select** (a `LevelFindings`), filled for the level
  just played, with `complete.found` as its title. A row hides itself in a level that has none of
  its kind. In a level with nothing to find, only Continue is left.
- **This is where the player sees the Knowledge books** they found in the level, out of the
  total. The HUD does not count them during play.
- **Continue cannot be pressed until it shows.** The clip unticks **Interactable** on the button's
  Canvas Group until then, and `LevelCompleteScreen` waits for that tick.
- **The banner shrinks to fit** its 1500 x 150 box, so a longer translation or a bigger Text Size
  stays on screen.

## Level Select

The tower is **three worlds of three levels each**, and each level is a scene named after its
number:

| World | Name on the map | Scenes |
| --- | --- | --- |
| 1, the top of the tower | `levels.top` | `1-1`, `1-2`, `1-3` |
| 2, the middle | `levels.mid` | `2-1`, `2-2`, `2-3` |
| 3, the bottom | `levels.bottom` | `3-1`, `3-2`, `3-3` |

**Edit the map in `Assets/Prefabs/UI/Level Select.prefab`.** The `Level Select.unity` scene only holds
the camera, the event system and one copy of that prefab. The prefab is a paper-coloured backdrop
(`Black Screen`) and a `Tower Map` image showing `Art/Sprites/UI/LevelSelect.png` at 1440x1080. Each
world's name is a plain label to the left of its part of the tower, and each level is a small button
named after its scene, placed on a feature of the tower (spires, windows, turret, balcony, door).
Its label carries a `LocalizedText` (`levels.level1` to `levels.level9`, which read just 1 to 9
down the tower).
The tutorial has a button too, **T**, left of `1-1` (`levels.levelTutorial`, with `levels.tutorial`
as its name).
Change the words in `Resources/Language/Game Text.asset`; move anything and the dotted line follows.

**The tutorial is an optional level.** It is the first entry in the Worlds list, with **Is Optional**
ticked: it is always open, `1-1` does not wait for it, and the dotted line leaves it out. Its
**Title Key** is the name the findings panel shows, in place of "Level" and the number. A new game
still starts in the tutorial until it has been finished once.

`LevelSelectMenu` sits on the canvas with a list of **Worlds**, top of the tower first. A world holds
its name label and its levels, and a level holds the scene it loads and its button. `1-1` is always
open, and every other level opens once the one before it is completed, so finishing `1-3` opens
`2-1`. `LevelExit` completes whichever scene is playing. Completed levels are saved, so they stay
open across launches until the wizard dies or the save is reset. A level whose scene is missing
from Build Settings stays locked and says so in the console. Selection starts on the deepest open
level.

**Picking a level opens the skill screen first** (after the travel dots), to spend Knowledge before it starts; its Dive button, or Escape, starts the level.
**The skill screen only starts doing this once 1-1 is completed**, so a new player plays the tutorial
and the first level without it. Before that, picking a level goes straight in. The level is
**Skills After Level** on the Level Select's `LevelSelectMenu` (empty: before every level).

**Only finished levels and the next one can be picked.** A locked level's button cannot be pressed,
and its **Locked Look** (a child of the button, a dark cover to start with) is shown over it; swap
in a padlock or your own art. **Cheats (M) open every level** - that is what the "CHEATS ON" label
in the corner means - and make the wizard unable to die, so nothing is wiped while they are on.

**Dying rolls the save back**: to the last `Checkpoint` lantern of the run if there is one,
otherwise to a fresh start, and the death message offers the world starts too (see *Checkpoints*
and *World starts*).

### What is left to find

**A panel beside the tower says what has been found in a level, out of all there is**, so the player
knows where to go back to. It shows the level under the mouse, or the selected one on a controller
or the keyboard, and keeps showing it until another is pointed at. It starts on the deepest open
level. It is the `Level Findings` object in the prefab, under `Tower Map`, with a row for each kind:

| Row | What it counts |
| --- | --- |
| Heart Upgrades | Pickups that give a Heart. |
| Secrets | Magic Doors opened with Telekinesis. |
| Knowledge | Pickups that give Knowledge. |
| Potions | Pickups that give a Potion. |
| Timed Rewards | Every pickup inside a `Timed Reward`, whatever it gives. It counts here and nowhere else. |
| Spells | Spell Pickups. The icon is the Telekinesis one, as a stand-in. |

A row hides itself in a level that has none of its kind, and shows its **Finished Look**, a tick,
once everything in it has been found. A level with nothing left to find has the same tick on its
button: that is its **Everything Found Look**, a child of the button. A locked level shows the
**Locked Note** instead of the rows, so it gives nothing away. The panel takes no clicks and grows
with Text Size. The tick is `Art/Sprites/Icons/UI/Check.png`. The star on Potions is a stand-in:
swap the Sprite on that row's `Icon`.

**The totals come from `Assets/Resources/Level Catalogue`, which the editor writes by itself.** The
menu cannot open nine levels to count them, so the catalogue lists the name each thing is
remembered by in the save, level by level. It is brought up to date when a level is saved, when a
prefab with a pickup or a Magic Door in it changes, when the list in Build Settings changes, and
before every build. **Commit it with the level you changed.** If it ever looks wrong, run
**Tools > Falling Wizard > Rebuild Level Catalogue**. Switched-off objects do not count, and neither
do levels missing from Build Settings. Two things on the same spot share one name in the save, so
they count once and the Console says so.

**Adding a row for a new kind:** duplicate a row under `Level Findings`, add it to **Rows** with its
Kind, and give its label a key from Game Text. Do the same under `Tally` in
`Resources/Level Complete.prefab`, and give the row its own fade in `Level Complete Reveal`.

**A moved pickup is a new pickup**, here as in the save: it counts as missing again for a player who
had already taken it. The same goes for a Magic Door.

**The dotted line** joins only the level numbers, 1 to 9, in the order of the Worlds list. The
world names are plain labels the line never touches. It is made of copies of `Dot`, a switched-off child of `Tower Map`, placed when the
screen opens. Restyle `Dot` (sprite, size, colour) and every dot follows. Move a level on the map
and the line follows it. `Dot Spacing` sets the gap, and no dot lands on top of a
button, so a spacing that is large for the room between stops can leave very few dots. At 15 each
gap gets three. The line only shows in Play mode, because the copies do not exist before then.

**Travelling.** Picking a level lays copies of `Travel Dot` along the line, one at a time, from
level 1 down to that level, and then the level loads. Restyle `Travel Dot` the same way as
`Dot`, and set the pace with `Seconds Per Dot`. A level further down is a longer journey: `3-3` takes
about a second.

**Cheats.** Press **M** anywhere to turn cheats on: every level on this screen opens, whatever has
been completed, and **L** jumps here from any scene. It changes nothing in the save, so turning
cheats off locks the levels again. Both keys are **Toggle Key** and **Level Select Key** on
`Assets/Resources/Cheats.prefab`, and its `On Label` is the yellow "CHEATS ON" text: style it like
any other text (the game only writes the two keys into it and shows it while cheats are on).

**Music.** One song plays through the levels, carrying on from one level to the next. It is the
`Audio Source` on `Assets/Resources/Music Player.prefab`: drag another clip into **Audio Resource**,
set **Volume** (0.3; the Volume setting scales it again), and leave **Loop** on and **Play On Awake**
off. **Silent Scenes** on its `Music Player` lists the scenes where it stops (Main Menu, Cutscene);
leaving one starts the song from the top.

`2-1` and `3-1` started as empty levels: the wizard, the camera, the light, the HUD, the menus and
the tile grid, a strip of floor and one Level Exit. The other new levels are copies of that same
empty level, so every level can be finished from the start. To add one, duplicate a scene in the
Project window, add it to File > Build Settings, and add it to a world in the Worlds list.


## Saving

Every level starts the wizard where the scene places them, and dying shows a message offering the
last lantern touched in this run and every world start reached (see *Checkpoints* and *World
starts*), or starting the whole game again with nothing.

**Everything is written the moment it changes.** Picking up Knowledge or a heart, buying,
upgrading, moving a spell and finishing a level each save on the spot, so quitting halfway down and
coming back carries on with everything you had. The save is also **read back** —
`Progress.Load()` runs on `BeforeSceneLoad`, after `ResetOnPlay` clears the statics.
`Progress.ResetSave()` wipes it — on a death with no Checkpoint to go back to, and from Settings ▸ Reset Save — and lets saving
start again if the old file could not be read. Settings live in their own file and survive both.
Lanterns and world starts live in their own file too (`checkpoints.json`), and only Reset Save
(`Progress.EraseEverything`) erases them.
Potions live in `keepsakes.json` and survive a death, but not Settings ▸ Reset Save
(`Progress.EraseEverything`).

The save carries a `version`, now **2**. Version 1 kept a banked `wisps` count and a `spent` list;
`JsonUtility` ignores fields it does not know, so an old save still loads without errors — its
spells, loadout, hearts and finished levels come across, and the purse and taken pickups start
empty.

**Where it is written.** The save is pretty-printed JSON in `<project>/Saves/progress.json`
— beside `Assets`, so it is in the working copy where you can open it, read it and diff it. It used
to be PlayerPrefs, which on Windows is a handful of registry values nobody can track, and which hid a
stale save so well that a long-forgotten Glide once reappeared.
`Assets/Scripts/Core/SaveFile.cs` does the reading and writing: it writes to a scratch file and swaps
it in, so a crash mid-write cannot truncate the save; it sorts the ranks and the taken list so a diff
means something; and it answers **three** ways, not two — `Missing`, `Loaded` and `Unreadable`. That
third one is the whole point. A save that exists but will not open must never read back as "nothing
saved", or the next purchase writes a blank over it. `GuardedSaveFile` keeps that promise for each
file (`progress.json`, `checkpoints.json`, `keepsakes.json`, `settings.json`): once a file could not
be read at launch it refuses to write over it, and says so once. A build keeps the same promise
beside the executable, dropping to the OS save folder only when that is read-only.

## Tripping

A trip **launches you onward** — your speed, plus `launchForward`, never below `minimumLaunch`, and
`launchUp` of lift so you actually leave the floor. Landing back down, the skid bleeds at
`slideFriction` boxes per second squared. All of it on `PlayerLogic ▸ Ragdoll`, and all of it the
same every time: a wet floor sign, a Bouncy Hat and a bad staircase throw you identically, because none of
them supply their own knock — they just call `TryTrip()`.

The one exception is the **rake**, which calls `TryTrip(int)` to throw you *back the way you came*. That
overload also drops the momentum you arrived with, because `Begin` adds `launchForward` to your
current speed: keep it, and a wizard running in at 4 boxes a second and "thrown backwards" comes out
still going forwards. Do not add a second hazard that reverses you — one is a punchline, two is a
movement system that takes things back.

**The sprite tumbles; the collider does not.** A rotating box levers itself up on its corners — its
half-diagonal is longer than its half-height, 0.64 against 0.52 here, so the solver must lift it
0.11 boxes every time a corner swings down. That reads as bouncing along the floor, and no material
setting removes it because it is geometry, not bounciness. It also makes how far you slide depend
on which corner happens to be down. Spinning the art instead costs nothing and looks the same.

The wizard's `Rigidbody2D` rotation is frozen and nothing in the game ever unfreezes it.

**Bump stars.** `RagdollBumps` on the PLAYER spawns its `bumpEffect` wherever a tumbling wizard hits
something:

- **Floor and ceiling:** any collision faster than `minimumBumpSpeed`.
- **Walls:** the tumble turns round just *before* it touches a wall, so a wall hit would never count
  as a collision. `Ragdoll.BouncedOffAWall` reports those bounces instead.

`secondsBetweenBumps` stops a shower of stars. The effect is whatever prefab is plugged into the
PLAYER's `bumpEffect` slot by hand — a short burst of stars is what it is meant for. Any prefab
works in the slot, and each copy is cleared away after `secondsToKeepEachBump`.

## Slopes, steps, and why neither of them slows you down

Two separate pieces of `Movement` handle uneven ground, and they answer different questions.

**`TryRunAlongRamp` steers ALONG a slope instead of across it.** Driving sideways into a 45 degree
face cannot work here and the numbers say why: acceleration is 20 boxes a second squared, of which
only cos(45) — about 14 — pushes up the face, while gravity pulls about 21 straight back down it,
and there is no friction to make up the difference. The wizard loses that argument every time and
slides. So on a ramp both velocity components are written together and gravity is left out of the
sum entirely, which is also what makes letting go of the stick leave them stood on the slope
instead of sliding off it.

**The target speed is a HORIZONTAL one**, the same number the flat ground uses, so it is divided by
the tangent's x before being applied along the face — and so are the top speed and the
acceleration. Without that divide a 45 degree ramp quietly costs the wizard 30% of their pace the
moment they touch it and hands it back at the top, which does not read as *that was steep*; it
reads as the stairs being sticky. With it, a slope changes neither how fast they end up nor how
long it takes to get there. The divide is bounded by cos(`maxSlopeAngle`), so a wall-ish surface
sneaking past the walkable test cannot divide by nothing.

**`StepUpSmallLedges` carries them over a lip a box collider cannot climb.** The wizard is a box with
square corners, frozen rotation and no friction, so a lip is a flat vertical face meeting a flat
vertical face; the solver's only answer is to delete the sideways speed, and `Run` puts it straight
back on the next step. That is what "stuck on the scenery" feels like — the stick is forward, the
wizard is not moving, and nothing is actually broken.

It drives **`linearVelocityY`, not `position`**, and that is the whole of "the movement teleports".
Writing `Rigidbody2D.position` outright moves the body a quarter of a box in a single frame *and*
makes Unity throw away that frame's interpolation, so even a small step snapped. Driven by speed,
the same climb spreads over three or four physics steps and interpolates across every rendered
frame between them.

Two things follow from using speed, and both are handled:

- It goes **straight up**, never diagonally. The line to a destination out over the lip passes
  through the lip's own corner, so a partial move along it can end inside the geometry. The column
  directly overhead cannot, because the wizard is standing in it. Once their soles clear the lip,
  `Run` carries them forward on its own.
- The leftover speed is **taken back** the moment the lip runs out, or the assist would read as a
  small hop. `steppedLastStep` is what remembers, and the guard only takes back speed the assist
  could plausibly have produced, so a Bouncy Hat or a fling is left alone. It is the identical
  tidy-up `TryRunAlongRamp` does when a ramp ends.

`stepHeight` stays far below a whole box on purpose. This is for tile seams and the pixel-high
teeth along a ramp's edge, **not** for real steps — anything taller is what the staff is for.

## Ground, friction and getting stuck

**The feet probe stays inside the body.** `SenseGround` never lets the probe be wider than
90% (`GroundCheckWidthFactor`) of the wizard's collider, and centres it under the collider, whatever
`groundCheckSize` says. The saved probe had been sized for an older, wider collider, so it stuck
out past the body; a wizard dropping off the staff slid down the wall touching it, counted as
standing the whole way, and landed with a fall of nearly zero — no fall damage at all.

**Contact friction is 0**: the **Wizard Contact** physics material (`Assets/Settings`) sits in the
Material slot of PLAYER's Rigidbody2D.
Horizontal speed is written outright every physics step, so contact friction never helps the wizard
move — it only fights them, catching on corners and seams. The only thing that slows them is
`groundFriction`, which is a number you can see. That makes `Ragdoll.slideFriction` the only thing
that stops a tumble.

**Everything the wizard stands on must be on the Ground layer** (layer 6, `Layers.GroundMask`).
Physics does not care about that mask, so a wrong layer still holds the wizard up — but every query
comes back empty, and then `IsGrounded` is never true, which means permanent air control,
no ledge detection and no staff. Tilemaps start on Default, which is how you walk into it. The
wizard logs a warning naming the mask if it has not found ground after three seconds.

A tumble also ends on a timer (`Ragdoll.maximumDuration`) as well as on landing. A ragdoll that can
only recover once grounded is one bad drop — or one wrongly-layered floor — away from a wizard who
can never move again.

## The staff

**How every staff climbs is set in one place: the Staff spell asset** (`Assets/Spells/Staff`),
under **Climbing and Planting**:

- **Climbing**: Slide Speed, Swing Depth, Drop Hold Time, Mount Seconds
- **Raising**: Raise Height, Aim Speed
- **Planting**: Plant Seconds, Cooldown, Grip Height
- **Technical**: Lean Threshold

Change a number there and Staff Level 1, 2 and 3 all follow (`StaffHandling`, handed to every
staff by `StaffAbility.ModifyStats` through `PlayerLogic.UseStaffHandling`). Below it, **Staff
Flight** is how the staff floats while the button is held. What really differs between the levels
stays on each `Staff Level` object under PLAYER: its **Safe Drop Bonus**, its looks, its pole hitbox
(how far down it reaches) and its Climb Check (how far up).

**Better staves let you drop further.** Each staff's `Pole` has a **Safe Drop Bonus**: extra
boxes a drop off the bottom of that staff can fall before it hurts, on top of the wizard's usual
safe fall. Level 1 has 0; Levels 2 and 3 have 1, so they take the wizard one tile further down
unhurt. `DropFromStaff` hands it to `Movement.BeginFallFrom`, and the next real landing uses it up.

A child of the wizard with its own hitbox and sprite. **The pole's hitbox height is how far down
it takes you; the Climb Check box is how far up.** Each staff level has its own Climb Check (a
trigger BoxCollider2D under its Visual), and the climb only ever reads where that box is: the top
of the box, with the staff raised by **Raise Height**, is the highest lip that staff can catch.

Two staff numbers are fixed in code because every staff had the same value and nobody tunes them:
the pole stands 0.15 boxes past the lip (`Pole.LipClearance`) and it only finds footing on the
Ground layer (`Layers.GroundMask`).

**The wizard never jumps.** The staff is how they get up anything tall. What the staff does not have
to do is half steps: `Movement.stepHeight` is 0.55 and a painted tile is a whole box, so the
wizard walks up half-tile lips on their own and needs the staff for every full tile. Standing,
the staff refuses anything `stepHeight` or lower (`ClimbRefusal.LowEnoughToStepUp`), so a hook
brushing a slope or a half step never turns a walk into a climb.

It is a **held** button, and that is the only way to use it: hold, and the staff leaves the hand and
drifts a box ahead of the wizard, where it floats (see *Floating the staff*). Beside a wall it finds the ledge, plants itself and takes the wizard
on without any steering. Let go early and it comes back.

However it was planted, it ends with the wizard hanging on the same pole, driven by the same stick.

*Down*, planted from the top of a ledge: the pole is driven in just past the lip with its top flush to the
ledge, so the far end is where your feet will end up and you can read the drop off it. Slide down,
and keep pushing down at the bottom to let go.

*Up*, planted against a wall: `Movement.TryFitClimb` measures it, `Staff.Pole.TryPlantAsClimb`
stands the pole against it (swinging it there from the wizard's hand over **Plant Seconds**,
0.12 s, so it does not jump into place; the climb down swings the same way), and from there it is
the identical ride — push up to climb, push up at
the top to step over the lip. Releasing the button does **not** drop you off: a climb is a place you
are, not a button you are holding.

**The climbing pose is the three climb clips.** On the staff the Player Animator plays `Climb Up` or
`Climb Down` and then `Climb`; all three (`Animations/Climb*.anim`) hold one frame,
`Prot_Running_100_1`. Swap the sprite in those clips to change the pose. Facing does not change
while the wizard hangs, so the art's left/right flip keeps them looking at the pole.

### Floating the staff

Hold the button, standing on the ground, and the staff leaves the hand at once and drifts **Send
Forward** boxes (1) in front of the wizard, at hand height, then waits there. The wizard stands
still and **Move steers the staff**: the first push takes over from the drift. Let go with nothing
found and it flies back. The numbers are on the
**Staff** asset under **Floating**, the same for every rank; `StaffFlight` does the flying.

- **It never passes through walls.** It stops at solid ground and shut Magic Doors, stays within
  `leash` boxes of the wizard, and stays where they can see it: pushed behind a corner, it slides
  along the edge of what they can see. Ground it starts out touching only blocks its lower part, so a
  staff that starts against a low ceiling can still leave. The drift forward is ordinary flight,
  so walls stop it too.
- **It looks for a place all the time.** A ledge within `catchDistance` to either side, or, pushed
  down onto a Wooden Platform, the planks. One that stays in reach for `settleSeconds` is taken, so
  you can fly past a ledge you do not want. The staff swings in over `placeSeconds` and a puff plays.
- **Nobody climbs higher than before.** `Movement.TryFindLipAt` measures the climb from the ground
  under the staff (or, across a narrow gap, from as far back as they could still get on), against the same height the staff reaches when it is raised in the hand in the air
  (`Pole.HighestClimb`), and the wizard must fit on top. A higher ledge is taken only when the
  wizard is already up there and would climb down from it. Getting on measures it again from the
  wizard's real feet.
- **Then it waits.** A wizard within `mountReach` gets on at once. The down that steered the staff
  slides them to its end but does not let go there: that takes a new push.
  Otherwise the staff stands there on its own, and they walk over and push up to climb, or stand on top and push down to go down. One
  planted staff works both ways. A press calls it back, and so does walking `waitDistance` away, the
  ledge vanishing, dying, or upgrading the staff.
- **Falling onto it works too.** A wizard who falls past a waiting staff within `mountReach` grabs hold
  by themselves, with nothing pressed (`PlayerLogic.TryGrabInTheAir`), from any height as long as
  some of the staff is beside them. They hang beside the wall and can go both ways: up over the lip, or
  down to the end of the staff. Grabbing clears the fall so far. Pushing up grabs it on the way up as
  well. `Movement.IsInAFall` ignores drops of `stepHeight` or less, so walking past a planted staff
  over small steps never grabs it. A tumbling wizard cannot grab it.
- **The press that planted it is spent.** One press plants one staff; press again for the next.
- **It only floats while the wizard stands.** Holding the button in the air keeps the staff raised in
  the hand, and it plants itself on the first ledge they fall past that they are facing
  (`PlayerLogic.TryCatchLedge`, switched by **Catch Ledges In The Air** on PLAYER). Tripping, a fling,
  a vine, a stun, pausing or being blown off the ground brings a floating staff back; a waiting one
  stays put.
- **It grabs books.** A Knowledge pickup it touches, floating or raised, flies to the wizard
  (`PulledPickup`, see *Telekinesis*).

`Pole.IsPlanted` still means **the wizard is on it**. A staff standing on its own is `IsWaiting`, and
`IsAway` is floating or waiting. `IsStaffFree` is false for all of them.

Each staff has two child looks: `Floating Sparkles`, on only while it floats, and `Planted Puff`,
played when it has swung into place.

### Finding a ledge

Floating, or raised in the hand in the air, the staff looks the same way, to half of `catchDistance` and then to
all of it on each side (in the hand, only the side the wizard faces):

1. **Is there a top there?** `Movement.TryFindTopOfWall` looks down through the height of the Climb
   Check box. Where it starts inside rock it starts again a little lower, so a ledge under an overhang
   is still found.
2. **Where is its face?** A ray sideways from the staff, just under that top, finds the lip.
3. **Is it worth it?** Floating: `Movement.IsWorthPlantingAt`, the rise and the room on top. In the
   air: `Movement.CanCatchLip`, which also wants the wall within `mountReach` of the wizard.

**The Climb Check box does two jobs.** Its height is how far up and down the staff looks, and its top,
with the staff raised by **Raise Height** (0.6), is the highest ledge that staff can climb
(`Pole.HighestClimb`). Raised, every level's box runs from 0.7 above the feet (just over `stepHeight`)
to that level's top, 1.64, 2.14 or 2.64. If you move or resize one, keep its raised bottom between
`stepHeight` and 1 box above the feet, and its top where that level's climb should end.
The floating staff starts at hand height, 0.6 below that, so a ledge in the top 0.6 of the reach
needs a short push up before the staff finds it, and a low one is found straight away.

Tiles use `ColliderType.Sprite`, so their outlines follow the sprite's alpha. A tile whose art
starts a few pixels in leaves a gap the staff can miss; switching the load-bearing ones to
`ColliderType.Grid` is the fix.

### When it still says no

A held spell never expires a buffered press, so the console line `Spellbook` prints for an ordinary
refused press could never fire for this one — a button held down with nothing happening was exactly
the silence that line exists to break. `Spellbook.AdvanceCharge` now reports a hold that is coming
to nothing, once, after a third of a second, and `StaffAbility.WhyNot` says which check refused. On
the ground a hold always does something, since the staff lifts off, so for this spell it now only
speaks in the air.

**The staff rides whatever it is planted in.** A planted pole is a set of world positions — where
the pole stands, where the wizard hangs, where a climb lands — so on a `Moving Platform` the
platform used to slide away and leave the wizard hanging from nothing. Now `Pole.RideOn` looks at
the ground the pole went into, at the lip it hooked or the ledge it went over, and if that ground
belongs to a Rigidbody2D that is not Static it remembers it. `Pole.FollowCarrier` runs first thing
in every `Slide` and shifts all of those positions by however far that body moved since the last
step. It reads the body's position, so the wizard trails the platform by one physics step, about
a pixel at the prefab's speed. Climbing down off a platform's edge and climbing up onto one both
work this way, and topping out leaves the wizard standing on the platform, which carries them from
there as normal.

The staff no longer lays flat as a bridge. `StaffMode.Bridge` is kept only so the enum stays in
order, and the Staff keeps its old Bridge Collider switched off. `IsStaffFree` still says whether
the pole is busy. (The bridge code was removed on 2026-12-22; it is in git history if it is ever
wanted back.)

## Hazards

**The family tree.** Everything the wizard touches starts from `Item`:

```
Item                      finds the wizard in its trigger; shared Look helpers
├── Zone                  something you are INSIDE: Affects On Staff, Affects Ragdolled
│   ├── Hazard            catches you: speed gate, re-arm, damage, walking (a plain Hazard just hurts)
│   │   ├── TripHazard    trips you - wet floor sign, stairs, rakes
│   │   ├── BouncyHat   bounces you
│   │   ├── SteamVent     burns on a timer
│   │   └── WaxDrop       falls and burns
│   ├── WindZone2D        pushes you (WindTrap: on a timer)
│   └── SlipperyFloor     takes your grip
├── Pickup                collectables: Gives Knowledge or a Heart

└── LevelExit             the way out
```

**Lift beats a fall.** A hazard that throws the wizard upward never lets a fall eat the throw.
`PlayerLogic.Lift` (rakes, through `TripHazard.extraLift`) drops any downward speed before
adding the lift, and still works on a wizard who is already tumbling. `BouncyHat` with **Keeps
The Fall** on bounces the wizard at least as high as they fell from, so going from one bouncy hat
into another never loses height.

A hazard only gets its own script when it **does** something different. Hazards that only differ in
numbers share one script, and the prefab holds the numbers: the wet floor sign, the stairs and both
rakes are all `TripHazard`, and broken glass is a plain `Hazard`.

| | What it is | Notes |
| --- | --- | --- |
| `TripHazard` | Something you clip at a run | `minimumSpeed` 3 means a run trips and a walk does not. **Aim** sets the way you go down: the way you were running (wet floor, stairs), Left or Right (the rakes, which throw you back the way you came), or the way its art faces. **Extra Kick** and **Extra Lift** add a shove on top. |
| `SlipperyFloor` | Ground that does not hold you | Calls `Slicken` every step you are in it; nothing to leave, because not calling IS leaving. |
| `BouncyHat` | Fall into it, get thrown back up | Launches you on the way past. The `Bouncy Hat` prefab. |
| `WindZone2D` | A volume that pushes you | One `Vector2` covers left, right, up and down. `groundScale` decides how much you feel with both feet down. |
| `WindTrap` | A `WindZone2D` on a timer | Shuts, warns, then blows. `Blast` is a one-off `Shove`; the rest is the base class's steady `Push`. No damage: it is a `Zone`, not a `Hazard`. |

**Nothing on the Hazard layer blocks you.** `Hazard.Awake` always makes the collider a trigger,
so hazards are things you pass straight through that do something to you on the way, not
things you bump into. That is also why they belong on layer 8: the ground check ignores that layer,
so a *solid* hazard there would be something the wizard comes to rest on while the game still
believes they are falling — no step assist, and no way out of a tumble, since a ragdoll only recovers once
grounded. A solid hazard is no longer an option; the Pass Through tick box was removed because
every hazard had it on.

`Hazard` handles speed gating, re-arming and damage. `Zone` decides whether it can reach a wizard
who is on their staff or already tumbling. **A new hazard that only hurts needs no script at all:**
use a plain `Hazard`. One that does something new is one subclass with one `Affect` method.

**`Hazard.everyStep` is the difference between a thing and a place.** Off — the default — it fires
once, on the way in, which is right for anything you HIT: a Bouncy Hat, a rake, a sign. On, it is asked
every physics step you are inside it, which is right for a stretch of floor, where breaking into a
run half way along has to count for as much as arriving at a run. `rearmDelay` is what stops it
firing fifty times a second. `SlipperyFloor` and `WindZone2D` are `Zone`s, not hazards: they act
every step you are inside them and have no gate at all — a floor cannot be dodged by being slow.
That is also why they no longer show the Hazard settings, which did nothing on them.

### Stairs

The steps themselves are **tilemap**, not the hazard. The two stair tiles (`Tilemap-Tutorial-W1_31`
rising, `_32` falling) are drawn as 3-pixel steps, but their **hitbox is a clean 45 degree
triangle**, set as a custom Physics Shape in the Sprite Editor. Following the drawn steps gave the
collider ten tiny ledges per tile, which the step assist had to hop one by one; a straight face hands
the job to the ramp handling instead, so the wizard runs up at full speed. A stacked flight of them
meets corner to corner with no lip. The feet land in the notches of the drawn steps.

The `Stairs` prefab is a `TripHazard` trigger you lay over a staircase, saying *this stretch of floor
is a staircase*, and all it does is `TryTrip()` above `minimumSpeed`. Its shape covers one two-tile
hump (rise then fall) plus half a box above the treads, where the wizard's body is. Put its root at
the bottom of the hump, on the line between the two tiles. For a longer flight, edit the collider's
points to follow it.

Walk mode (`ignoresWalking`) is always safe on stairs. So is a staircase Telekinesis has put to
sleep: run it while the stars are still out.

That gives the whole rule in two numbers a designer can see: **run at them and you go down them the
way you were already travelling; walk, or jog, and you go up and down without noticing.** The
tumble is `Ragdoll`'s, shared with every other trip in the game, so all of them tune together.

### Seeing the wind

A rock and a Bouncy Hat are objects — you can see them coming. Wind is a volume, so it is the one
hazard a player can only learn by being caught out unless the level shows it: put your own wind art
(an animated sprite, particles) inside the zone. The script draws nothing in the game.

In the editor, `WindZone2D` draws **arrows** as scene-view gizmos *without selecting the zone
first*. To hide them, untick `WindZone2D` (or `WindTrap`, `SlipperyFloor`) in the Scene view's
Gizmos menu. Arrow length reads the strength against the same scale as everything
else: a run is 6 boxes a second, so a gale you cannot walk out of draws longer than the wizard is
tall.

**`push` turns with the object.** Rotate a Wind or a Wind Trap and its wind - and a trap's
`kick` - turn with it, which the arrows show. `groundScale` only softens the *sideways* push while
the wizard is standing; up and down is always felt in full, so an updraft lifts a wizard who is
standing in it.

**The streaks are the `WindFX` gusts.** The Wind prefab's `Streaks` particle system plays the 7
`WindFX` frames once over each gust's life (Texture Sheet Animation, Sprites mode). `WindZone2D`
aims every gust along Push, so the art must point **right**. `WindFX` is drawn moving left, so the
Streaks renderer has **Flip X = 1**. If you redraw it facing right, set Flip X back to 0.
**List the frames in the order they were drawn**, `WindFX_0` first and `WindFX_6` last: listed
backwards, every gust curls against the wind, whichever way it blows. The Wind Trap's single
`Wind Streak` sprite already points right (faded tail on the left), so its Flip X stays 0.

- **Streak Travel** (on the Wind) is how far a gust flies, in boxes. Its life is that distance at
  the wind's speed, so it also sets how fast the frames play. The prefab's 2 boxes in a wind of 4
  is half a second, about 14 frames a second. Raise it to slow the curl down.
- Swap the art by changing the sprites in the Texture Sheet Animation list. Size, colour and fade
  live on the particle system too.

**Walls shelter the wizard from the wind.** With **Blocked By Walls** on, the wind looks back from
the wizard to the edge of its box the wind comes from (the upwind edge). Solid ground in between
shelters them only when there is open air behind it, still inside the box: a platform the wind has
to blow round. Ground that stays solid all the way to the edge is the wall the box was drawn into,
and does not shelter. Ground within **Source Depth** boxes of that edge never counts, so a wind can
come out of a wall.

- **A wind with streaks but no push** means a platform between the wizard and the upwind edge
  shelters them. Move or shrink the box, or raise Source Depth past that platform.
- **Flipping Push moves the upwind edge to the other side of the box.** Check the new side when you
  do.
- **Source Depths set in the levels:** `1-1` Wind 2.5, `1-3` Wind (3) 10, `2-2` Wind (5) 2, `2-3`
  Wind (5) 3 and Wind (6) 2.

**Hazards push you onward, never back.** Rocks, Bouncy Hat and tumbles all send you the way you were
already travelling — `Movement.TravelDirection`, which is the direction you *arrived* in, not the
direction you happen to be facing and not away from the hazard's own centre. Being thrown back the
way you came is the least predictable thing a hazard can do: you lose the ground you covered and
land somewhere you were not looking. Tripping keeps your speed too (`Ragdoll.momentumKept`), so a
trip is a loss of footing rather than a wall.

Two things follow from that, and they matter when you place hazards: a hazard read live from
`HorizontalSpeed` would measure *after* the impact — which against a solid rock is nearly zero, so
every speed gate would refuse to fire. Both direction and speed come from the value recorded at the
end of the previous physics step instead.

Two things worth knowing:

- Hazards go on **layer 8 (Hazard)** and at the **scene root**. Several platforms in the test level
  carry non-uniform scales that would squash anything parented under them.
- `Item` only answers to the wizard's **Hurtbox**: a trigger child of PLAYER called `Hurtbox`,
  shaped to the art and separate from the collider the wizard walks with, so a hazard that touches
  the hat or the robe counts. Everything else on the wizard's rigidbody — the walking collider, the
  staff's trigger — is ignored, so no hazard fires twice. If the child is missing,
  `PlayerCharacter` warns and falls back to the walking collider.

## Health and the hat

**Health is shown on the HUD, not on the wizard.** The top-left `Hearts` row holds the hat
(`UI Health.png`) and then one blip (`Health Icon.png`) per heart the wizard can have:

```
HUD
└── Hearts      Horizontal Layout Group, top left
    ├── Hat     the hat, 32 px art drawn at 4x
    ├── Blip    TEMPLATE, switched off - copied once per Starting Health heart
    └── Golden Blip    TEMPLATE, switched off - copied once per heart gained on top
```

`PlayerHud.ShowHealth` builds as many blips as the wizard's maximum health, and rebuilds them when
a Heart Upgrade raises it. Blips for hearts still held show the sprite as drawn, and blips for hearts
already lost take the HUD's **Lost Tint**. Restyle the `Blip` template and every blip follows.

**Hearts gained are golden.** The first Starting Health blips are the ordinary red ones; every heart
on top of those, from a Heart Upgrade or from the potions, is a `Golden Blip`
(`Health Icon Golden.png`), so the player sees how far they have grown. Damage empties the golden
ones first, from the right. The count is `Health.Golden`, the bonus hearts of this run plus the
permanent ones.

The wizard starts every run with **Starting Health** (4), set on PLAYER. Heart Upgrades add to it,
up to **Max Bonus Hearts** under Logic > Health. The wizard's own sprite never changes with health:
the old Health Look system, one look per health level, is gone.

`PlayerLogic.reportHits` (on by default, editor only) prints every hit to the console - *"Broken
Glass took 1 heart(s) from the wizard - 2 left."* `PlayerLogic.Hurt` takes that cause as its second
argument: a hazard passes its own name, a fall passes how far it was.

**Two hurt animations.** A hit on the ground plays `Take Damage` (`TakeDamage.anim`, frame 1 of
`Damage and Death.png`) once, and the wizard carries on. **A fall that costs hearts knocks the
wizard flat** instead: for `fallStunSeconds` (1, under Fall Damage on PLAYER) they cannot move or
cast, a landing mid-tumble ends the tumble, and `Player.controller` holds the `Fall Damage` state
(`FallDamage.anim`, frame 0, the splat) for exactly that long, through its **Stunned** parameter.
Change the pose by redrawing frame 0 or editing that clip; change how long it lasts on PLAYER. The
`Hat Change` state is left over from the old system and nothing triggers it any more, so it can be
deleted.

**Walking Look** (on PLAYER's `PlayerAnimator`) is a child shown while walk mode is on and hidden
while running, so the player always knows which one they are in. It is the warning triangle from
the wet floor sign (`Art/Sprites/Icons/UI/Walk Warning.png`), floating above the hat. Change the
sprite on it for another sign, keeping it on the PLAYER root so it neither flips nor tumbles with
the wizard.

## Animations

`Player.controller` is set up by hand: its states, transitions and clips are yours, and no script
ever writes to a clip - the frames, timing and looping in a clip are exactly what you put there. To
fill a clip: select a Health Look in the PLAYER prefab, open Window > Animation > Animation, pick
the clip from the drop-down, and drag the sliced frames of a sprite sheet onto the timeline. Set
Samples (the frame rate) in the same window.

### Hazards

A hazard with frames has **one Look child per state**, and its script only switches them on and
off. A Look that animates has its own Animator with a one-state controller, and a clip that plays
**once** and holds its last frame. Switching the Look on starts the clip over, so the animation
always begins when the state does, and a clip that runs a little short just waits on its last
frame. The clips and controllers live in `Assets/Animations/Hazards`.

| Prefab | Looks, in the order they show | Frames | Clip |
| --- | --- | --- | --- |
| `Pressure Plate` | Idle → Pressed → Launched → Idle | `PressurePlate_0` → `_1`, `_2` → `_3` | `Pressure Plate Pressed`: 1 s, as long as Seconds To Launch |
| `Steam Vent` | Quiet → Warning → Steam → Quiet | `Gas trap` frame 5 (shut) → 4, 3, 2 → frame 1 (open), counting from the left | `Steam Vent Warning`: 0.6 s, as long as Warning Seconds |
| `Wind Trap` | Shut → Warning → Blowing → Shut | `SteamValve_0` → `_1`, `_2` → `_3` | `Wind Trap Warning`: 0.6 s, as long as Shutter Travel |

The steam vent burns only while the Steam Look shows, which is the vent fully open.

**Every piece of hazard art is at its own size.** Transform scale 1, Draw Mode Simple, so a sprite
is exactly as many boxes as it has pixels divided by 32. A 32×16 frame is 1 × 0.5 boxes. Never
size art with the Transform or with a Sliced Size. Each prefab's root sits **on the floor**, at the
bottom middle of the art: the Looks are lifted by half the frame height (0.25 for a 16 px frame,
0.5 for a 32 px one), and the trigger collider is the frame's rectangle. The one exception is
the Wind Trap's collider, which is where the wind reaches: one box tall (the frame's height) and
three boxes long, starting at the mouth. The mouth faces left, so `push` and `kick` both point
left.

To change a timing, change the number on the script and the clip's length together. To add a
frame, open the Look's clip in the Animation window and drag the frame onto the timeline.

## HUD

**The HUD is a prefab, `Assets/Prefabs/UI/HUD.prefab`, and every level holds one instance of it.**
Open the prefab to change the spell bar, the health row or the potion count, and all nine levels
follow. A new level only needs the prefab dragged in. It is an ordinary screen-space `Canvas` you
can open up and restyle:

```
HUD              Canvas (Overlay, order 10) + CanvasScaler + PlayerHud
├── Spell Bar    bottom-left, HorizontalLayoutGroup + ContentSizeFitter
│   ├── Left End     switched off: the old wooden shelf's end
│   ├── Spell Slot   TEMPLATE, inactive - Image (Skill Tab_0, one 16 px box at 4x) + HudSlot
│   │   ├── Icon         the spell's own icon, 64 x 64 (a 32 px icon at 2x), filling the box
│   │   ├── Charge       Image, Filled/Radial360 - the running and cooling wipe
│   │   ├── Ring         switched off: the old ring art
│   │   ├── Button       ButtonPrompt, under the box; its text is only the fallback
│   │   │   └── Icon         the button's picture
│   │   └── Charges      one blip per cast left this level, above the box
│   │       └── Charge Blip  TEMPLATE: the empty blip, with its Full child on top
│   └── Right End    switched off: the old wooden shelf's other end
├── Potions      top-right, HorizontalLayoutGroup + ContentSizeFitter + PotionCounter
│   ├── Potion Found, All Potions Found    the flares, switched off; each plays its clip once
│   ├── Word         shown while Icon has no sprite
│   ├── Icon         EMPTY: drop your potion sprite here, 64 x 64
│   └── Found Digit, Slash, Total Digit
└── Quick Reset  bottom-right, QuickReset
    └── Sign         the button's picture and the words
        └── Hold Bar     shown while the button is held, with its Fill on top
```

**Charges are blips.** A spell with `Uses Per Level` (Falling Star) shows one `Charge
Blip` per cast it can make this level; `Full` hides on each blip as the casts are spent. Spells with
no limit show none. With **cheats on** (`M`) every spell keeps all its charges: `Slot.UsesLeft`
answers the maximum and casting spends nothing.

Slots are **copies of the template**, made at runtime, one per spell. Restyle the template —
sprite, size, colour, add a border — and every slot follows. `PlayerHud` only ever fills them in;
it never builds layout. The icon each slot shows is the spell's own `icon`.

**The HUD does not count Knowledge.** The books found in a level are shown at its end, on the
Knowledge row of the Level Complete screen (found / total). The purse is shown on the Skill Screen
(`skill.purse`). `PlayerHud` still has **Knowledge Counter** and **Knowledge Digits**: to show the
purse during play again, place a row with the book icon and a `Digit` template (children `0` to
`9`, the Timer Digits sprites) and drag them in. The digits are a `DigitRow` (in `Ui.cs`, next to
`BlipRow`). In code the purse is still `Progress.Scrap`.

The **Potions** counter shows how many are found out of how many there are. It has no picture yet, so
it shows the word (`hud.potions`) instead; give `Icon` a Source Image and the picture takes its place.
Finding a potion switches on `Potion Found`, a burst of stars, and the last one switches on
`All Potions Found`, a bigger one. Both are ordinary animations in `Assets/Animations/HUD`, running on
unscaled time so a menu does not freeze them: redraw or retime them there.

**There is no boot on the HUD.** Walk mode shows only as the warning triangle over the hat
(*Walking Look* on PLAYER). `PlayerHud` still has **Pace Sign**, **Running Look** and **Walking
Look**: to bring a sign back, place an object with two picture children (Boot Running.png and Boot
Walking.png are still in `Art/Sprites/Icons/UI`) and drag them in.

**Hold R to start the level over** (the right stick pressed in, on a controller). `Quick Reset` fills
its bar while the button is held and calls `Game.RestartLevel` after **Hold Seconds** (0.8); letting go
empties it. It is the same as Restart in the Pause Menu, so whatever was already picked up stays picked
up. It only listens while the wizard is alive and no menu is open, and only to a press made then: a
button still held from a menu, or from the reset before, does nothing until it is let go.

Set `CanvasScaler.referencePixelsPerUnit` to **32**, not the default 100, or every icon comes out
at a third of its size.

It finds the wizard through the singleton and re-checks every frame, because every scene load
destroys them and builds a new one — anything that had subscribed would be holding a destroyed
object.

The button under each spell follows **whichever device is actually in use**: the E key on a
keyboard, the left face button on a pad. `Core.Controls` watches only the actions this game asked
for, which is what stops a mouse twitch flipping the HUD back to keyboard pictures mid gamepad
play.

### Button prompts are pictures

Everywhere the game names a button - under each spell, on the skill screen's slots and cards, both
columns of the controls sheet - it shows a **picture**, through a `ButtonPrompt`. The pictures are
all in one table, `Assets/Resources/Button Icons.asset`: one row per key or pad button, the
control on the left (`<Keyboard>/q`, `<Gamepad>/leftShoulder`), the sprite on the right. **Swap a
sprite there and every prompt in the game follows.** The starter pictures are in
`Assets/Art/Sprites/Icons/Buttons`. The four face buttons are single round buttons with their Xbox
letter (`Pad South` A, `Pad East` B, `Pad West` X, `Pad North` Y); the first ones were all the same
four-button diamond with one button tinted, which could not be told apart at game size.

- A combined binding is named `composite:` and its name: the WASD keys are `composite:WASD`.
- The menu buttons are bound as "whatever the device calls Submit", so their rows name the device
  first: `Keyboard&Mouse */{Submit}`, `Gamepad */{Cancel}`.
- A button with no row shows its name as text instead (the prompt's `Fallback` label), so a new
  binding never shows a blank. Add a row to give it a picture.

**To teach a button in a level, drag in `Assets/Prefabs/Level/Level Hint.prefab`.** It reads as part of
the tower's art: the button's picture and one line of words beside it, with a second line under
them.

```
[Shift] Walk (toggle)
Walk over hazards without tripping.
```

- **Pixels match the tiles.** It is a World Space canvas at scale 1/32, with a `Canvas Scaler` at
  Reference Pixels Per Unit **32**. So one pixel of a button picture or of BoldPixels at size 16 is
  one pixel of the level. Don't scale it to make it bigger; that breaks the match.
- **It sizes itself.** Layout groups and a `Content Size Fitter` give every picture its own size
  (Shift is 23×16, LT 15×15) and fit the box round the words. Swap the picture or the language and
  it re-centres.
- **The picture follows the device.** `Button` has a `ButtonPrompt` with **Device** on Current. It
  shows the key on a keyboard and the pad button on a controller, and swaps the moment the player
  touches the other one. The Shift picture in the editor is only a preview.
- **What it teaches:**
  - **Action** on `Button` picks the button.
  - **Key** on the `Localized Text` of `Label` and `Tip` picks the words, from Game Text.
  - Defaults: `Player/Walk`, `controls.walk` and `hint.walk.safe`.
- **Where it draws:** Order in Layer -9, just in front of the Background tilemap (-10) and behind
  everything else. The cream text is the menus' cream.
- **Fade:** the `Canvas Group`'s **Alpha** (0.9) fades the whole hint.

`1-1` has one, with the `Tip` line deleted so it is just a button and a word: **Walk Hint**, above
the first rake, where the wizard lands (1.45, -9.5): Shift, `hint.toggle` "(toggle)". (The Staff
Climb Hint was removed; `hint.staff.hold` is still in Game Text, unused.)

`Button Prompt.prefab` is the bare picture: it stretches its icon to fill a fixed box, so it isn't
pixel-matched. Use Level Hint in levels.

To put a prompt on a menu, add a `ButtonPrompt` to a UI object, give it an `Image` for `Icon`, and
type the action in `Action`. `Device` picks the keyboard, the controller, or whichever is in use.

The face buttons are drawn as the four-dot diamond with one dot lit, so the same picture is right on
an Xbox, PlayStation or Switch pad. The shoulders and triggers say LB, RB, LT and RT.

No `GraphicRaycaster`, on purpose: the HUD must never swallow a pause-menu click or steal
controller focus from the menus. The `Charge` image must stay set to **Filled** — an `Image` with
no sprite, or one set to Simple, draws a plain quad and silently ignores `fillAmount`, so every
cooldown would sit frozen at full with nothing in the console.

## Input

| Action | Keyboard | Gamepad | Read by |
| --- | --- | --- | --- |
| `Player/Move` | WASD / arrows | left stick or D-pad | `PlayerCharacter.Controls` |
| `Player/Jump` | Space | south | `PlayerCharacter.Controls` — only to let go of a vine; the wizard never jumps |
| `Player/Walk` | Left Shift | left trigger | `PlayerCharacter.Controls` |
| `Player/Spell1` | Q | left shoulder | slot 1 — the Staff, always |
| `Player/Spell2` | E | west | slot 2 |
| `Player/Spell3` | F | right shoulder | slot 3 |
| `Player/Spell4` | C | north | slot 4 |
| `Player/Reset` | R, held | right stick pressed, held | `QuickReset` |
| `UI/Pause` | Esc | start | `Core.Controls` |
| `UI/Skip` | Space, Enter, click | south, start | `Core.Controls` |

Steering and climbing the staff and swinging on a vine all read `Move`, so they need no action of
their own.

The four spell actions are bound to the four slots **by index**, once, in `Spellbook.Attach` — the
action never changes, only what is sitting in front of it. That is why adding a spell needs no
input work at all, and why the HUD's per-slot glyph cache is safe: a slot's button is fixed for the
life of the scene even as its contents change.

### Menus on a controller

Each button in the Pause Menu, the Settings Panel, the Main Menu's title page and the three screen
prefabs has a `Highlight` child: a frame that is part of the prefab,
so it is moved, resized or redrawn there like any other UI element. A `SelectedLook` on the
button switches it on while that button is selected and a controller is in use (tick **Show With
Keyboard** to show it always).

**Nothing is selected until a key is pressed.** A menu that opens asks for its first button with
`Core.Controls.Focus(button)`, which only remembers it while the player is using the mouse. The
first arrow, stick or confirm press (`UI/Navigate`, `UI/Submit`) turns `Controls.IsUsingKeys` on
and selects that remembered button one frame later, so the same press does not also move or click.
If nothing was remembered, it picks the top button of the front-most menu. Moving or clicking the
mouse turns it off again and clears the selection, remembering where it was. Open a menu through
`Controls.Focus`, never `EventSystem.SetSelectedGameObject`, or the pre-highlight comes back.

Every menu uses **Automatic** navigation, which skips dim (not interactable) buttons, and
`Controls` moves the cursor off a button that goes dim. The one exception is a button with
**Explicit** navigation: it keeps the cursor even while dim. Only the Skill Screen's learn buttons
use it (see the Skill Screen above).

The stand-in frame art is `Art/Placeholders/Menu Highlight.png`. Keep the Image **Sliced** so its
corners stay crisp, with **Pixels Per Unit Multiplier 0.78125**, the same as the buttons, so one
pixel of the frame is four screen pixels like one pixel of a button. At 0.25 each pixel became 12.5
and the frame swallowed the button. To give another menu's button the same frame,
copy a `Highlight` child into it, add `SelectedLook` to the button, and drag the child into
**Look**.

## The camera

Every level's Main Camera has Unity's **Pixel Perfect Camera** beside `FollowCamera`. It only ever
zooms by a whole number, so every art pixel covers the same square of screen pixels: 3×3 at
1920×1080, 2×2 at 1280×720 and 1366×768. Before it, 1080p drew each one 3.375 pixels wide, so some
came out 3 wide and some 4.

- **It owns the camera's Size.** Changing Size on the Camera does nothing. Change **Reference
  Resolution** instead: the least art the screen may show, in art pixels. The zoom is the biggest
  whole number that still fits it. Assets Pixels Per Unit stays 32.
- **Every level uses 640×360**, which is 20 × 11.25 boxes on a 16:9 screen. Screens that are not a
  whole number of times that size see a little more, never less: 12 boxes tall at 1366×768, 14 at
  1600×900.
- **`2-2` uses 800×450**, to show more of the tower at once. It is about 17 boxes tall at 1080p,
  15 at 1440p, and 22 to 24 at 720p and 768p, where one art pixel is one screen pixel.
- **Leave Grid Snapping on None** and Crop Frame on None. The other snapping choices move the
  picture a whole art pixel at a time, which makes the scrolling jerky.
- **Place art on whole art pixels at scale 1.** A sprite that is rotated, stretched or imported at
  another Pixels Per Unit still has the wrong size of pixel, whatever the camera does.
- If the Game view says it is rendering at an odd-numbered resolution, pick a fixed one such as
  1920×1080 instead of Free Aspect. The message never shows in a release build.

**`FollowCamera`** eases after the wizard and then stands a whole number of screen pixels away from
them. The wizard and the camera are each drawn on the nearest screen pixel, and without that step
they would round differently and the wizard would tremble while walking.

**`IntroZoom`**, only on `2-2`, starts the level on **Start View** (640×360, the usual close-up) and
eases out to the Pixel Perfect Camera's own Reference Resolution. It keeps that component switched
off while it moves, because the sizes in between are not whole zooms, and switches it back on when
it arrives. Both ends are worked out for the screen being used, so it never jumps at the end.

## Light and time of day

**The light is Unity's own 2D lighting** (the Universal Render Pipeline's 2D Renderer, already in
the project: no plugin to install). Everything is a **Light 2D** component on an object in a prefab,
so it is all tuned in the Inspector: Color, Intensity, and for a point light its Inner and Outer
Radius. There are no light scripts.

**Every sprite, tilemap and particle in the levels is lit**: they all use `Sprite-Lit-Default`.
Nothing is unlit on purpose. The HUD and every menu are UI canvases, which lights never touch, so
they always look the same. To make one thing ignore the light (a glow of its own, say), give its
renderer the material `Sprite-Unlit-Default`.

**`Prefabs/Level/Day Light` is the level's light, and there is one in every level.** It has three
children. **The time of day is removed for now**: only `Midday` is on. `Early Day` and `Late Day`
stay in the prefab, switched off, for when it comes back:

| Child | Global Light 2D | Also holds |
| --- | --- | --- |
| `Early Day` | warm white, intensity 0.97 | `Sky Tint`, a soft yellow sheet over the sky |
| `Midday` | white, intensity 1 | nothing: the level as it was drawn |
| `Late Day` | orange, intensity 0.92 | `Sky Tint`, a stronger orange sheet over the sky |

- **To change the light of every level**, open the prefab, select `Midday` and change its Light 2D.
- **To look at another time of day**, switch `Midday` off and the other child on. `Sky Tint` is
  the plain `Square` sprite, stretched, behind everything but the sky (Order in Layer -950).
- **To bring the random time of day back**, restore `DayLight.cs` from git (it was removed on
  2026-12-22, with `Progress.TimeOfDay`), add it to the prefab's root and drag the three children in.
- A level with no Day Light has no light at all and draws black. Drop the prefab in at the root.

**Point lights** are children called `Glow` or `Glow Light`. Move, recolour or delete each one:

| On | What it lights |
| --- | --- |
| `PLAYER` > `Glow Light` | a soft warm circle around the wizard |
| `Furniture/Lantern` > `Glow` | the lantern |
| `World 2/Wax Candle` > `Glow` | the candle flame |
| `World Checkpoint` > `Lit Look` > `Glow` | the world-start ball once its world is saved |
| `Checkpoint` > `Lit Look` > `Glow` | the lantern once it is lit |
| `Spell Pickup` > `Glow` | the spell waiting to be picked up |

A point light **adds** to the day's light, so in the middle of the day it only shows as a gentle
glow. For lights that matter more, lower the Intensity of the day's Global Light 2D: the darker the
level, the more each glow shows. To add one anywhere, **GameObject > Light > 2D > Spot Light 2D**
(or copy a `Glow`) and make sure its **Target Sorting Layers** is *Everything*.

The Main Menu and the Cutscene keep the Global Light 2D they already had, in their own scenes.

## Setting a scene up by hand

There are no editor tools: every prefab and scene, including the tilemap collision, is set up by
hand:

**Tilemap ground**, on the Tilemap that actually has tiles painted on it, never the Grid:

| | |
| --- | --- |
| `TilemapCollider2D` | the shape of the painted tiles |
| `Rigidbody2D`, **Static** | a composite needs a body, and a Dynamic one makes the level fall on Play |
| `CompositeCollider2D` | welds the per-tile boxes into one outline, so you cannot catch on a seam |
| `compositeOperation` = **Merge** on the tilemap collider | without it the composite stays empty |
| layer **Ground** | or the wizard never registers as standing on it |

A `Grid` is a coordinate system. A collider or a rigidbody on one is always a mistake.

**Hazards.** A trigger collider plus one of the hazard scripts above, on layer **Hazard**, at the
scene root — several platforms carry non-uniform scales that would squash a child.
`Hazard.Awake` always sets the collider to a trigger, so an existing one is fixed on Play.

**HUD.** A `Canvas` (Screen Space Overlay, order 10) with a `CanvasScaler` at
`referencePixelsPerUnit` **32** and **no `GraphicRaycaster`**, laid out as the diagram above. The
template starts inactive; `PlayerHud` copies it.

**Background.** Every level's `Grid` has a second tilemap called `Background`, for tiles that are only
scenery: no collider, sorting layer `Default`, Order in Layer **-10**. Pick it under Active Tilemap in
the Tile Palette before painting. The lowest order on any prefab is -3, so everything draws in front
of it. A plain sprite behind it goes lower still, like the sky below. The old `BG` sprite in `1-1`
(order -11) is switched off, not deleted.

Keep background art on `Default`. All three sorting layers are lit by `Day Light`, but `BG` and
`Background` sit after `Default`, so anything on them draws in front of the whole game.

**Sky.** World 1's levels share one prefab, `Prefabs/Level/World 1 Sky`. It sits at the top of
each level (y 0), centred on it sideways: x 39 in `1-1`, 2 in `1-2`, 3 in `1-3`. Edit it in Prefab
Mode and all three levels follow. Move something in one scene only and it becomes an override for
that level.

- **`Sky`** is `BG-export` at its own size, 200×150 boxes, centred 40 boxes down, so it covers a
  whole level. Its Order in Layer is -1000.
- **Three cloud layers.** Each is an empty object with a `CloudDrift` on it and the clouds as its
  children:
  - `Far Clouds` holds the small, paler clouds, from order -900, all the way down.
  - `Mid Clouds` holds every other big cloud, slightly pale, from about -800.
  - `Near Clouds` holds the rest of the big ones, from -700.

  Inside a layer, the lower a cloud is, the higher its order, so each cloud overlaps the one above it.
- **Thicker further down.** Few big clouds near the top, more lower down, and only small ones at
  the very bottom (no cloud bank).
- **`CloudDrift`** slides every child sideways at **Speed** boxes a second, and wraps it round
  inside **Loop Width**, centred on the layer. Far clouds are slower (0.3) than mid (0.55) and
  near ones (0.8). The clouds only move in Play mode, so the editor shows them where you put them.
- **Parallax** (X, Y) on `CloudDrift` is how much the layer travels with the camera: 0 stays put
  like the level, 1 is glued to the camera. Sky (1, 0.25), Far (0.5, 0.5), Mid (0.35, 0.35), Near
  (0.2, 0.2). The layer sits exactly where you placed it when the camera is centred on it. A camera
  that falls 80 boxes passes only 80 × (1 − Y) boxes of a layer, which is why each layer's clouds
  are laid out squashed by that much. It moves in whole pixels after the camera, so it never
  jitters. With Speed 0 it works on a single picture too, like the Sky.
  - Keep Loop Width wider than anything the camera sees, or clouds pop across. 150 covers `1-1`,
    the widest level.
  - Select a layer to see its loop edges as two yellow lines.
- **Adding a cloud:** drag a `Clouds_` sprite in as a child of a layer, and give it an Order in
  Layer inside that layer's range.
  - Don't use `Clouds_2`: its slice box also takes in bits of the clouds above and beside it,
    which show as thin slivers in the sky.
  - The big clouds are `Clouds_0`, `Clouds_4` and `Clouds_5`. The small ones are `Clouds_1` and
    `Clouds_3`.

**Roofs.** The red roofs in `Tilemaps/Sheets/World1.png` are cut as whole roofs, not 32×32 pieces:
`Roof Round` and `Roof Pointy` are three tiles wide, `Roof Small` two. Each is one tile in the
`Mundo 1 final` palette, with its pivot in its left-hand tile. A roof lives in that left cell and
its art spills over the cells to its right. Pick it, paint it and erase it by that left cell.

- **Joining roofs.** Every roof ends in the same 32 px slope, so two roofs join by sharing a cell.
  Start the next roof on the last cell of the one before, and the two slopes cross into a valley.
  This works because each roof sits in a different cell, and a tilemap cell can hold only one tile.
- **Roof Brush** does the joining for you. Pick **Roof Brush** in the Tile Palette's brush list,
  take the **Box Fill** tool, and drag across the row the roof should cover. It lays a joined roof
  exactly that wide, replacing whatever was in the box, and previews it while you drag.
  - **Which roofs it uses** is set on `Tilemaps/Brushes/Roof Brush.asset`, or in the palette's brush panel.
    `Roof Pattern` is laid left to right, repeating; `Filler Roof` goes in the middle when the
    pattern cannot fill the width exactly. Each roof's width comes from its own sprite.
  - **Any width from two cells up** comes out exact with Round, Pointy and Small. A box one cell
    wide fits no roof, so it changes nothing.
  - **Clicks** with the Paint tool stamp the roof you picked, like the Default brush.
  - **The code** is `RoofBrush`, with `RoofBrushEditor` for the preview, in `Scripts/Editor`.
- **Solid or scenery.** Paint them on `Tilemap` to stand on them (the collider follows the drawn
  slope), or on `Background` for scenery.
- **Which roof is in front** where two overlap is the Tilemap Renderer's **Sort Order**. Change it,
  for example from Bottom Left to Bottom Right, to swap them.

**Tile sheets and the palette grid.** The `Mundo 1 final` palette's **Cell Sizing** (on its
Palette Settings) is **Manual**, at 1×1 cells, which is 32×32 px. On Automatic, Unity re-measures
the cells from the palette's smallest sprite every time it opens, so one 32×16 piece squashes the
whole palette.

- Keep every tile sheet a multiple of 32 px wide and tall, padding it with empty space if needed,
  and slice it with **Grid By Cell Size** 32×32.
- `World1Extra2.png` (96×64) is laid out that way. Its tall roof is four 32×32 pieces that you
  paint like any other tiles, so the Roof Brush doesn't use it.

## Importing sprites

Any picture in `Assets/Art/Sprites` (or a folder inside it) is imported as pixel art by
`PixelArtImporter`: Sprite, 32 Pixels Per Unit, Full Rect, Extrude Edges 1, Center pivot, Generate
Physics Shape on, Clamp, Point (no filter), Max Size 2048, Mitchell, Automatic, no compression.

- These are set on every import, so changing one of them in the Inspector puts it straight back.
  To change the rule, change the constants or the lines in `PixelArtImporter`.
- **Sprite Mode is the exception.** A new picture starts as Single, and after that the importer
  never touches it. Switch it to Multiple and slice it, and it stays that way.
- To bring old sprites in line, right-click `Assets/Art/Sprites` and pick **Reimport**.

## Worth knowing

- The wizard's ground, wall and rope checks all use `Layers.GroundMask` (Ground only), so they
  never stand on themselves. Layers: 6 Ground, 7 Player, 8 Hazard.
- The project queries triggers by default, so every ground query passes
  `ContactFilter2D { useTriggers = false }`. Without it any trigger on the Ground layer becomes
  walkable floor.
- Never write `body.gravityScale` from a spell — `ApplyFallGravity` reassigns it 50 times a second.
  Use `Modifiers.FallSpeedMultiplier`, which is already threaded through both the gravity and the
  terminal-speed clamp.
- Buttons are wired in `Awake` in code, not through the inspector's OnClick list. Add both and they
  fire twice.
- The **Exit** button is always shown. Console certification usually forbids quitting to the OS from
  a menu, so hide it in `MainMenuController.WireButtons` for a console build.
