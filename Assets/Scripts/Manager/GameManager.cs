using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using System;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [Header("Prefabs")]
    [SerializeField] private GameObject filledCardholderPrefab;
    [SerializeField] private GameObject emptyCratePrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] boardSpawnPoints; //11
    [SerializeField] private Transform[] crateSpawnPoints; //4

    [SerializeField] private int totalHoldersToPool = 16;
    [SerializeField] private int[] cascadeGroupIndices = new int[] {0,1,2};
    [SerializeField] private float slidingDistance = 1f,slidingTime =0.5f;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip cardPopSound;
    public AudioClip crateMatchSound;

    private readonly Queue<GameObject> holderPool = new Queue<GameObject>();
    private readonly List<GameObject> allSpawnedHolders = new List<GameObject>();
    private readonly List<GameObject> allSpawnedCrates = new List<GameObject>();
    private GameObject[] activeHoldersOnBoard;
    private int activeHolderCount;
    private LevelData currentLevel;
    private bool levelBuilt;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.InitializeGame();
        }
        else
        {
            Debug.LogError("GameManager: Add a LevelManager to the scene.");
        }
    }
    public void BuildLevel(LevelData level)
    {
        if (level == null) return;
        currentLevel = level;
        levelBuilt = false;

        if (ConveyorController.Instance != null)
        {
            ConveyorController.Instance.ClearConveyor();
            ConveyorController.Instance.ConfigureCapacity(level.maxConveyorCards);
        }

        DOTween.KillAll();
        ClearExistingBoards();

        activeHoldersOnBoard = new GameObject[boardSpawnPoints.Length];
        SpawnCrates();
        SpawnFilledHolders();

        levelBuilt = true;
    }
    private void ClearExistingBoards()
    {
        holderPool.Clear();

        foreach (GameObject holder in allSpawnedHolders)
        {
            if (holder != null)
                Destroy(holder);
        }
        allSpawnedHolders.Clear();

        foreach (GameObject crate in allSpawnedCrates)
        {
            if (crate != null)
                Destroy(crate);
        }
        allSpawnedCrates.Clear();

        // Destroy any remaining stray cards in the scene (e.g., overflow or mid-jump cards)
        Card[] strayCards = FindObjectsByType<Card>(FindObjectsSortMode.None);
        foreach (Card card in strayCards)
        {
            if (card != null)
                Destroy(card.gameObject);
        }
    }


    private void SpawnCrates()
    {
        // Map each configured crate by its exact spawn point index
        Dictionary<int, InitialEmptyCrateConfig> configByIndex = new Dictionary<int, InitialEmptyCrateConfig>();

        if (currentLevel.initialEmptyCrates != null)
        {
            foreach (InitialEmptyCrateConfig crateConfig in currentLevel.initialEmptyCrates)
            {
                int idx = crateConfig.crateSpawnPointIndex;

                if (idx < 0 || idx >= crateSpawnPoints.Length)
                {
                    Debug.LogError($"Level {currentLevel.levelNumber}: Empty crate index {idx} is out of range (size: {crateSpawnPoints.Length}).");
                    continue;
                }

                if (!configByIndex.ContainsKey(idx))
                    configByIndex.Add(idx, crateConfig);
            }
        }

        for (int i = 0; i < crateSpawnPoints.Length; i++)
        {
            if (crateSpawnPoints[i] == null) continue;

            bool isStandActive = configByIndex.TryGetValue(i, out InitialEmptyCrateConfig crateConfig);

            if (crateSpawnPoints[i].parent != null)
                crateSpawnPoints[i].parent.gameObject.SetActive(isStandActive);

            if (!isStandActive) continue;

            GameObject crateObject = Instantiate(
                emptyCratePrefab,
                crateSpawnPoints[i].position,
                crateSpawnPoints[i].rotation
            );

            MatchingCard crate = crateObject.GetComponent<MatchingCard>();
            if (crate == null)
            {
                Debug.LogError("MatchingCard component missing on emptyCratePrefab!");
                Destroy(crateObject);
                continue;
            }

            allSpawnedCrates.Add(crateObject);
            crate.InitializeCrate(crateConfig.crateColor);
        }
    }

    private void SpawnFilledHolders()
    {
        int spawnedCount = 0;
        HashSet<int> usedIndices = new HashSet<int>();

        if (currentLevel.initialFilledCrates != null)
        {
            foreach (InitialFilledCrateConfig holderConfig in currentLevel.initialFilledCrates)
            {
                int idx = holderConfig.boardSpawnPointIndex;

                if (idx < 0 || idx >= boardSpawnPoints.Length)
                {
                    Debug.LogError($"Level {currentLevel.levelNumber}: Filled crate index {idx} is out of range (boardSpawnPoints size: {boardSpawnPoints.Length}).");
                    continue;
                }

                if (!usedIndices.Add(idx))
                {
                    Debug.LogWarning($"Level {currentLevel.levelNumber}: Duplicate filled crate index {idx} skipped.");
                    continue;
                }

                GameObject holder = Instantiate(filledCardholderPrefab);
                allSpawnedHolders.Add(holder);
                ConfigureAndPlaceHolder(holder, idx, holderConfig);
                spawnedCount++;
            }
        }

        activeHolderCount = spawnedCount;

        int extraPoolCount = Mathf.Max(totalHoldersToPool - spawnedCount, 2);
        for (int i = 0; i < extraPoolCount; i++)
        {
            GameObject holder = Instantiate(filledCardholderPrefab);
            allSpawnedHolders.Add(holder);
            holder.SetActive(false);
            holderPool.Enqueue(holder);
        }
    }
    private void ConfigureAndPlaceHolder(
    GameObject holder, int index, CardHolderLevelConfig config)
    {
        Transform point = boardSpawnPoints[index];

        holder.transform.SetPositionAndRotation(point.position, point.rotation);
        CardHolder script = holder.GetComponent<CardHolder>();
        script.spawnIndex = index;
        script.Configure(config);
        holder.SetActive(true);

        activeHoldersOnBoard[index] = holder;
    }
    private void SpawnMatchingCrates()
    {
        for (int i = 0; i < crateSpawnPoints.Length; i++)
        {
            Instantiate(emptyCratePrefab, crateSpawnPoints[i].position, crateSpawnPoints[i].rotation);
        }
    }
    private void SpawnFilledCrates()
    {
        for(int i = 0; i < totalHoldersToPool; i++)
        {
            GameObject newHolder = Instantiate(filledCardholderPrefab);
            if (i < boardSpawnPoints.Length) 
            {
                newHolder.transform.position = boardSpawnPoints[i].position;
                newHolder.transform.rotation = boardSpawnPoints[i].rotation;
                newHolder.GetComponent<CardHolder>().spawnIndex=i;
                newHolder.SetActive(true);
                activeHoldersOnBoard[i] = newHolder;
            }
            else
            {
                newHolder.SetActive(false);
                holderPool.Enqueue(newHolder);
            }
        }
    }
    public void ReplaceEmptyHolder(GameObject emptyHolder,int spawnIndex)
    {
        if (!levelBuilt || (LevelManager.Instance != null && !LevelManager.Instance.IsPlaying))
            return;

        if (spawnIndex < 0 || spawnIndex >= activeHoldersOnBoard.Length)
            return;

        Transform targetSpot = boardSpawnPoints[spawnIndex];
        Vector3 exitPosition = targetSpot.position + targetSpot.right * slidingDistance;

        emptyHolder.transform.DOMove(exitPosition, slidingTime).OnComplete(() =>
        {
            emptyHolder.SetActive(false);
            holderPool.Enqueue(emptyHolder);
        });

        int groupPos = Array.IndexOf(cascadeGroupIndices, spawnIndex);

        if (groupPos != -1)
        {
            for (int i = groupPos; i < cascadeGroupIndices.Length - 1; i++)
            {
                int currentIndex = cascadeGroupIndices[i];
                int nextIndex = cascadeGroupIndices[i + 1];

                if (currentIndex < 0 || currentIndex >= activeHoldersOnBoard.Length ||
                    nextIndex < 0 || nextIndex >= activeHoldersOnBoard.Length)
                {
                    Debug.LogError($"GameManager: Invalid cascade index ({currentIndex} -> {nextIndex}). Board size is {activeHoldersOnBoard.Length}.");
                    continue;
                }

                GameObject holderToMove = activeHoldersOnBoard[nextIndex];
                if (holderToMove == null) continue;

                activeHoldersOnBoard[currentIndex] = holderToMove;
                CardHolder holderScript = holderToMove.GetComponent<CardHolder>();
                holderScript.spawnIndex = currentIndex;

                Transform stepTarget = boardSpawnPoints[currentIndex];
                holderToMove.transform.DOMove(stepTarget.position, 0.1f).SetEase(Ease.OutQuad);
                holderToMove.transform.DORotateQuaternion(stepTarget.rotation, 0.1f).SetEase(Ease.OutQuad);
            }

            int backIndex = cascadeGroupIndices[cascadeGroupIndices.Length - 1];
            if (backIndex >= 0 && backIndex < activeHoldersOnBoard.Length)
            {
                SpawnNewHolderAt(backIndex);
            }
        }
        else
        {
            SpawnNewHolderAt(spawnIndex);
        }
    }
    private void SpawnNewHolderAt(int targetIndex)
    {
        if (holderPool.Count == 0)
        {
            Debug.LogWarning("GameManager: Holder pool is empty.");
            return;
        }

        GameObject newHolder = holderPool.Dequeue();
        Transform targetSpot = boardSpawnPoints[targetIndex];

        newHolder.transform.position = targetSpot.position + targetSpot.right * slidingDistance;
        newHolder.transform.rotation = targetSpot.rotation;

        CardHolder holderScript = newHolder.GetComponent<CardHolder>();
        holderScript.spawnIndex = targetIndex;
        holderScript.Configure(LevelManager.Instance.GetNextReplacementConfig());

        activeHoldersOnBoard[targetIndex] = newHolder;
        newHolder.SetActive(true);

        newHolder.transform.DOMove(targetSpot.position, 0.1f).SetEase(Ease.OutBack);
    }
    private void PopCardsIntoHolder(GameObject holder)
    {
        CardHolder cardHolderScript = holder.GetComponent<CardHolder>();
        
        if (cardHolderScript != null)
        {
            cardHolderScript.RegenrateCards();
            Debug.Log("New Cards spaned");
        }
    }
    public void PlaySFX(AudioClip clip)
    {
        
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
