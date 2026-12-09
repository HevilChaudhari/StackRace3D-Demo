using System;
using UnityEngine;

public class BodyBehaviour : MonoBehaviour
{
    public static event Action OnBodyDeteched;

    public float jumpHeight = 0.5f;
    [SerializeField] private float upperRayDistance = 0.6f;

    [SerializeField] private LayerMask bodyLayer;
    [SerializeField] private LayerMask waterLayer;
    [SerializeField] private LayerMask multiplierLayer;

    private bool isBodyDetected = false;
    private bool isWaterDetected = false;
    private bool isBounsLevelStarted = false;
    private bool ismultiplierDetected = false;

    private int detachedLayerIndex;

    private void Start()
    {
        detachedLayerIndex = LayerMask.NameToLayer("DetachedBody");
    }

    private void OnEnable()
    {
        GameManager.OnGameStateChanged += GameManager_OnGameStateChanged;
    }

    private void GameManager_OnGameStateChanged(GameState state)
    {
        isBounsLevelStarted = state == GameState.bonus;
    }

    private void Update()
    {
        CheckUpperBody();
    }

    private void CheckUpperBody()
    {
        if (!isBodyDetected && Physics.Raycast(transform.position, transform.up, out RaycastHit hit, upperRayDistance, bodyLayer))
        {
            if (hit.collider != null && AttechBodyWithPlayer.instance != null &&
                !AttechBodyWithPlayer.instance.hitObjectsThisFrame.Contains(hit.collider.gameObject))
            {
                isBodyDetected = true;
                jumpHeight += 0.5f;
            }
        }

        if (!isWaterDetected && Physics.Raycast(transform.position, Vector3.down, out _, 0.31f, waterLayer))
        {
            VFXManager.Instance.PlayWaterSplash(transform.position);
            DetachFromPlayer();
            isWaterDetected = true;
            return;
        }

        if (isBounsLevelStarted && !ismultiplierDetected &&
            Physics.Raycast(transform.position, Vector3.down, out _, 0.31f, multiplierLayer))
        {
            ismultiplierDetected = true;
            GameManager.Instance.multiplier++;
            DetachFromPlayer();
        }
    }

    private void DetachFromPlayer()
    {
        GameManager.Instance.numberOfBlocksAttech--;
        gameObject.layer = detachedLayerIndex;
        transform.SetParent(null);
        OnBodyDeteched?.Invoke();
        enabled = false;
    }

    private void OnDisable()
    {
        GameManager.OnGameStateChanged -= GameManager_OnGameStateChanged;
    }
}