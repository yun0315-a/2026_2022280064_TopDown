using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NPCWaypointMover : MonoBehaviour
{
    [Serializable]
    public class Waypoint
    {
        public Transform point;
        [Min(0f)] public float waitSeconds;
        public UnityEvent onArrived;
        public Talk dialogue;
        public bool waitForDialogue = true;
    }

    [Serializable]
    public class Route
    {
        public string id;
        public bool repeatable;
        [Min(0.01f)] public float moveSpeed = 2f;
        [Min(0.001f)] public float arriveDistance = 0.05f;
        public Waypoint[] waypoints = Array.Empty<Waypoint>();
        public UnityEvent onMovementComplete;
        public bool guidePlayer;
        public Transform player;
        [Min(0.01f)] public float maximumDistance = 3f;
        [Min(0f)] public float resumeDistance = 2f;
        public bool waitAtDestination;
    }

    [Header("기존 경로 (StartMoving)")]
    public Waypoint[] waypoints;
    public float moveSpeed = 2f;
    public float arriveDistance = 0.05f;
    public UnityEvent onMovementComplete;

    [Header("이름이 있는 경로 (StartRoute)")]
    public Route[] routes = Array.Empty<Route>();

    private readonly HashSet<Route> completedRoutes = new();
    private Coroutine movement;
    private bool legacyCompleted;
    private bool paused;
    private int runId;
    public bool IsMoving => movement != null;

    public void StartMoving()
    {
        if (legacyCompleted || IsMoving) return;
        Begin(new Route
        {
            waypoints = waypoints,
            moveSpeed = moveSpeed,
            arriveDistance = arriveDistance,
            onMovementComplete = onMovementComplete
        }, true);
    }

    public void StartRoute(string id)
    {
        if (IsMoving || string.IsNullOrWhiteSpace(id)) return;
        Route route = Array.Find(routes, candidate => candidate != null && candidate.id == id);
        if (route == null)
        {
            Debug.LogWarning($"{name}: 이동 경로 '{id}'를 찾을 수 없습니다.", this);
            return;
        }

        if (route.repeatable || !completedRoutes.Contains(route)) Begin(route, false);
    }

    public void PauseMoving() { if (IsMoving) paused = true; }
    public void ResumeMoving() => paused = false;

    public void CancelMoving()
    {
        if (movement == null) return;
        ++runId;
        StopCoroutine(movement);
        movement = null;
        paused = false;
    }

    private void OnDisable() => CancelMoving();

    private void Begin(Route route, bool legacy)
    {
        if (!isActiveAndEnabled || route.waypoints == null ||
            !Array.Exists(route.waypoints, waypoint => waypoint?.point != null)) return;

        if (route.guidePlayer && route.player == null)
        {
            Debug.LogWarning($"{name}: 안내 경로에 Player Transform이 필요합니다.", this);
            return;
        }

        paused = false;
        movement = StartCoroutine(Move(route, legacy, ++runId));
    }

    private IEnumerator Move(Route route, bool legacy, int currentRun)
    {
        // Coroutine handle must be assigned before any waypoint or completion listener can fire.
        yield return null;
        bool waitingForPlayer = false;
        float maximum = Mathf.Max(0.01f, route.maximumDistance);
        float resume = Mathf.Clamp(route.resumeDistance, 0.01f, maximum);

        foreach (Waypoint waypoint in route.waypoints)
        {
            if (waypoint?.point == null) continue;
            Vector3 target = waypoint.point.position;
            target.z = transform.position.z;

            while (true)
            {
                if (route.guidePlayer)
                {
                    if (route.player == null) { CancelMoving(); yield break; }
                    float distance = Vector2.Distance(transform.position, route.player.position);
                    waitingForPlayer = waitingForPlayer ? distance > resume : distance > maximum;
                }

                if (!paused && !waitingForPlayer)
                {
                    if (Vector2.Distance(transform.position, target) <= Mathf.Max(0.001f, route.arriveDistance))
                        break;
                    transform.position = Vector3.MoveTowards(transform.position, target,
                        Mathf.Max(0.01f, route.moveSpeed) * Time.deltaTime);
                }
                yield return null;
            }

            transform.position = target;
            waypoint.onArrived?.Invoke();
            if (currentRun != runId) yield break;

            if (waypoint.dialogue != null)
            {
                Talk dialogue = waypoint.dialogue;
                dialogue.Say();
                while (waypoint.waitForDialogue && dialogue.dialogueBox != null &&
                       dialogue.dialogueBox.HasPendingDialogue)
                    yield return null;
            }

            float remaining = waypoint.waitSeconds;
            while (remaining > 0f)
            {
                yield return null;
                if (!paused) remaining -= Time.deltaTime;
            }
        }

        while (paused || (route.guidePlayer && route.waitAtDestination &&
               route.player != null && Vector2.Distance(transform.position, route.player.position) > resume))
            yield return null;

        if (route.guidePlayer && route.player == null) { CancelMoving(); yield break; }
        if (legacy) legacyCompleted = true;
        else completedRoutes.Add(route);
        movement = null;
        route.onMovementComplete?.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        DrawRoute(waypoints, Color.yellow);
        foreach (Route route in routes)
            if (route != null) DrawRoute(route.waypoints, Color.cyan);
    }

    private void DrawRoute(Waypoint[] points, Color color)
    {
        if (points == null) return;
        Gizmos.color = color;
        Vector3 previous = transform.position;
        foreach (Waypoint waypoint in points)
        {
            if (waypoint?.point == null) continue;
            Vector3 position = waypoint.point.position;
            Gizmos.DrawLine(previous, position);
            Gizmos.DrawWireSphere(position, 0.15f);
            previous = position;
        }
    }
}
