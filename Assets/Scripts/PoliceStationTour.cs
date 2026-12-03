using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PoliceStationTour : MonoBehaviour
{
    public enum TourState
    {
        ChiefIntroduction,
        UpperHall,
        FirstFloorTour,
        VisitorEvent,
        TeamArrival,
        FreeExploration,
        DispatchPrepared
    }

    [SerializeField] private NPCWaypointMover guide;
    [SerializeField] private Talk guideInteraction;
    [SerializeField] private Collider2D guideTrigger;
    [SerializeField] private Talk[] guideReplies;
    [SerializeField] private GameObject visitor;
    [SerializeField] private Talk visitorDialogue;
    [SerializeField] private TMP_Text announcement;
    [SerializeField] private string futureOutcome;
    [SerializeField] private Talk teamArrival;
    [SerializeField] private Talk dispatchDialogue;
    [SerializeField] private DialogueBox dialogueBox;

    private int replyIndex;
    public int GuideReplyCount => replyIndex;
    public TourState State { get; private set; }
    public bool DispatchReady => State == TourState.DispatchPrepared;

    private bool IsGuiding => State == TourState.UpperHall || State == TourState.FirstFloorTour;

    private void Awake()
    {
        SetInteraction(false);
        if (guideReplies == null) return;

        foreach (var reply in guideReplies)
        {
            if (reply == null) continue;
            reply.onDialogueStart ??= new UnityEvent();
            reply.onDialogueEnd ??= new UnityEvent();
            reply.onDialogueStart.AddListener(PauseForReply);
            reply.onDialogueEnd.AddListener(ResumeAfterReply);
        }
    }

    public void BeginUpperHall(string routeId) => BeginGuide(TourState.UpperHall, routeId);
    public void BeginDownstairs(int previousReplies)
    {
        if (State != TourState.ChiefIntroduction) return;
        replyIndex = previousReplies;
        BeginGuide(TourState.FirstFloorTour, "first_floor_tour");
    }

    private void BeginGuide(TourState state, string routeId)
    {
        if (State != TourState.ChiefIntroduction) return;
        State = state;
        SetNextReply();
        SetInteraction(true);
        guide.StartRoute(routeId);
    }

    public void FinishUpperHall()
    {
        if (State == TourState.UpperHall) SetInteraction(false);
    }

    public void IntroduceVisitor()
    {
        if (State != TourState.FirstFloorTour) return;
        State = TourState.VisitorEvent;
        SetInteraction(false);
        guide.PauseMoving();
        StartCoroutine(ShowVisitor());
    }

    public void FinishVisitor()
    {
        if (State != TourState.VisitorEvent) return;
        State = TourState.FirstFloorTour;
        SetInteraction(true);
        guide.ResumeMoving();
    }

    public void FinishRecordedVisitor()
    {
        if (State == TourState.VisitorEvent) StartCoroutine(ShowOutcome());
    }

    public void ArriveAtTeam()
    {
        if (State != TourState.FirstFloorTour) return;
        State = TourState.TeamArrival;
        SetInteraction(false);
        teamArrival.Say();
    }

    public void StartFreeExploration()
    {
        if (State != TourState.TeamArrival) return;
        State = TourState.FreeExploration;
        guideInteraction.SetNextInteraction(dispatchDialogue);
        SetInteraction(true);
    }

    public void PrepareDispatch()
    {
        if (State != TourState.FreeExploration) return;
        State = TourState.DispatchPrepared;
        SetInteraction(false);
    }

    private void PauseForReply()
    {
        if (IsGuiding) guide.PauseMoving();
    }

    private void ResumeAfterReply()
    {
        if (!IsGuiding) return;
        replyIndex++;
        SetNextReply();
        guide.ResumeMoving();
    }

    private void SetNextReply()
    {
        if (guideReplies == null || guideReplies.Length == 0) return;
        guideInteraction.SetNextInteraction(guideReplies[Mathf.Min(replyIndex, guideReplies.Length - 1)]);
    }

    private void SetInteraction(bool active)
    {
        guideTrigger.enabled = active;
        if (active) return;
        if (guideInteraction.prompt != null) guideInteraction.prompt.SetActive(false);
        if (dialogueBox.nearTalk == guideInteraction) dialogueBox.nearTalk = null;
    }

    private IEnumerator ShowVisitor()
    {
        visitor.SetActive(true);
        yield return ShowAnnouncement(announcement.text);
        while (dialogueBox.HasPendingDialogue) yield return null;
        visitorDialogue.Say();
    }

    private IEnumerator ShowOutcome()
    {
        yield return ShowAnnouncement(futureOutcome);
        FinishVisitor();
    }

    private IEnumerator ShowAnnouncement(string message)
    {
        announcement.text = message;
        announcement.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(1.4f);
        announcement.gameObject.SetActive(false);
    }
}
