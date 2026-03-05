using UnityEngine;

[CreateAssetMenu(fileName ="Level" ,menuName ="Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Level Info")]
    public int levelNumber;

    [Header("Belt Setup")]
    public int activeHolders;
    public int activeCrate;

    [Header("Mechanics")]
    public int[] cascadeGroupIndices;
    public float slidingDistance = 1f;
    public float slidingTime = 0.5f;
}
