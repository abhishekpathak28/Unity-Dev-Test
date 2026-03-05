using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using System.Collections;

public class MainMenuCards : MonoBehaviour
{  
    [SerializeField] private Card cardPrefab;
    [SerializeField] private Transform[] spawnPoints;
    private CardColor cardColor;

    [Header("Materials")]
    [SerializeField] private Material redMat;
    [SerializeField] private Material blueMat;
    [SerializeField] private Material greenMat;
    [SerializeField] private Material yellowMat;

    [SerializeField] private MeshRenderer holderMeshRenderer;

    [Header("Animation Settings")]
    [SerializeField] private float dropHeight = 4f;         
    [SerializeField] private float dropDuration = 0.4f;      
    [SerializeField] private float staggerDelay = 0.15f;      
    [SerializeField] private float breathScaleMultiplier = 1.05f; 
    [SerializeField] private float breathDuration = 0.8f;
    public int spawnIndex;
    private CardColor previousHolderColor;

    private bool isInitialized = false;
    void Start()
    {
        if (!isInitialized)
        {
            
        RandomizeColor();
        SpwanCards();
        isInitialized = true;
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
        Sequence spwanSeq = DOTween.Sequence();
        for(int i=0;i<spawnPoints.Length;i++){
            Vector3 finalPos = spawnPoints[i].position;
            Vector3 startPos = finalPos + (Vector3.up * dropHeight);
            Card card = Instantiate(cardPrefab,startPos,spawnPoints[i].rotation,transform);

            CardColor randomCardColor = (CardColor)Random.Range(0, 4);

            Material mat = GetMaterial(randomCardColor);

            card.Intialize(randomCardColor, mat);

            card.transform.localScale = Vector3.zero;


            float delay = i * staggerDelay;
            spwanSeq.Insert(delay,card.transform.DOMove(finalPos,dropDuration).SetEase(Ease.OutBack));
            spwanSeq.Insert(delay,card.transform.DOScale(Vector3.one,dropDuration).SetEase(Ease.OutBack));

            Transform cardTransform = card.transform;
            spwanSeq.InsertCallback(delay + dropDuration, () =>
            {
                if (cardTransform != null)
                {
                    cardTransform.DOScale(Vector3.one*breathScaleMultiplier,breathDuration).SetEase(Ease.OutSine)
                    .SetLoops(-1,LoopType.Yoyo);
                }    
            });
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

}
