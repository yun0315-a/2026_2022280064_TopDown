
using UnityEngine;

public class GuardNPC : MonoBehaviour
{
    [Header("NPC 이동")]
    public Vector2 detectionSize = new Vector2(6f, 2f);
    public Vector2 detectionOffset = Vector2.zero;
    public float stopDistance = 1f;
    public float moveSpeed = 2f;

    [Header("통행 제한")]
    public Transform returnPoint;
    public float returnDistance = 0.3f;

    private Transform player;
    private Vector3 startPosition;
    private Talk talk;
    private DialogueBox dialogueBox;

    private bool hasTriggered = false;

    private enum State
    {
        Idle,
        Approach,
        Talking,
        Returning,
        Waiting
    }

    private State state = State.Idle;

    void Start()
    {
        startPosition = transform.position;

        talk = GetComponent<Talk>();

        if (talk != null)
            dialogueBox = talk.dialogueBox;

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        // 직사각형 감지 범위 계산
        Vector2 detectionCenter =
            (Vector2)startPosition + detectionOffset;

        Vector2 offset =
            (Vector2)player.position - detectionCenter;

        bool playerDetected =
            Mathf.Abs(offset.x) <= detectionSize.x / 2f &&
            Mathf.Abs(offset.y) <= detectionSize.y / 2f;

        switch (state)
        {
            case State.Idle:

                if (!hasTriggered && playerDetected)
                {
                    hasTriggered = true;
                    state = State.Approach;
                }
                break;

            case State.Approach:

                if (distance > stopDistance)
                {
                    MoveTo(player.position);
                }
                else
                {
                    if (talk != null && dialogueBox != null &&
                        talk.lines != null && talk.lines.Length > 0 &&
                        !dialogueBox.isOpen)
                    {
                        talk.Say();
                        state = State.Talking;
                    }
                }
                break;

            case State.Talking:

                if (!dialogueBox.isOpen)
                {
                    state = State.Returning;
                }
                break;

            case State.Returning:

                MoveTo(startPosition);

                if (Vector2.Distance(
                    transform.position,
                    startPosition) < 0.05f)
                {
                    transform.position = startPosition;
                    state = State.Waiting;
                }
                break;

            case State.Waiting:

                if (!playerDetected)
                {
                    hasTriggered = false;
                    state = State.Idle;
                }
                break;
        }
    }

    void MoveTo(Vector3 target)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );
    }

    void OnDrawGizmosSelected()
    {
        // 직사각형 감지 범위 표시
        Gizmos.color = Color.yellow;

        Vector3 center = Application.isPlaying
            ? startPosition
            : transform.position;

        center += (Vector3)detectionOffset;

        Gizmos.DrawWireCube(
            center,
            new Vector3(
                detectionSize.x,
                detectionSize.y,
                0f
            )
        );

        // 복귀 지점 표시
        if (returnPoint != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(
                returnPoint.position,
                returnDistance
            );
        }
    }
}
