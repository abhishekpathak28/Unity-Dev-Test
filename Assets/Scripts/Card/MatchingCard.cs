using UnityEngine;
using DG.Tweening;
using System.Collections;

public class MatchingCard : MonoBehaviour
{
    [SerializeField] private int capacity = 6;
    [SerializeField] private Transform[] landPos;
    [SerializeField] private MeshRenderer crateRenderer;

    [Header("Crate Materials")]
    [SerializeField] private Material redMat;
    [SerializeField] private Material insideRedMat;
    [SerializeField] private Material blueMat;
    [SerializeField] private Material insideBlueMat;
    [SerializeField] private Material greenMat;
    [SerializeField] private Material insideGreenMat;
    [SerializeField] private Material yellowMat;
    [SerializeField] private Material insideYellowMat;

    private CardColor cardHolderColor;
    private int filled;
    private Vector3 startPos;
    private Vector3 startScale;
    private bool isFilling;

    private void Awake()
    {
        startPos = transform.position;
        startScale = transform.localScale;
    }

    public void InitializeCrate(CardColor color)
    {
        cardHolderColor = color;
        filled = 0;
        isFilling = false;
        transform.localScale = startScale;
        transform.position = startPos;
        ApplyMaterials(color);
    }

    public bool CanFill(Card card)
    {
        return card != null &&
               !isFilling &&
               card.color == cardHolderColor &&
               filled < capacity;
    }

    private void OnTriggerEnter(Collider other)
    {
        Card passingCard = other.GetComponent<Card>();

        if (passingCard == null || !passingCard.OnBelt)
            return;

        if (CanFill(passingCard))
        {
            if (ConveyorController.Instance != null)
                ConveyorController.Instance.RemoveFromBelt(passingCard);

            AcceptCard(passingCard);
        }
    }

    public void AcceptCard(Card card)
    {
        if (!CanFill(card)) return;

        card.OnBelt = false;
        int slotIndex = filled;
        filled++;

        Transform slot = landPos[slotIndex];
        DOTween.Kill(card, true);

        Sequence sequence = DOTween.Sequence().SetId(card);
        float flyTime = 0.35f;
        Vector3 originalScale = card.transform.localScale;

        sequence.Append(card.transform.DOJump(slot.position, 1.5f, 1, flyTime).SetEase(Ease.OutQuad));
        sequence.Join(card.transform.DORotateQuaternion(slot.rotation, flyTime).SetEase(Ease.OutQuad));
        sequence.Join(card.transform.DOScale(
            new Vector3(originalScale.x * 0.8f, originalScale.y, originalScale.z * 1.3f),
            flyTime / 2).SetEase(Ease.OutSine));
        sequence.Insert(flyTime / 2f,
            card.transform.DOScale(originalScale, flyTime / 2).SetEase(Ease.InSine));

        if (GameManager.Instance != null)
            GameManager.Instance.PlaySFX(GameManager.Instance.cardPopSound);

        sequence.OnComplete(() =>
        {
            if (card == null) return;

            card.transform.SetParent(slot);
            card.transform.localPosition = Vector3.zero;
            card.transform.localRotation = Quaternion.identity;

            transform.DOPunchScale(new Vector3(0.08f, -0.08f, 0.08f), 0.15f, 1, 1f);

            if (filled >= capacity)
                FilledCrate();
        });
    }

    private void FilledCrate()
    {
        if (isFilling) return;
        isFilling = true;

        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOMoveY(transform.position.y + 1.5f, 0.5f).SetEase(Ease.OutCubic));
        sequence.AppendCallback(() =>
        {
            if (GameManager.Instance != null)
                GameManager.Instance.PlaySFX(GameManager.Instance.crateMatchSound);

            if (LevelManager.Instance != null)
                LevelManager.Instance.RegisterCrateFilled();
        });
        sequence.AppendInterval(0.5f);
        sequence.Append(transform.DOScale(0f, 0.25f));

        sequence.OnComplete(() =>
        {
            if (LevelManager.Instance != null && !LevelManager.Instance.IsPlaying)
                return;

            StartCoroutine(RespawnCrate());
        });
    }

    private IEnumerator RespawnCrate()
    {
        yield return new WaitForSeconds(0.3f);

        foreach (Transform slot in landPos)
        {
            for (int i = slot.childCount - 1; i >= 0; i--)
                Destroy(slot.GetChild(i).gameObject);
        }

        filled = 0;
        transform.position = startPos;
        transform.localScale = Vector3.zero;

        CardColor nextColor = LevelManager.Instance != null
            ? LevelManager.Instance.GetNextCrateColor()
            : (CardColor)Random.Range(0, 4);

        InitializeCrate(nextColor);
        transform.DOScale(startScale, 0.4f).SetEase(Ease.OutBack);
    }

    private void ApplyMaterials(CardColor color)
    {
        if (crateRenderer == null) return;

        Material[] materials = crateRenderer.sharedMaterials;
        if (materials.Length < 2)
        {
            Debug.LogError($"{name}: Crate mesh needs two material slots.");
            return;
        }

        materials[0] = GetOuterMaterial(color);
        materials[1] = GetInsideMaterial(color);
        crateRenderer.sharedMaterials = materials;
    }

    private Material GetOuterMaterial(CardColor color)
    {
        switch (color)
        {
            case CardColor.Red: return redMat;
            case CardColor.Blue: return blueMat;
            case CardColor.Green: return greenMat;
            case CardColor.Yellow: return yellowMat;
            default: return redMat;
        }
    }

    private Material GetInsideMaterial(CardColor color)
    {
        switch (color)
        {
            case CardColor.Red: return insideRedMat;
            case CardColor.Blue: return insideBlueMat;
            case CardColor.Green: return insideGreenMat;
            case CardColor.Yellow: return insideYellowMat;
            default: return insideRedMat;
        }
    }
}
