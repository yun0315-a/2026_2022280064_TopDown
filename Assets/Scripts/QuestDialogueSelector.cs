
using UnityEngine;

public class QuestDialogueSelector : MonoBehaviour
{
    public enum NPCType
    {
        Elder,
        Guard
    }

    [Header("NPC 종류")]
    public NPCType npcType;

    [Header("퀘스트 관리자")]
    public QuestManager questManager;

    [Header("대화 컴포넌트")]
    public Talk talk;

    [Header("촌장 대사")]
    public DialogueLine[] elderSearchingLines;
    public DialogueLine[] elderPermitLines;
    public DialogueLine[] elderAfterPermitLines;
    public DialogueLine[] elderReturnKeyLines;
    public DialogueLine[] elderCompletedLines;

    [Header("경비원 대사")]
    public DialogueLine[] guardBlockedLines;
    public DialogueLine[] guardPermitLines;
    public DialogueLine[] guardAfterPassLines;

    private DialogueLine[] originalLines;
    private string originalChoice1;
    private string originalChoice2;

    void Awake()
    {
        if (talk == null)
            talk = GetComponent<Talk>();

        if (talk != null)
        {
            originalLines = talk.lines;
            originalChoice1 = talk.choice1;
            originalChoice2 = talk.choice2;
        }
    }

    public void PrepareDialogue()
    {
        if (questManager == null || talk == null)
            return;

        QuestManager.QuestState state =
            questManager.questState;

        // 기본적으로 퀘스트 대화에서는 선택지 제거
        talk.choice1 = "";
        talk.choice2 = "";

        if (npcType == NPCType.Elder)
        {
            switch (state)
            {
                case QuestManager.QuestState.NotStarted:
                    talk.lines = originalLines;
                    talk.choice1 = originalChoice1;
                    talk.choice2 = originalChoice2;
                    break;

                case QuestManager.QuestState.SearchingKey:
                    talk.lines = elderSearchingLines;
                    break;

                case QuestManager.QuestState.BlockedByGuard:
                    talk.lines = elderPermitLines;
                    break;

                case QuestManager.QuestState.HasPermit:
                    talk.lines = elderAfterPermitLines;
                    break;

                case QuestManager.QuestState.PassageOpened:

                    if (questManager.hasVillageKey)
                    {
                        talk.lines = elderReturnKeyLines;
                    }
                    else
                    {
                        talk.lines = elderAfterPermitLines;
                    }

                    break;

                case QuestManager.QuestState.Completed:
                    talk.lines = elderCompletedLines;
                    break;
            }
        }
        else if (npcType == NPCType.Guard)
        {
            switch (state)
            {
                case QuestManager.QuestState.NotStarted:
                case QuestManager.QuestState.SearchingKey:
                case QuestManager.QuestState.BlockedByGuard:
                    talk.lines = guardBlockedLines;
                    break;

                case QuestManager.QuestState.HasPermit:
                    talk.lines = guardPermitLines;
                    break;

                case QuestManager.QuestState.PassageOpened:
                case QuestManager.QuestState.Completed:
                    talk.lines = guardAfterPassLines;
                    break;
            }
        }
    }
}
