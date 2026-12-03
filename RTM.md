# Requirement Traceability Matrix

This matrix traces every stable requirement in the Adventure Game GDD (Game Bible v1.7.0) to the code that implements it, the automated tests that verify it, and the demo scripts in `demos/` that show it during play.

Paths are relative to the repository root. Source files are in `src/AdventureGame/` and tests are in `tests/AdventureGame.Tests/`.

**Status key:** **Verified** means the requirement is implemented, covered by passing xUnit tests, and shown in a demo play-through.

**Last verified:** `dotnet build` with 0 errors, `dotnet test` with 110 of 110 passing, and all seven demo scripts run with `dotnet run`.

## Functional requirements

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 Dungeon Rooms | Verified | `Room.cs` (`Connect`, `GetNeighbor`), dungeon built in `Program.Main`. Tests: `RoomTests`, `RoomConnectionTests`. Demo: `1-successful-adventure.txt` | Seven rooms: Entrance, Gallery, Archive, Storage, Workshop, Inner Hall, Cellar. Connections are always reciprocal. |
| AGB-FR-002 Room Description | Verified | `Program.ShowRoom`, `LookCommand.cs`, `GoCommand.Execute`. Tests: `DoorTests.RoomDisplay_ShowsDoorButConcealsUnlitArchive`, `LeverTests.DisplayAndInventory_UseCorrectObjectCategories`. Demo: `1-successful-adventure.txt` | Shows the description, exits, items, doors, mechanisms, creatures and chest whenever the player enters a room or uses LOOK. |
| AGB-FR-003 Movement | Verified | `Player.TryMove`, `GoCommand.cs`. Tests: `PlayerTests`, `DoorTests.TryMove_RejectsClosedDoorWithoutChangingReturnDirection`. Demo: `1-successful-adventure.txt` | A closed door blocks its exit until it is opened. |
| AGB-FR-004 Invalid Movement | Verified | `Player.TryMove` (unsupported direction, missing exit, closed door, Goblin guard). Tests: `PlayerTests.TryMove_MissingExitPreservesLocation`, `PlayerTests.TryMove_UnsupportedDirectionPreservesLocation`. Demo: `4-commands-and-objects.txt` | The player stays in the room and sees `You remain in <room>.` |
| AGB-FR-005 Dark Rooms | Verified | `Room.IsLit`, `Program.HasLight`, `Program.ShowRoom`. Tests: `DarknessStateTests`, `LampTests.SwitchedOffLampOnFloorOrInAnotherRoom_DoesNotLightADarkRoom`, `GoblinTests.UnlitRoom_ConcealsRegisteredGoblinFromPlayerDisplay`. Demo: `2-grue-defeat.txt` | The Archive is dark. Only a switched-on Lamp in the same room, carried or dropped, lights it. |
| AGB-FR-006 Grue Hazard | Verified | Grue check in `Program.Main` (before `ICommand.Execute`), `ICommand.DescribeInterruptedAttempt`. Tests: `GrueCommandTests` (23 scenarios), `MapTests.Map_InUnlitDarknessSummonsGrue`. Demo: `2-grue-defeat.txt` | Safe exceptions: returning through the entry exit, turning on a carried switched-off Lamp, QUIT, and malformed or unknown input. |
| AGB-FR-007 Lamp Effect | Verified | `Lamp.cs` (`TryUse` override, `IsOn`). Tests: `LampTests`, `GrueCommandTests.Lamp_ReactivationInArchive_RequiresLookForRoomRedisplay`, `GrueCommandTests.DroppedActiveLamp_PreservesLightAndPermitsTakeButNotUncarriedUse`. Demo: `1-successful-adventure.txt` | Turning the Lamp on does not redisplay the room. TAKE and DROP keep its switch state. |
| AGB-FR-008 Room Items | Verified | `Room.PlaceItem`, `Room.Items` (read-only view). Tests: `ItemTests` | A room can hold zero or more items. |
| AGB-FR-009 Take Item | Verified | `Player.TryTake`, `TakeCommand.cs`. Tests: `TakeTests.TryTake_CarriesOriginalItemsFromDifferentRooms`. Demo: `1-successful-adventure.txt` | Multi-word names such as `OLD COIN` are supported. |
| AGB-FR-010 Inventory | Verified | `Player.Inventory`, `InventoryCommand.cs`, `Program.ShowInventory`. Tests: `TakeTests.RetainedReadOnlyViews_ReflectCompletedTransfers`. Demo: `1-successful-adventure.txt` | The player can carry several items. |
| AGB-FR-011 Drop Item | Verified | `Player.TryDrop`, `DropCommand.cs`. Tests: `TakeTests.TryDrop_PersistsThroughTravelAndCanBeRetaken`. Demo: `5-world-state-persistence.txt` | |
| AGB-FR-012 Use Item | Verified | `UseCommand.cs` calls the virtual `Item.TryUse`. Tests: `ItemUseTests.VirtualUse_SelectsLampOverrideAndOrdinaryItemFallback`. Demo: `1-successful-adventure.txt` | The item must be carried. Ordinary items report that they cannot be used. |
| AGB-FR-013 Different Item Behavior | Verified | `Lamp.TryUse`, `Potion.TryUse` and `Weapon.TryUse` override `Item.TryUse`. Tests: `ItemUseTests`, `GrueCommandTests.Items_*`. Demos: `1-successful-adventure.txt`, `4-commands-and-objects.txt` | Lamp toggles. Potion heals a Wounded player and is consumed, but is kept when Healthy. `USE WEAPON ON GOBLIN` removes the Goblin. Lamp and Potion reject an `ON` target. |
| AGB-FR-014 Locked Objects | Verified | `Door.cs` (locked Iron Door, unlocked but closed Wooden Door), `TreasureChest.cs`. Tests: `DoorTests`, `TreasureChestTests.Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey`. Demo: `1-successful-adventure.txt` | The chest and the Iron Door start locked. The Wooden Door starts closed but unlocked. |
| AGB-FR-015 Compatible Keys | Verified | `Door.TryOpen`, `TreasureChest.TryOpen` (match the key by reference). Tests: `DoorTests.TryOpen_RequiresExactCarriedKeyAndDoesNotConsumeIt`. Demos: `1-successful-adventure.txt`, `4-commands-and-objects.txt` | The Iron Key opens only the Iron Door and the Chest Key opens only the chest. Keys are never consumed. |
| AGB-FR-016 Openable Objects | Verified | `IOpenable` interface, implemented by `Door` and `TreasureChest`. `OpenCommand.cs`, `Room.FindOpenable`. Tests: `DoorTests.UnlockedDoor_OpensWithoutAKey`, `TreasureChestTests.Room_FindOpenableRetainsIronDoorAndFindsTheChest`. Demo: `1-successful-adventure.txt` | Opening something that is already open reports `already open` and changes nothing. |
| AGB-FR-017 Interaction | Verified | `IInteractable` interface, `Lever.cs`, `InteractCommand.cs`. Tests: `LeverTests`, `InteractableTests`. Demo: `5-world-state-persistence.txt` | The Lever connects Storage NORTH to Workshop once. Pulling it again changes nothing and says so. |
| AGB-FR-018 Room Creatures | Verified | `Room.PlaceGoblin`, `Room.Goblins`, `Room.RemoveGoblin`. Tests: `GoblinTests.Placement_*` | A room can hold zero or more Goblins, each guarding a different exit. |
| AGB-FR-019 Creature Behavior | Verified | `Goblin.cs` (`TryBlockPassage`), Grue rule in `Program.Main`. Tests: `GoblinTests`, `GrueCommandTests` | The Grue follows the darkness rules. The Goblin guards only its designated exit. |
| AGB-FR-020 Creature Consequences | Verified | `Goblin.TryBlockPassage`, `Player.ReceiveGoblinAttack`, `Weapon.TryUse`. Tests: `GoblinTests.GuardedMovement_WoundsThenDefeatsWithoutMoving`, `ItemUseTests.Weapon_DefeatsLocalGoblinAndUnblocksInheritedMovement`. Demos: `1-successful-adventure.txt`, `3-goblin-defeat.txt` | The first attempt wounds a Healthy player. The second defeats a Wounded player. A defeated Goblin is removed. |
| AGB-FR-021 Treasure Chest | Verified | `TreasureChest.cs` (holds the Treasure), placed in Inner Hall. Tests: `TreasureChestTests` | |
| AGB-FR-022 Treasure Access | Verified | `TreasureChest.TryOpen` places the Treasure in the room. Tests: `TreasureChestTests.Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer`, `GrueCommandTests.Treasure_LockedThenReleasedAndTakenEndsGameInVictory`. Demo: `1-successful-adventure.txt` | `TAKE TREASURE` fails until the chest is open. |
| AGB-FR-023 Victory | Verified | `Program.Main` checks `player.Carries(treasure)`. Tests: `TreasureChestTests.VictoryCondition_RequiresTheDesignatedTreasureReference`, `GrueCommandTests.Treasure_OpeningWithoutTakeDoesNotWin`. Demo: `1-successful-adventure.txt` | Opening the chest is not enough. The player wins only by taking the Treasure. |
| AGB-FR-024 Defeat | Verified | `PlayerHealth` enum (Healthy, Wounded, Defeated), `Player.Defeat`, `Player.IsDefeated`. Tests: `GoblinTests.Defeat_TransitionsDirectlyToTerminalHealth`. Demos: `2-grue-defeat.txt`, `3-goblin-defeat.txt` | Grue and Goblin defeats share the same termination check in `Program.Main`. |
| AGB-FR-025 Quit | Verified | `QUIT` handled in `Program.Main`. Tests: `InputTests.NormalizeInput_NullStillMapsToQuit`, `GrueCommandTests`. Demos: `6-quit.txt`, `2-grue-defeat.txt` | QUIT is safe in both lit and dark rooms. End of input is treated as QUIT. |

## Game rules

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-RULE-001 Object Location | Verified | `Room.PlaceItem` and `Room.PlaceChest` reject duplicates, and items are matched by reference. Tests: `ItemTests.Room_StoresOriginalReferencesAndRejectsDuplicatePlacement`, `TreasureChestTests.Room_RejectsWrongOrDuplicateChestPlacement` | The level designer places each object exactly once in `Program.Main`. |
| AGB-RULE-002 Inventory Transfer | Verified | `Player.TryTake` and `Player.TryDrop` move the same object reference. Tests: `TakeTests`. Demo: `5-world-state-persistence.txt` | |
| AGB-RULE-003 State Changes Persist | Verified | State is kept in `Door`, `Lever`, `Room` and `Player` for the whole session. Tests: `GrueCommandTests.Door_UnlockAndRoundTrip_PreserveKeyAndDoorState`, `GrueCommandTests.Lever_PassageAppearsOnlyAfterInteractionAndPersists`. Demo: `5-world-state-persistence.txt` | Taken items, unlocked doors, defeated Goblins and the Lever passage all persist. |
| AGB-RULE-004 Capability Differences | Verified | Each command looks up only the matching capability: `IOpenable` for OPEN, `IInteractable` for INTERACT, `Item` for TAKE. Tests: `InteractableTests`, `LeverTests.InteractCommand_ValidatesGrammarAndFindsLocalLever`. Demo: `4-commands-and-objects.txt` | Example: `INTERACT IRON DOOR` is rejected because a door is not interactable. |
| AGB-RULE-005 Distinct Behavior | Verified | Polymorphism: `Item.TryUse` is overridden by Lamp, Potion and Weapon. `IOpenable.TryOpen` is implemented by Door and TreasureChest. Tests: `ItemUseTests`, `InteractableTests` | |

## Non-functional requirements

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-NFR-001 Text Interface | Verified | Console loop in `Program.Main` | Runs with `dotnet run --project src/AdventureGame`. |
| AGB-NFR-002 Clear Feedback | Verified | Every command prints a result message. Tests: the console-output assertions in `GrueCommandTests` | |
| AGB-NFR-003 Robust Input Handling | Verified | `Program.NormalizeInput`, `ICommand.HasValidArguments`, `UseCommand.TryParseArguments`. Tests: `InputTests`, `GrueCommandTests.UnknownVerbInDarkness_IsRejectedAndRetreatStillWorks`. Demo: `4-commands-and-objects.txt` | Input is case-insensitive, whitespace is trimmed, and blank lines, unknown verbs and malformed commands are handled without crashing. |
| AGB-NFR-004 Deterministic Demonstration | Verified | `demos/1-...` to `demos/7-...` give the same output on every run | Fed to the game with input redirection, as shown in `README.md`. |
| AGB-NFR-005 Buildability | Verified | `AdventureGame.slnx`, `.csproj` files, `README.md` (clone, restore, build, test, run) | Targets .NET 10. Needs no packages beyond xUnit. |
| AGB-NFR-006 Context-Sensitive Narrative Feedback | Verified | `DescribeInterruptedAttempt()` in each `ICommand` class. Tests: `GrueCommandTests.InterruptedCommands_KeepTheirNarrationAndSkipNormalEffects`. Demo: `2-grue-defeat.txt` | Each verb has its own Grue narration, and none of it reveals hidden contents. |

## Bonus: Dungeon Map Feature

| Requirement | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| BONUS MAP command | Verified | `MapCommand.cs` (`ICommand`), `DungeonMap.cs` (grid layout and drawing), `Player.VisitedRooms` and `Player.HasVisited`. Tests: `MapTests` (10 tests). Demo: `7-map.txt` | Draws the rooms the player has visited on a compass grid. `*` marks the current room, `?` marks unexplored neighbors, and `#` marks closed doors. The Workshop appears only after the Lever is pulled. MAP is an ordinary gameplay command, so it summons the Grue in unlit darkness. |
