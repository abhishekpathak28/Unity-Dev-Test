using System.Collections.Generic;
using UnityEngine;
using Dreamteck.Splines;
using DG.Tweening;
using TMPro;
public class ConveyorController : MonoBehaviour
{
    public static ConveyorController Instance { get; private set; }
    [Header("Spline")]
    [SerializeField] private SplineComputer spline;

    [SerializeField] private Transform entryPoint;

    [Header("Movement")]
    [SerializeField] private float beltSpeed = 5f;
    [SerializeField] private float YoffSet = 0.15f;
    [SerializeField] private double startSplinePercent = 0.0;
    [Header("Capacity")]
    [Min(1)][SerializeField] private int maxCards = 12;
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI capacityText;
    private readonly HashSet<Card> registeredCards = new HashSet<Card>();
    private Dictionary<Card, double> cardDistances = new Dictionary<Card, double>();
    private float splineLength;
    private bool overflowReported;
    private bool isPaused = false;
    public int CurrentCardCount => registeredCards.Count;
    public int MaxCards => maxCards;
    public bool IsFull => CurrentCardCount >= maxCards;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    void Start()
    {
        if (spline == null)
        {
            Debug.LogError("ConveyorController: Spline is not assigned.");
            return;
        }
            splineLength =spline.CalculateLength();
            SplineSample sample = spline.Project(entryPoint.position);
        
        UpdateCapacityUI();
    }
    public void ConfigureCapacity(int capacity)
    {
        maxCards = Mathf.Max(1, capacity);
        overflowReported = false;
        UpdateCapacityUI();
    }
    public void RegisterCard(Card card)
    {
        // StartCoroutine(EnterBelt(card));
        if (card == null || spline == null || !isActiveAndEnabled)
            return;
        if (registeredCards.Contains(card)) return;
        if(LevelManager.Instance !=null && !LevelManager.Instance.IsPlaying)
        {
            return;
        }
        if (IsFull)
        {
            RegisterOverflow();
            return;
        }
        registeredCards.Add(card);
        card.OnBelt = false;
        UpdateCapacityUI();
        EnterBelt(card);
    }

    private void EnterBelt(Card card)
    {
        SplineSample startSample = spline.Evaluate(startSplinePercent);
        Vector3 targetPos = startSample.position + (Vector3.up * YoffSet);

        Sequence seq = DOTween.Sequence();
        seq.Append(card.transform.DOJump(targetPos, 5f, 1, 0.6f).SetEase(Ease.OutSine));
        seq.Join(card.transform.DORotate(new Vector3(0, 180, 0), 0.6f, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad));
        seq.OnComplete(() =>
        {
            if (card == null || !registeredCards.Contains(card)) return;
            double startDist = spline.CalculateLength(0.0, startSplinePercent);
            cardDistances[card] = startDist;
            card.OnBelt = true;
        });
        seq.OnKill(() =>
        {
            if(card !=null && registeredCards.Contains(card)&& !cardDistances.ContainsKey(card))
            {
                registeredCards.Remove(card);
                card.OnBelt = false;
                UpdateCapacityUI();
            }
        });
    }
    void Update()
    {
        if (isPaused) return;
        if (spline == null || cardDistances.Count == 0 || splineLength <= 0) return;
            List<Card> activeCards = new List<Card>(cardDistances.Keys);

        foreach (Card card in activeCards)
        {
            if(card == null)
            {
                cardDistances.Remove(card);
                registeredCards.Remove(card);
                UpdateCapacityUI();
                continue;
            }
            if (!card.OnBelt) continue;
            double dist = cardDistances[card] - beltSpeed * Time.deltaTime;
  //          dist -= beltSpeed * Time.deltaTime; 
            if (dist < 0.0f)
            {
                dist += splineLength;
            }
            dist %= splineLength;

            cardDistances[card] = dist;
            double percent = spline.Travel(0.0, (float)dist);
            SplineSample sample = spline.Evaluate(percent);
            
            Quaternion offset = Quaternion.Euler(0f, 90f, 0f);
            Vector3 finalPosition = sample.position + (Vector3.up * YoffSet);
            
            card.transform.SetPositionAndRotation(finalPosition, sample.rotation * offset);
        }
    }
    public void RemoveFromBelt(Card card)
    {
        if (card == null)
            return;

        cardDistances.Remove(card);
        registeredCards.Remove(card);
        card.OnBelt = false;
        UpdateCapacityUI();
    }
    void RegisterOverflow()
    {
        if (overflowReported) return;
        overflowReported = true;
        Debug.Log("CONVEYOR OVERFLOW!");
        if (LevelManager.Instance != null)
            LevelManager.Instance.RegisterConveyorOverflow();
    }
    public void ClearConveyor()
    {
        foreach (Card card in registeredCards)
        {
            if (card != null)
            {
                card.OnBelt = false;
                card.transform.DOKill();
                Destroy(card.gameObject);
            }
        }

        registeredCards.Clear();
        cardDistances.Clear();
        overflowReported = false;
        UpdateCapacityUI();
    }
    private void UpdateCapacityUI()
    {
        if (capacityText == null) return;
        capacityText.text = $"{CurrentCardCount}/{maxCards}";
    }
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
    public void SetPaused(bool paused)
    {
        isPaused = paused;
    }

    public void AddExtraSlots(int amount)
    {
        maxCards += amount;
        overflowReported = false;
        UpdateCapacityUI();
    }
}
