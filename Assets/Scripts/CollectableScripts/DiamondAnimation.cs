using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DiamondAnimation : MonoBehaviour
{
    public static DiamondAnimation Instance;

    [SerializeField] private GameObject animatedDiomandPrefab;
    [SerializeField] private RectTransform target;
    [SerializeField] private RectTransform startPoint;

    private Vector3 targetPos;

    [Space]
    [Header("Available Diamonds : (Diamond to Pool)")]
    [SerializeField] private int maxDiamonds = 20;
    private readonly Queue<GameObject> diamondQueue = new Queue<GameObject>();

    [Space]
    [Header("Animation Settings")]
    [SerializeField][Range(0.2f, 0.9f)] private float minAnimationDuration = 0.4f;
    [SerializeField][Range(0.9f, 2f)] private float maxAnimationDuration = 1.2f;
    [SerializeField] private Ease easeType = Ease.OutQuad;

    private void Awake()
    {
        Instance = this;

        Camera mainCam = Camera.main;
        if (mainCam != null && target != null)
        {
            targetPos = mainCam.ScreenToWorldPoint(target.position);
        }

        PrepareDiamonds();
    }

    private void OnEnable()
    {
        GameManager.OnGameStateChanged += GameManager_OnGameStateChanged;
    }

    private void GameManager_OnGameStateChanged(GameState state)
    {
        if (state == GameState.finish && startPoint != null)
        {
            Animate(startPoint.position);
        }
    }

    private void PrepareDiamonds()
    {
        if (animatedDiomandPrefab == null) return;

        for (int i = 0; i < maxDiamonds; i++)
        {
            GameObject diamond = Instantiate(animatedDiomandPrefab, transform);
            diamond.SetActive(false);
            diamondQueue.Enqueue(diamond);
        }
    }

    public void Animate(Vector3 collectedDiamondPos)
    {
        int count = Mathf.Min(GameManager.Instance.totalScore, diamondQueue.Count);
        for (int i = 0; i < count; i++)
        {
            GameObject diamond = diamondQueue.Dequeue();
            diamond.SetActive(true);
            diamond.transform.position = collectedDiamondPos;
            float duration = Random.Range(minAnimationDuration, maxAnimationDuration);
            diamond.transform.DOMove(targetPos, duration)
                .SetEase(easeType)
                .OnComplete(() =>
                {
                    diamond.SetActive(false);
                    diamondQueue.Enqueue(diamond);
                });
        }
    }

    private void OnDisable()
    {
        GameManager.OnGameStateChanged -= GameManager_OnGameStateChanged;
    }
}
