# AdventureGame

COMP2400 Object-Oriented Programming course project: a console text adventure game written in C#, built incrementally lesson by lesson.

## Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) or later (check with `dotnet --version`)
- [Git](https://git-scm.com/downloads)

## Clone, build, test and run

Run these commands in a terminal (PowerShell, Command Prompt or Bash). All commands after `cd` run from the repository root.

```powershell
git clone https://github.com/Tomi0268/AdventureGame.git
cd AdventureGame
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

| Step | What it does | Expected result |
|---|---|---|
| `git clone` | Downloads the repository | An `AdventureGame` folder |
| `dotnet restore` | Downloads the NuGet packages (xUnit) | `Restore complete` |
| `dotnet build` | Compiles the game and the test project | `Build succeeded` with 0 errors |
| `dotnet test` | Runs the xUnit test suite | `Passed!` with 0 failed |
| `dotnet run --project src/AdventureGame` | Starts the game in the console | The Entrance room description and a `>` prompt |

Type commands at the `>` prompt, for example `GO EAST`, `LOOK` or `MAP`. Type `QUIT` to leave.

## Repository layout

| Path | Contents |
|---|---|
| `AdventureGame.slnx` | Solution file |
| `src/AdventureGame/` | Console game project and source code |
| `tests/AdventureGame.Tests/` | xUnit test project |
| `demos/` | Scripted, repeatable play-throughs |
| `RTM.md` | Requirement Traceability Matrix (GDD requirement to code, tests and demos) |

## Features

- Seven rooms: Entrance, Gallery, Archive, Storage and Cellar are connected from the start; Workshop appears only after the Lever is pulled, and Inner Hall lies east of Workshop
- `GO <direction>` (NORTH, SOUTH, EAST, WEST), `LOOK`, `TAKE <item>`, `DROP <item>`, `USE <item>`, `OPEN <object>`, `INTERACT <object>`, `INVENTORY`, `MAP`, `QUIT`
- Collectible items in rooms (Old Coin, Copper Ring, Brass Token, Lamp, Iron Key) that move between rooms and inventory
- Archive is dark: its description and items are hidden, and any well-formed action there (except `QUIT` or going back the way you came) summons a Grue and ends the game
- A Lamp (a specialized Item) sits in the Gallery; carry it and `USE LAMP` to toggle it. A switched-on Lamp, carried or dropped, lights the Archive, and a carried switched-off Lamp can be safely turned back on in the dark. Switching off one Lamp only reports darkness when no other light remains
- Commands are `ICommand` objects (GO, LOOK, TAKE, DROP, INVENTORY, USE, OPEN, INTERACT, MAP) that `Program` resolves and runs through the interface; `QUIT` and the Grue rule stay in `Program`
- An unlocked but closed Wooden Door leads from Entrance SOUTH to a small Cellar; `OPEN WOODEN DOOR` opens it without a key
- A locked Iron Door blocks Gallery EAST to Storage. The Iron Key is in the Archive; carrying it and typing `OPEN IRON DOOR` unlocks and opens the door (the key is kept). One shared Door object controls the passage from both sides
- A noncollectible Lever in Storage: `INTERACT LEVER` connects Storage NORTH to Workshop once; repeating it changes nothing. Room displays show the Lever as inactive or activated
- A Goblin in Workshop guards the EAST exit to Inner Hall. The first `GO EAST` blocks you and leaves you Wounded; a second one defeats you and ends the game. Other exits stay usable while Wounded, and LOOK or INVENTORY never trigger it
- Bonus `MAP` command: draws the rooms you have visited on a compass grid (`*` = you are here, `?` = unexplored neighbor, `#` = closed door). The Workshop only appears after the Lever is pulled. Like other gameplay commands, MAP in unlit darkness summons the Grue
- Case-insensitive input with whitespace handling and feedback for invalid commands
- `USE <item> [ON <target>]`: each Item decides its own use. A Potion in Workshop heals a Wounded Player and is consumed; a Weapon in Storage defeats the Goblin with `USE WEAPON ON GOBLIN`, which opens the EAST exit. Ordinary Items report that they cannot be used
- A locked Treasure Chest in Inner Hall opens with the Chest Key (`OPEN TREASURE CHEST`) and releases the Treasure into the room. Taking the Treasure wins the game; opening alone does not. OPEN and INTERACT now work through the `IOpenable` and `IInteractable` interfaces
- xUnit tests for rooms, items, take/drop, player movement, darkness, the Lamp, doors, the Lever, the Goblin, Potion and Weapon, the Treasure Chest and victory, the MAP command, command dispatch and input

## Repeatable demo play-throughs

The `demos/` folder holds one scripted command file per Baseline Demonstration group. Each runs from a fresh game, so the output is identical every time:

```powershell
# Bash, Command Prompt
dotnet run --project src/AdventureGame < demos/1-successful-adventure.txt

# PowerShell (does not support <)
Get-Content demos/1-successful-adventure.txt | dotnet run --project src/AdventureGame
```

| Script | Demonstrates |
|---|---|
| `1-successful-adventure.txt` | Doors, key, Lamp, Lever, Goblin wound and recovery with the Potion, Weapon, Chest and Treasure victory |
| `2-grue-defeat.txt` | Dark Archive, safe rejection of bad input, then a Grue defeat |
| `3-goblin-defeat.txt` | Wound, then defeat by a second Goblin attack |
| `4-commands-and-objects.txt` | Unknown and malformed commands, unsupported targets, locked and closed doors |
| `5-world-state-persistence.txt` | Lever, Goblin and Chest state persisting after repeated actions |
| `6-quit.txt` | Voluntary `QUIT` |
| `7-map.txt` | Bonus `MAP` command as the dungeon is explored and the Lever opens the Workshop |

You can also play interactively with `dotnet run --project src/AdventureGame` and type the commands yourself.
