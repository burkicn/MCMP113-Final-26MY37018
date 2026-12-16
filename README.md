# Teyvat Wishes - C# Gacha RPG & Pity Simulator (.NET 10 Console)

A menu-driven **.NET 10 C# console application** built for **MCMP113 Introduction to Basic Algorithms and Programming**.

## Features & Course Requirements
- **Main Menu (6 working sections + `0) Exit`):**
  1. **Wish Banner (Submenu):** Single wish, 10-pull, Pull Until 5-Star, Custom Budget Pull, and `0) Back to main menu`.
  2. **Character & Weapon Archive:** Displays owned items, counts, rarity totals, and combat bonuses stored in parallel arrays.
  3. **Domain Monster Battle:** Turn-based RPG waves with normal attacks, Elemental Burst energy, healing, and Primogem rewards.
  4. **Paimon's Bargains:** Salvages duplicate characters/weapons into Starglitter and exchanges them for Primogem packs.
  5. **Pity & Drop-Rate Simulator:** Runs Monte Carlo simulations (`while` loops + arrays) and renders an ASCII probability distribution chart.
  6. **Redeem Cheat / Debug Code:** Supports testing codes (`INFPRIMOS`, `FORCE3`, `FORCE4`, `FORCE5`, `RADIANCE`, `UNLOCKALL`, `RESETCHEATS`).
- **Input Safety (`int.TryParse`):** All menu selections and numeric inputs use `ReadValidatedInt` with `int.TryParse` so invalid input never crashes the application.
- **Custom Methods & Arrays:** Includes modular methods with parameters and return values (`CalculateFiveStarRate`, `RollWishRarity`, `SimulateUntilFiveStar`, `CalculateAttackBonus`, etc.) and parallel arrays (`itemNames`, `itemRarities`, `ownedCounts`, `results`, `buckets`).

## How to Run
```bash
dotnet run
```
