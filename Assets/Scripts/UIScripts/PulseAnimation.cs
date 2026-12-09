using UnityEngine;

public class PulseAnimation : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float amount = 0.06f;

    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void Update()
    {
        float scale = 1f + Mathf.Sin(Time.unscaledTime * speed) * amount;
        transform.localScale = baseScale * scale;
    }
}
