using System;

namespace GenshinGacha
{
    internal class Program
    {
        private const int WishCost = 160;
        private const int HardPityFiveStar = 90;
        private const int HardPityFourStar = 10;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            RunGame();
        }

        static void RunGame()
        {
            Random rng = new Random();

            // Catalog arrays (parallel arrays storing item names and star ratings)
            string[] itemNames =
            {
                "Raiden Shogun (Electro)",
                "Nahida (Dendro)",
                "Furina (Hydro)",
                "Zhongli (Geo)",
                "Bennett (Pyro)",
                "Xiangling (Pyro)",
                "Xingqiu (Hydro)",
                "Fischl (Electro)",
                "Thrilling Tales (Catalyst)",
                "Harbinger of Dawn (Sword)",
                "Black Tassel (Polearm)",
                "Debate Club (Claymore)"
            };

            int[] itemRarities =
            {
                5, 5, 5, 5,
                4, 4, 4, 4,
                3, 3, 3, 3
            };

            // Player state arrays and counters
            int[] ownedCounts = new int[itemNames.Length];
            int primogems = 3200;
            int starglitter = 0;
            int pity5 = 0;
            int pity4 = 0;
            int totalWishes = 0;

            // Cheat code state
            bool infinitePrimos = false;
            int forcedNextRarity = 0; // 0 = normal RNG, 3 = 3*, 4 = 4*, 5 = 5*
            bool forcedNextRadiance = false;

            bool isRunning = true;

            while (isRunning)
            {
                int leaderIdx = GetActiveLeaderIndex(itemRarities, ownedCounts);
                string leaderName = leaderIdx >= 0 ? itemNames[leaderIdx] : "Traveler (Anemo)";
                int atkBonus = CalculateAttackBonus(ownedCounts, itemRarities);

                PrintHeader("TEYVAT WISHES - GACHA RPG & PITY SIMULATOR (.NET 10 CONSOLE)");
                Console.WriteLine($"Active Leader : {leaderName} (+{atkBonus} ATK / +{atkBonus} HP)");
                Console.WriteLine($"Primogems     : {(infinitePrimos ? "999999 (INF)" : primogems.ToString())}   |   Starglitter: {starglitter}");
                Console.WriteLine($"5* Pity       : {pity5}/{HardPityFiveStar}   |   4* Pity: {pity4}/{HardPityFourStar}   |   Total Wishes: {totalWishes}");
                Console.WriteLine($"Status        : {BuildActiveCheatLabel(infinitePrimos, forcedNextRarity, forcedNextRadiance)}");
                PrintDivider();
                Console.WriteLine("1) Wish Banner (Submenu)");
                Console.WriteLine("2) Character & Weapon Archive (Array Collection)");
                Console.WriteLine("3) Domain Monster Battle (Turn-Based RPG)");
                Console.WriteLine("4) Paimon's Bargains (Salvage Duplicates & Shop)");
                Console.WriteLine("5) Pity & Drop-Rate Simulator (Distribution Chart)");
                Console.WriteLine("6) Redeem Cheat / Debug Code");
                Console.WriteLine("0) Exit");
                PrintDivider();

                int choice = ReadValidatedInt("Select an option (0-6): ", 0, 6);

                switch (choice)
                {
                    case 1:
                        RunWishSubmenu(
                            itemNames, itemRarities, ownedCounts, rng,
                            ref primogems, ref starglitter, ref pity5, ref pity4, ref totalWishes,
                            infinitePrimos, ref forcedNextRarity, ref forcedNextRadiance);
                        break;

                    case 2:
                        ShowArchive(itemNames, itemRarities, ownedCounts);
                        break;

                    case 3:
                        RunBattle(
                            leaderName, ownedCounts, itemRarities, rng,
                            ref primogems, infinitePrimos);
                        break;

                    case 4:
                        RunShop(
                            itemNames, itemRarities, ownedCounts,
                            ref primogems, ref starglitter);
                        break;

                    case 5:
                        RunSimulator(rng);
                        break;

                    case 6:
                        RunCheatMenu(
                            ownedCounts, ref primogems,
                            ref infinitePrimos, ref forcedNextRarity, ref forcedNextRadiance);
                        break;

                    case 0:
                        isRunning = false;
                        Console.WriteLine("\nThanks for playing Teyvat Wishes! Goodbye.");
                        break;
                }
            }
        }

        // =========================================================================
        // SECTION 1: WISH BANNER SUBMENU (At least 3 options + 0) Back)
        // =========================================================================
        static void RunWishSubmenu(
            string[] itemNames,
            int[] itemRarities,
            int[] ownedCounts,
            Random rng,
            ref int primogems,
            ref int starglitter,
            ref int pity5,
            ref int pity4,
            ref int totalWishes,
            bool infinitePrimos,
            ref int forcedNextRarity,
            ref bool forcedNextRadiance)
        {
            bool inWishMenu = true;

            while (inWishMenu)
            {
                double ratePct = CalculateFiveStarRate(pity5) * 100.0;

                PrintHeader("CELESTIA WISH BANNER (SUBMENU)");
                Console.WriteLine("Featured 5* : Raiden Shogun, Nahida, Furina, Zhongli");
                Console.WriteLine($"Primogems   : {(infinitePrimos ? "999999 (INF)" : primogems.ToString())} | 5* Pity: {pity5}/{HardPityFiveStar} | Next 5* Rate: {ratePct:F1}%");
                Console.WriteLine($"Cheat State : {BuildActiveCheatLabel(infinitePrimos, forcedNextRarity, forcedNextRadiance)}");
                PrintDivider();
                Console.WriteLine("1) Single Wish (160 Primogems)");
                Console.WriteLine("2) 10-Pull Wish (1,600 Primogems)");
                Console.WriteLine("3) Pull Until 5-Star (Condition-Controlled Loop)");
                Console.WriteLine("4) Custom Budget Pull (TryParse Limit)");
                Console.WriteLine("0) Back to main menu");
                PrintDivider();

                int choice = ReadValidatedInt("Select wish option (0-4): ", 0, 4);

                switch (choice)
                {
                    case 1:
                    {
                        if (!infinitePrimos && primogems < WishCost)
                        {
                            Console.WriteLine("\n[!] Not enough Primogems! Battle monsters or salvage duplicates.");
                            Pause();
                            break;
                        }

                        int r = ExecuteSingleWish(
                            itemNames, itemRarities, ownedCounts, rng,
                            ref primogems, ref starglitter, ref pity5, ref pity4, ref totalWishes,
                            infinitePrimos, ref forcedNextRarity, 5,
                            out string name, out bool isNew);

                        PrintWishResults(new[] { name }, new[] { r }, new[] { isNew }, 1, ref forcedNextRadiance, rng);
                        Pause();
                        break;
                    }

                    case 2:
                    {
                        if (!infinitePrimos && primogems < WishCost * 10)
                        {
                            Console.WriteLine($"\n[!] Need {WishCost * 10} Primogems for a 10-Pull.");
                            Pause();
                            break;
                        }

                        string[] names = new string[10];
                        int[] rarities = new int[10];
                        bool[] isNewArr = new bool[10];
                        int batchMaxCap = (forcedNextRarity == 3 || forcedNextRarity == 4) ? forcedNextRarity : 5;

                        int i = 0;
                        while (i < 10)
                        {
                            rarities[i] = ExecuteSingleWish(
                                itemNames, itemRarities, ownedCounts, rng,
                                ref primogems, ref starglitter, ref pity5, ref pity4, ref totalWishes,
                                infinitePrimos, ref forcedNextRarity, batchMaxCap,
                                out names[i], out isNewArr[i]);
                            i++;
                        }

                        PrintWishResults(names, rarities, isNewArr, 10, ref forcedNextRadiance, rng);
                        Pause();
                        break;
                    }

                    case 3:
                    {
                        int maxPulls = infinitePrimos ? 90 : primogems / WishCost;
                        if (maxPulls == 0)
                        {
                            Console.WriteLine("\n[!] Not enough Primogems to start wishing!");
                            Pause();
                            break;
                        }

                        string[] names = new string[maxPulls];
                        int[] rarities = new int[maxPulls];
                        bool[] isNewArr = new bool[maxPulls];
                        int count = 0;
                        bool pulledFiveStar = false;

                        while (!pulledFiveStar && (infinitePrimos || primogems >= WishCost) && count < maxPulls)
                        {
                            int r = ExecuteSingleWish(
                                itemNames, itemRarities, ownedCounts, rng,
                                ref primogems, ref starglitter, ref pity5, ref pity4, ref totalWishes,
                                infinitePrimos, ref forcedNextRarity, 5,
                                out names[count], out isNewArr[count]);
                            rarities[count] = r;
                            if (r == 5) pulledFiveStar = true;
                            count++;
                        }

                        PrintWishResults(names, rarities, isNewArr, count, ref forcedNextRadiance, rng);
                        Console.WriteLine(pulledFiveStar
                            ? $"-> Landed a 5-Star in {count} wish(es)!"
                            : $"-> Stopped after {count} wish(es) - out of Primogems (5* pity: {pity5}).");
                        Pause();
                        break;
                    }

                    case 4:
                    {
                        int maxAffordable = infinitePrimos ? 90 : primogems / WishCost;
                        if (maxAffordable == 0)
                        {
                            Console.WriteLine("\n[!] You don't have enough Primogems for even 1 wish.");
                            Pause();
                            break;
                        }

                        int cap = ReadValidatedInt($"Enter max wishes to spend (1-{maxAffordable}): ", 1, maxAffordable);
                        int stopOpt = ReadValidatedInt("Stop early if a 5-Star drops? (1 = Yes, 0 = No): ", 0, 1);
                        bool stopOnFiveStar = (stopOpt == 1);

                        string[] names = new string[cap];
                        int[] rarities = new int[cap];
                        bool[] isNewArr = new bool[cap];
                        int count = 0;
                        bool hitFive = false;
                        int batchMaxCap = (forcedNextRarity == 3 || forcedNextRarity == 4) ? forcedNextRarity : 5;

                        while (count < cap && !(stopOnFiveStar && hitFive))
                        {
                            int r = ExecuteSingleWish(
                                itemNames, itemRarities, ownedCounts, rng,
                                ref primogems, ref starglitter, ref pity5, ref pity4, ref totalWishes,
                                infinitePrimos, ref forcedNextRarity, batchMaxCap,
                                out names[count], out isNewArr[count]);
                            rarities[count] = r;
                            if (r == 5) hitFive = true;
                            count++;
                        }

                        PrintWishResults(names, rarities, isNewArr, count, ref forcedNextRadiance, rng);
                        Console.WriteLine($"-> Budget wish finished ({count} pull(s)). Remaining Primogems: {primogems}.");
                        Pause();
                        break;
                    }

                    case 0:
                        inWishMenu = false;
                        break;
                }
            }
        }

        static void PrintWishResults(
            string[] names,
            int[] rarities,
            bool[] isNew,
            int count,
            ref bool forcedNextRadiance,
            Random rng)
        {
            int highest = 3;
            for (int i = 0; i < count; i++)
            {
                if (rarities[i] > highest) highest = rarities[i];
            }

            bool radiance = forcedNextRadiance || (highest == 5 && rng.NextDouble() < 0.25);
            forcedNextRadiance = false;

            Console.WriteLine();
            PrintDivider();
            if (radiance)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  *** CAPTURING RADIANCE TRIGGERED! GOLDEN ECLIPSE WISH! ***");
                Console.ResetColor();
            }
            else if (highest == 5)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  *** 5-STAR GOLDEN METEOR FALLS FROM CELESTIA! ***");
                Console.ResetColor();
            }
            else if (highest == 4)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("  ** 4-STAR PURPLE SHOOTING STAR! **");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("  * 3-STAR BLUE WISH *");
                Console.ResetColor();
            }
            PrintDivider();

            for (int i = 0; i < count; i++)
            {
                SetRarityColor(rarities[i]);
                string stars = new string('*', rarities[i]);
                string newTag = isNew[i] ? " [NEW!]" : "";
                Console.WriteLine($"  #{i + 1,2}: [{rarities[i]}{stars}] {names[i]}{newTag}");
                Console.ResetColor();
            }
            PrintDivider();
        }

        // =========================================================================
        // SECTION 2: CHARACTER & WEAPON ARCHIVE (Array Traversal & Stats)
        // =========================================================================
        static void ShowArchive(string[] itemNames, int[] itemRarities, int[] ownedCounts)
        {
            PrintHeader("CHARACTER & WEAPON ARCHIVE (ARRAY INVENTORY)");

            int uniqueOwned = 0;
            for (int i = 0; i < itemNames.Length; i++)
            {
                bool owned = ownedCounts[i] > 0;
                if (owned) uniqueOwned++;

                if (owned) SetRarityColor(itemRarities[i]);
                else Console.ForegroundColor = ConsoleColor.DarkGray;

                string status = owned ? $"Owned x{ownedCounts[i]}" : "LOCKED";
                Console.WriteLine($"  {i + 1,2}. [{itemRarities[i]}*] {itemNames[i],-30} | {status}");
                Console.ResetColor();
            }

            int total5 = CountOwnedByRarity(ownedCounts, itemRarities, 5);
            int total4 = CountOwnedByRarity(ownedCounts, itemRarities, 4);
            int total3 = CountOwnedByRarity(ownedCounts, itemRarities, 3);
            int atkBonus = CalculateAttackBonus(ownedCounts, itemRarities);

            PrintDivider();
            Console.WriteLine($"Collection Progress : {uniqueOwned}/{itemNames.Length} unique items unlocked");
            Console.WriteLine($"Total Copies in Bag : 5*: {total5}  |  4*: {total4}  |  3*: {total3}");
            Console.WriteLine($"Domain Battle Bonus : +{atkBonus} ATK / +{atkBonus} Max HP");
            Pause();
        }

        // =========================================================================
        // SECTION 3: DOMAIN MONSTER BATTLE (Turn-Based RPG)
        // =========================================================================
        static void RunBattle(
            string leaderName,
            int[] ownedCounts,
            int[] itemRarities,
            Random rng,
            ref int primogems,
            bool infinitePrimos)
        {
            string[] monsters = { "Hilichurl Fighter", "Pyro Abyss Mage", "Ruin Guard", "Childe (Weekly Boss)" };
            int[] monsterMaxHpBase = { 45, 75, 110, 160 };
            int[] monsterAtkBase = { 8, 12, 16, 22 };
            int[] monsterReward = { 120, 220, 360, 640 };

            int bonus = CalculateAttackBonus(ownedCounts, itemRarities);
            int wave = 1;
            int tier = 0;
            int heroAtk = 18 + bonus;
            int heroMaxHp = 100 + bonus;
            int heroHp = heroMaxHp;
            int burstEnergy = 2;
            const int maxBurstEnergy = 3;

            int enemyMaxHp = monsterMaxHpBase[0];
            int enemyHp = enemyMaxHp;
            int enemyAtk = monsterAtkBase[0];
            int enemyReward = monsterReward[0];
            int bankedPrimogems = 0;

            bool inBattle = true;
            while (inBattle)
            {
                string currentMonster = monsters[tier];
                PrintHeader($"DOMAIN BATTLE - WAVE {wave} (BANKED LOOT: {bankedPrimogems} PRIMOGEMS)");
                Console.WriteLine($"Hero  : {leaderName,-26} | HP: {heroHp}/{heroMaxHp} | ATK: {heroAtk} | Burst Energy: {burstEnergy}/{maxBurstEnergy}");
                Console.WriteLine($"Enemy : {currentMonster,-26} | HP: {enemyHp}/{enemyMaxHp} | ATK: ~{enemyAtk} | Wave Reward: +{enemyReward} Primos");
                PrintDivider();
                Console.WriteLine("1) Normal Attack (+1 Burst Energy)");
                Console.WriteLine("2) Elemental Burst (Requires 2 Burst Energy)");
                Console.WriteLine("3) Eat Sweet Madame (+35 HP)");
                Console.WriteLine("4) Retreat & Keep Banked Loot");
                PrintDivider();

                int action = ReadValidatedInt("Choose combat action (1-4): ", 1, 4);

                if (action == 4)
                {
                    if (!infinitePrimos) primogems += bankedPrimogems;
                    Console.WriteLine($"\nYou retreated safely with {bankedPrimogems} Primogems!");
                    Pause();
                    return;
                }

                if (action == 1)
                {
                    int dmg = rng.Next(15, 23) + (heroAtk - 18);
                    enemyHp = Math.Max(0, enemyHp - dmg);
                    burstEnergy = Math.Min(maxBurstEnergy, burstEnergy + 1);
                    Console.WriteLine($"\n-> {leaderName} strikes {currentMonster} for {dmg} DMG! (+1 Energy)");
                }
                else if (action == 2)
                {
                    if (burstEnergy < 2)
                    {
                        Console.WriteLine("\n[!] Not enough Burst Energy (need 2)! Use Normal Attack first.");
                        continue;
                    }
                    int dmg = rng.Next(34, 48) + (heroAtk - 18) * 2;
                    burstEnergy -= 2;
                    enemyHp = Math.Max(0, enemyHp - dmg);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n-> ELEMENTAL BURST! {leaderName} blasts {currentMonster} for {dmg} DMG!");
                    Console.ResetColor();
                }
                else if (action == 3)
                {
                    int healed = Math.Min(heroMaxHp - heroHp, 35);
                    heroHp += healed;
                    Console.WriteLine($"\n-> Ate Sweet Madame and restored +{healed} HP!");
                }

                // Check if monster defeated
                if (enemyHp <= 0)
                {
                    bankedPrimogems += enemyReward;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"*** VICTORY! {currentMonster} defeated! Banked Loot: {bankedPrimogems} Primogems. ***");
                    Console.ResetColor();

                    int nextChoice = ReadValidatedInt("1) Advance to Next Wave   0) Cash Out & Return to Menu: ", 0, 1);
                    if (nextChoice == 0)
                    {
                        if (!infinitePrimos) primogems += bankedPrimogems;
                        Console.WriteLine($"\nClaimed +{bankedPrimogems} Primogems!");
                        Pause();
                        return;
                    }

                    wave++;
                    tier = Math.Min(wave - 1, monsters.Length - 1);
                    int extraScaling = wave > monsters.Length ? (wave - monsters.Length) : 0;
                    enemyMaxHp = monsterMaxHpBase[tier] + extraScaling * 25;
                    enemyHp = enemyMaxHp;
                    enemyAtk = monsterAtkBase[tier] + extraScaling * 3;
                    enemyReward = monsterReward[tier];
                    continue;
                }

                // Enemy turn
                int enemyDmg = Math.Max(1, enemyAtk + rng.Next(-3, 4));
                heroHp = Math.Max(0, heroHp - enemyDmg);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"<- {currentMonster} counterattacks for {enemyDmg} DMG!");
                Console.ResetColor();

                if (heroHp <= 0)
                {
                    int kept = bankedPrimogems / 2;
                    if (!infinitePrimos) primogems += kept;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n[DEFEATED] You fell in Wave {wave}! Kept half of banked loot (+{kept} Primogems).");
                    Console.ResetColor();
                    Pause();
                    inBattle = false;
                }
            }
        }

        // =========================================================================
        // SECTION 4: PAIMON'S BARGAINS (Duplicate Salvage & Shop)
        // =========================================================================
        static void RunShop(
            string[] itemNames,
            int[] itemRarities,
            int[] ownedCounts,
            ref int primogems,
            ref int starglitter)
        {
            bool inShop = true;
            while (inShop)
            {
                int dupGains = 0;
                for (int i = 0; i < ownedCounts.Length; i++)
                {
                    if (ownedCounts[i] > 1)
                    {
                        int extra = ownedCounts[i] - 1;
                        int val = itemRarities[i] == 5 ? 10 : (itemRarities[i] == 4 ? 4 : 1);
                        dupGains += extra * val;
                    }
                }

                int maxPacks = starglitter / 2;

                PrintHeader("PAIMON'S BARGAINS - DUPLICATE EXCHANGE SHOP");
                Console.WriteLine($"Primogems: {primogems}  |  Starglitter: {starglitter}  |  Salvageable Duplicates: +{dupGains} Starglitter");
                Console.WriteLine("Rates: 5* Dup = 10 Glitter | 4* Dup = 4 Glitter | 3* Dup = 1 Glitter | 2 Glitter = 160 Primos");
                PrintDivider();
                Console.WriteLine($"1) Salvage All Extra Duplicates (+{dupGains} Starglitter)");
                Console.WriteLine($"2) Buy 160-Primogem Packs (Affordable: {maxPacks} pack(s))");
                Console.WriteLine("0) Back to main menu");
                PrintDivider();

                int choice = ReadValidatedInt("Select shop option (0-2): ", 0, 2);

                if (choice == 1)
                {
                    if (dupGains == 0)
                    {
                        Console.WriteLine("\n[!] You have no extra duplicate copies to salvage.");
                    }
                    else
                    {
                        for (int i = 0; i < ownedCounts.Length; i++)
                        {
                            if (ownedCounts[i] > 1) ownedCounts[i] = 1;
                        }
                        starglitter += dupGains;
                        Console.WriteLine($"\n-> Salvaged all duplicates for +{dupGains} Starglitter!");
                    }
                    Pause();
                }
                else if (choice == 2)
                {
                    if (maxPacks == 0)
                    {
                        Console.WriteLine("\n[!] You need at least 2 Starglitter to buy a 160-Primogem pack.");
                        Pause();
                    }
                    else
                    {
                        int packs = ReadValidatedInt($"How many packs to buy (1-{maxPacks})? ", 1, maxPacks);
                        starglitter -= packs * 2;
                        primogems += packs * WishCost;
                        Console.WriteLine($"\n-> Exchanged {packs * 2} Starglitter for +{packs * WishCost} Primogems!");
                        Pause();
                    }
                }
                else
                {
                    inShop = false;
                }
            }
        }

        // =========================================================================
        // SECTION 5: PITY & DROP-RATE SIMULATOR (Monte Carlo Array Analysis)
        // =========================================================================
        static void RunSimulator(Random rng)
        {
            PrintHeader("PITY & DROP-RATE SIMULATOR (MONTE CARLO ARRAY ANALYSIS)");
            int startPity = ReadValidatedInt("Enter starting 5* pity (0-89): ", 0, 89);
            int trials = ReadValidatedInt("Enter number of simulation trials (1-5000): ", 1, 5000);

            int[] results = new int[trials];
            int completed = 0;
            while (completed < trials)
            {
                results[completed] = SimulateUntilFiveStar(startPity, rng);
                completed++;
            }

            int[] buckets = new int[5];
            int sum = 0;
            int minPulls = results[0];
            int maxPulls = results[0];

            for (int i = 0; i < results.Length; i++)
            {
                int p = results[i];
                sum += p;
                if (p < minPulls) minPulls = p;
                if (p > maxPulls) maxPulls = p;

                if (p <= 20) buckets[0]++;
                else if (p <= 40) buckets[1]++;
                else if (p <= 60) buckets[2]++;
                else if (p <= 73) buckets[3]++;
                else buckets[4]++;
            }

            double avgPulls = (double)sum / results.Length;

            Console.WriteLine();
            PrintDivider();
            Console.WriteLine($"Simulation Summary ({trials} trials starting at {startPity} pity):");
            Console.WriteLine($"Min Pulls: {minPulls}  |  Max Pulls: {maxPulls}  |  Average: {avgPulls:F2} pulls (~{avgPulls * WishCost:F0} Primogems)");
            PrintDivider();

            string[] labels =
            {
                " 1 - 20 Pulls (Early) ",
                "21 - 40 Pulls         ",
                "41 - 60 Pulls         ",
                "61 - 73 Pulls         ",
                "74 - 90 Soft/Hard Pity"
            };

            for (int b = 0; b < buckets.Length; b++)
            {
                double pct = (double)buckets[b] / trials * 100.0;
                int barLen = (int)Math.Round(pct / 2.5);
                string bar = new string('#', Math.Max(0, barLen));
                Console.WriteLine($"{labels[b]} | {buckets[b],4} ({pct,5:F1}%) | {bar}");
            }

            PrintDivider();
            Pause();
        }

        // =========================================================================
        // SECTION 6: REDEEM CHEAT / DEBUG CODE
        // =========================================================================
        static void RunCheatMenu(
            int[] ownedCounts,
            ref int primogems,
            ref bool infinitePrimos,
            ref int forcedNextRarity,
            ref bool forcedNextRadiance)
        {
            PrintHeader("REDEEM CHEAT / DEBUG CODE");
            Console.WriteLine("Available codes: INFPRIMOS, FORCE3, FORCE4, FORCE5, RADIANCE, UNLOCKALL, RESETCHEATS");
            Console.Write("Enter code (or press Enter to cancel): ");
            string rawCode = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(rawCode))
            {
                return;
            }

            string feedback = RedeemCheatCode(
                rawCode, ownedCounts,
                ref primogems, ref infinitePrimos, ref forcedNextRarity, ref forcedNextRadiance,
                out bool isError);

            Console.ForegroundColor = isError ? ConsoleColor.Red : ConsoleColor.Cyan;
            Console.WriteLine($"\n{feedback}");
            Console.ResetColor();
            Pause();
        }

        static string RedeemCheatCode(
            string rawCode,
            int[] ownedCounts,
            ref int primogems,
            ref bool infinitePrimos,
            ref int forcedNextRarity,
            ref bool forcedNextRadiance,
            out bool isError)
        {
            string code = rawCode.Trim().ToUpperInvariant();
            isError = false;

            switch (code)
            {
                case "INFPRIMOS":
                case "INFINITE":
                case "PRIMOS":
                case "RICH":
                    infinitePrimos = true;
                    primogems = 999999;
                    return "Infinite Primogems active!";

                case "FORCE3":
                case "GUARANTEE3":
                case "3STAR":
                case "WEAPON":
                    forcedNextRarity = 3;
                    forcedNextRadiance = false;
                    return "Next wish guaranteed: 3* Weapon!";

                case "FORCE4":
                case "GUARANTEE4":
                case "4STAR":
                    forcedNextRarity = 4;
                    forcedNextRadiance = false;
                    return "Next wish guaranteed: 4* Character!";

                case "FORCE5":
                case "GUARANTEE5":
                case "5STAR":
                    forcedNextRarity = 5;
                    forcedNextRadiance = false;
                    return "Next wish guaranteed: 5* Character!";

                case "RADIANCE":
                case "CAPTURING":
                    forcedNextRarity = 5;
                    forcedNextRadiance = true;
                    return "Next wish guaranteed: 5* + Capturing Radiance!";

                case "UNLOCKALL":
                case "ALLITEMS":
                    for (int i = 0; i < ownedCounts.Length; i++)
                    {
                        if (ownedCounts[i] == 0) ownedCounts[i] = 1;
                    }
                    return "Unlocked all 12 items in the Archive!";

                case "RESETCHEATS":
                case "NORMAL":
                    infinitePrimos = false;
                    forcedNextRarity = 0;
                    forcedNextRadiance = false;
                    return "Cheats reset to normal.";

                default:
                    isError = true;
                    return "Invalid code. Try INFPRIMOS, FORCE3, FORCE4, FORCE5, RADIANCE, UNLOCKALL, or RESETCHEATS.";
            }
        }

        // =========================================================================
        // CUSTOM METHODS WITH PARAMETERS & RETURN VALUES + TRYPARSE VALIDATION
        // =========================================================================
        static int ReadValidatedInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine();
                if (int.TryParse(raw, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Invalid input '{raw}': please enter a whole number between {min} and {max}.");
                Console.ResetColor();
            }
        }

        static string BuildActiveCheatLabel(bool infinitePrimos, int forcedNextRarity, bool forcedNextRadiance)
        {
            string primoTag = infinitePrimos ? "INF PRIMOS" : "Normal Primos";
            string nextTag = forcedNextRadiance
                ? "Next: 5* RADIANCE"
                : (forcedNextRarity > 0 ? $"Next: {forcedNextRarity}* Guaranteed" : "Next: Normal RNG");
            return $"{primoTag} | {nextTag}";
        }

        static int GetActiveLeaderIndex(int[] itemRarities, int[] ownedCounts)
        {
            for (int r = 5; r >= 4; r--)
            {
                for (int i = 0; i < ownedCounts.Length; i++)
                {
                    if (ownedCounts[i] > 0 && itemRarities[i] == r)
                    {
                        return i;
                    }
                }
            }
            return -1;
        }

        static double CalculateFiveStarRate(int currentPity)
        {
            int nextPull = currentPity + 1;
            if (nextPull >= HardPityFiveStar) return 1.0;
            if (nextPull >= 74) return Math.Min(1.0, 0.006 + (nextPull - 73) * 0.06);
            return 0.006;
        }

        static int RollWishRarity(int pity5, int pity4, Random rng)
        {
            double roll = rng.NextDouble();
            double fiveStarChance = CalculateFiveStarRate(pity5);
            if (roll < fiveStarChance) return 5;
            if (pity4 + 1 >= HardPityFourStar || roll < fiveStarChance + 0.051) return 4;
            return 3;
        }

        static int PickRandomItemIndex(int rarity, int[] itemRarities, Random rng)
        {
            int matchCount = 0;
            for (int i = 0; i < itemRarities.Length; i++)
            {
                if (itemRarities[i] == rarity) matchCount++;
            }

            int targetMatch = rng.Next(matchCount);
            int seen = 0;
            for (int i = 0; i < itemRarities.Length; i++)
            {
                if (itemRarities[i] == rarity)
                {
                    if (seen == targetMatch) return i;
                    seen++;
                }
            }
            return 0;
        }

        static int CountOwnedByRarity(int[] ownedCounts, int[] itemRarities, int targetRarity)
        {
            int total = 0;
            for (int i = 0; i < ownedCounts.Length; i++)
            {
                if (itemRarities[i] == targetRarity) total += ownedCounts[i];
            }
            return total;
        }

        static int CalculateAttackBonus(int[] ownedCounts, int[] itemRarities)
        {
            int bonus = 0;
            for (int i = 0; i < ownedCounts.Length; i++)
            {
                if (ownedCounts[i] > 0)
                {
                    if (itemRarities[i] == 5) bonus += 8 + Math.Min(ownedCounts[i] - 1, 6) * 2;
                    else if (itemRarities[i] == 4) bonus += 3 + Math.Min(ownedCounts[i] - 1, 6);
                }
            }
            return bonus;
        }

        static int SimulateUntilFiveStar(int startPity, Random rng)
        {
            int currentPity = startPity;
            int pulls = 0;
            bool gotFiveStar = false;

            while (!gotFiveStar)
            {
                pulls++;
                int rarity = RollWishRarity(currentPity, (pulls - 1) % HardPityFourStar, rng);
                if (rarity == 5) gotFiveStar = true;
                else currentPity++;
            }

            return pulls;
        }

        static int ExecuteSingleWish(
            string[] itemNames,
            int[] itemRarities,
            int[] ownedCounts,
            Random rng,
            ref int primogems,
            ref int starglitter,
            ref int pity5,
            ref int pity4,
            ref int totalWishes,
            bool infinitePrimos,
            ref int forcedNextRarity,
            int maxRarityCap,
            out string pulledName,
            out bool isNew)
        {
            if (infinitePrimos)
            {
                primogems = 999999;
            }
            else
            {
                primogems -= WishCost;
            }
            totalWishes++;

            int rarity;
            if (forcedNextRarity >= 3 && forcedNextRarity <= 5)
            {
                rarity = forcedNextRarity;
                forcedNextRarity = 0;
            }
            else
            {
                rarity = Math.Min(maxRarityCap, RollWishRarity(pity5, pity4, rng));
            }

            int index = PickRandomItemIndex(rarity, itemRarities, rng);
            isNew = ownedCounts[index] == 0;
            ownedCounts[index]++;
            pulledName = itemNames[index];

            if (rarity == 5)
            {
                pity5 = 0;
                pity4 = 0;
                if (!isNew) starglitter += 10;
            }
            else if (rarity == 4)
            {
                pity5++;
                pity4 = 0;
                if (!isNew) starglitter += 2;
            }
            else
            {
                pity5++;
                pity4++;
            }

            return rarity;
        }

        // =========================================================================
        // CONSOLE FORMATTING HELPERS
        // =========================================================================
        static void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.WriteLine("========================================================================");
            Console.WriteLine($"  {title}");
            Console.WriteLine("========================================================================");
        }

        static void PrintDivider()
        {
            Console.WriteLine("------------------------------------------------------------------------");
        }

        static void SetRarityColor(int rarity)
        {
            if (rarity == 5) Console.ForegroundColor = ConsoleColor.Yellow;
            else if (rarity == 4) Console.ForegroundColor = ConsoleColor.Magenta;
            else Console.ForegroundColor = ConsoleColor.Cyan;
        }

        static void Pause()
        {
            Console.Write("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
