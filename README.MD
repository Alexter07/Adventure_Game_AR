# Adventure Game

## COMP2400 - Object-Oriented Programming

A C# console-based adventure game developed incrementally
through Lessons 01-10.

## Requirements

- .NET 10 SDK
- Git

## Clone and Build

```bash
git clone https://github.com/Alexter07/Adventure_Game_AR.git
cd Adventure_Game_AR
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet run --project src/AdventureGame -c Release
```

## Objective

Explore the dungeon, collect items, overcome obstacles,
defeat the Goblin, unlock the Treasure Chest and recover
the Treasure to achieve victory.

## Commands

| Command | Description |
| --- | --- |
| GO direction | Move between rooms |
| LOOK | Examine the current room |
| TAKE item | Collect an item |
| DROP item | Drop an inventory item |
| INVENTORY | Display carried items |
| USE item | Use an item |
| USE item ON target | Use an item on a target |
| OPEN object | Open a door or chest |
| INTERACT object | Activate a mechanism |
| QUIT | Exit the game |

## Project Structure

- src/AdventureGame - Game source code
- tests/AdventureGame.Tests - xUnit automated tests
- Adventure_Game.slnx - Solution
- RTM.MD - Requirements Traceability Matrix

## Verification

- All ten lessons implemented.
- 98 automated tests passed in Release configuration.
- Complete victory sequence manually verified.

Release configuration was used because Windows Smart App
Control previously blocked Debug test execution.

