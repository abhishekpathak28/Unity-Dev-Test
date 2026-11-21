using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using DG.Tweening;
public class CardHolder : MonoBehaviour
{
    [SerializeField] private Card cardPrefab;
    [SerializeField] private Transform[] spawnPoints;
    private CardColor cardColor;

    [Header("Card Materials")]
    [SerializeField] private Material redMat;
    [SerializeField] private Material blueMat;
    [SerializeField] private Material greenMat;
    [SerializeField] private Material yellowMat;

    [Header("Holder Materials")]
    [SerializeField] private Material redHolderMat;
    [SerializeField] private Material insideRedHolderMat;
    [SerializeField] private Material blueHolderMat;
    [SerializeField] private Material insideBlueHolderMat;
    [SerializeField] private Material greenHolderMat;
    [SerializeField] private Material insideGreenHolderMat;
    [SerializeField] private Material yellowHolderMat;
    [SerializeField] private Material insideYellowHolderMat;
    [SerializeField] private Material mysteryHolderMat;

    [SerializeField] private MeshRenderer holderMeshRenderer;

    private List<Card> cardsList = new();
    public int spawnIndex;
    private CardColor previousHolderColor;
    private bool isReleasing = false;
    private bool isInitialized = false;
    public int CardCount => cardsList.Count;
    void Start()
    {
        if (!isInitialized)
        {
            
        RandomizeColor();
        SpwanCards();
        isInitialized = true;
        }
    }
    public void Configure(CardHolderLevelConfig config)
    {
        isInitialized = true;
        StopAllCoroutines();
        isReleasing = false;
        ClearCards();

        if (config == null)
        {
            config = new CardHolderLevelConfig();
        }

        cardColor = config.cardColor;
        ApplyHolderMaterial(config.holderColor, config.mysteryHolder);

        Material cardMat = GetMaterial(config.cardColor);
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            Card card = Instantiate(cardPrefab, spawnPoints[i].position, spawnPoints[i].rotation, transform);
            bool mystery = config.mysteryHolder || (config.mysteryCardIndices != null && config.mysteryCardIndices.Contains(i));
            card.Intialize(config.cardColor, cardMat, mystery);
            cardsList.Add(card);
        }
    }
    private void RandomizeColor()
    {
        CardColor previousCardColor = cardColor;
        do
        {
            cardColor = (CardColor)Random.Range(0, 4); 
        } 
        while (cardColor == previousCardColor);

        CardColor newHolderColor;
        do
        {
            newHolderColor = (CardColor)Random.Range(0, 4); 
        } 
        while (newHolderColor == previousHolderColor);

        previousHolderColor = newHolderColor;

        if (holderMeshRenderer != null)
        {
            holderMeshRenderer.sharedMaterial = GetMaterial(newHolderColor);
        }
    }
    private void SpwanCards()
    {
        Material mat = GetMaterial(cardColor);
        for(int i=0;i<spawnPoints.Length;i++){
            Card card = Instantiate(cardPrefab,spawnPoints[i].position,spawnPoints[i].rotation,transform);
            card.Intialize(cardColor,mat);
            cardsList.Add(card);
        }
    }
    private Material GetMaterial(CardColor col)
    {
        return col switch
        {
            CardColor.Red => redMat,
            CardColor.Blue => blueMat,
            CardColor.Green => greenMat,
            CardColor.Yellow => yellowMat,
            _=>redMat
        };
    }
    private Material GetInsideMaterial(CardColor col)
    {
        return col switch
        {
            CardColor.Red => insideRedHolderMat,
            CardColor.Blue => insideBlueHolderMat,
            CardColor.Green => insideGreenHolderMat,
            CardColor.Yellow => insideYellowHolderMat,
            _ => insideRedHolderMat
        };
    }
    private void ApplyMaterial(CardColor color)
    {
        if (holderMeshRenderer == null)
        {
            Debug.Log("Matching crate renderer is null");
            return;
        }
        Material[] materials = holderMeshRenderer.sharedMaterials;
        if (materials.Length < 2)
        {
            Debug.LogError("CardBox requires two material slots!");
            return;
        }
        materials[0] = GetMaterial(color);
        materials[1] = GetInsideMaterial(color);
        holderMeshRenderer.sharedMaterials = materials;

    }
    public void ReleaseCards()
    {
        if (isReleasing || cardsList.Count == 0) return;
        if (LevelManager.Instance != null && !LevelManager.Instance.IsPlaying) return;

        foreach (Card card in cardsList)
        {
            if (card != null && card.IsMystery && !card.IsRevealed) return;
        }

        isReleasing = true;
        StartCoroutine(ReleaseCoRO());
    }
    private IEnumerator ReleaseCoRO()
    {
        List<Card> releasingCards = new List<Card>(cardsList);

        foreach (Card card in releasingCards)
        {
            if (card == null) continue;

            card.transform.SetParent(null);
            card.OnBelt = true;

            if (ConveyorController.Instance != null)
                ConveyorController.Instance.RegisterCard(card);

            yield return new WaitForSeconds(0.15f);

            if (GameManager.Instance != null)
                GameManager.Instance.PlaySFX(GameManager.Instance.cardPopSound);
        }

        cardsList.Clear();
        isReleasing = false;

        if (GameManager.Instance != null)
            GameManager.Instance.ReplaceEmptyHolder(gameObject, spawnIndex);
    }
    public void RegenrateCards()
    {
        isInitialized = true;
        if(cardsList.Count>0)
        {
            foreach(var card in cardsList) if(card != null) Destroy(card.gameObject);
            cardsList.Clear();
        }
        SpwanCards();
        Sequence seq = DOTween.Sequence();
        for (int i = 0; i < cardsList.Count; i++)
        {
            Transform cardTransform = cardsList[i].transform;
            cardTransform.localScale = Vector3.zero;
            seq.Insert(i * 0.04f, cardTransform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack));
        }
    }
    public void RegenerateCards(CardHolderLevelConfig config)
    {
        Configure(config);

        Sequence sequence = DOTween.Sequence();
        for (int i = 0; i < cardsList.Count; i++)
        {
            Transform cardTransform = cardsList[i].transform;
            cardTransform.localScale = Vector3.zero;
            sequence.Insert(i * 0.04f,
                cardTransform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack));
        }
    }
    private void ClearCards()
    {
        foreach (Card card in cardsList)
        {
            if (card != null)
                Destroy(card.gameObject);
        }

        cardsList.Clear();
    }
    private void ApplyHolderMaterial(CardColor color, bool mystery)
    {
        if (holderMeshRenderer == null) return;

        if (mystery && mysteryHolderMat != null)
        {
            holderMeshRenderer.sharedMaterial = mysteryHolderMat;
            return;
        }

        Material[] materials = holderMeshRenderer.sharedMaterials;
        if (materials.Length < 2)
        {
            Debug.LogError($"{name}: Holder mesh needs two material slots.");
            return;
        }

        materials[0] = GetHolderOuterMaterial(color);
        materials[1] = GetHolderInsideMaterial(color);
        holderMeshRenderer.sharedMaterials = materials;
    }
    private Material GetHolderOuterMaterial(CardColor color)
    {
        switch (color)
        {
            case CardColor.Red: return redHolderMat;
            case CardColor.Blue: return blueHolderMat;
            case CardColor.Green: return greenHolderMat;
            case CardColor.Yellow: return yellowHolderMat;
            default: return redHolderMat;
        }
    }

    private Material GetHolderInsideMaterial(CardColor color)
    {
        switch (color)
        {
            case CardColor.Red: return insideRedHolderMat;
            case CardColor.Blue: return insideBlueHolderMat;
            case CardColor.Green: return insideGreenHolderMat;
            case CardColor.Yellow: return insideYellowHolderMat;
            default: return insideRedHolderMat;
        }
    }

}
