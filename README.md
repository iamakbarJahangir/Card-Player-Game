<p align="center">
  <img src="docs/cover.jpg" alt="Card Player – card game logic with MVP and unit tests in Unity" width="100%">
</p>

<h1 align="center">Card Player</h1>
<p align="center"><b>Card game logic in Unity and C#, built with the MVP pattern and covered by NUnit tests</b></p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.1-000000?logo=unity&logoColor=white" alt="Unity 6">
  <img src="https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/Pattern-MVP-0EA5E9" alt="MVP">
  <img src="https://img.shields.io/badge/Tests-NUnit-25A162" alt="NUnit tests">
</p>

---

## About the project

A player has stamina and a hand of cards. Each card costs stamina to play. Some cards help the player and some hurt the opponent. The goal of this project is clean, testable game logic: the rules live in plain C# models, a presenter runs them, and unit tests check every rule.

## Card types

| Card | What it does |
|---|---|
| **Dance card** | A normal move card with a stamina cost |
| **Buff card** | Gives the player extra stamina |
| **Taunt card** | Lowers the opponent's stamina |

## Project structure

| Folder | What is inside |
|---|---|
| `Scripts/Interfaces` | `IPlayerModel`, `ICardModel`, `IDanceCardModel`, `IBuffCardModel`, `ITauntCardModel` |
| `Scripts/Abstracts` | `ACardModel` – shared base for all cards |
| `Scripts/Models` | `PlayerModel`, `DanceCardModel`, `SampleBuffCardModel`, `SampleTauntCardModel` |
| `Scripts/Presenters` | `PlayerPresenter` – runs the game rules on the models |
| `Tests/Editor` | `PlayerCardTests` – NUnit tests for the rules |

## Unit tests

Six Edit Mode tests check the core rules:

- `CanPlayCard_WhenEnoughStamina_ReturnsTrue`
- `CannotPlayCard_WhenNotEnoughStamina_ReturnsFalse`
- `PlayCard_ReducesStamina`
- `PlayCard_RemovesCardFromHand`
- `ApplyBuffCard_IncreasesStamina`
- `ApplyTauntCard_DecreasesOpponentStamina`

Run them in Unity from **Window → General → Test Runner → EditMode → Run All**.

## Built with

- Unity 6 (6000.1.3f1)
- C#
- Unity Test Framework (NUnit)

## How to run

1. Clone the repository
   ```bash
   git clone https://github.com/iamakbarJahangir/Card-Player-Game.git
   ```
2. Open the folder in **Unity Hub** with Unity **6000.1.3f1** or newer.
3. Open the **Test Runner** and run the Edit Mode tests.

## Author

**Akbar Jahangir** – Unity Mobile Game Developer
[LinkedIn](https://www.linkedin.com/in/akbarjahangir) · [YouTube](https://www.youtube.com/@akbarjahangirdev) · [Portfolio](https://claude.ai/artifact/E46KJeiCwfFj1VmHad8PPD) · jahangirakbar015@gmail.com
