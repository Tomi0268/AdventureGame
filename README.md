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

## Features (Lesson 03)

- Three connected rooms: Entrance, Gallery, Archive
- `GO <direction>` (NORTH, SOUTH, EAST, WEST), `LOOK`, `TAKE <item>`, `DROP <item>`, `INVENTORY`, `QUIT`
- Collectible items in rooms (Old Coin, Copper Ring, Brass Token) that move between rooms and inventory
- Archive is dark: its description and items are hidden, and any well-formed action there (except `QUIT` or going back the way you came) summons a Grue and ends the game
- Case-insensitive input with whitespace handling and feedback for invalid commands
- xUnit tests for rooms, items, take/drop, player movement, darkness and input
