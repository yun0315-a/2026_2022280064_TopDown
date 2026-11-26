
using UnityEngine;
using UnityEngine.Events;

public class Talk : MonoBehaviour
{
    [Header("대화 내용")]
    public DialogueLine[] lines;

    [Header("선택지")]
    public string choice1;
    public string choice2;

    public UnityEvent onChoice1;
    public UnityEvent onChoice2;

    [Header("대화 종료 이벤트")]
    public UnityEvent onDialogueEnd;

    [Header("선택 기억 시스템")]
    public bool rememberChoice = false;

    public string memoryId;
    public string choice1Id = "choice_1";
    public string choice2Id = "choice_2";

    public bool showMemoryNotification = true;

    [Header("선택지별 기억 알림")]
    public string choice1RememberCharacter = "서장";
    public string choice2RememberCharacter = "서장";

    [Header("대화 진행 상태")]
    public Talk nextInteractionTalk;

    // 첫 대화 종료 후 다음 상호작용 대사 지정
    public void SetNextInteraction(Talk nextTalk)
    {
        if (nextTalk == this)
        {
            Debug.LogWarning(
                $"{gameObject.name}: 자기 자신을 다음 대화로 설정할 수 없습니다."
            );
            return;
        }

        nextInteractionTalk = nextTalk;

        Debug.Log(
            $"{gameObject.name}: 다음 대화가 " +
            $"{(nextTalk != null ? nextTalk.name : "None")}으로 변경되었습니다."
        );
    }

    [Header("상호작용 UI")]
    public GameObject prompt;
    public DialogueBox dialogueBox;

    // NPC 대화 시작
    public void Say()
    {
        // 다음 대화가 설정되어 있다면 해당 대화 실행
        if (nextInteractionTalk != null &&
            nextInteractionTalk != this)
        {
            nextInteractionTalk.Say();
            return;
        }

        // 기존 퀘스트 대화 시스템 유지
        QuestDialogueSelector selector =
            GetComponent<QuestDialogueSelector>();

        if (selector != null)
        {
            selector.PrepareDialogue();
        }

        // 대화창 실행
        if (dialogueBox != null)
        {
            dialogueBox.Open(this);
        }
        else
        {
            Debug.LogWarning(
                $"{gameObject.name}: DialogueBox가 연결되지 않았습니다."
            );
        }
    }

    // 플레이어가 NPC에게 접근
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log($"NPC Trigger 진입: {gameObject.name}");

        if (prompt != null)
        {
            prompt.SetActive(true);
        }

        if (dialogueBox != null)
        {
            dialogueBox.nearTalk = this;
        }
    }

    // 플레이어가 NPC에게서 멀어짐
    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log($"NPC Trigger 퇴장: {gameObject.name}");

        if (prompt != null)
        {
            prompt.SetActive(false);
        }

        if (dialogueBox != null &&
            dialogueBox.nearTalk == this)
        {
            dialogueBox.nearTalk = null;
        }
    }
}
