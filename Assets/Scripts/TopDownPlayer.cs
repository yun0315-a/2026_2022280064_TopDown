
using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownPlayer : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 4f;
    public float runSpeed = 7f;

    [Header("애니메이션")]
    public float frameTime = 0.15f;
    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;

    [Header("대화 시스템")]
    public DialogueBox dialogueBox;

    [Header("스태미나 시스템")]
    public PlayerStamina playerStamina;

    private Vector2 moveInput;
    private Vector2 facingDir = Vector2.down;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Sprite[] currentSprites;
    private int frameIndex = 0;
    private float frameTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (playerStamina == null)
            playerStamina = GetComponent<PlayerStamina>();
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();

        if (moveInput != Vector2.zero)
            facingDir = moveInput;
    }

    void Update()
    {
        bool inDialogue =
            dialogueBox != null && dialogueBox.isOpen;

        Vector2 actualMove = inDialogue
            ? Vector2.zero
            : moveInput;

        // 스태미나 소모 및 회복
        if (playerStamina != null)
            playerStamina.UpdateStamina(
                actualMove.sqrMagnitude > 0.01f
            );

        // 달리기 속도 적용
        float currentSpeed = moveSpeed;

        if (playerStamina != null &&
            playerStamina.IsRunning)
        {
            currentSpeed = runSpeed;
        }

        rb.linearVelocity =
            actualMove.normalized * currentSpeed;

        // 방향별 스프라이트 선택
        if (facingDir.y > 0)
            currentSprites = upSprites;
        else if (facingDir.y < 0)
            currentSprites = downSprites;
        else if (facingDir.x < 0)
            currentSprites = leftSprites;
        else
            currentSprites = rightSprites;

        if (currentSprites == null ||
            currentSprites.Length == 0)
            return;

        // 걷기 / 달리기 애니메이션
        if (actualMove != Vector2.zero)
        {
            float currentFrameTime = frameTime;

            if (playerStamina != null &&
                playerStamina.IsRunning)
            {
                currentFrameTime = frameTime * 0.7f;
            }

            frameTimer -= Time.deltaTime;

            if (frameTimer <= 0f)
            {
                frameTimer = currentFrameTime;
                frameIndex++;

                if (frameIndex >= currentSprites.Length)
                    frameIndex = 0;
            }
        }
        else
        {
            frameIndex = 0;
            frameTimer = 0f;
        }

        if (frameIndex >= currentSprites.Length)
            frameIndex = 0;

        sr.sprite = currentSprites[frameIndex];
    }
}
