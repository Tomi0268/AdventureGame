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

## Features (Lesson 01)

- Three connected rooms: Entrance, Gallery, Archive
- `GO <direction>` (NORTH, SOUTH, EAST, WEST), `LOOK`, `QUIT`
- Case-insensitive input with whitespace handling and feedback for invalid commands
- xUnit tests for rooms, connections, player movement and input
