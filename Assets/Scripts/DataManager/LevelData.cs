using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CardHolderLevelConfig
{
    public CardColor holderColor;
    public CardColor cardColor;
    public bool mysteryHolder;
    public List<int> mysteryCardIndices = new List<int>();
}

[Serializable]
public class InitialFilledCrateConfig : CardHolderLevelConfig
{
    [Min(0)] public int boardSpawnPointIndex;
}

[Serializable]
public class InitialEmptyCrateConfig
{
    [Min(0)] public int crateSpawnPointIndex;
    public CardColor crateColor;
}
public enum LevelDifficulty
{
    Easy,
    Medium,
    Hard,
    VeryHard
}

[CreateAssetMenu(fileName = "LevelData", menuName = "Color Card Game/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Level Info")]
    [Min(1)] public int levelNumber = 1;
    public LevelDifficulty difficulty = LevelDifficulty.Easy;
    [Min(1)] public int cratesFillToWin = 6;

    [Header("Conveyor Settings")]
    [Min(1)] public int maxConveyorCards = 12;

    [Header("Initial Filled Crates (boardSpawnPoints)")]
    public List<InitialFilledCrateConfig> initialFilledCrates = new List<InitialFilledCrateConfig>();

    [Header("Initial Empty Crates (crateSpawnPoints)")]
    public List<InitialEmptyCrateConfig> initialEmptyCrates = new List<InitialEmptyCrateConfig>();

    [Header("Replacement Filled Crates")]
    public List<CardHolderLevelConfig> replacementHolders = new List<CardHolderLevelConfig>();
    public bool loopReplacementConfigurations = true;

    [Header("Respawn Empty Crate Colors")]
    public List<CardColor> crateColorSequence = new List<CardColor>();
    public bool randomCratesAfterSequence = true;

    public CardHolderLevelConfig GetRepalcementConfig(int replacementIndex)
    {
        if (replacementHolders != null && replacementHolders.Count > 0)
        {
            if (replacementIndex < replacementHolders.Count)
                return Clone(replacementHolders[replacementIndex]);

            if (loopReplacementConfigurations)
                return Clone(replacementHolders[replacementIndex % replacementHolders.Count]);
        }

        if (initialFilledCrates != null && initialFilledCrates.Count > 0)
            return Clone(initialFilledCrates[replacementIndex % initialFilledCrates.Count]);

        return new CardHolderLevelConfig();
    }

    public CardColor GetCrateColor(int sequenceIndex)
    {
        if (crateColorSequence != null && sequenceIndex < crateColorSequence.Count)
            return crateColorSequence[sequenceIndex];

        if (crateColorSequence != null && crateColorSequence.Count > 0 && !randomCratesAfterSequence)
            return crateColorSequence[sequenceIndex % crateColorSequence.Count];

        return (CardColor)UnityEngine.Random.Range(0, 4);
    }

    private CardHolderLevelConfig Clone(CardHolderLevelConfig source)
    {
        return new CardHolderLevelConfig
        {
            holderColor = source.holderColor,
            cardColor = source.cardColor,
            mysteryHolder = source.mysteryHolder,
            mysteryCardIndices = source.mysteryCardIndices != null
                ? new List<int>(source.mysteryCardIndices)
                : new List<int>()
        };
    }
}