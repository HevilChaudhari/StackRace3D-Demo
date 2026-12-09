using UnityEngine;

public class RayCastDetector : MonoBehaviour
{
    [SerializeField] private Transform followPlayer;
    [SerializeField] private float maxRayDistance;
    [SerializeField] private float jumpHeight = 0f;
    [SerializeField] private LayerMask bodyLayer;

    private bool isPlayerBodyDetected = false;
    private bool isBonusLevelStarted = false;

    private void OnEnable()
    {
        AttechBodyWithPlayer.OnAttach += StartCheckingBody;
        BodyBehaviour.OnBodyDeteched += DecreaseHeight;
        GameManager.OnGameStateChanged += BonusLevel;
    }

    private void BonusLevel(GameState state)
    {
        if (state == GameState.bonus)
        {
            isBonusLevelStarted = true;
        }
    }

    private void DecreaseHeight()
    {
        jumpHeight -= 0.5f;
    }

    private void StartCheckingBody()
    {
        isPlayerBodyDetected = false;
    }

    private void Update()
    {
        transform.position = new Vector3(followPlayer.position.x, 0f, followPlayer.position.z + 0.5f);
        ForwardRayCastDetector();
    }

    private void ForwardRayCastDetector()
    {
        if (!isPlayerBodyDetected && Physics.Raycast(transform.position, Vector3.forward, out RaycastHit hit, maxRayDistance, bodyLayer))
        {
            isPlayerBodyDetected = true;
            if (hit.transform.TryGetComponent(out BodyBehaviour body))
            {
                jumpHeight += body.jumpHeight;
            }
        }

        if (GridMovement.instance == null) return;

        GridMovement.instance.currentGridPosition = !isBonusLevelStarted
            ? new Vector3((int)followPlayer.position.x, jumpHeight, (int)followPlayer.position.z)
            : new Vector3(0, jumpHeight, (int)followPlayer.position.z);
    }

    private void OnDisable()
    {
        AttechBodyWithPlayer.OnAttach -= StartCheckingBody;
        BodyBehaviour.OnBodyDeteched -= DecreaseHeight;
        GameManager.OnGameStateChanged -= BonusLevel;
    }
}