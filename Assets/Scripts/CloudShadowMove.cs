
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CloudShadowMove : MonoBehaviour
{
    [Header("Movement")]
    public Vector2 direction = new Vector2(1f, -1f);
    public float speed = 0.5f;

    [Header("Loop")]
    public float travelDistance = 15f;

    [Header("Fade Settings")]
    [Range(0f, 1f)]
    public float maxAlpha = 0.25f;

    [Range(0.01f, 0.5f)]
    public float fadePortion = 0.2f;

    private Vector3 startPosition;
    private float distanceMoved;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPosition = transform.position;
        direction = direction.normalized;
    }

    void Update()
    {
        if (travelDistance <= 0f) return;

        // 대각선 이동
        float movement = speed * Time.deltaTime;
        distanceMoved += movement;

        // 이동 거리에 따라 위치 설정
        float progress = Mathf.Clamp01(
            distanceMoved / travelDistance
        );

        transform.position = startPosition +
            (Vector3)(direction * distanceMoved);

        // 처음에는 서서히 나타남
        float fadeIn = Mathf.Clamp01(
            progress / fadePortion
        );

        // 마지막에는 서서히 사라짐
        float fadeOut = Mathf.Clamp01(
            (1f - progress) / fadePortion
        );

        // 투명도 계산
        float alpha = maxAlpha *
            Mathf.Min(fadeIn, fadeOut);

        Color color = spriteRenderer.color;
        color.a = alpha;
        spriteRenderer.color = color;

        // 완전히 사라진 상태에서 시작 위치로 복귀
        if (distanceMoved >= travelDistance)
        {
            distanceMoved = 0f;
            transform.position = startPosition;
        }
    }
}
