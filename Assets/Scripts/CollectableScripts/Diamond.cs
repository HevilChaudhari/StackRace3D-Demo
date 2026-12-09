using UnityEngine;

public class Diamond : MonoBehaviour
{
    public bool scoremode = false;
    private bool scoreAdded = false;
    private int playerLayer;
    private int bodyLayer;

    private void Awake()
    {
        playerLayer = LayerMask.NameToLayer("Player");
        bodyLayer = LayerMask.NameToLayer("Body");
    }

    private void Update()
    {
        if (!scoremode) return;

        if (GridMovement.instance != null && GridMovement.instance.diamondNextPos != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, GridMovement.instance.diamondNextPos.position, Time.deltaTime * 10f);
        }

        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * 1.99f);

        if (transform.localScale.sqrMagnitude < 0.001f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        int layer = other.gameObject.layer;
        if (layer == playerLayer || layer == bodyLayer)
        {
            if (!scoreAdded)
            {
                scoreAdded = true;
                GameManager.Instance.UpdateScoreState(AddScore.addScore);
                VFXManager.Instance.PlayDiamondBurst(transform.position);
            }
            scoremode = true;
        }
    }
}
