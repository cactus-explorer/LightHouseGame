# Lighthouse Game: MVP scripts setup

## The scenes are already set up

On this branch, `SampleScene` already has every component (on the GameManager object, plus CameraRig on the Main Camera and a BellTower object). `MainMenu.unity` exists and is first in the build scene list. Open `MainMenu` and press Play.

The ship prefabs, bgm and piano note clips are all linked. The new sound effect slots on GameAudio (slosh, crack, shipwreck, thunder...) are empty until Vi's clips are in the project.

## Quick setup (if anything is missing)

There's now a **Lighthouse** menu in the editor's top bar:

1. Open `SampleScene` and choose **Lighthouse > Set Up Game Scene**. It adds every missing game component to the GameManager object, removes broken "missing script" components, and fills empty slots by name (the bgm, the `PianoC/F/G_1-5` note clips, and the ship prefabs in `Assets/GameObjects`). It never overwrites a slot that's already filled, so you can run it again any time. **Save the scene afterwards.**
2. Choose **Lighthouse > Create Main Menu Scene**. It makes `Assets/Scenes/MainMenu.unity` and puts it first in the build scene list.
3. Press Play in `MainMenu`.

The manual steps below are still there if you'd rather wire things by hand.

## Important: commit your .meta files

The repo's `.gitignore` used to exclude `*.meta`. Unity stores the ID of every script, model, sound and material in those files, and scenes and prefabs point at assets by those IDs. Without them, anyone who clones the repo gets "missing script" components and empty slots.

This branch removes that line. **Chloe:** your local `.meta` files will now appear as new files in GitHub Desktop. Commit all of them (Assets and ProjectSettings) so everyone's scene matches yours. Everyone else: after pulling them, close and reopen Unity.


Drop all the `.cs` files into `Assets/Scripts/` and **replace** the old HexGridSystem, ShipManager, NoteInputHandler and TimeManager.
If an old `ShipSpawner.cs` exists, delete it.

## New files

| File | What it does |
| --- | --- |
| `ShipTypes.cs` | `ShipType` enum and `ShipControls`, the one table of which key steers which ship |
| `Ship.cs` | Component for ship prefabs: type, HP, hexes per turn |
| `Obstacle.cs` | Base class for anything that damages ships (rocks now, monster/storm later) |
| `ObstacleManager.cs` | Places rocks (hand-placed list + random ones) and tracks what's on each hex |
| `GameManager.cs` | Win (save N ships) / lose (X wrecks), and R to restart |
| `GameHUD.cs` | Builds a placeholder HUD in code: saved/wrecked, chord + turn timer bar, flashing keys, game over |
| `GameAudio.cs` | SFX hooks: slosh, crack, shipwreck, saved, gear click, ambience |
| `BillboardConstraint.cs` | Moved out of ShipManager.cs (Unity wants one MonoBehaviour per file with the same name) |

## Scene setup (about 5 minutes)

1. Keep your existing objects: **HexGridSystem**, **TimeManager** (with its AudioSource + bgm clip), **NoteInputHandler** (with its AudioSource + note clips), **ShipManager**.
2. Add empty GameObjects with **ObstacleManager**, **GameManager**, **GameHUD** and **GameAudio** on them (they can all go on one "Game" object).
3. References find each other automatically if left empty. NoteInputHandler's old "Ship Spawner" slot is now "Ship Manager".
4. On **ShipManager**, the old 6-slot prefab array is replaced by a **Spawn Table**. Each entry has a type, an optional prefab, and the turn it unlocks on. With no prefab assigned you get coloured placeholder boxes, so it's playable straight away.
5. Add the scene to **File > Build Profiles > Scene List** or the R-to-restart won't work.
6. Requires TextMeshPro essentials (already used before) and the Input System (already used).

## Rules I picked (all tweakable in the Inspector)

- **1 turn = 1 chord = 8 s.** Ships advance on every chord change. Enter still advances a turn, in the editor only.
- **Steering:** "up" = north-east, "down" = south-east, nothing pressed = straight east. Last key pressed in a turn wins. Steering off the top or bottom edge is ignored (the ship goes straight).
- **Sailing off the right edge = saved.**
- **Hitting a rock, or a hex another ship is in or entering = 1 damage, and the ship stays where it is.** It bumps forward and back so it's visible. If it doesn't steer away, it'll hit again next turn.
- **Stats:** dinghy 1 HP / 1 hex, sloop 2 HP / 2 hexes (steering applies to the first hex), galleon 3 HP / 1 hex. To change them, add a `Ship` component to the prefab.
- **Ship types unlock over time** (DinghyA from turn 0, then a new type every 3 turns) so players learn one key pair at a time.
- **Spawn** every 2 turns on a free left-edge hex. It never stacks ships on one hex.
- **Win:** save 10 ships. **Lose:** 3 wrecks.
- **Rocks:** 6 random + any hand-placed coords, kept 2 columns away from the spawn edge. Set a non-zero seed for a fixed layout. Turn on "Enable Click Select" on the grid to log hex coords when you click.

## Things to check in Unity

- **Model facing:** ships face their heading with `LookRotation`, assuming the model's front is +Z. If they sail sideways, set **Model Yaw Offset** (90 or -90) on ShipManager.
- **Arrow material:** the preview arrows use `Sprites/Default`. If they show up pink, assign any unlit material that supports vertex colour to **Arrow Material**.
- **▲ ▼ glyphs:** if the labels show boxes, the TMP font lacks them. Change the text in `ShipManager.UpdateLabel` to "Up"/"Dn".
- **Pacing:** with grid radius 5, a ship takes about 10 turns (80 s) to cross. If that feels slow, try grid radius 4 or `turnsPerSpawn` 1.
- **Camera:** game logic assumes +Z is "up" on screen.

## Main menu

`MainMenu.cs` builds the whole menu in code: title, Play / How to Play / Quit, a How to Play panel with every ship's keys, fade in/out, and optional menu music. Enter also starts the game. Quit is hidden in WebGL builds, where it does nothing.

1. **File > New Scene**, save it as `Assets/Scenes/MainMenu.unity`.
2. Add an empty GameObject called `Menu` with the **MainMenu** component. The scene's default camera is enough.
3. On MainMenu, check **Game Scene Name** matches the gameplay scene (default `SampleScene`). Drop Vi's menu theme into **Menu Music** if it's ready.
4. In **File > Build Profiles > Scene List**, put `MainMenu` **first** and `SampleScene` after it.
5. After a level ends, **M** goes back to the menu and **R** restarts. If you rename the menu scene, change **Menu Scene Name** on GameManager to match.

**For the keeper's study later:** put a collider and a **MenuInteractable** on any 3D object (window = Play, bed = Quit, letter = How to Play) and set its hover text. It lights up on hover and runs its action on click. Turn off **Show Buttons** on MainMenu once the study objects replace the buttons, and lower **Background Dim** so the scene shows through.

## Sea monster and thunderstorms

Both are spawned by **ObstacleManager**, so no extra setup is needed. Tune them in its Inspector.

**Sea monster** (`SeaMonster.cs`). By default 1 monster appears on turn 6, at least 3 hexes from any ship.
- Each turn it shows a **red arrow and a red hex** where it will move next turn.
- At the start of the next turn it moves there. If a ship is on that hex, it **attacks** instead: the ship takes 1 damage and the monster stays put.
- Ships can't sail into the monster's hex; it counts like a rock.
- It chases the nearest ship 60% of the time and wanders otherwise (**Chase Chance** on the component).
- Placeholder: a purple capsule. Assign **Monster Prefab** when there's a model; the prefab can carry its own `SeaMonster` component to tweak.

**Thunderstorms** (`Thunderstorm.cs`). By default one storm of 2–4 hexes every 5 turns, starting on turn 10.
- **Warning turn:** small grey clouds and grey hexes. Ships can still pass.
- **Active (3 turns):** dark clouds, purple hexes, and a lightning flash when it breaks. Entering costs 1 HP. A ship sitting there when it breaks also takes 1 damage.
- Then it clears by itself.
- Placeholder: a flattened sphere. Assign **Storm Prefab** for a cloud model (its first child gets scaled and recoloured).

Hazards never appear in the first 2 columns (**Spawn Safe Columns**), so new ships always get a turn to react.

**New sound slots on GameAudio:** Monster Appears, Monster Roar (attack), Storm Warning, Thunder, and Storm Ambience (a loop that fades in while a storm is active). Thunder plays once per storm, not once per hex.

## Map and camera

- **MapBackground:** add it to any object and it lays a flat map under the grid, sized to fit. Drop the painted sea map into **Map Texture** (or a full material into **Map Material**). With nothing assigned you get a plain parchment-coloured sea. It keeps the texture's aspect ratio.
- **Semi-transparent grid:** for the "grid over a map" look, give HexGridSystem's **Tile Material** a transparent unlit material (URP: Surface Type = Transparent) and lower **Default Color**'s alpha to about 0.4.
- **CameraRig:** put it on the Main Camera. It tilts the camera (55° by default, Inscryption-style) and pulls it back to fit the whole grid. Right-click the component and choose **Frame Grid Now** to preview. Keep **Yaw** at 0, because the game treats +Z as up on screen.

## Pause menu and the keeper's letter

- **Esc** pauses: time, the music and therefore the turn timer all stop. The pause menu has Resume, Restart, Main Menu, Keeper's Letter and a volume setting (saved between sessions).
- **TutorialLetter** shows a 5-page letter from the previous keeper when the level starts, with the game paused until it's closed. Enter, Space or Next turns the page; Backspace goes back; Esc skips. The pages are editable in the Inspector, and `{goal}` / `{wrecks}` are filled in from GameManager.
- By default the letter shows automatically only the first time someone plays, but **always in the editor** so it's easy to test. Use **Lighthouse > Show Tutorial Letter Again** to reset it. It can always be reopened from the pause menu.
- Add a page-turn sound in **Page Turn Sound** if Vi makes one.

## Game feel, turn warning, results and the bell tower

**Lighthouse > Set Up Game Scene** adds all of these. To add them by hand: put FeedbackFX on the GameManager object, and BellTower on **its own** empty object.

- **FeedbackFX:** camera shake, a burst of spray and floating text ("-1", "Wrecked!", "Home!", "Something stirs...") when ships are hit, wrecked or saved, the monster appears, or a storm breaks. Strengths and colours are in the Inspector. **Splash Prefab** takes a real particle effect if you have one.
- **Turn warning:** in the last 2 seconds of each turn the HUD timer bar turns red and pulses. GameAudio ticks once a second if you assign **Turn Warning Tick**.
- **Results screen:** shows ships home, wrecked, hits taken and turns. A win gets 1–3 stars (3 = no wrecks, 2 = one wreck), and the best rating is remembered per scene.
- **BellTower:** a lighthouse with five bells beside the grid. A bell swings and glows when its key is played, and all the bells take on the current chord's colour (C gold, F teal, G pink) with a small shiver when the chord changes. That's the in-world "the bells swap to the new key" moment. It places itself just off the grid's bottom-left corner (turn off **Auto Place** to position it yourself), and CameraRig keeps it in shot. **Tower Prefab** and **Bell Prefab** take real models; bells swing around their pivot, so a bell model should hang down from its origin.

## Levels

There are three levels, listed in `Assets/Resources/LevelCatalog.asset`, with each level's settings in `Assets/Levels/`. **LevelLoader** (on the GameManager object) applies the current level's settings before anything else starts. The Inspector values on the other components only matter when there's no catalog.

| Level | Map | Goal | Ships | Hazards | Music speed |
| --- | --- | --- | --- | --- | --- |
| 1. Calm Waters | radius 4, 4 rocks | save 6 | dinghies, then SloopA from turn 8 | none | 1.0 (8 s turns) |
| 2. Fog Rolls In | radius 5, 6 rocks | save 10 | five types, GalleonA from turn 8 | 1 sea monster from turn 6 | 1.1 (~7.3 s) |
| 3. The Storm | radius 5, 7 rocks | save 12 | all six | 2 monsters from turn 5, storms every 4 turns from turn 6 | 1.2 (~6.7 s) |

All three allow 3 wrecks. The keeper's letter shows on level 1 only.

- **Flow:** winning unlocks the next level, and the results screen says **N for next level**. The menu's Play button becomes **Continue (Level N)**, and a **Levels** panel lets you replay any unlocked level and shows its best stars.
- **Music speed** speeds up the same track, which also raises its pitch. When Vi makes faster tracks, drop each one into that level's **Music** slot and set **Music Speed** back to 1.
- **Testing a level:** set **Editor Test Level** on LevelLoader (1, 2 or 3) and press Play in `SampleScene`. **Lighthouse > Reset Level Progress** locks everything again.
- **Adding a level:** Assets > Create > Lighthouse > Level, fill it in, and add it to the end of LevelCatalog's list. Ship prefabs come from ShipManager's spawn table in the scene, matched by type.

## Galleon model

`GalleonA` and `GalleonB` now use Vi's `Galleon.fbx` instead of a cube. Each prefab is:
- the root, with a **Ship** component (3 HP, 1 hex per turn)
- **GalleonModel**, the FBX, scaled to 0.04 (the Blender model is about 35 m long, so this makes it about 1.4 units, fitting a hex), turned 90° so the bow points +Z, and lowered 0.3 so the hull sits in the water
- **Pennant**, a small flag at the masthead in the old purple materials, so A and B can be told apart at a glance

If the galleon sails backwards, set GalleonModel's Y rotation to -90. If it looks too big or small, change its scale. Its sails and hull use the material imported from the FBX. To recolour them, extract the FBX's materials (Model import settings > Materials > Extract Materials) and edit those.

## Vi's models and sounds (integrated)

**Ships** (`Assets/GameObjects`): every ship prefab now uses a real model, with a small flag in the old A/B colour.

| Prefab | Model | Scale | Facing | Stats |
| --- | --- | --- | --- | --- |
| DinghyA/B | Dinghy.fbx | 0.2 (~0.6 long) | Y 90 | 1 HP, 1 hex |
| SloopA/B | Sloop.fbx | 0.055 (~0.9 long) | Y -90 (its bow points the other way in the file) | 2 HP, 2 hexes |
| GalleonA/B | Galleon.fbx | 0.04 (~1.4 long) | Y 90 | 3 HP, 1 hex |

If a ship sails backwards, add 180 to its model's Y rotation.

**Hazards:** `Rock.prefab` (Rocks.fbx with the Rock material: base colour + normal map, a random rotation per rock) and `StormCloud.prefab` (StormCloud.fbx with its texture, floating about 1.4 above the hex). Both are assigned on ObstacleManager.

**Map:** `Models/Map.fbx` sits in SampleScene at the origin, at full scale. It was modelled around the grid, with the docks on the left where ships come in, open water over the board, and the lighthouse top right. The flat MapBackground quad is turned off so it doesn't cover the water; re-enable it if you remove the map.

**Menu (keeper's study):** `Models/Bedroom/Bedroom.fbx` is in MainMenu, seen from the keeper's chair looking down at the desk, lit by the fire, two candles and dim moonlight. **StudyMenuHotspots** (on the Menu object) makes the room clickable by object name:
- the **map** on the desk: Play
- the **letter**: How to Play
- the **candle** on the desk: Quit
- the **bed** (out of shot from the chair, but still works if the camera moves): Quit

The menu buttons are turned off (**Show Buttons** on MainMenu), so the room is the menu. Enter still starts the game. The Levels screen has no hotspot yet, so it's only reachable with the buttons on.

**Sounds wired in:**

| Slot | Clip |
| --- | --- |
| GameAudio: Move Slosh | ShipMove |
| GameAudio: Crack | ShipHit |
| GameAudio: Shipwreck Dinghy / Sloop / Galleon | ShipwreckDinghy / Sloop / Galleon |
| GameAudio: Sea Ambience | OceanAmbience |
| GameAudio: Monster Appears / Roar | SeaMonsterWarning / SeaMonsterAttack |
| GameAudio: Storm Warning / Thunder / Storm Ambience | PreStormAmbience / ThunderCrack / StormAmbience |
| TutorialLetter: Page Turn | PageTurn |
| MainMenu: Menu Music / Click | Bedroom Ambience / BedroomClick |

Still empty: Ship Saved, Chord Change Click, Turn Warning Tick, Level Won / Lost, and the 15 bell notes (still the piano).

## Gameplay camera

The SampleScene camera is placed by hand at (-1.59, 27.9, -5.63), rotated 77.2° on X. **Frame On Start** on CameraRig is off, so neither CameraRig nor the BellTower moves it. Turn it back on to go back to automatic framing.

## Grid lined up with the docks

The map's docks are nine piers whose ends trace the same `<` shape as the left edge of a radius-4 hex grid, so each pier is a port where ships come in. To line them up, the **GameManager** object (which owns the grid, ships, rocks, clouds and monster) is:
- **scaled 1.73** (hexes are about 3 m across)
- **moved to (-1.56, -0.17, -0.29)**, which puts each left-edge hex at the end of a pier, and the grid 2 cm above the map's water

Every pier end meets its hex to within 0.4 m, and no hex has land inside it. To fit it this way, **all three levels now use grid radius 4** (9 rows for 9 piers); levels 2 and 3 used radius 5 before.

Ship height, arrow widths, sinking, the monster's arrow, spray, popups, camera shake and the bell tower all follow the grid's scale automatically (`HexGridSystem.WorldScale`), so the GameManager can be rescaled freely.

## Sea monster model and updated models (Nov 30)

- **SeaMonster.prefab** (`Assets/GameObjects`) uses Vi's `Sea Monster.fbx`: a serpent with two humps and a head. It's scaled 0.44 (about 1.6 units long, inside one hex) and turned -53.8° so the head points along +Z, and it's assigned to **Monster Prefab** on ObstacleManager. The monster now **turns to face the hex it will strike next**, so its head agrees with its red arrow (**Face Next Move** on the SeaMonster component). If it swims sideways or backwards, change SeaMonsterModel's Y rotation.
- **Galleon.fbx / Sloop.fbx** now come with Wood, Sail and Rope materials. Their size and facing didn't change, so the prefabs needed nothing. The sloop no longer contains a camera and light.
- **Map.fbx** got fixed normals and real materials (grass, sand, rock, brick...). Its geometry didn't move, so the grid still lines up with the docks.
- **Bedroom with the keeper:** the new bedroom model (uploaded as `bedroomrealashellfrfr.fbx`) now **replaces `Bedroom.fbx`**, keeping the original `.meta` and ID, so the MainMenu scene, camera, lights and clickable objects carry on working. It's the same room plus the keeper sitting at the desk. His face material finds `jeffm face.jpg` by file name, since it's in the same folder. From the menu camera he doesn't block the map, letter or candle. **To update the bedroom again, upload the new file as `Bedroom.fbx` over the old one**; don't delete its `.meta`, or the menu scene loses the model.

## Marching ants on the menu's clickable objects

Every clickable object in the keeper's study (the map, the letter and stamp, the desk candle, the bed) has an animated dashed "marching ants" border. It's dim and slow at rest, and wider, brighter and faster when hovered. StudyMenuHotspots adds it at start (**Ants Mask** / **Ants Outline** materials on the Menu object; untick **Ants When Idle** to show the border only on hover).

How it works (`Assets/Shaders`):
- **MarchingAntsMask** marks each clickable object's exact on-screen shape in the stencil buffer, drawing nothing.
- **MarchingAnts** draws the object again, grown outward by a few pixels from its centre on screen, only where the mask isn't, so only a rim shows. The rim is filled with diagonal stripes that slide over time, which reads as marching dashes. Growing from the centre on screen (not along the surface) also works for the flat map and letter.
- Objects in one group share the mask, so there's no border between the letter and its stamp, or between the bed's pieces. The ants are hidden wherever something is in front, such as the keeper.

**To tune:** the dash colours and dash length are on `Materials/MarchingAnts.mat`. Width, speed and opacity for idle and hover are on the **MarchingAntsOutline** component that appears on each object in Play mode; change the defaults in `MarchingAntsOutline.cs` to keep them.

`Bedroom.fbx` is now imported with **Read/Write enabled**, which the click colliders need in a built game.

## Credits (the fireplace)

Clicking the **fireplace** (or its logs) in the keeper's study opens a Credits panel: "A game by violapog and catalac with additional contributions by KameLeon." Esc or Back closes it. The text is **Credits Text** on MainMenu. Hover text: "Sit by the fire (credits)". From the menu camera the keeper and desk hide part of the fireplace, but the top of it is clickable.

The map's hover text, and the last button in the keeper's letter, now say **Start Your Shift**.

## Ambience and preloading

- **Gameplay:** `OceanAmbience` loops for the whole level (GameAudio > Sea Ambience), including pauses, the keeper's letter and the results screen.
- **Main menu:** `Bedroom Ambience` loops (MainMenu > Menu Music) and fades out when you start your shift.
- **Sea monster:** `SeaMonsterWarning` plays when a monster appears (GameAudio > Monster Appears), in levels 2 and 3.
- Both ambience files are imported as **Streaming**, the usual setting for long loops, so they aren't fully decompressed into memory.
- Every sound in the project is imported with Preload Audio Data off, so GameAudio, NoteInputHandler, MainMenu and TutorialLetter load their clips when the scene starts (`AudioPreload`). The first play of a sound, like the monster warning or a piano note, is then immediate.
