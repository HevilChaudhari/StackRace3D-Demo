using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GridMovement : MonoBehaviour
{
    public static GridMovement instance;

    [SerializeField] private float jumpHeight = 1.0f;
    [SerializeField] private float jumpDuration = 0.5f;
    private float offset;

    public Vector3 currentGridPosition;
    public Transform diamondNextPos;
    [SerializeField] private Transform groundRaycastDetector;

    private bool isMoving = false;
    private bool canMove = false;
    private bool isGameActive = false;
    private bool isMultiplierDetected = false;
    private bool isWaterDetected = false;
    public bool isGrounded = false;

    [SerializeField] private LayerMask multiplierlayer;
    [SerializeField] private LayerMask waterLayer;

    [SerializeField] private GameObject diamondCoinNumberPrefab;

    private int movingPlatformLayer;
    private int diamondLayer;

    private static readonly WaitForSeconds ShortJumpWait = new WaitForSeconds(0.02f);
    private static readonly WaitForSeconds AutoMoveWait = new WaitForSeconds(0.03f);
    private static readonly WaitForSeconds BonusStartDelay = new WaitForSeconds(0.1f);
    private static readonly List<RaycastResult> UiRaycastResults = new List<RaycastResult>(8);
    private static PointerEventData cachedPointerData;

    private void Awake()
    {
        instance = this;
        movingPlatformLayer = LayerMask.NameToLayer("MovingPlatform");
        diamondLayer = LayerMask.NameToLayer("Diamond");
    }

    private void OnEnable()
    {
        GameManager.OnGameStateChanged += BehaviourBaseOnstate;
    }

    private void BehaviourBaseOnstate(GameState state)
    {
        switch (state)
        {
            case GameState.mainmenu:
            case GameState.levelSelect:
            case GameState.ready:
                canMove = false;
                isGameActive = false;
                break;
            case GameState.playing:
                canMove = true;
                isGameActive = true;
                break;
            case GameState.restart:
                canMove = false;
                isGameActive = false;
                break;
            case GameState.bonus:
                canMove = false;
                isGameActive = true;
                StartCoroutine(DelayedAutoMove());
                break;
            case GameState.finish:
                canMove = false;
                isGameActive = false;
                StopAllCoroutines();
                break;
        }
    }

    private void Start()
    {
        currentGridPosition = transform.position;
        transform.position = currentGridPosition;
    }

    private void Update()
    {
        if (!isMoving && isGrounded && canMove && Input.GetMouseButtonDown(0) && !IsPointerOverItemUI())
        {
            Vector3 forwardPosition = currentGridPosition + Vector3.forward;
            StartCoroutine(MoveToGridPosition(forwardPosition));
        }

        if (isGameActive)
        {
            MultiplierRaycast();
        }
    }

    private IEnumerator JumpArcRoutine(Vector3 startPosition, Vector3 targetPosition)
    {
        float journey = 0f;
        while (journey <= jumpDuration)
        {
            journey += Time.deltaTime;
            float percent = Mathf.Clamp01(journey / jumpDuration);
            float yOffset = Mathf.Sin(percent * Mathf.PI) * jumpHeight;
            transform.position = Vector3.Lerp(startPosition, targetPosition, percent) + Vector3.up * yOffset;
            yield return null;
        }

        transform.position = targetPosition;
        currentGridPosition = targetPosition;
    }

    private IEnumerator MoveToGridPosition(Vector3 targetGridPosition)
    {
        isMoving = true;
        yield return JumpArcRoutine(transform.position, targetGridPosition);
        yield return ShortJumpWait;
        isMoving = false;
    }

    private IEnumerator DelayedAutoMove()
    {
        yield return BonusStartDelay;
        yield return StartAutoMove();
    }

    private IEnumerator StartAutoMove()
    {
        while (isGrounded)
        {
            yield return ShortJumpWait;
            isMoving = true;

            Vector3 targetPosition = currentGridPosition + Vector3.forward;
            yield return JumpArcRoutine(transform.position, targetPosition);

            yield return AutoMoveWait;
            isMoving = false;

            while (!isGrounded)
            {
                yield return null;
            }
        }
    }

    public static bool IsPointerOverItemUI()
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null) return false;

        if (cachedPointerData == null)
        {
            cachedPointerData = new PointerEventData(eventSystem);
        }
        else
        {
            cachedPointerData.Reset();
        }

        cachedPointerData.position = Input.mousePosition;
        UiRaycastResults.Clear();
        eventSystem.RaycastAll(cachedPointerData, UiRaycastResults);

        for (int i = 0; i < UiRaycastResults.Count; i++)
        {
            if (UiRaycastResults[i].gameObject.layer == 5)
            {
                return true;
            }
        }
        return false;
    }

    private void MultiplierRaycast()
    {
        if (!isMultiplierDetected && Physics.Raycast(transform.position, -transform.up, out _, 0.3f, multiplierlayer))
        {
            isMultiplierDetected = true;
            GameManager.Instance.numberOfBlocksAttech--;
            GameManager.Instance.multiplier++;
            GameManager.Instance.UpdateScoreState(AddScore.multiplierScore);
            VFXManager.Instance.PlayConfetti(transform.position + Vector3.up * 1.5f);
            GameManager.Instance.UpdateGameState(GameState.finish);
            return;
        }

        if (!isWaterDetected && Physics.Raycast(transform.position, -transform.up, out _, 0.3f, waterLayer))
        {
            isWaterDetected = true;
            VFXManager.Instance.PlayWaterSplash(transform.position);
            GameManager.Instance.UpdateGameState(GameState.restart);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        int layer = other.gameObject.layer;

        if (layer == movingPlatformLayer)
        {
            offset = other.transform.position.x - transform.position.x;
        }
        else if (layer == diamondLayer)
        {
            if (!other.TryGetComponent(out RectTransform rect))
            {
                rect = other.gameObject.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.one;
                rect.anchorMax = Vector2.one;
            }

            if (diamondNextPos != null)
            {
                other.transform.SetParent(diamondNextPos.parent);
            }

            if (diamondCoinNumberPrefab != null)
            {
                Destroy(Instantiate(diamondCoinNumberPrefab, transform.position + Vector3.up, Quaternion.identity), 0.5f);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == movingPlatformLayer)
        {
            currentGridPosition.x = Mathf.Round(other.transform.position.x);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.layer == movingPlatformLayer)
        {
            currentGridPosition.x = Mathf.Round(other.transform.position.x);
            transform.position = new Vector3(other.transform.position.x - offset, transform.position.y, transform.position.z);
        }
    }

    private void OnDisable()
    {
        GameManager.OnGameStateChanged -= BehaviourBaseOnstate;
    }
}

