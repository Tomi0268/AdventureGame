# AdventureGame

COMP2400 Object-Oriented Programming course project: a console text adventure game written in C#, built incrementally lesson by lesson.

## Prerequisites

- .NET SDK 10.0 or later
- Git

## Build

```powershell
dotnet build
```

## Test

```powershell
dotnet test
```

## Run

```powershell
dotnet run --project src/AdventureGame
```

## Features (Lesson 06)

- Four connected rooms: Entrance, Gallery, Archive, Storage
- `GO <direction>` (NORTH, SOUTH, EAST, WEST), `LOOK`, `TAKE <item>`, `DROP <item>`, `USE <item>`, `OPEN <object>`, `INVENTORY`, `QUIT`
- Collectible items in rooms (Old Coin, Copper Ring, Brass Token, Lamp, Iron Key) that move between rooms and inventory
- Archive is dark: its description and items are hidden, and any well-formed action there (except `QUIT` or going back the way you came) summons a Grue and ends the game
- A Lamp (a specialized Item) sits in the Gallery; carry it and `USE LAMP` to toggle it. A switched-on Lamp, carried or dropped, lights the Archive, and a carried switched-off Lamp can be safely turned back on in the dark. Switching off one Lamp only reports darkness when no other light remains
- Commands are `ICommand` objects (GO, LOOK, TAKE, DROP, INVENTORY, USE, OPEN) that `Program` resolves and runs through the interface; `QUIT` and the Grue rule stay in `Program`
- A locked Iron Door blocks Gallery EAST to Storage. The Iron Key is in the Archive; carrying it and typing `OPEN IRON DOOR` unlocks and opens the door (the key is kept). One shared Door object controls the passage from both sides
- Case-insensitive input with whitespace handling and feedback for invalid commands
- xUnit tests for rooms, items, take/drop, player movement, darkness, the Lamp, doors, command dispatch and input
