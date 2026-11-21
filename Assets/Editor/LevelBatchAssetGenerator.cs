#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class LevelBatchAssetGenerator
{
    private struct LevelSpec
    {
        public int level;
        public LevelDifficulty diff;
        public int colors;
        public int cratesToWin;
        public int beltCap;
        public int emptySlots;
        public int boardSlots;
        public int mysteryCount;

        public LevelSpec(int l, LevelDifficulty d, int c, int w, int cap, int e, int b, int m)
        {
            level = l; diff = d; colors = c; cratesToWin = w;
            beltCap = cap; emptySlots = e; boardSlots = b; mysteryCount = m;
        }
    }

    [MenuItem("Tools/Color Card Game/Generate Levels 1-200")]
    public static void Generate200Levels()
    {
        string folderPath = "Assets/Levels";
        if (!AssetDatabase.IsValidFolder(folderPath))
            Directory.CreateDirectory(folderPath);

        List<LevelSpec> allSpecs = new List<LevelSpec>(200)
        {
            // Levels 1-20 (Max 4 Colors)
            new(1,  LevelDifficulty.Easy,     2, 4,  16, 2, 4,  0),
            new(2,  LevelDifficulty.Easy,     2, 5,  16, 2, 4,  0),
            new(3,  LevelDifficulty.Easy,     3, 6,  15, 2, 5,  0),
            new(4,  LevelDifficulty.Medium,   3, 7,  14, 3, 5,  0),
            new(5,  LevelDifficulty.Hard,     3, 8,  12, 3, 6,  0),
            new(6,  LevelDifficulty.Easy,     4, 6,  15, 3, 6,  0),
            new(7,  LevelDifficulty.Medium,   4, 8,  14, 3, 6,  1),
            new(8,  LevelDifficulty.Medium,   4, 8,  13, 3, 6,  2),
            new(9,  LevelDifficulty.Hard,     4, 9,  12, 3, 7,  2),
            new(10, LevelDifficulty.VeryHard, 4, 10, 10, 3, 7,  3),
            new(11, LevelDifficulty.Easy,     4, 7,  15, 4, 7,  1),
            new(12, LevelDifficulty.Medium,   4, 8,  14, 4, 7,  2),
            new(13, LevelDifficulty.Medium,   4, 9,  13, 4, 8,  2),
            new(14, LevelDifficulty.Hard,     4, 10, 12, 4, 8,  3),
            new(15, LevelDifficulty.Hard,     4, 11, 11, 4, 8,  3),
            new(16, LevelDifficulty.Easy,     4, 8,  15, 4, 8,  1),
            new(17, LevelDifficulty.Medium,   4, 9,  14, 4, 9,  2),
            new(18, LevelDifficulty.Hard,     4, 10, 12, 4, 9,  3),
            new(19, LevelDifficulty.Hard,     4, 11, 11, 4, 9,  3),
            new(20, LevelDifficulty.VeryHard, 4, 12, 10, 4, 9,  4),

            // Levels 21-30 (Scaling to 5 and 6 Colors)
            new(21, LevelDifficulty.Easy,     5, 8,  16, 4, 8,  1),
            new(22, LevelDifficulty.Medium,   5, 9,  14, 4, 8,  2),
            new(23, LevelDifficulty.Medium,   5, 10, 13, 4, 9,  2),
            new(24, LevelDifficulty.Hard,     5, 11, 12, 4, 9,  3),
            new(25, LevelDifficulty.Hard,     5, 12, 11, 4, 9,  4),
            new(26, LevelDifficulty.Easy,     6, 9,  16, 4, 9,  2),
            new(27, LevelDifficulty.Medium,   6, 10, 14, 4, 9,  2),
            new(28, LevelDifficulty.Hard,     6, 11, 12, 4, 10, 3),
            new(29, LevelDifficulty.Hard,     6, 13, 11, 4, 10, 4),
            new(30, LevelDifficulty.VeryHard, 6, 14, 10, 4, 11, 5),
        };

        // Levels 31-200 (Sawtooth 5-level cycles, scaling up to 8 colors)
        for (int lvl = 31; lvl <= 200; lvl++)
        {
            allSpecs.Add(CreateScaledSpec(lvl));
        }

        try
        {
            AssetDatabase.StartAssetEditing();
            for (int i = 0; i < allSpecs.Count; i++)
            {
                LevelSpec s = allSpecs[i];
                LevelData asset = BuildLevelAsset(s);
                string assetPath = $"{folderPath}/Level_{s.level:000}_{s.diff}.asset";
                AssetDatabase.CreateAsset(asset, assetPath);
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        Debug.Log($"Generated {allSpecs.Count} LevelData assets in {folderPath}!");
    }

    private static LevelSpec CreateScaledSpec(int lvl)
    {
        // Color unlocks: 6 (31-35), 7 (36-45), 8 (46-200)
        int colors = lvl < 36 ? 6 : (lvl < 46 ? 7 : 8);

        // 5-level Sawtooth pattern:
        // x1 = Easy (Relief), x2 = Medium, x3 = Medium/Hard, x4 = Hard, x5 = Hard (or VeryHard every 10th)
        int cyclePos = (lvl - 1) % 5;
        LevelDifficulty diff;
        if (cyclePos == 0) diff = LevelDifficulty.Easy;
        else if (cyclePos == 1) diff = LevelDifficulty.Medium;
        else if (cyclePos == 2) diff = (lvl % 2 == 0) ? LevelDifficulty.Hard : LevelDifficulty.Medium;
        else if (cyclePos == 3) diff = LevelDifficulty.Hard;
        else diff = (lvl % 10 == 0) ? LevelDifficulty.VeryHard : LevelDifficulty.Hard;

        // Crates to win scales gently up to 24 max so late levels stay snappy
        int baseCrates = Mathf.Clamp(11 + (lvl / 15), 11, 20);
        int cratesToWin = diff switch
        {
            LevelDifficulty.Easy => Mathf.Max(9, baseCrates - 2),
            LevelDifficulty.Medium => baseCrates,
            LevelDifficulty.Hard => baseCrates + 2,
            LevelDifficulty.VeryHard => Mathf.Min(24, baseCrates + 4),
            _ => baseCrates
        };

        int beltCap = diff switch
        {
            LevelDifficulty.Easy => 15,
            LevelDifficulty.Medium => 13,
            LevelDifficulty.Hard => 11,
            LevelDifficulty.VeryHard => 10,
            _ => 12
        };

        int emptySlots = 4; // All 4 stands active
        int boardSlots = diff == LevelDifficulty.Easy ? 9 : (diff == LevelDifficulty.Medium ? 10 : 11);

        int mysteryCount = diff switch
        {
            LevelDifficulty.Easy => Mathf.Clamp(cratesToWin / 6, 1, 3),
            LevelDifficulty.Medium => Mathf.Clamp(cratesToWin / 4, 2, 5),
            LevelDifficulty.Hard => Mathf.Clamp(cratesToWin / 3, 3, 7),
            LevelDifficulty.VeryHard => Mathf.Clamp((cratesToWin * 2) / 5, 5, 9),
            _ => 2
        };

        return new LevelSpec(lvl, diff, colors, cratesToWin, beltCap, emptySlots, boardSlots, mysteryCount);
    }

    private static LevelData BuildLevelAsset(LevelSpec s)
    {
        LevelData data = ScriptableObject.CreateInstance<LevelData>();
        System.Random rng = new System.Random(s.level * 92821 + 42);

        data.levelNumber = s.level;
        data.difficulty = s.diff;
        data.cratesFillToWin = s.cratesToWin;
        data.maxConveyorCards = s.beltCap;
        data.loopReplacementConfigurations = false;
        data.randomCratesAfterSequence = false;

        // 1. Build balanced crate colors so every active color appears
        List<CardColor> allCrateColors = new List<CardColor>();
        for (int i = 0; i < s.cratesToWin; i++)
        {
            CardColor col = (i < s.colors)
                ? (CardColor)i
                : (CardColor)rng.Next(0, s.colors);
            allCrateColors.Add(col);
        }
        Shuffle(allCrateColors, rng, 0);

        // 2. Assign initial empty crates + respawn sequence
        data.initialEmptyCrates = new List<InitialEmptyCrateConfig>();
        data.crateColorSequence = new List<CardColor>();

        for (int i = 0; i < allCrateColors.Count; i++)
        {
            if (i < s.emptySlots)
            {
                data.initialEmptyCrates.Add(new InitialEmptyCrateConfig
                {
                    crateSpawnPointIndex = i,
                    crateColor = allCrateColors[i]
                });
            }
            else
            {
                data.crateColorSequence.Add(allCrateColors[i]);
            }
        }

        // 3. Create 1 matching card holder per crate (guarantees solvability)
        List<CardHolderLevelConfig> allHolders = new List<CardHolderLevelConfig>();
        for (int i = 0; i < allCrateColors.Count; i++)
        {
            CardColor cardCol = allCrateColors[i];
            CardColor holderCol = PickHolderColor(cardCol, s.colors, s.diff, rng);

            allHolders.Add(new CardHolderLevelConfig
            {
                cardColor = cardCol,
                holderColor = holderCol,
                mysteryHolder = false,
                mysteryCardIndices = new List<int>()
            });
        }

        // 4. Shuffle based on difficulty pattern
        if (s.diff == LevelDifficulty.Easy)
        {
            int lockCount = Mathf.Min(s.emptySlots, allHolders.Count);
            Shuffle(allHolders, rng, lockCount);
        }
        else if (s.diff == LevelDifficulty.VeryHard)
        {
            allHolders.Reverse();
            Shuffle(allHolders, rng, Mathf.Min(2, allHolders.Count));
        }
        else
        {
            Shuffle(allHolders, rng, 0);
        }

        // 5. Assign mystery holders + partial mystery cards on Hard/VeryHard
        int mysteriesAssigned = 0;
        for (int i = 0; i < allHolders.Count && mysteriesAssigned < s.mysteryCount; i++)
        {
            int targetIdx = (i * 2 + 1) % allHolders.Count;
            if (!allHolders[targetIdx].mysteryHolder)
            {
                allHolders[targetIdx].mysteryHolder = true;
                mysteriesAssigned++;
            }
        }

        if (s.diff >= LevelDifficulty.Hard && s.mysteryCount > 0)
        {
            foreach (var h in allHolders)
            {
                if (!h.mysteryHolder && rng.NextDouble() < 0.25)
                {
                    h.mysteryCardIndices.Add(rng.Next(0, 6));
                    h.mysteryCardIndices.Add(rng.Next(0, 6));
                }
            }
        }

        // 6. Split into initial board holders and replacement holders
        data.initialFilledCrates = new List<InitialFilledCrateConfig>();
        data.replacementHolders = new List<CardHolderLevelConfig>();

        for (int i = 0; i < allHolders.Count; i++)
        {
            if (i < s.boardSlots)
            {
                data.initialFilledCrates.Add(new InitialFilledCrateConfig
                {
                    boardSpawnPointIndex = i,
                    cardColor = allHolders[i].cardColor,
                    holderColor = allHolders[i].holderColor,
                    mysteryHolder = allHolders[i].mysteryHolder,
                    mysteryCardIndices = allHolders[i].mysteryCardIndices
                });
            }
            else
            {
                data.replacementHolders.Add(allHolders[i]);
            }
        }

        return data;
    }

    private static CardColor PickHolderColor(CardColor cardCol, int maxColors, LevelDifficulty diff, System.Random rng)
    {
        if (diff == LevelDifficulty.Easy) return cardCol;

        bool forceMismatch = (diff == LevelDifficulty.VeryHard) ||
                             (diff == LevelDifficulty.Hard && rng.NextDouble() < 0.7) ||
                             (diff == LevelDifficulty.Medium && rng.NextDouble() < 0.35);

        if (!forceMismatch || maxColors < 2) return cardCol;

        CardColor picked;
        do { picked = (CardColor)rng.Next(0, maxColors); }
        while (picked == cardCol);
        return picked;
    }

    private static void Shuffle<T>(List<T> list, System.Random rng, int startIndex)
    {
        for (int i = list.Count - 1; i > startIndex; i--)
        {
            int j = rng.Next(startIndex, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
#endif