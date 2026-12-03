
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

    // [추가] Idle 애니메이션
    [Header("Idle 애니메이션")]
    public float idleFrameTime = 0.3f;
    public Sprite[] idleDownSprites;
    public Sprite[] idleUpSprites;
    public Sprite[] idleLeftSprites;
    public Sprite[] idleRightSprites;

    // [추가] Run 애니메이션
    [Header("Run 애니메이션")]
    public float runFrameTime = 0.10f;
    public Sprite[] runDownSprites;
    public Sprite[] runUpSprites;
    public Sprite[] runLeftSprites;
    public Sprite[] runRightSprites;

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

    // [추가] 애니메이션 변경 감지
    private Sprite[] previousSprites;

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

        // 스태미나 소모 및 회복 (기존 유지)
        if (playerStamina != null)
            playerStamina.UpdateStamina(
                actualMove.sqrMagnitude > 0.01f
            );

        // 달리기 속도 적용 (기존 유지)
        float currentSpeed = moveSpeed;

        if (playerStamina != null &&
            playerStamina.IsRunning)
        {
            currentSpeed = runSpeed;
        }

        rb.linearVelocity =
            actualMove.normalized * currentSpeed;

        // [추가] 현재 애니메이션 상태 판정
        bool isMoving = actualMove != Vector2.zero;

        bool isRunning =
            isMoving &&
            playerStamina != null &&
            playerStamina.IsRunning;

        // 방향별 스프라이트 선택 (기존 걷기 로직 유지)
        if (facingDir.y > 0)
            currentSprites = upSprites;
        else if (facingDir.y < 0)
            currentSprites = downSprites;
        else if (facingDir.x < 0)
            currentSprites = leftSprites;
        else
            currentSprites = rightSprites;

        // [추가] 정지 상태에서는 Idle 스프라이트 선택
        if (!isMoving)
        {
            if (facingDir.y > 0)
                currentSprites = idleUpSprites;
            else if (facingDir.y < 0)
                currentSprites = idleDownSprites;
            else if (facingDir.x < 0)
                currentSprites = idleLeftSprites;
            else
                currentSprites = idleRightSprites;
        }
        // [추가] 달리기 상태에서는 Run 스프라이트 선택
        else if (isRunning)
        {
            if (facingDir.y > 0)
                currentSprites = runUpSprites;
            else if (facingDir.y < 0)
                currentSprites = runDownSprites;
            else if (facingDir.x < 0)
                currentSprites = runLeftSprites;
            else
                currentSprites = runRightSprites;
        }

        // [추가] Idle 또는 Run 스프라이트가 없다면
        // 기존 걷기 스프라이트를 사용
        if (currentSprites == null ||
            currentSprites.Length == 0)
        {
            if (facingDir.y > 0)
                currentSprites = upSprites;
            else if (facingDir.y < 0)
                currentSprites = downSprites;
            else if (facingDir.x < 0)
                currentSprites = leftSprites;
            else
                currentSprites = rightSprites;
        }

        if (currentSprites == null ||
            currentSprites.Length == 0)
            return;

        // [추가] 애니메이션 종류 또는 방향이 바뀌면
        // 첫 번째 프레임부터 재생
        if (currentSprites != previousSprites)
        {
            frameIndex = 0;
            frameTimer = 0f;
            previousSprites = currentSprites;
        }

        // 걷기 / 달리기 애니메이션
        if (actualMove != Vector2.zero)
        {
            float currentFrameTime = frameTime;

            if (playerStamina != null &&
                playerStamina.IsRunning)
            {
                currentFrameTime = frameTime * 0.7f;
            }

            // [추가] Run 전용 프레임 시간
            if (isRunning &&
                currentSprites != null &&
                currentSprites.Length > 0)
            {
                currentFrameTime = runFrameTime;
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
            // [추가] Idle 프레임이 여러 개라면 재생
            if (currentSprites.Length > 1 &&
                currentSprites != downSprites &&
                currentSprites != upSprites &&
                currentSprites != leftSprites &&
                currentSprites != rightSprites)
            {
                frameTimer -= Time.deltaTime;

                if (frameTimer <= 0f)
                {
                    frameTimer = idleFrameTime;
                    frameIndex++;

                    if (frameIndex >= currentSprites.Length)
                        frameIndex = 0;
                }
            }
            else
            {
                // 기존 정지 처리 유지
                frameIndex = 0;
                frameTimer = 0f;
            }
        }

        if (frameIndex >= currentSprites.Length)
            frameIndex = 0;

        sr.sprite = currentSprites[frameIndex];
    }
}
