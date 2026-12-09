using UnityEngine;

public class GroundRayCastHit : MonoBehaviour
{
    public LayerMask layerMask;
    public float distance = 0.001f;

    private Vector3 halfBoxSize;
    private float posSetter;
    private bool isBonusLevelTrigger = false;
    private int finishLineLayer;
    private readonly RaycastHit[] hitBuffer = new RaycastHit[8];

    private void Start()
    {
        posSetter = transform.localPosition.y;
        finishLineLayer = LayerMask.NameToLayer("FinishLine");

        if (TryGetComponent(out BoxCollider boxCollider))
        {
            halfBoxSize = boxCollider.size * 0.5f;
        }
        else
        {
            Debug.LogWarning("BoxCollider component not found on the object.");
        }
    }

    private void OnEnable()
    {
        AttechBodyWithPlayer.OnAttach += AttechBodyWithPlayer_OnAttach;
        BodyBehaviour.OnBodyDeteched += BodyBehaviour_OnBodyDeteched;
    }

    private void BodyBehaviour_OnBodyDeteched()
    {
        posSetter += 1f;
        transform.localPosition = new Vector3(0f, posSetter, 0f);
    }

    private void AttechBodyWithPlayer_OnAttach()
    {
        posSetter -= 1f;
        transform.localPosition = new Vector3(0f, posSetter, 0f);
    }

    private void Update()
    {
        GroundCheck();
    }

    private void GroundCheck()
    {
        if (GridMovement.instance == null) return;

        int hitCount = Physics.BoxCastNonAlloc(transform.position, halfBoxSize, Vector3.down, hitBuffer, Quaternion.identity, distance, layerMask);
        GridMovement.instance.isGrounded = hitCount > 0;

        if (!isBonusLevelTrigger)
        {
            for (int i = 0; i < hitCount; i++)
            {
                if (hitBuffer[i].collider.gameObject.layer == finishLineLayer)
                {
                    isBonusLevelTrigger = true;
                    GameManager.Instance.UpdateGameState(GameState.bonus);
                    break;
                }
            }
        }
    }

    private void OnDisable()
    {
        AttechBodyWithPlayer.OnAttach -= AttechBodyWithPlayer_OnAttach;
        BodyBehaviour.OnBodyDeteched -= BodyBehaviour_OnBodyDeteched;
    }
}
