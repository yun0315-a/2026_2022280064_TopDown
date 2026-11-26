
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class NPCWaypointMover : MonoBehaviour
{
    [System.Serializable]
    public class Waypoint
    {
        public Transform point;
        public float waitSeconds = 0f;
        public UnityEvent onArrived;
    }

    [Header("이동 경로")]
    public Waypoint[] waypoints;

    [Header("이동 설정")]
    public float moveSpeed = 2f;
    public float arriveDistance = 0.05f;

    [Header("전체 이동 종료")]
    public UnityEvent onMovementComplete;

    private Coroutine moveRoutine;
    private bool completed = false;

    public void StartMoving()
{
    Debug.Log("정보석 이동 명령 실행!");

    if (completed || moveRoutine != null)
        return;

    moveRoutine = StartCoroutine(MoveRoutine());
}

    private IEnumerator MoveRoutine()
    {
        foreach (Waypoint waypoint in waypoints)
        {
            if (waypoint.point == null)
                continue;

            Vector3 target = waypoint.point.position;
            target.z = transform.position.z;

            while (Vector2.Distance(
                transform.position, target) > arriveDistance)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    target,
                    moveSpeed * Time.deltaTime
                );

                yield return null;
            }

            transform.position = target;

            waypoint.onArrived?.Invoke();

            if (waypoint.waitSeconds > 0f)
                yield return new WaitForSeconds(
                    waypoint.waitSeconds
                );
        }

        completed = true;
        moveRoutine = null;

        Debug.Log($"{gameObject.name}: 이동 완료");

        onMovementComplete?.Invoke();
    }
}
