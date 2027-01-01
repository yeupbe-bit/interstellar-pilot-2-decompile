# Code guide: how Interstellar Pilot 2 is put together

This guide is a tour of the decompiled code in [`decompiled/`](../decompiled/). It is written for a reader who knows C# and Unity basics but does not know this game's internals. It answers two questions: what each assembly is for, and where the main systems live.

Read [`README.md`](../README.md) first for how the pseudocode was produced and for its known limits. Every statement here comes from reading the classes in this repository. When a class name is given, you can open the matching `.cs` file and jump to it.

Paths below are relative to the repository root. Class paths follow `decompiled/<Assembly>/<Namespace as folders>/<Class>.cs`. Compiler-generated nested types sit in a `_Global` folder.

---

## 1. The 11 assemblies

The game ships 80 assemblies in the APK. This repository holds the 11 that are game code: all `Pixelfactor.*` assemblies plus `Assembly-CSharp`. The class counts below match the table in `README.md` and `manifest.json`.

| Assembly | Classes | Role |
|---|---:|---|
| `Pixelfactor.IP.dll` | 2323 | All runtime game logic: engine, world, units, combat, AI, economy, UI, scenarios and save import/export |
| `Pixelfactor.IP.SavedGames.V2.Model.dll` | 327 | Plain data classes that describe one saved game |
| `Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll` | 142 | Binary readers and writers for the save file |
| `Pixelfactor.IP.Common.dll` | 56 | Shared enums, flags and save interfaces |
| `Pixelfactor.IP.Avatars.dll` | 24 | Random character avatar generation and rendering |
| `Assembly-CSharp.dll` | 13 | Small helper classes, including secure PlayerPrefs |
| `Pixelfactor.IP.SpaceUnity.dll` | 12 | Star field, nebula and sky generation |
| `Pixelfactor.IP.OutlawNamesGenerator.dll` | 10 | Outlaw and pirate name generation |
| `Pixelfactor.Unity.Utils.dll` | 8 | Unity helper methods (find, load, random, layers) |
| `Pixelfactor.Math.dll` | 2 | Small math helpers |
| `Pixelfactor.IP.Android.dll` | 2 | Android screen metrics |

### Pixelfactor.IP: the game itself (2323 classes)

This is where the game runs. The namespace root is `Pixelfactor.IP`, and the files are grouped in folders that mostly match namespaces:

- `Pixelfactor/IP/Engine/` holds the simulation. It has 269 top-level class files and many more in subfolders such as `Factions`, `UnitComponents`, `Missions`, `WorldSeeding`, `WorldGeneration`, `AI`, `Fleets`, `Settings`, `SaveGame`, `Tactical`-style modules (`Wormholes`, `GasClouds`, `CargoFactory`, `Intel`, `Treaties`) and `Core`.
- `Pixelfactor/IP/UI/` holds the interface: `Screens/` (366 files, not counting controller classes), `Hud/`, `Components/`, `Controls/`, `UniverseMap/`, `IAP/`, `Initialzation/`.
- `Pixelfactor/IP/Scenarios/` holds scenario-specific worlds and code (`UniverseWorld`, `SkirmishWorld`, `CustomScenarioWorld`, `WinScenario`, `FactionSpawner`, `Tutorials`, `RandomEvents`, `UniverseEventsNotifier`).
- Smaller folders: `Testing` (spawn helpers and God Mode options), `WorldBuilding`, `Rendering`, `PlayerInput`, `IO`, `Hints`, `Mercenaries`, `MusicPlayer`, `Scratchcard`, `ZFrame`, `Extensions`, `Misc`, `Assets/Scripts`.

The important files for orientation are `Engine/GameController.cs`, `Engine/EngineASX.cs`, `Engine/WorldBase.cs`, `Engine/World.cs`, `Engine/Sector.cs`, `Engine/Unit.cs`, `Engine/Fleet.cs`, `Engine/Factions/Faction.cs` and `Engine/GamePlayer.cs`.

### Pixelfactor.IP.SavedGames.V2.Model: the save data (327 classes)

A pure data model. Most classes are named `Model...` and have only fields plus property getters and setters. There are no engine references here: only other `Model` types, primitives, `Vec2`/`Vec3`/`Vec4` structs and plain collections.

The root is `SavedGame` in `decompiled/Pixelfactor.IP.SavedGames.V2.Model/Pixelfactor/IP/SavedGames/V2/Model/SavedGame.cs`. Subfolders organise the model:

- `FleetOrders/` holds all fleet and active order data classes such as `ModelActiveTradeOrder`, `ModelMoveToSectorOrder`, `ModelDockOrder`.
- `Actions/` holds `ModelAction` and its subclasses used by dialogs and triggers.
- `Triggers/`, `Dialog/`, `Factions/`, `Jobs/`, `Scenarios/`, `CustomVariants/`, `Helpers/` hold the rest of the saved state.

### Pixelfactor.IP.SavedGames.V2.BinarySerialization: the save format (142 classes)

This assembly converts between the `Model` objects and bytes. It has:

- `BinarySerialization/Readers/`: the current `SaveGameReader`, older `SaveGameReader1721`, `SaveGameReader1725`, `SaveGameReader1726`, `SaveGameReader2000`, `SaveGameReader2003`, `SaveGameReader2004`, `SaveGameReader2016`, `SaveGameReader2017`, `SaveGameReader2019`, `SaveGameReader2043`, `SaveGameReader2051`, plus `HeaderReader` and its versions `HeaderReader1720`, `HeaderReader2019`, `HeaderReader2043`.
- `BinarySerialization/Writers/`: `HeaderWriter`, `SaveGameWriter`.
- `Readers/Helpers/` and `Writers/Helpers/`: readers and writers for individual sections such as `ActiveFleetOrderReader`, `MissionWriter`, `FleetOrdersWriter`, `JobReader`, `JobWriter`.
- `BinaryReaderExtensions` and `BinaryWriterExtensions`, and `Constants` with the header date format.

`Pixelfactor/IP/SavedGames/V2/BinarySerialization/` is the base namespace folder for these classes.

### Pixelfactor.IP.Common: shared enums and contracts (56 classes)

Mostly `enum` and interface files with no method bodies. Examples: `FleetOrderType`, `MissionType`, `JobType`, `FactionType`, `FactionStrategy`, `FactionAIType`, `TreatyType`, `DamageDirectType`, `ShipDamage`-style enums, `ISavedGame`, `ISavedGameHeader`, `ISaveGameReader`, `ISaveGameWriter`, `ISavedGameHeaderReader`. One class has real code: `FactionStrategyExtensions.IsPeaceful`. These enums define the values stored in saves and in prefab fields.

### The helper assemblies

- **`Pixelfactor.IP.Avatars` (24 classes)**: builds cartoon avatars for people. `AvatarProfile` and `AvatarData` describe an avatar; `AvatarGenerator.GenerateRandom(AvatarProfile, bool isMale, Random)` makes a random one; `AvatarRenderer` draws it; `AvatarColourSettings`, `AvatarDataAsset`, `AvatarResourceLoader` and related classes load colours and assets. The game uses it from `Engine/Core/AvatarController.cs` and `Engine/Avatars/AvatarRendererWrapper.cs`.
- **`Assembly-CSharp` (13 classes)**: `Assembly-CSharp/Pixelfactor/IP/SecurePlayerPrefs/SPlayerPrefs.cs` is an encrypted PlayerPrefs helper (`GetInt`, `GetFloat`, `GetString`, `Set*`, `Save`, `Encrypt`, `Decrypt`, with 555 iterations). Three Unity UI layout classes (`AbstractFlowLayoutGroup`, `HorizontalFlowLayoutGroup`, `VerticalFlowLayoutGroup`) add flow layout support. The remaining global classes (`DemoShooting`, `DemoShooting2D`, `ProjectileMover`, `ProjectileMover2D`, `ParticleCollisionInstance`, `AutoDestroyPS`, and two compiler-generated classes) look like Unity sample or demo scripts; no reference to them was found in `Pixelfactor.IP`.
- **`Pixelfactor.IP.SpaceUnity` (12 classes)**: makes the space backdrop. `SpaceConstructor` holds a nebula prefab, a `StaticStars` object and `NebulaColour` settings; `StarsConstructor`, `NebulaConstructor`, `StarsAsset`, `NebulaAsset`, `SpaceConstructorParams`, `SpaceConstructorSettings` and related classes build and configure stars and nebulas. `EngineASX.SpaceConstructor` and `CustomSectorAppearance` in the main assembly hold references to it. Two classes in `_Global` (`__StaticArrayInitTypeSize=32`, `__2`) are compiler helpers.
- **`Pixelfactor.IP.OutlawNamesGenerator` (10 classes)**: `PirateNameGenerator.Generate(...)` and `GenerateName(...)` create outlaw names from `PirateNameData` (`PirateName`, `PirateGroupName`, `GeneratedPirateName`, `Levenshtein`). The game calls it from `Engine/OutlawNames/OutlawNamesController.cs` and `Scenarios/FactionSpawner.cs`.
- **`Pixelfactor.Unity.Utils` (8 classes)**: `UnityObjectHelper` (generic `FindComponent`, `FindComponents`, `LoadAll`, `NewGameObject` for `GameObject` and components), `CollectionExtensions`, `LayerMaskUtility`, `RandExtensions`, `UnityRandomHelper`, `IWeighted`, `SimpleMeshSineAlpha`.
- **`Pixelfactor.Math` (2 classes)**: `Maths` with `WrapValue` and `Lerp` style helpers (the `Lerp` overload in the file works on time ranges for asteroid respawning).
- **`Pixelfactor.IP.Android` (2 classes)**: `AndroidDisplayMetrics` and the empty compiler `<Module>` class. See section 5.

---

## 2. How the game is structured at runtime

### Starting the application

`Engine/GameControllerInstantiator.cs` holds a `GameControllerInstantiator` component with a `GameContollerPrefab` field (spelling as in the code). Its `Awake` method instantiates the prefab if no `GameController` exists yet, then destroys its own GameObject. So `GameController` is created once and lives for the whole session.

`Engine/GameController.cs` is the application-level service holder. It has a static `instance`, fields for the main camera, UI controller, music player, layer masks, quality and UI settings, scenario info objects (`MainMenuScenario`, `CustomScenarioInfo`, `SandboxScenarioInfo`, `SkirmishScenarioInfo`), a `PurchaserBridge`, `GameData`, `UnitClasses`, `CargoClasses` and many preference keys. Its `Awake` sets up these references and calls loader methods such as `LoadUIController`, `LoadUniverseSectors`, `LoadUnitClasses` and `LoadScenarios`. Other methods read and write player preferences (`SavePlayerPrefs`, `SaveAutoSaveSettings`, `SaveCanvasHeight`, and so on).

`UI/UIController.cs` is the UI root. It has a `ScreenNavigator`, a `MessageBoxScreen`, `SavingGameIcon`, and static `Instance`. `UI/AllScreensLoader.cs` loads screen scenes and navigates to the first screen at start.

### UI navigation

- `UI/Screens/ScreenNavigator.cs` is the screen manager. It maps screen types to `ScreenBase` objects (`screenNameMapping`), keeps a navigation stack of loaded screens, and raises `ScreenNavigated` and `NavigatedBack` events. Static helpers like `NavigateToScreen<T>()` are used all over the UI.
- `UI/Screens/ScreenBase.cs` is the base class for every screen: fade in and out, help button, pause behaviour, `KeepInMemory`, `RefreshOnEnable`, `PauseWhenShown`.
- `UI/EngineScreen.cs` adds an `engine` reference and dock header handling. Most in-game screens extend `EngineScreen`.
- `ScreenNames.cs` (namespace `Pixelfactor.IP`) is a static class holding the Unity scene name for each screen (`HudScene`, `OptionsScene`, `UniverseMap` screen, `StoreScene`, `LoadGameScene`, and so on). Screens are separate Unity scenes loaded by name; the logic class lives in this repository and the visual layout lives in the game's scenes, which are not included here.

### Loading a universe or a save

The game never has a single "Universe" class. A running universe is a `WorldBase` object (plus its subclass) and an `EngineASX` object. The flow looks like this:

1. The player picks a game in the menus: `UI/MainMenuScreen.cs` opens `GameModeScreen`. From there `UI/Screens/GameMode/GameModeScreen.cs` leads to `UniverseGameTypeScreen`, `UniverseSelectScreen`, `ScenarioUI`, `BattlesScreen` or the load screen. New universes also pass through `UniverseSandboxSettingsScreen`.
2. The chosen scenario becomes either a `ScenarioInfo` (a prefab describing the scenario: `Title`, `TargetSceneName`, `InitialScene`, date fields, `PilotFaction`, `Prereqs`) or an `EngineSaveGameHeader` read from an existing save file.
3. `UI/ScenarioLoaderUI.cs` turns that into a `ScenarioLoadData` (`Engine/ScenarioLoadData.cs`): `FullSaveGamePath` for a save, `ScenarioInfo` for a scenario, `SaveVersion`, `SeedSettings`, `CustomSeed`. Subclasses add more data (`UniverseScenarioData`, `SkirmishScenarioData`).
4. `ScenarioLoaderUI.TryLoadScenario(...)` calls `QueueSceneLoad`. That fades music out, clears the screen stack and opens the loading scene from `ScreenNames`. On the next frames, `ScenarioLoaderUI.Update` writes the data into the static field `WorldBase.LoadData` and calls `StartAsyncLoadOperation`, which loads the target scene (`ScenarioInfo.TargetSceneName`) in single mode.
5. The target scene contains a `WorldBase` subclass. Its `Awake` logs "World: Awake. Loading engine scene..." and loads the engine scene from `ScreenNames` additively. The engine scene holds the `EngineASX` object and its modules.
6. `Engine/EngineASX.cs` is the runtime engine object. `Awake` creates `DateAndTimeUtils` and stores the static instance. `Start` initialises modules (`PlayerWaypointController`, `AdvDialogController`, `GasCloudController`, `NpcPathfindingController`, `CompatibleComponentsCacher`, `EngineStats` and others), starts coroutines that load the HUD, dialog and cinematic scenes, and calls `LoadWorldData`. `LoadWorldData` loads the game data assets: faction types and prefabs, cargo classes, pilot ranks, mission data, unit classes, dialog profiles, component bay types, component types, component classes and `EngineResources`.
7. `WorldBase.Update` calls `WorldBase.Init` while the world has not initialised yet. `Init` slows time to zero, finds the engine, sets `engine.world = this`, creates the `WorldSeeder` object, and reads the load data from `WorldBase.LoadData` or from `CreateDefaultLoadData()`.

From here the two branches split inside `WorldBase.Init`:

- **New game**: if there is no save file path, the log reads "World did not find any savegame data. Calling OnNewGAme". It calls `OnNewGameStarting`, then `OnWorldInitSuccessful(false)`. `OnNewGameStarting` clears and randomises ship and faction names, and `SeedWorldOnNewGame` configures the seed settings and calls `WorldSeeder.SeedWorld(Seeder, engine.world)`. `WorldSeeder.SeedWorld` in `Engine/WorldSeeding/WorldSeeder.cs` runs the special seeding layers, sets up factions, fills valid trader targets and separates overlapping units. Scenario-specific subclasses override `SeedWorldOnNewGame` and `OnNewGame`.
- **Loading a save**: `Init` logs "World loading savegame data from : "{0}"", destroys new-game units, and calls a world hook that reaches `WorldBase.OnLoadGame`. `OnLoadGame` calls `EngineIO.LoadAndImport(savePath, engine)` and sets `PlayerFaction` from the loaded player. Section 4 covers this in detail.

The world classes are:

- `Engine/WorldBase.cs`: the base class for every scenario instance.
- `Engine/World.cs`: extends `WorldBase`; adds fields for respawn points and discovery flags.
- `Engine/WorldAdvanced.cs`: extends `World`.
- `Scenarios/UniverseWorld.cs`: extends `WorldAdvanced`; the normal universe game; has a default `UniverseScenarioData` and a `ScavengerModeTractorTurretClass`.
- `Scenarios/SkirmishWorld.cs`: extends `WorldBase`; skirmish battles.
- `Scenarios/CustomScenarioWorld.cs`: extends `WorldBase`; custom scenarios.
- `Scenarios/WinScenario.cs`: extends `WorldBase`; a small spectate-then-win scene object with `spectateUnit`, `ChangeUnitTime` and a `WinUI` screen.

### The main loop

There is no single tick function. Several MonoBehaviours update themselves, and the engine calls the rest explicitly.

- `EngineASX.Update` (`Engine/EngineASX.cs`) runs the engine-wide housekeeping each frame: `CleanupDestroyedUnits`, `MovePlayerUnitBackWhenTooFarOutOfBounds`, the `NeutralitySyncer`, `FactionSectorStats.Update`, the `Broadcaster`, `TraderHeatmapModule`, `AsteroidRespawner`, `WormholeUpdater`, `UnitCaptureModule`, `DitchUnitModule`, `DitchUnitCleanupModule`, `CargoUpdater`, wormhole collision checks, then `HudScreen.UpdateInactive`, `UpdateInactiveUnits`, `UpdateInactiveFleets`, `UpdateInactiveGroupSpawners` and `CleanupEmptyFleets`.
- `WorldBase.Update` runs scenario logic: `GrantFactionIncome`, `UpdateActiveMissions`, and autosave checks. It also calls `WorldBase.Init` until the world is ready.
- Each faction AI object (`FactionAIBase.Update`, plus `UpdateHeavy` and its `UpdateLight`/`UpdateHeavyInternal` overrides) runs its own timer-driven logic.
- Each fleet has an `activeOrder` (`ActiveFleetOrder`) and processes it. `EngineASX` also updates inactive fleets and inactive units on a slower schedule.
- Each piloted ship is driven by an `NpcPilot` (`UpdateWhenInActiveSector` and related methods). The player's ship uses the same `Unit`/`UnitController` data and is steered through the HUD.
- Small modules such as `AutoRepairUnit.Tick`, `CargoUpdater`, `WormholeUpdater` and `AsteroidRespawner` update on their own.

The game also has a time scale. `EngineASX` has pauses and time-scale handling, `HudScreen` has a game speed button, and `EngineASX` can freeze time for hypersleep or loading. `DateAndTimeUtils` (created in `EngineASX.Awake`) converts engine time to game dates.

### The main objects and how they point at each other

- **`EngineASX`** (`Engine/EngineASX.cs`): the central runtime object. Its fields include `Factions` (`List<Faction>`), `sectors` and `sectorIdMap`, `fleets` and `fleetIdMap`, `localPlayer` (`GamePlayer`), `activeSector` and `activeSectorData`, `world` (`WorldBase`), `ComponentClasses`, `SpaceConstructor`, `MissionManager`, `PassengerManager`, `FactionSpawner`, `RandomEventsController`, `UniverseEventsNotifierController`, `AmbientSoundManager` and many other modules. It also owns the id counters (`UnitIdCounter`, `FleetIdCounter`, `SectorIdCounter`, `FactionIdCounter`, `MissionIdCounter`, and more) that give new objects unique ids. It raises the main events: `UnitKilled`, `UnitDestroyed`, `UnitAttacked`, `UnitConstructed`, `UnitInitialised`, `UnitHangarChanged`, `PlayerUnitChanged`, `SectorChanged`, `WorldLoaded`, `MissionsChanged` and others.
- **`WorldBase`** (`Engine/WorldBase.cs`): scenario instance. It holds `engine`, `PlayerFaction`, `InitialPlayer`, `InitialSector`, `ScenarioInfo`, `Seeder` (`WorldSeeder`), the static `LoadData` (`ScenarioLoadData`), `lastLoadedData`, scenario date and options, and event delegates `NewGame` and `Initialised`. Its `ScenarioState` tracks scenario progress.
- **`Sector`** (`Engine/Sector.cs`): one star system. Fields: `UniqueId`, `Name`, `Description`, `MapPosition`, `neighbors` (`List<SectorNeighbour>`), `controllingFaction`, `unitsByType` (`Dictionary<UnitType, HashSet<Unit>>`), `engine`, `SectorType`, `SecurityLevel`, `RandomSeed`, appearance fields (`SkyTintColor`, `AmbientLightColor`, `DirectionLightColor`, `SkyExposure`, asteroid and planet flags). The active sector has an `ActiveSectorData` (`Engine/ActiveSectorData.cs`) with background objects, space fog and the background music resource name.
- **`SectorObject`** (`Engine/SectorObject.cs`): base class for anything placed in a sector. It has `sector` and `SetSectorAndLocation(newSector, localPosition, localRotation, updateGameObjectParent)`. Both `Unit` and `Fleet` extend it.
- **`Unit`** (`Engine/Unit.cs`): any object in space: ship, station, cargo container, wormhole, asteroid, debris, projectile, planet, gas cloud, waypoint. The `UnitType` enum lists these. Key fields: `UnitName`, `ClassName`, `Mass`, `Radius`, `Seed`, `uniqueId`, `faction`, `engine`, `unitClass` (`UnitClass`), `components` (`UnitComponentHolder`), `CargoComponent` (`Cargo`), `destructable` (`DestructableUnit`), `activeUnit` (`ActiveUnit`), `wormholeComponent` (`Wormhole`), `DebrisComponent`, `rBody` (`Rigidbody`), `CollisionCollider`, `DamageCollider`.
- **`UnitComponentHolder`** (`Engine/UnitComponentHolder.cs`): the installable parts of a unit. It exposes the cargo bay (`get_CargoBayComponent`), the cargo trader (`get_CargoTrader`), the list of components, capacitor charge, engine throttle, current and maximum speed, cloak state, turret arming state, passenger capacity and groups, and the tractor turret.
- **`UnitClass`** (`Engine/UnitClass.cs`): the prefab data for a kind of unit. Fields include `ShipPurposes`, `StationPurpose`, `CombatRating`, `RequiredProduct`, purpose flags (`PurposeWarship`, `PurposeTrader`, `PurposeMiner`, `PurposeStealth`, `PurposePassengerTransport`, `PurposeCourier`, `PurposeEquipmentDealer`, `PurposeScout`), `Legal`, `AICreditsReserve` and AI build settings.
- **`ComponentBay`, `ComponentClass`, `ComponentBase`** (`Engine/UnitComponents/`): a unit has component bays; each bay holds one component. `ComponentBase` is the base of every installed part, and each part has a matching `...Class` asset (`UnitEngineClass`, `LaserTurretClass`, `ShieldClass`, `PwrGeneratorClass`, and so on).
- **`Faction`** (`Engine/Factions/Faction.cs`): a faction has `UniqueId`, `Name`, `ShortName`, `FactionType`, `factionAi` (`FactionAIBase`), `fleets`, `controlledSectors`, `homeSector`, `homeSectorPosition`, `leaderPerson`, `credits`, `relations` and `relationMap` (`FactionAttitude`), `recentDamageReceived`, `Intel` and `IntelScanner`, `tradeNetwork` (`FactionTradeNetwork`), `AISettings`, `bountyBoard` (`FactionBountyBoard`), `missionSpecs`, `RestrictedTradeGoods`, and personality floats (`TradeEfficiency`, `Aggression`, `Virtue`, `Greed`, `Cooperation`). `GamePlayer.get_Faction()` returns the faction of the player's `Person`.
- **`Fleet`** (`Engine/Fleet.cs`): a group of ships that move and act together. It extends `SectorObject` and has `Name`, `Seed`, `faction`, `engine`, `Settings` (`FleetSettings`), `FleetStrategy` (`FactionStrategy`), `pilots` (`List<NpcPilot>`), `npcShips` (`List<UnitComponentHolder>`), `activeOrder` (`ActiveFleetOrder`), `curState` (`FleetState`), `fleetFormation`, `targetScanner`, and a home base via `get_HomeBaseUnit()`. Fleets are organised by the faction AI and by player orders.
- **`NpcPilot`** (`Engine/NpcPilot.cs`): extends `UnitController`. It is the controller for one piloted ship: `currentUnit`, `currentUnitComponents`, `fleet`, `person`, `targetter` (`NpcPilotTargetter`), `targetScanner` (`NpcTargetScanner`), combat target, desired bearing, avoidance targets, turret loading and formation navigation. `EngineASX` also spawns `NpcPilot` objects as turret controllers (`TurretControllerPrefab`).
- **`GamePlayer`** (`Engine/GamePlayer.cs`): the player's save state and message inbox. It holds `person`, `Stats` (`GamePlayerStats`), `messageList`/`messagesById` (`PlayerActiveMessage`), `activeMission`, `xp`/`xpLevel`, `visitedUnits`, and `delayedMessages`. It has `AddXp`, `LevelUp`, `AddMessage` overloads and `SetCustomWaypoint`.
- **`Person`** (`Engine/Person.cs`): a character in the game. It appears as `Faction.leaderPerson`, `NpcPilot.person`, `GamePlayer.person` and `PlayerActiveMessage.SenderPerson`. Avatars are generated for people by `AvatarController`.
- **`Cargo`, `CargoClass`, `CargoTrader`**: `Cargo` is the cargo container component on a unit (`CargoComponent`); the `CargoBayComponent` stores item counts; `CargoClass` is the item definition (price, volume, legality, sprite, whether it is equipment or ore); `CargoTrader` is the trading behaviour of a station or ship.

---

## 3. The main systems

Each part below names the classes to start from. Folder names are relative to `decompiled/Pixelfactor.IP/Pixelfactor/IP/`.

### Space flight and physics

The simulation uses Unity physics through a `Rigidbody` on each `Unit` (`rBody` in `Engine/Unit.cs`). Movement comes from `UnitEngineComponent` in `Engine/UnitComponents/UnitEngineComponent.cs`, which holds the `UnitEngineClass` and the unit `Rigidbody`. `UnitComponentHolder` exposes `get_EngineThrottle`, `set_EngineThrottle`, `get_CurrentMaxSpeed` and capacitor charge.

Piloting logic lives in `Engine/NpcPilot.cs`: `SetDesiredBearing`, `SetDesiredBearingFromTargetSectorPosition`, `ClearDesiredBearing`, `UpdateThrottle`, `RequestAvoidUnit`, `StartAvoidTarget`, `StartAvoidMissile`, formation positioning (`SetNavpointToFormationPosition`, `GetFormationSectorPosition`) and turret auto-loading. `Engine/AutoPilot.cs` is a small MonoBehaviour that holds an `NpcPilot controller`; `Engine/AutoPilotGroup.cs` and `Engine/PlayerAutopilotCachedGroupController.cs` handle player autopilot groups.

Visual and audio feedback is handled by `Engine/ActiveUnit.cs` (`ActiveUnit`, `ActiveUnitShip`): draw distance, renderers, cloak outlines, damage particles, thruster audio (`Engine/ActiveUnitFx/ActiveUnitThrusterAudio.cs`), ambient sounds, explosions and `UnitThruster` (`Engine/UnitThruster.cs`).

Sector changes go through `SectorObject.SetSectorAndLocation` and `EngineASX.TryStartSectorTransition`, with jump gates handled by `Engine/Wormhole.cs`, `Engine/Wormholes/WormholeUpdater.cs` and `Engine/ActiveWormhole.cs`. Position helpers include `Engine/SectorPositioner.cs`, `Engine/PhysicsNonOverlappingPositionFinder.cs`, `Engine/UnitOutOfBoundsValidator.cs` and `Engine/UniverseBoundsSettings.cs`.

Player controls: `PlayerInput/InputActionWrapper.cs` wraps input actions; `UI/Screens/Hud/HudScreen.cs` has `AllowPlayerSteering`, `AllowPlayerTargetting`, `AllowPlayerThrottle` and works with `UI/Screens/Hud/HudShipInput.cs` and `UI/Screens/Hud/HudAutoPilotController.cs`. Camera behaviour is in `Engine/HudCamera.cs`, `Engine/PlanetCamera.cs`, `Engine/SkyboxCamera.cs` and `UI/CameraSpectator.cs`.

### Ships and their components

The parts system is in `Engine/UnitComponents/`:

- `ComponentBase.cs` is the base of every installed component: bay, health points, energy supply, user powered flag. `ComponentBay.cs` is a slot on the unit (`BayType`, `Id`, `MaxClass`, `WeaponArc`, `InitialComponentClass`, installed `ComponentBase`).
- `UnitEngineComponent.cs`: engines.
- `ShieldComponent.cs`: shields, with `currentShieldPoints[]` and `ShieldClass`.
- `LaserTurretComponent.cs`, `ProjectileTurretComponent.cs`, `TractorTurretComponent.cs`: weapons and tractor beams, all extending `TurretComponent.cs` (auto fire, charge state, `TurretClass`). `ProjectileTurretComponent` tracks the loaded `ProjectileClass`; `TractorTurretComponent` tracks `tractorTarget`.
- `HyperdriveComponent.cs`: jump drive charge and state.
- `CloakComponent.cs`: cloak progress and `CloakState`.
- `PwrGeneratorComponent.cs` and `CapacitorComponent.cs`: power generation and storage.
- `CargoBayComponent.cs`: cargo items (`Dictionary<CargoClass, int>`), load and value.
- `PassengerModuleComponent.cs`: passenger capacity.

The data assets for these parts are the `...Class` files next to them (`UnitEngineClass`, `LaserTurretClass`, `ProjectileTurretClass`, `ShieldClass`, `TurretClass`, `HyperdriveClass`, `CloakComponentClass`, `CapacitorClass`, `PwrGeneratorClass`, `CargoBayComponent` has no matching class in the list; its `CargoTrader` and bay settings carry the data). `Engine/CompatibleComponents/` decides which components fit which bays. Upgrades and repair live in `Engine/ComponentUpgrades/`, `Engine/CompatibleComponents/`, `Engine/AutoRepairUnit.cs`, `Engine/RepairHelper.cs` and `Engine/ComponentTradeHelper.cs`.

Installed ships are stored in `UnitHangar` (`Engine/UnitHangar.cs`, with `UnitHangarBay`), which holds docked ships and free bays. Ship classes are defined by `UnitClass`; `UnitClasses` is the collection type found on `GameController`.

### Combat

Combat starts from `DestructableUnit` (`Engine/DestructableUnit.cs`): `currentHealth`, `MaxHealth`, `AllowDestruction`, `IsInvulnerable`, the `Damaged` event and damage bookkeeping. `UnitDamageInfo` and `UnitDamagedInfo` style classes (`Engine/UnitDamageInfo.cs`, `Engine/ActiveEffects/`) record hits and effects.

Weapons are split into data and runtime behaviour:

- Data components: `Engine/UnitComponents/TurretComponent.cs`, `LaserTurretComponent.cs`, `ProjectileTurretComponent.cs`, `TractorTurretComponent.cs`, with their `...Class` assets. `Engine/UnitComponents/ShieldComponent.cs` holds shield points.
- Runtime behaviour: `Engine/ActiveTurret.cs` (abstract base: firing state, burst rounds, fire audio, `TurretComponent`, `lastFireTarget`), with `Engine/ActiveLaserTurret.cs` (laser beam, `ActiveLaserState`), `Engine/ActiveProjectileTurret.cs` (spawns `Projectile`), and `Engine/ActiveTractorTurret.cs`.
- Projectiles: `Engine/Projectile.cs` and `Engine/ProjectileClass.cs`; guided missiles use `Engine/Missile.cs` and `Engine/MissileLockController.cs`; countermeasures use `Engine/Countermeasure.cs` and `Engine/CountermeasureClass.cs`.
- Explosions and debris: `Engine/ActiveUnitExplosion.cs`, `Engine/AnimatedUnitExplosion.cs`, `Engine/Explosion.cs`, `Engine/ExplosionClass.cs`, `Engine/DebrisMaker.cs`, `Engine/DebrisSimple.cs`, `Engine/UnitDebris.cs`.
- Damage types and defence: `DamageType.cs`, `ShieldPointData.cs`, `ShieldHitInfo.cs` in `Pixelfactor/IP/` (used by `ActiveLaserTurret`), `Engine/AutoTurrets/` (auto turret modules), `Engine/ActiveEffects/`.

Targeting and threat detection live in `Engine/Npcs/NpcPilotTargetter.cs`, `Engine/Npcs/NpcTargetScanner.cs`, `Engine/Npcs/FleetTargetScanner.cs`, `Engine/TargetScanning/TargetScanUtils.cs`, `Engine/AISpecificTarget.cs`, `Engine/AIGroupHostileTarget.cs`, `Engine/AICombatNavigator.cs`, `Engine/AICombatNavigationMode.cs` and `Engine/AICombatProbabilityCalculator.cs`. `Engine/CombatRatings/` and `UnitClass.CombatRating` supply strength estimates.

Combat rewards and consequences: `Engine/BountyHelper.cs`, `Engine/Factions/Bounty/FactionBountyBoard.cs`, `Engine/Factions/FactionRecentDamageController.cs`, `Engine/RecentAttackType.cs`, `Engine/Factions/FactionAttitude.cs`.

### AI and faction behaviour

Ship-level AI:

- `Engine/NpcPilot.cs` is the main ship controller (target choice, navigation, formation, avoidance, turret management, throttle). Its settings live in `Engine/NpcPilotSettings.cs` and the `NpcPilotBehaviour*Settings.cs` classes; `Engine/Npcs/` has scanner and target helper classes.
- `Engine/Fleet.cs` and the fleet order system drive groups. Order definitions are in `Engine/Fleets/FleetOrders/` (`FleetOrder`, `MoveToOrder`, `MoveToSectorOrder`, `TradeOrder`, `PatrolOrder`, `DockOrder`, `AttackTargetOrder`, `BuildStationOrder`, and many more). Their runtime implementations are in `Engine/AI/ActiveOrders/` (`ActiveFleetOrder` and subclasses such as `ActiveTradeOrder`, `ActiveMoveToSectorOrder`, `ActivePatrolOrder`, `ActiveTransportPassengersOrder`, `ActiveBountyHunterOrder`, `ActiveMineOrder`, `ActiveRepairFleetOrder`) and in `Engine/Fleets/ActiveOrders/` (`ActiveBuildStationOrder`, `ActiveSellShipOrder`, `TradeSearchOperation`, `MineSearchOperation`, and others). `ActiveFleetOrder` is the class to read for how a fleet follows one order.
- `Engine/NpcPathfinding/` (`NpcPathfinder`, `NpcPathfindingController`) and `Engine/Pathfinding/` (`AdvPathfinder`, `UniversePathNode`) handle route finding. `Engine/Wormholes/` and `Engine/SectorNeighbour.cs` supply jump connections.
- `Engine/Fleets/FleetFormations/` (`FleetFormation`, `FleetFormationDesign`, `FleetFormationStyle`) defines group formations.
- `Engine/Factions/FactionFleetComposition.cs`, `FactionShipBuilder.cs` and `FactionShipBuildSettings.cs` decide what a faction builds and puts in fleets.

Faction-level AI:

- `Engine/Factions/FactionAIBase.cs` is the base class. It has `Update`, `UpdateLight`, `UpdateHeavy`, `UpdateHeavyInternal`, `UpdateBuilding`, `OnBuildShips`, `OnBuildStations`, `UpdateExpansion`, `HandleUnitUnderAttack`, `RequestToBuildNewStation`, `OnNewGame`, `OnNewGameFaction`, `RequestHireMercenary` and many more. It owns a `FactionAIStrategy` (`FactionAIStrategyModule.cs`, `FactionAIStrategy.cs`), `FactionAIAttackModule`, `FactionStationBuilder`, `FactionShipBuilder`, `FactionAIUnitsUnderAttackProcessor`, and `FactionAIStrategyItem` entries.
- The concrete AI types all extend `FactionAIBase`: `FactionAIEmpire`, `FactionAITrader`, `FactionAIMiner`, `FactionAIBandit`, `FactionAIOutlaw`, `FactionAIMercenary`, `FactionAIBountyHunter`, `FactionAIExplorer`, `FactionAIEquipmentDealer`, `FactionAIPassengerTransport`, `FactionAIPatroller`, `FactionAIScavenger`, `FactionAIStationBuilder`, `FactionAIStationOwner`. `FactionAIType` (in Common) selects the type.
- Diplomacy: `FactionAttitude`, `FactionRelationSettings`, `FactionOpinionSetter`, `FactionPeaceController`, `FactionWarDeclaration`, `FactionWarDeclarationsController`, `FactionWarRequestHandler`, `FactionWarFriendRequestor`, `FactionWarDeclarationMessageGenerator`, `Engine/Treaties/TreatyBase.cs`, and the `NeutralitySyncer` in `Engine/Core/`.
- Intelligence and discovery: `Engine/Factions/FactionIntel.cs` (`FactionIntel`, `FactionIntelProcessor`, `FactionIntelScanner`), `Engine/Factions/Intel/IntelUniversePathCalculator.cs`, `Engine/Factions/Intel/UniversePath.cs`, `Engine/Factions/DiscoverUnitResult.cs`, `Engine/Claiming/` (`ClaimController`), `Engine/Dialog/AdvDialogController.cs` and `Engine/Broadcasting/Broadcaster.cs`.
- Faction economy and trade routing as used by AI: `Engine/Factions/TradeNetwork/FactionTradeNetwork.cs`, `FactionTradeNetworkBuy`, `Engine/Factions/FactionAITrader.cs`, `Engine/Factions/FactionAIStationOwner.cs`, `Engine/Factions/FactionAIEquipmentDealer.cs`.

### Trade and economy

Trade data:

- `Engine/CargoClass.cs`: item definition: `BasePrice`, `Volume`, `Rarity`, `IsOre`, `IsEquipment`, `IsDeployable`, `IsTraded`, `Legal`, `IsReserved`, `ConstituentCargoClasses`, `RelatedPrefab`, `SpriteName`.
- `Engine/EngineEconomySettings.cs`: global economy tuning: tax rates (`StationMiscTaxRate`, `StationShipSaleTaxRate`), rounding, AI trade search settings, cargo factory price bounds, asteroid yield multipliers and more.
- `Engine/EngineStats.cs` and `Engine/GamePlayerStats.cs`: counters for produced, consumed, bought, sold, mined and trimmed cargo, destroyed units and player progress.
- `Engine/CargoFactory/` (`UnitCargoFactory`, `CargoFactoryProfile`, `CargoFactoryProfileItem`, `CargoFactoryCalculator`, `CargoFactoryItem`): stations that transform input cargo into output cargo.
- `Engine/EngineEconomySettings` also feeds `Engine/CargoTraderPriceSetter.cs` and `CargoTraderPriceValidator.cs`.

Trading at a unit:

- `Engine/CargoTrader.cs`: attached to a unit through `UnitComponentHolder`; caches sold and bought cargo classes, stock levels (`CargoTraderStockLevels`), `GetCargoCountOf`, `HasInfiniteOf`. Stations and traders sell or buy from these sets.
- `Engine/CargoTraderPriceSetter.cs` and `CargoTraderPriceValidator.cs` compute and check prices. `Engine/TraderHeatmap/` and `Engine/TradeRouteCalculator.cs` (`TradeRoute`, `TradeRouteBestLocation`, `TradeRouteCalculatorSortMode`) find trade routes. `Scenarios/TradeRouteScenarioWorld.cs` is a scenario built around trade route scoring.
- UI side: `UI/CargoTradeHelper.cs` has the price and transfer helpers used by the trade screens (`GetSellPrice`, `GetBuyPrice`, `GetMaxSellable`, `GetMaxBuyable`, `BuyMax`, `SellMax`, `DoTransferToPlayerAndExchangeCredits`). `UI/CargoTradeItemScreen.cs`, `UI/Screens/CargoTrade/`, `UI/Screens/CargoTransfer/`, `UI/Screens/CargoPrices/`, `UI/TradeItemListUI.cs` and `UI/DockFacilitiesUI.cs` drive the screens.
- Ship and component sales: `Engine/UnitShipTrader.cs` (`UnitShipTraderProfile`, `UnitShipTraderItem`) and `UI/Screens/ShipBuyScreen.cs`, `UI/ShipTradeScreen.cs`, `UI/ShipTradeItemUI.cs`, `Engine/ShipTrade/ShipTradeHelper.cs`. Component sales use `Engine/UnitComponentTrader.cs`, `UI/Screens/ComponentTrade/ComponentTradeScreen.cs`, `UI/UnitComponentsScreen.cs`, `Engine/CompatibleComponents/` and `Engine/ComponentUpgrades/`.
- Component trading helper: `Engine/ComponentTradeHelper.cs`.
- Cargo leakage and salvage: `Engine/CargoLeakage/CargoLeakageController.cs`, `Engine/Cargos/` (`CargoUpdater`), `Engine/UnitLootData.cs`.
- Faction trading bookkeeping: `Engine/Factions/FactionTransaction.cs`, `Engine/Factions/TradeNetwork/FactionTradeNetwork.cs`, and `EngineASX.OnFactionTraded` / `OnCargoConsumed` hooks.

### Missions and jobs

- `Engine/Mission.cs`: base mission with `Title`, `Objectives`, `Stages`, `MissionGiverFaction`, `MissionRewardCredits`, `MissionProfitCredits`, `CompletionOpinionChange`, `FailureOpinionChange`, `ShowInJournal`, `DynamicMission`, and methods `Init`, `UpdateObjectiveState`, `OnObjectiveComplete`.
- Mission types in `Engine/Missions/`: `BreakdownMission`, `CourierMission`, `DeliverShipMission`, `DestroyUnitsMission`. Specs in `Engine/MissionSpecs/`: `MissionSpec`, `BreakdownMissionSpec`, `CourierMissionSpec`, `DeliverShipMissionSpec`, `DestroyGroupMissionSpec`, with settings classes.
- Generation: `Engine/MissionGenerators/MissionGenerator.cs` is abstract with `GenerateMissionSpec(...)` and `CanGenerateMission(...)`. Its subclasses are `BreakdownMissionGenerator`, `CourierMissionGenerator`, `DeliverShipMissionGenerator`, `DestroyShipsMissionGenerator`. `Engine/MissionManager.cs` holds `missionSpecGenerators`, `MissionTypes` weighting, `RegenerateAllMissionSpecs` and `ReplenishUnitMissions(Unit missionLocationUnit)`. Faction-specific mission specs live on `Faction.missionSpecs`; `Engine/MissionSpecs` is referenced by `Faction`.
- Jobs: the game calls generated mission offers jobs. `JobType` (in Common) has `Courier = 1`, `DeliverShip = 2`, `DestroyGroup = 3`, `Breakdown = 4`. `UI/JobBoardScreen.cs` lists `MissionSpec` entries, shows a description and accepts a mission; `UI/JobBoardList.cs` and `UI/JobBoardListItem.cs` render it. `Model/Jobs/` and `Readers/Helpers/JobReader.cs`, `Writers/Helpers/JobWriter.cs` save them.
- Player-facing missions and messages: `UI/MissionsScreen.cs`, `UI/Screens/ActiveMission/`, `UI/Screens/PlayerMessagesHelper.cs`, `UI/MessagesUI.cs`, `UI/JobBoardScreen.cs`. `Engine/PlayerActiveMessage.cs` is one message (sender unit/person, subject unit, text, timestamp). `Engine/GamePlayer.AddMessage(...)` creates messages; `Engine/MissionManager.cs` and `Engine/Factions/FactionWarDeclarationMessageGenerator.cs` are other message sources.
- Bounties: `Engine/BountyHelper.cs`, `Engine/Factions/Bounty/FactionBountyBoard.cs`, `FactionBountyItem.cs`, `FactionBountySeeder.cs`; `UI/Screens/Bounty/`.
- Mission contracts with worlds: `Engine/EngineActions/` (trigger and dialog actions) and `Engine/Triggers/` drive scenario steps.

### Stations, docking and construction

Station kinds are listed in `Engine/StationPurpose.cs`: `Refinery`, `TradeStation`, `Factory`, `Shipyard`, `Equipment`, `Repair`, `Defence`, `Satellite`, `Bar`, `SectorControl`, `Outpost`, `Scrapyard`. The combos are bit flags on `UnitClass.StationPurpose`.

- Building and placement: `UI/Screens/BuildMode/`, `UI/Screens/BuildModePlacement/BuildModePlacementScreen.cs`, `Engine/StationBuildDistanceValidator.cs`, `Engine/StationDistanceCalculator.cs`, `Engine/StationDistanceCache.cs`, `Engine/StationPostscriptGenerator.cs`, `Engine/Factions/StationBuilding/FactionStationBuilder.cs`, `FactionStationBuildRequestProcessor.cs`, `Engine/Fleets/FleetOrders/BuildStationOrder.cs`, `Engine/Fleets/ActiveOrders/ActiveBuildStationOrder.cs`, `UI/UnitConstructionControllerUI.cs`. `UnitClass` and `UnitComponentHolder` carry the construction state; `Common/ConstructionState.cs` lists the states.
- Docking: `Engine/UnitHangar.cs` (`UnitHangarBay`), `Engine/Fleets/FleetOrders/DockOrder.cs` and `UndockOrder.cs`, `Engine/AI/ActiveOrders/ActiveDockOrder.cs`, `UI/DockUI.cs`, `UI/DockFacilitiesUI.cs`, `UI/DockedShipItemUI.cs`. `Engine/EngineASX` has `AllowPlayerDock`.
- Station services: ship dealer (`UnitShipTrader`), component dealer (`UnitComponentTrader`), cargo market (`CargoTrader`), repair (`Engine/RepairHelper.cs`, `UI/RepairUI.cs`, `Engine/AutoRepairUnit.cs`), rearm (`Engine/Fleets/RearmHelper.cs`, `Engine/Fleets/ActiveOrders/ActiveRearm*`), cargo factory (`Engine/CargoFactory/`), passenger terminal (`PassengerManager`), mission board (`JobBoardScreen`), bar (`Scratchcard` and `Engine/Factions/Npc`, `UI/Screens/Bounty/` and dialog code), sector control (`Engine/Factions/FactionAIStationOwner.cs`; a sector stores its controlling faction in `Sector.controllingFaction`).
- Station placement at world creation: `Engine/WorldPopulation/WorldStationSeeder.cs` and `Engine/WorldSeeding/WorldSeedingLayers/CreateStationsSeeder.cs`, `CreateEmpireFactionsSeeder.cs`, `CreateFleetsSeeder.cs`, `FactionStationBuilder` in `Engine/Factions/StationBuilding/`.

### Passengers

`Engine/PassengerManager.cs` handles passenger contracts and groups across the universe. A `PassengerGroup` (`Engine/PassengerGroup.cs`) has a destination and fare data (`Engine/PassengerFareCalculator.cs`, `Engine/PassengerFareSettings.cs`). Transport is done by the fleet orders `Engine/AI/ActiveOrders/ActiveTransportPassengersOrder.cs` and `Engine/Fleets/FleetOrders/AutonomousTransportPassengersOrder.cs`, and by the faction type `Engine/Factions/FactionAIPassengerTransport.cs`. `UnitComponentHolder` reports `get_PassengerCapacity`, `get_FreePassengerSpace` and `get_PassengerCount`. The UI is `UI/PassengersScreen.cs` and the `PassengersScreen*` list classes.

### World generation, seeding and scenarios

- `Engine/WorldGeneration/WorldBlueprintSectorGenerator.cs` and `WorldBlueprint` (referenced by `GameController.WorldBlueprintToGenerate`) describe how a universe is laid out. `Engine/WorldGeneration/` holds blueprint sector classes and settings. `UI/Screens/UniverseBlueprint/` and `UI/Screens/UniverseBlueprintMap/` display and edit blueprints.
- `Engine/WorldSeeding/WorldSeeder.cs` is the entry point (`SeedWorld`). The layers are in `Engine/WorldSeeding/WorldSeedingLayers/`: `CreateBlueprintSectorsSeeder`, `CreateEmpireFactionsSeeder`, `FactionSeeder`, `CreateFleetsSeeder`, `CreateShipsSeeder`, `CreateStationsSeeder`, `CreatePlanetsSeeder`, `CreateAsteroidsSeeder`, `CreateAsteroidClustersSeeder`, `CreateGasCloudsSeeder`, `CreatePassengersSeeder`, `SpawnPointSeeder`, `AbandonedShipsSeeder`, `AbandonedCargoSeeder`, `AsteroidYieldSeeder`, `BountySeeder`, `FactionIntelSeeder`, `FactionRelationSeeder`, `WorldTraderCargoSeeder`, `ModdedUnitSeeder`, `RandomizedFleetSeeder`, `OrderFleetsSeeder`, `RefreshSectorContentTypeSeeder`, `RenameSectorsSeeder`, `ValidateOwnedUnitsAreReachableSeeder`, `CustomScenarioSeeder`, `SkirmishUniverseGeneratorSeeder` and others. `WorldSeeder` also calls `SeedSpecialLayers`, `SetupFactions`, `PopulateFactionValidTraderTargets` and `SeperateOverlappingUnitsInAllSectors`. `Engine/WorldSeeding/WorldSeederUnitDiscovery.cs` computes what each faction knows after seeding.
- Scenario data and flow: `Engine/ScenarioInfo.cs` (a scenario definition), `Engine/ScenarioLoadData.cs` (what the loader passes to the world), `Engine/UniverseScenarioData.cs`, `Engine/SkirmishScenarioData.cs`, `Engine/UniverseGameTypeInfo.cs`, `Engine/UniverseGameTypeSpawnUnit.cs`, `Engine/UniverseGameType.cs`. The menus are `UI/Screens/UniverseGameType/`, `UI/Screens/UniverseSelect/`, `UI/ScenarioUI.cs`, `UI/Screens/Battles/BattlesScreen.cs`, `UI/Screens/Skirmish/SkirmishSetupScreen.cs` and `UI/Screens/UniverseSandboxSettings/UniverseSandboxSettingsScreen.cs`.
- Scenario worlds: `Scenarios/UniverseWorld.cs`, `SkirmishWorld.cs`, `CustomScenarioWorld.cs`, `WinScenario.cs`; `Scenarios/FactionSpawner.cs` spawns new factions during play; `Scenarios/FactionObjectiveAssigner.cs`; `Scenarios/TurretControllerSpawner.cs`.
- Tutorials: `Scenarios/Tutorials/TutorialShipControls.cs` uses `Action_Hud_ShowSpeech` actions to react to the player's throttle and turn input.
- Random events: `Scenarios/RandomEvents/RandomUniverseEventsController.cs` (timing: `NextEventTime`, `MinTimeBetweenEvents`, `MaxTimeBetweenEvents`) with events `AsteroidYieldEvent`, `NewCargoEvent`, `NewDerilectShip` and `RandomUniverseEvent`. `Scenarios/UniverseEventsNotifier/UniverseEventsNotifierController.cs` reports universe events to the player.
- Sandbox and skirmish settings: `Engine/Sandbox/` (`SandboxSettings`, `SandboxPlayerSettings`, `SandboxSectorCount`), `Engine/SkirmishScenarioData.cs`, `Engine/SkirmishTeamParams.cs`.

### Saving and loading in the UI

The Save and Load actions are on the in-game menu and the main menu. The screens are `UI/Screens/LoadGame/LoadGameScreen.cs` (lists saves, loads, deletes, exports and imports save files) and `UI/OptionsScreen.cs` (options, including display of autosave settings). `UI/Screens/LoadGame/LoadGameHelper.cs` and `SaveGameUtilities` do the header listing. Saving itself is triggered through `EngineIO.Save` (section 4).

### The UI screens

All screens share `ScreenNavigator` and `ScreenBase`. `ScreenNames.cs` lists the scene names. The main screen groups are:

- **Main menus**: `UI/MainMenuScreen.cs` (Quit, Tutorials, Store, News, Continue, Load, Credits, New Game), `UI/Screens/GameMode/GameModeScreen.cs` (Universe, Sandbox, Scenarios, Skirmish, Tutorials, Battles), `UI/Screens/UniverseGameType/UniverseGameTypeScreen.cs`, `UI/Screens/UniverseSelect/UniverseSelectScreen.cs`, `UI/ScenarioUI.cs`, `UI/Screens/Skirmish/SkirmishSetupScreen.cs`, `UI/Screens/Battles/BattlesScreen.cs`, `UI/Screens/LoadGame/LoadGameScreen.cs`, `UI/Screens/Options/` and `UI/OptionsScreen.cs`, `UI/Screens/KeyBindings/`, `UI/Screens/HelpSystem/`, `UI/CreditsUI.cs`. `UI/Screens/GameMode/GameModeScreen` navigates to these with methods such as `NavigateToUniverse`, `NavigateToUniverseSandbox`, `NavigateToScenarios`, `NavigateToSkirmish`, `NavigateToTutorials` and `NavigateToBattles`.
- **In-flight HUD**: `UI/Screens/Hud/HudScreen.cs` and the rest of `UI/Screens/Hud/` (`HudCamera`, `HudComponentManager`, `HudTargetController`, `HudScanner`, `HudAutoScanner`, `HudViewOptions`, `HudShipInput`, `HudAutoPilotController`, target selection, shield and hull indicators, missile lock buttons, quick tractor). `UI/CurrentUnitUI.cs`, `UI/HudTargetUI.cs`, `UI/SectorDisplayIcons.cs` and `UI/HUDScannerDisplay/` support it.
- **Maps**: `UI/Screens/UniverseMap/UniverseMapScreen.cs` and its `UniverseMapItemUI`, `UniverseMapConnectionItem`, `UniverseMapZoomer`, and `UI/Screens/SectorMap/` (`SectorMap`, `SectorMapSceneDrawer`, `SectorMapCurrentTargetController`).
- **Fleet and property management**: `UI/Screens/PropertyScreen.cs` and `UI/Screens/Property/PropertyUnitPopupMenu.cs`, `UI/Screens/Fleets/FleetsScreen.cs`, `UI/Screens/OrdersScreen.cs` with `UI/Screens/OrdersHelper.cs`, `UI/Screens/Orders/AdvancedOrdersController.cs` and `StanceSettingsController.cs`, `UI/Screens/NewFleetOrder/`, `UI/Screens/FleetSettings/`, `UI/Screens/FleetOrders/`, `UI/Screens/FleetFormations/`, `UI/Screens/FleetCargo/`.
- **Factions and diplomacy**: `UI/FactionsScreen.cs` and `UI/Screens/Factions/`, `UI/Screens/FactionSettings/`, `UI/Screens/FactionTransactions/`, `UI/Screens/BuySectorIntel/` and `BuySectorIntelConfirm/`. These show `Faction` data and intel.
- **Unit and ship screens**: `UI/UnitInfoUI.cs`, `UI/Screens/UnitInfo/`, `UI/UnitComponentsScreen.cs`, `UI/ComponentInfoUI.cs`, `UI/ComponentInfoGenerator.cs`, `ShipStatsGenerator`, `UI/Screens/ShipScan/`, `UI/Screens/UnitCargo/`, `UI/Screens/ShipTrader/`, `UI/Screens/UnitClassPicker/`, `UI/Screens/UnitPicker/`, `UI/Screens/RenameUnit/`.
- **Trade screens**: `UI/CargoTradeItemScreen.cs`, `UI/Screens/CargoTrade/`, `UI/Screens/CargoTransfer/`, `UI/Screens/CargoPicker/`, `UI/Screens/MultiCargoPicker/`, `UI/Screens/CargoPrices/`, `UI/Screens/ComponentTrade/`, `UI/Screens/ShipTrader/`, `UI/ShipTradeScreen.cs`, `UI/ShipTradeItemUI.cs`, `UI/Screens/ShipBuyScreen.cs`, `UI/DockFacilitiesUI.cs`, `UI/DockUI.cs`.
- **Missions and messages**: `UI/MissionsScreen.cs`, `UI/Screens/ActiveMission/`, `UI/JobBoardScreen.cs`, `UI/MessagesUI.cs`, `UI/MessageUI.cs`, `UI/Screens/MessageBox/` (the dialog box screen used by `UIController.ShowMessageBox`).
- **Ship building and variants**: `UI/Screens/CreateUnitVariant/` (`CreateUnitVariantScreen`, `CreateUnitVariantComponentsScreen`, `CreateUnitVariantCargoScreen`, `ManageUnitVariantsScreen`), `Engine/CustomUnitVariants/` (`CustomUnitVariantHelper`, `CustomUnitVariantIO`).
- **Sandbox and testing**: `UI/Screens/UniverseSandboxSettings/UniverseSandboxSettingsScreen.cs`, and the God Mode set in `UI/Screens/Test/` (`GodModeScreen`, `GodModeGeneralOptions`, `GodModeAdvancedOptions`, `GodModeDiplomacyOptions`, `GodModeIntelOptions`, `GodModeScenarioOptions`, `SpawnOptions`, `EditUnitScreen`, and many small button controllers). Access is tied to `GameController.GodModeRequiredProduct` and `GameController.get_IsGodModePurchased` (property `IsGodModePurchased`).
- **Store**: `UI/Screens/StoreScreen.cs`; see section 5.

### Audio

- Music: `MusicPlayer/SimpleMusicPlayer.cs` is a track queue with fade in and out (`EnqueueTrack`, `ClearAllTracksWithFadeOut`, `PlayTrack`), using `Track.cs`, `PlayingTrack.cs` and `TrackFinishMode.cs`. `Engine/EngineMusicPlayerController.cs` chooses tracks: scenario music, combat music (`Engine/EngineMusic/CombatTrack.cs`), sector tracks (`SectorTrack.cs`) and jukebox tracks (`JukeboxTrack.cs`). `Engine/EngineMusic/` holds the track settings.
- Ambient sound: `Engine/AmbientSounds/EngineAmbientSoundManager.cs` and `AmbientSound.cs`; `Engine/DockAmbientSoundPlayer.cs`; `Engine/ActiveUnitFx/ActiveUnitThrusterAudio.cs`; `Engine/Pooling/FadeOutAudioSource.cs`; `Engine/AutoRecycleAudioSource.cs`.
- UI and event sound: `UI/ButtonSound.cs`, `UI/ToggleSound.cs`, `UI/Screens/ToggleGroupButtonSoundsController.cs`, `UI/Screens/Hud/HudTargetChangeSoundPlay.cs`, `UI/MissileLockAudioController.cs`. `Engine/Settings/GameAudioSettings.cs` stores audio options. `EngineASX` holds many audio clips and prefabs (`JumpGateEnterAudioSourcePrefab`, `EnterShipAudioClip`, `BuySellAudioClip`, `CargoCollectAudioSource`, and more).
- Spoken lines: `Engine/SpeechModel.cs` (not voice audio; it is the model for the short pilot lines shown in the HUD dialog panel: queue, timing, source text). `UI/SpeechModelSelector.cs` chooses the speech model. `Engine/EngineActions/Action_Hud_ShowSpeech.cs` and `Action_Hud_ClearSpeech.cs` play them from scripted events.

### Other notable systems

- **Communications and dialogs**: `Engine/Dialog/AdvDialogController.cs`, `AdvDialogMessage`, `IDialogEventHandler`, `DialogEventHandler`; `Engine/DialogController.cs` (the older dialog controller); the trigger and action system in `Engine/Triggers/` and `Engine/EngineActions/` (each `Action_*` class can `Execute`, `WriteBinary` and `ReadBinary`). These are used by scenario scripts and saved into `ModelAction_*` classes. `ModelAction_*.cs` files in the Model assembly list the action types; `EngineAction` is the base class.
- **Sectors and universe travel**: `Engine/SectorFinder.cs`, `Engine/SectorExtensions.cs`, `Engine/UniverseWorld/` (universe world helpers), `Engine/Pathfinding/` and `Engine/Factions/Intel/IntelUniversePathCalculator.cs` (universe routes), `Engine/Wormholes/` and `Engine/Asteroids` (`Asteroid.cs`, `AsteroidCluster.cs`, `AsteroidClass.cs`, `AsteroidType.cs`, `AsteroidFieldSpawner.cs`), `Engine/GasClouds/GasCloudController.cs`.
- **Player progression**: `Engine/GamePlayer.cs` (XP, level, visited units), `Engine/PilotRankings/` (`PilotRank`, `PilotRankingSystem`), `Engine/WealthLevels.cs`, `Engine/GamePlayerStats.cs`.
- **Input settings and controls**: `PlayerInput/InputActionWrapper.cs`, `UI/Screens/KeyBindings/`, `Engine/GameSettings.cs`, `Engine/Settings/` (gameplay, audio, video, HUD camera, performance settings classes).
- **Hints and help**: `Hints/`, `UI/Screens/HelpSystem/`.
- **Scratchcard mini feature**: `Scratchcard/ScratchcardSeller.cs`, `Scratchcard/Model/` (`ScratchcardGenerator`, `ScratchcardDrawer`, `ScratchcardPrize`, `ScratchcardSetup`) and `Scratchcard/UI/` (`ScratchcardScreen`, `ScratchcardOverlay`, `ScratchcardPrizeItem`, `ScratchcardBuyButton`). It is tied to `ScratchcardSeller` stations. The exact gameplay rules are in `ScratchcardGenerator` and `ScratchcardDrawer`; read those classes if needed.
- **Mercenaries**: `Mercenaries/MercenarySettings.cs`, `MercenaryHireDurationSetting.cs`, `Engine/Factions/FactionAIMercenary.cs`, `FactionAIBase.RequestHireMercenary`.
- **Version info**: `Versioning.cs` (static class in the root namespace of `Pixelfactor.IP`), used in `WorldBase.OnNewGameStarting`.

---

## 4. The save system in detail

The save system has four layers. From the outside in:

1. **`EngineIO`** (`Pixelfactor.IP/Pixelfactor/IP/Engine/SaveGame/EngineIO.cs`) owns files, versions, validation and backups.
2. **Importers and exporters** (`SaveGameModelExporter`, `SaveGameModelImporter170` in `Engine/SaveGame/`) convert between live engine objects and the `SavedGame` data model.
3. **The model** (`Pixelfactor.IP.SavedGames.V2.Model`) is a snapshot of a game: `SavedGame` and its `Model*` objects.
4. **The binary serializers** (`Pixelfactor.IP.SavedGames.V2.BinarySerialization`) write and read that model.

### The V2 model

`SavedGame` (`decompiled/Pixelfactor.IP.SavedGames.V2.Model/Pixelfactor/IP/SavedGames/V2/Model/SavedGame.cs`) is the root. Its fields are:

- `Header` (`ModelHeader`), `MissionLog`
- `People` (`List<ModelPerson>`), `Sectors`, `Factions`, `PatrolPaths`, `Units` (`List<ModelUnit>`), `Fleets`, `FleetSpawners`, `Missions`
- `Player` (`ModelPlayer`), `CurrentHudTarget` (`ModelUnit`), `ScenarioData` (`ModelScenarioData`), `Moons`, `SeedOptions`, `TriggerGroups`, `EngineData`, `DitchedUnitsToBeCleanedUp`, `PlayerUnitFleetSettingItems`, `PlayerDefaultFleetSettings`, `TractorerDataItems`, `Claims`, `Dialog`.

`ModelHeader` carries the save metadata: `SaveVersion`, `GameVersion`, `CreatedVersion`, `IsAutoSave`, `TimeStamp`, `ScenarioInfoId`, `GlobalSaveNumber`, `SaveNumber`, `HavePlayer`, `PlayerSectorName`, `PlayerName`, `Credits`, `NetWorth`, `FactionName`, `Permadeath`, `GameStartDate`, `SecondsElapsed`, `ScenarioTitle`, `ScenarioAuthor`, `ScenarioAuthoringTool`, `ScenarioDescription`.

The important model classes are:

- `ModelSector`: `Id`, `Name`, `MapPosition`, `Description`, `GateDistanceMultiplier`, `RandomSeed`, `BackgroundRotation`, light rotations/colours, `CustomAppearance`.
- `ModelUnit`: `Id`, `Seed`, `Class` (`ModelUnitClass`), `Sector`, `Position`, `Rotation`, `Faction`, `CargoData`, `DebrisData`, `ShipTraderData`, `ProjectileData`, `AsteroidData`, `Name`, `ShortName`, `ComponentUnitData`, `HealthData`, `IsInvulnerable`, `AvoidDestruction`, `TotalDamagedReceived`, `PassengerGroups`, `WormholeData`, `Jobs`, `ActiveData`, `Radius`, `Mass`, `CustomClassName`.
- `ModelFleet`: `Id`, `Name`, `Position`, `Rotation`, `Sector`, `Faction`, `HomeBase`, `ExcludeFromFactionAI`, `FleetSettings`, `OrdersCollection`, `IsActive`, `Npcs`, `Seed`, `Strategy`, `FormationId`.
- `ModelFaction`: `Id`, `HomeSector`, `HomeSectorPosition`, `GeneratedNameId`, `GeneratedSuffixId`, `CustomName`, `CustomShortName`, `Credits`, plus relations, stats, AI and settings data.
- `ModelPlayer`, `ModelPlayerStats`, `ModelPlayerMessage`, `ModelPlayerDelayedMessage`, `ModelPlayerWaypoint`, `ModelPlayerFleetSettings`, `ModelPlayerUnitFleetSettings`, `ModelPlayerFleetSettingsCombined`.
- `ModelComponentUnitData` and its items (cargo, cloak state, component health, dock data, factory data, mod data, shield health), `ModelComponentBayMap`, `ModelComponentClass`, `ModelComponentBayType`, `ModelComponentBayUpgrade`.
- Order data in `Model/FleetOrders/`: `ModelFleetOrder`, `ModelFleetOrderCollection`, and many `ModelActive*Order` and `Model*Order` classes such as `ModelActiveMoveToSectorOrder`, `ModelActiveTradeOrder`, `ModelDockOrder`.
- Mission and job data: `ModelMission`, `ModelMissionObjective`, `ModelMissionStage`, `ModelCourierMission`, `ModelDeliverShipMission`, `ModelBreakdownMission`, `ModelDestroyUnitsMission` (the mission classes are in the `Missions/` subfolder) and `ModelJob` (in the `Jobs/` subfolder).
- Trigger, action and dialog data: `ModelTriggerGroup`, `ModelTrigger`, `ModelAction` and its `ModelAction_*` subclasses, `ModelDialog`, `ModelDialogStage`, `ModelDialogOption`, `ModelDialogMessage`.
- Scenario and engine data: `ModelScenarioData`, `ModelSeedOptions`, `ModelEngineData`, `ModelFactionSpawner`, `ModelFleetSpawner`, `ModelCustomUnitVariant`, `ModelClaim`, `ModelDitchedUnit`, `ModelMoon`, `ModelTractorerDataItem`.

The model classes use object references (`ModelSector Sector`, `ModelFaction Faction`, `ModelUnit Class`) plus integer `Id` fields. The reader fills dictionaries by id and then links the objects.

### The binary serializer

`Constants.cs` defines `HeaderDateFormat = "yyyy-MM-dd HH-mm-ss"`. `BinaryReaderExtensions` and `BinaryWriterExtensions` add helpers such as `ReadVersion`, `WriteVersion`, `WriteStringOrEmpty`.

The current classes:

- `Writers/HeaderWriter.cs`: `Write(BinaryWriter, ModelHeader)`. It writes the save header in this order: `SaveVersion`, `GameVersion`, `CreatedVersion` (each via `WriteVersion`), `IsAutoSave`, the timestamp as a string formatted with the header date format, `ScenarioInfoId`, `GlobalSaveNumber`, `SaveNumber`, `HavePlayer`, `PlayerSectorName`, `PlayerName`, `Credits`, `FactionName`, `NetWorth`, `Permadeath`, `GameStartDate` as a string, `ScenarioTitle`, `ScenarioAuthor`, `ScenarioAuthoringTool`, `ScenarioDescription`.
- `Readers/HeaderReader.cs`: `Read(BinaryReader)` builds a `ModelHeader` from the same fields. Older header readers (`HeaderReader1720`, `HeaderReader2019`, `HeaderReader2043`) handle older layouts.
- `Writers/SaveGameWriter.cs`: `Write(BinaryWriter, ISavedGame, Action<string> logger)` and `WriteToPath(SavedGame, path)` write the whole model. The code logs section markers such as `"[Sectors]"`, `"[HUD]"` and other status strings. Section helpers in `Writers/Helpers/` write fleet orders, missions, jobs, spawned fleet data, sector targets, component cargo, faction AI and custom trade routes.
- `Readers/SaveGameReader.cs`: `Read(BinaryReader)` returns `ISavedGame`; `ReadFromPath(path)` opens the file and calls `Read`. The reader builds lookup dictionaries (`unitsById`, `sectorsById`, `factionsById`, `fleetsById`, `missionsById`, `peopleById`, and others), reads sections, and then resolves links (dialog option stage links, claims, trigger groups, actions, and so on). Helper readers in `Readers/Helpers/` handle the same sections as the writer helpers.

There is no compression and no encryption in the save code: it uses `System.IO.File.OpenRead`/`OpenWrite` with `BinaryReader`/`BinaryWriter` directly. The file extension and the `"SaveGames"` directory name and `"backup"` suffix are defined in `SaveGameUtilities` (the extension field is `Extension`, the backup extension `BackupExtension`). Because the values are static fields set in `.cctor`, read `Engine/SaveGame/SaveGameUtilities.cs` if you need the exact text.

Versioned readers exist for save formats from 1.7.21 onward. `EngineIO.GetBackwardsCompatibleReader` selects them by version: `SaveGameReader2051` for versions above 2.0.50, `SaveGameReader2043` for 2.0.43 and above, `SaveGameReader2019` for 2.0.18 and above, `SaveGameReader2017` for 2.0.17 and above, `SaveGameReader2016` for 2.0.11 and above, `SaveGameReader2004` for 2.0.4 and above, `SaveGameReader2003` for 2.0.3 and above, `SaveGameReader2000` for 1.7.30 and above, `SaveGameReader1726` for 1.7.26 and above, `SaveGameReader1725` for 1.7.25 and above, and `SaveGameReader1721` for 1.7.21 and above. `SaveGameUtilities.LoadHeader` similarly picks `HeaderReader2043`, `HeaderReader2019` or another header reader by version, and uses `LegacySaveGameHeaderReader` (`ReadHeader160`, `ReadHeader162`) for very old files.

### Writing a save

The game calls `EngineIO`:

- `EngineIO.SaveVersion` is initialised in `.cctor` as `new Version(2, 0, 59)` and `MinCompatibleSaveVersion` as `new Version(1, 7, 21)`.
- `EngineIO.Save(engine, out errorMessage)` saves through validation. `SaveWithValidation(engine, saveFileName, isAutoSave, out errorMessage)` calls `Validate` and `TryExportSavedGame`. `TryExportSavedGame` builds a `SavedGame` through `SaveGameModelExporter.Export(engine)` and an `EngineSaveGameHeader` through `ExportHeader`.
- `SaveToFile` ensures the save directory exists, backs up an existing file, opens `BinaryWriter` on `File.OpenWrite(savePath)`, creates `HeaderWriter` and `SaveGameWriter`, calls `Write` and logs "Saving complete...".
- `AutoSave(engine)` is the autosave path. `WorldBase.AutoSaveGameIfRequired` and `TimedAutosaver` / `AutoSaveSettings` trigger it, and `EngineIO.TryDeletePreviousSaveFileWhenPermadeath` removes the previous file when permadeath is on.

`SaveGameModelExporter` (`Engine/SaveGame/SaveGameModelExporter.cs`) is the runtime-to-model converter. Its `Export(EngineASX)` method calls many private `Export...` methods (claims, tractor units, fleet settings, ditched units, engine data, seed options, moons, scenario data, factions, fleets, units, people, dialogs, triggers, missions, fleet spawners, bounty boards, jobs, passengers, and more). It fills dictionaries such as `unitsById`, `sectorsById`, `factionsById`, `fleetsById`, `peopleById` so that cross references become model objects.

### Reading a save

1. The load list is built from file headers only: `SaveGameUtilities.LoadHeader(savePath)` reads the version and then the header with the right `HeaderReader`, returning an `EngineSaveGameHeader`. `FindSavedGameHeaders`, `CanFindHeaders`, `GetMostRecentSaveGame` and `GetOrderedSaveGames` use it. `LoadGameScreen` shows those headers.
2. `ScenarioLoaderUI.TryLoadScenario(EngineSaveGameHeader)` creates a `ScenarioLoadData` with `FullSaveGamePath` and loads the world scene (see section 2).
3. `WorldBase.OnLoadGame` calls `EngineIO.LoadAndImport(savePath, engine)`.
4. `LoadAndImport` calls `LoadOnly(savePath, out version)`, which reads the version, picks the reader with `GetSaveGameReader(version)` and calls `Read`. It then picks an importer with `GetSaveGameImporter(version)` and calls `Import(savedGame, engine)`.
5. The only importer class is `SaveGameModelImporter170` (`Engine/SaveGame/SaveGameModelImporter170.cs`), used for versions from 1.7.5 onward. `Import` turns `SavedGame` models into live objects and runs fix-up passes: `FixUpUnitMaxHealths`, `ImportDialogOwners`, `ImportDialog`, `ImportDialogOptionTargetLinks`, `ImportClaims`, `RepopulateTradeRouteEstimatedQuantities`, `FixNpcsPilottingInvalidUnits`, `RechargeComponents`, `ImportTractoringUnits`, `FixUpInvalidCargo`, `FixUpAIOrdersWithInfiniteMaxDuration`, `EnsureNpcPeopleDestroyedWhenKilled`, `FixUpMissingPowerGenerators`, `FixUpMissingComponents`, `ImportDefaultPlayerFleetSettings`, `ImportPlayerUnitFleetSettings`, `ImportDitchedUnits`, `ImportEngineData`, `ImportTriggerGroups`, and more. These passes exist because the model is a snapshot and the live engine has invariants that must hold.

`EngineIO.IsSaveVersionCompatible` decides whether a save version is inside the supported range. `EngineSaveGameHeader` has `get_IsOlderVersion` and `get_CanBeLoaded`; `MainMenuScreen.ContinueGame` uses `SaveGameUtilities.CanFindHeaders` and `get_CanBeLoaded` to enable the Continue button.

The code does not reconstruct types from reflection; every model field is read explicitly in `SaveGameReader` and every live object is rebuilt explicitly in `SaveGameModelImporter170`. When a field is added to the model, both the writer and the reader and the importer change together. Comparing `SaveGameReader1721` with `SaveGameReader` side by side shows how the format grew.

---

## 5. Online and platform-specific code

### In-app purchases

Purchase code is in `Pixelfactor.IP/billing/`, `Pixelfactor.IP/billing/UnityIAP/`, `Pixelfactor.IP/UI/IAP/` and `Pixelfactor.IP/UI/Screens/PurchasesStore/`. The classes are:

- `IPProduct` (`billing/IPProduct.cs`): one product, a MonoBehaviour asset with `Id`, `InternalDescription`, `Name`, `FullDescription`, and `get_IsPurchased()` (which asks `Products.HasProduct(this)`). Product ids and names are data on these assets in the game's prefabs and scenes, so they do not appear in this repository.
- `IPurchaser` (`billing/IPurchaser.cs`): the store interface: `Init`, `Dispose`, `BuyProductID`, `RestorePurchases`, `TryGetPriceText`, `get_Products`, `get_IsInitialised`, `get_InitializationFailureResult` and events (`PurchaseMade`, `Initialised`, `PurchasesRestored`, `InitialisationFailed`).
- `PurchaserBridge` (`billing/PurchaserBridge.cs`): the MonoBehaviour held by `GameController.PurchaseBridge`. It holds `Products` (`IPProduct[]`), `InitialisePurchaser`, `AnyProductsUnpurchased` and `CreatePurchaser`. `CreatePurchaser` adds a purchaser component to its GameObject. The assembly also contains `UnityPurchaser` and `MockPurchaser`; which one `CreatePurchaser` adds cannot be read from the pseudocode because the shared generic `AddComponent<object>` hides the concrete type, and the scene may also set the component in the inspector. Read `CreatePurchaser` and the prefab if you need the exact choice.
- `UnityPurchaser` (`billing/UnityIAP/UnityPurchaser.cs`): the real store implementation. It implements Unity's `IStoreListener` and `IPurchaser`, builds a `ConfigurationBuilder` with `StandardPurchasingModule.Instance()`, adds each product with `ConfigurationBuilder.AddProduct`, calls `UnityPurchasing.Initialize`, and implements `OnInitialized`, `OnInitializeFailed`, `ProcessPurchase`, `OnPurchaseFailed`, `BuyProductID`, `TryGetPriceText` and `RestorePurchases`. The log strings in the class show its steps, for example "Purchasing product asychronously: '{0}'", "ProcessPurchase: PASS. Product: '{0}'" and "OnPurchaseFailed: FAIL...".
- `MockPurchaser` (`billing/MockPurchaser.cs`): a fake purchaser for tests or editor use. It implements the same interface, has a synthetic price text "Buy (Free)", and `Init`/`RestorePurchases`/`BuyProductID` bodies are short.
- `Products` (`billing/Products.cs`): a static registry backed by `Pixelfactor.IP.ZFrame.ZPlayerPrefs`. `HasProduct(id)` reads an int preference (1 means owned), `SetHasProduct(id, bool)` writes it, and `get_IAPEnabled()` returns 1 (true) in this build.
- `StoreScreen` (`UI/Screens/StoreScreen.cs`): the store screen. It has banners in a `ScrollRect`, a Restore Purchases button, a Google Play help button, a loading widget, and listens to `Purchaser_Initialised`, `Purchaser_InitialisationFailed`, `Purchaser_PurchaseMade` and `Purchaser_PurchasesRestored`. Its texts include "Failed to initialize the store. Please contact support", "Purchases were restored successfully" and "An unknown error occured while attempting to restore purchases".
- `PurchaseBanner` (`UI/Screens/PurchasesStore/PurchaseBanner.cs`) and `StoreButtonBuyProduct` (`UI/Screens/PurchasesStore/StoreButtonBuyProduct.cs`): show one product with a buy button, purchased indicator and price text (`TrySetPriceText`), and call `BuyProductID`.
- `StoreButton` (`UI/StoreButton.cs`) opens the store screen.
- `RequiredProductItem` (`UI/IAP/RequiredProductItem.cs`): shows "Requires {0} pack" or "Requires {0} packs" or "Unlocked" for a list of `RequiredProducts`.
- `IAPInGameMessageGenerator` (`billing/IAPInGameMessageGenerator.cs`): on a new game it creates an in-game message about a restricted product ("Restricted Ship Access") and searches for a unit that sells it (`AttemptToFindSellerOfProduct`). It turns a paid product into an in-game objective/message.
- Product gating in the game code: `GameController.GodModeRequiredProduct` (with `Products.HasProduct(...)`) gates God Mode, `UnitClass.RequiredProduct` gates ship classes, and `UniverseGameTypeScreen.HasAllRequiredProductsForSelectedItem` blocks starting a game type until its required products are owned. `GameController` also has `StoreDefaultColor` and `StorePurchasedColor` for the store button colors.

The only network-capable code found in the game assemblies is Unity IAP inside `UnityPurchaser`. No HTTP client, web request, socket or custom server code was found in `Pixelfactor.IP` or `Pixelfactor.IP.Android`. `MainMenuScreen` has a `NewsButton` and the game data has a `NewsScene` screen name, but the button handler is not present in the parts we read; the screen itself would be a scene in the build.

### The Android assembly and Android-specific helpers

`Pixelfactor.IP.Android.dll` has two classes: `AndroidDisplayMetrics` and the empty compiler `<Module>` class. `AndroidDisplayMetrics` (`decompiled/Pixelfactor.IP.Android/Pixelfactor/IP/Android/AndroidDisplayMetrics.cs`) is a static class that exposes `Density`, `DensityDPI`, `HeightPixels`, `WidthPixels`, `ScaledDensity`, `XDPI`, `YDPI`, and computed `PhysicalHeight`/`PhysicalWidth`. Its `GetMetrics` method checks `Application.platform == 11` (Android), then uses `UnityEngine.AndroidJavaClass` and `AndroidJavaObject` to call into Java: `com.unity3d.player.UnityPlayer.currentActivity`, `getWindowManager`, `getMetrics`, and fields on `android.util.DisplayMetrics` (`density`, `densityDpi`, `heightPixels`, `widthPixels`, `scaledDensity`, `xdpi`, `ydpi`). The values are stored in the static backing fields. The game calls it from `GameController` (in the code around `GetMetrics`, `get_PhysicalHeight`) and from `UI/PhysicalCanvasScaler.cs` to scale the canvas to the physical screen size.

Other platform or device helpers in the main assembly:

- `UI/CustomSafeArea.cs` and `GameController.ApplyUISafeArea` adjust the UI for notches and safe areas using `GameController.UISafeAreaTop` and related fields.
- `GameController` has mobile input settings (`TiltControlEnabled`, `ForceTouchInputEnabled`, `TouchTurnRadius`, `TiltSensitivity`, and defaults such as `DefaultTiltControlEnabled = False`). `UI/AdaptingEventSystemDragThreshold.cs` and `UI/DisableSelectableHighlightOnMobile.cs` adjust touch behaviour.
- Preferences: `Pixelfactor.IP.ZFrame.ZPlayerPrefs` (`ZFrame/ZPlayerPrefs.cs`) and `Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs` (`Assembly-CSharp/Pixelfactor/IP/SecurePlayerPrefs/SPlayerPrefs.cs`) are PlayerPrefs wrappers that encrypt string values with a password/salt and 555 iterations. `ZPlayerPrefs` has `Initialize(password, salt)`, `GetInt`/`SetInt`, `GetFloat`/`SetFloat`, `GetString`/`SetString`, `HasKey`, `DeleteKey`, `DeleteAll`, `Save`, and private `Encrypt`/`Decrypt` using an IV. `Products` uses `ZPlayerPrefs`, and `GameController` saves player settings through preference keys.
- Save file export and import (copying a save file out of or into the save directory) use `Pixelfactor.IP.IO.FileImporter` (`IsImportFileSupported`) and `UI/Screens/LoadGame/LoadGameHelper.cs`; the picker UI itself comes from third-party assemblies that were not decompiled (see `README.md`, skipped assemblies list).

---

## 6. Reading around the hard parts of this dump

This repository holds lifted pseudocode, not compilable C#. The helper scripts (`tools/lifter.py`, `tools/generate.py`) produce a consistent style, and knowing that style makes the code much easier to read.

### Things you will see on almost every line

- **Raw offsets.** `this + 0x40` and `MEM64(x21 + 0x40)` are field reads. When the field belongs to `this` and is declared in that class, the lifter prints its name (`this.TargetSector`). Fields of other objects, inherited fields, and array or list internals stay as raw offsets. Read the class field list at the top of the file to map offsets back to names. For example, `MEM64(x0 + 0xB8)` is frequently a first access to another object's list.
- **Static addresses.** `*(0x3B0B242)` and `MEM32(typeof(SomeClass) + 0xE0)` are static field reads. The first is a raw static address; the second is a class-initialisation guard. When you see `if ((*(0x3B0B242) & 1) != 0) { ... goto L_... } IL2CPP_RUNTIME_CLASS_INIT(typeof(X)); *(0x3B0B242) = 1;`, that is the lazily initialised static constructor state of class `X`. The `goto` dance is the compiler's thread-safe `cctor` check, not game logic. You can usually skip to the label and ignore the first few lines of a method.
- **`IL2CPP_RUNTIME_CLASS_INIT`, `IL2CPP_RUNTIME_CLASS_INIT_SLOW`, `IL2CPP_THROW_NULL_REFERENCE`, `IL2CPP_WRITE_BARRIER`.** These are IL2CPP runtime helpers, not game calls. `IL2CPP_RUNTIME_CLASS_INIT(typeof(X))` forces the static initialiser of a class to run; `IL2CPP_THROW_NULL_REFERENCE(x)` is the engine's null check; `IL2CPP_WRITE_BARRIER` is garbage collector bookkeeping after storing a reference. Ignore them for behaviour.
- **`&slot(...)` and `methodof(...)`.** `&slot("text")` and `&slot(typeof(X))` are entries in the IL2CPP metadata usage tables; the actual value is loaded later by the generated helper or by pointer arithmetic. `"text"` is a string literal. `typeof(X)` is a type usage. `methodof(X.Y)` is a method usage, often used to build delegates or invoke generic methods.
- **`INDIRECT_CALL(target)(args)`.** This is a virtual, interface or delegate call. The target expression is the vtable slot (for example `MEM64(MEM64(obj) + 0x188)`). Match the argument list against the interfaces you know (`IPurchaser`, `ISaveGameReader`, `MonoBehaviour` method slots) or against the `override` methods of subclasses in the same folder. When several subclasses exist, read the subclass you care about directly.
- **`goto` and labels.** Control flow is not reconstructed into `if`, `while`, `for` or `switch`. A block that tests a condition and branches is shown as `if (cond) goto L_...;`. Loops are backward `goto`s. Read labels in address order; the floating-point and integer comparisons are preserved (`<= ?`, `& 1`, `!= 0`). Treat the labels like basic blocks.
- **Switch jump tables.** Some switches appear as `goto MEM64(vtable + 0x...) // indirect jump / switch` with no targets listed in this dump. Two examples are in `WorldBase` and the old header readers. If a switch cannot be followed, look for the corresponding enum (`FactionOrderType`, `MissionType`, `JobType`, `TriggerType`, `ActionType`) and for the reader/writer helpers that handle each case. The reader and writer helpers often contain the same switch in a more readable form.
- **No `try`/`catch` structure.** Exception handling landing pads are not reconstructed. You will see `__cxa_end_catch`, `_Unwind_Resume` and `il2cpp_helper_0xB0E95C` (runtime throw helper) calls at the edges of methods. The normal path is the non-cold sequence of statements. In `EngineIO.LoadAndImport` you can still read the catch strings: "No compatible importer found", "An IO error occured while reading game data" and "An error occured while reading game data".
- **One-line stubs.** Abstract, interface and generic-sharing methods with no native body are shown as `/* no native body (RVA: -1) */`. These are declarations only. Generic sharing also means a concrete call may print the shared type name: `UnityEngine.Object.Instantiate<object>` may really be `Instantiate<GameObject>`, and `List<object>` may really be `List<GameObject>`. Check the surrounding `typeof(...)`/`methodof(...)` usages and field types to recover the real type.
- **Shared helper names.** `il2cpp_helper_0xB0EBB0` and similar hex-named functions are unresolved runtime helpers in the binary. Their behaviour is not documented here. They are usually object allocators, cast checks or exception plumbing; the adjacent calls and `typeof`/`methodof` usages show what they work on.
- **Compiler-generated classes.** Files in `_Global` such as `X.c__DisplayClass...`, `X.<...>d__...` and `X.c` are closures, lambdas and coroutine state machines made by the C# compiler. A coroutine's `MoveNext` is split over labels; the real logic is the sequence of statements between the state dispatch. Empty files such as `<Module>` and compiler helper types (`__StaticArrayInitTypeSize=32`, `__2`) carry no game code.
- **Fields not named.** Inherited fields and fields reached through another object are printed with offsets (`MEM64(x21 + 0x40)`). Remember that `x21` is not always the same object across a basic block; the lifter names argument registers from the signature at calls, and `this` is named inside its own methods. Track `x` register use locally.

### Practical reading order

1. Open `README.md` and `manifest.json` for counts and the list of assemblies that were skipped.
2. For a system, start with the class named in this guide, open its file, and read the fields at the top first. The field list is the data model and is almost always correct, because it comes from `dump.cs`.
3. Jump to the method named in this guide (or a method whose name contains `Init`, `Start`, `Update`, `Export`, `Import`, `Read`, `Write`). Method names come from metadata, so they are the original names except for compiler-generated ones.
4. Use string literals as anchors. Log strings such as `"World loading savegame data from : "{0}""`, `"[Sectors]"`, `"Saving complete..."` and `"Restored purchases"` identify exact code paths.
5. When a call goes through `INDIRECT_CALL`, look up the interface or base class it belongs to and read the implementation in the relevant subclass. For example, `ISaveGameImporter.Import` leads to `SaveGameModelImporter170.Import`; `ISaveGameReader.Read` leads to `SaveGameReader.Read` and its versioned siblings.
6. When a field offset is not named, search the class declaration at the top of the file for the matching `// 0x...` offset. The field lists include offsets for every field of the declaring class.
7. If a value comes from a prefab or a Unity scene (product ids, ship models, UI text, scene names), it cannot be read from this dump, because scenes, prefabs and assets are not in this repository. Scene names are listed in `ScreenNames.cs`; product and unit data are in classes such as `IPProduct` and `UnitClass` and their instances are assets.

### What is not in this repository

The 69 engine, .NET and third-party assemblies were not decompiled (see `README.md` for the list and `manifest.json` under `skipped_assemblies`). That includes `UnityEngine.*`, `Unity.*`, `Unity.TextMeshPro`, `UnityEngine.Purchasing`, `Newtonsoft.Json`, `Fingers`, `SimpleFileBrowser.Runtime`, `CrystalFramework`, `NativeFilePicker.Runtime`, `Imphenzia.SpaceForUnity` and others. When game code calls one of those, the decompiled file shows the call and its arguments but not the implementation. Also not included: game assets, prefabs, scenes, Unity project files and the APK.

### Points where the code is not fully clear

- **Purchaser choice.** `PurchaserBridge.CreatePurchaser` adds a component with a generic `AddComponent<object>` call, so the concrete purchaser type (`UnityPurchaser` or `MockPurchaser`) is not visible in the pseudocode. The component may also be set in the scene.
- **Product ids and names.** They are fields on `IPProduct` assets in the game data, not in code. `GameController.GodModeRequiredProduct` and `UnitClass.RequiredProduct` show which game features are gated, but the product strings are not in this repository.
- **Scene and prefab data.** Screens, ships, stations, system names, dialogue text and UI layout come from Unity scenes and prefabs. Only the code and the string literals in code are here.
- **Some switch jump tables and indirect calls.** Where a `goto MEM64(...) // indirect jump / switch` appears with no table, or an `INDIRECT_CALL` target is a vtable slot, the target list must be recovered by reading the interface or the subclass files. This guide names the likely classes; it does not resolve every switch.
- **Small or data-only classes.** Some classes have only fields and inline getters/setters and no clear role beyond holding configuration (`UniverseGameTypeInfo`, `UniverseGameTypeSpawnUnit`, `ScenarioInfo` fields, `MercenarySettings`). Their behaviour is driven by the code that reads them, which is noted where it was found.

For the technical limits of the lifter (control flow, casts, local types, generic names) see the "Known limits" section in `README.md`.
