using UnityEngine.UI;   // 맨 위 using 줄들 아래에 추가
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;

public class DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;

    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;

    public bool isOpen = false;
    public Talk nearTalk;
    public Door nearDoor;

    private Talk current;
    private int index = 0;
    private bool choosing = false;
    public MemoryNotificationUI memoryNotificationUI;
    public Image portraitImage;   // public 변수들 아래에 추가
    private readonly Queue<Talk> pendingDialogues = new();
    public bool HasPendingDialogue => isOpen || pendingDialogues.Count > 0;

    void Update()
{
    if (Time.timeScale == 0f) return;

    if (!isOpen && pendingDialogues.Count > 0)
    {
        BeginDialogue(pendingDialogues.Dequeue());
        return;
    }

    Keyboard kb = Keyboard.current;

    if (kb == null)
        return;
        // 선택지 입력
        if (choosing)
    {
        if (kb.digit1Key.wasPressedThisFrame ||
            kb.numpad1Key.wasPressedThisFrame)
        {
            Debug.Log("1번 선택 입력 감지");
            Choose(1);
        }
        else if (kb.digit2Key.wasPressedThisFrame ||
                 kb.numpad2Key.wasPressedThisFrame)
        {
            Debug.Log("2번 선택 입력 감지");
            Choose(2);
        }

        return;
    }

    // 대화 및 상호작용
    if (kb.eKey.wasPressedThisFrame)
    {
        if (isOpen)
        {
            Next();
        }
        else if (nearTalk != null)
        {
            nearTalk.Say();
        }
        else if (nearDoor != null)
        {
            nearDoor.Use();
        }
    }
}


    public void Open(Talk talk)
    {
        if (talk == null) return;
        if (isOpen || Time.timeScale == 0f)
        {
            if (talk != current && !pendingDialogues.Contains(talk))
                pendingDialogues.Enqueue(talk);
            return;
        }

        BeginDialogue(talk);
    }

    private void BeginDialogue(Talk talk)
    {
        if (talk != null && talk.TryGetComponent(out QuestDialogueSelector selector))
            selector.PrepareDialogue();

        if (talk == null ||
            talk.lines == null ||
            talk.lines.Length == 0)
        {
            Debug.LogWarning("대화 내용이 없습니다.");
            return;
        }

        current = talk;
        index = 0;
        choosing = false;
        isOpen = true;

        choicePanel.SetActive(false);
        panel.SetActive(true);

        talk.onDialogueStart?.Invoke();
        ShowLine();
    }

    void ShowLine()
    {
        nameText.text = current.lines[index].speaker;
        bodyText.text = current.lines[index].text;
        Sprite face = current.lines[index].portrait;   // 추가
        portraitImage.sprite = face;   // 추가
        portraitImage.gameObject.SetActive(face != null);   // 추가
        // 아래 두 줄(bool last ...)은 그대로

        bool last =
            index == current.lines.Length - 1;

        if (last &&
            !string.IsNullOrEmpty(current.choice1))
        {
            ShowChoices();
        }
    }

    void Next()
    {
        index++;

        if (index < current.lines.Length)
        {
            ShowLine();
        }
        else
        {
            Close(true);
        }
    }

    void ShowChoices()
    {
        choosing = true;

        choiceText1.text = "1. " + current.choice1;
        choiceText2.text = "2. " + current.choice2;

        choicePanel.SetActive(true);
    }

    
void Choose(int number)
{
    Talk chosen = current;

    if (chosen == null)
        return;

    // 플레이어 선택 기억
    if (chosen.rememberChoice)
    {
        if (ChoiceMemoryManager.Instance != null)
        {
            string choiceId = number == 1
                ? chosen.choice1Id
                : chosen.choice2Id;

            ChoiceMemoryManager.Instance.Remember(
                chosen.memoryId,
                choiceId
            );

            if (chosen.showMemoryNotification &&
    memoryNotificationUI != null)
{
    string characterName = number == 1
        ? chosen.choice1RememberCharacter
        : chosen.choice2RememberCharacter;

    if (!string.IsNullOrWhiteSpace(characterName))
    {
        memoryNotificationUI.Show(characterName);
    }
}
        }
        else
        {
            Debug.LogWarning(
                "ChoiceMemoryManager가 씬에 없습니다."
            );
        }
    }

    // 기존 대화 종료
    Close(false);

    // 기존 UnityEvent 실행
    if (number == 1)
    {
        chosen.onChoice1.Invoke();
    }
    else
    {
        chosen.onChoice2.Invoke();
    }
}


    void Close(bool completed)
{
    Talk finishedTalk = current;

    choosing = false;
    isOpen = false;

    panel.SetActive(false);
    choicePanel.SetActive(false);

    current = null;

    if (!completed || finishedTalk == null)
        return;

    // 기존 퀘스트 처리
    QuestDialogueSelector selector =
        finishedTalk.GetComponent<QuestDialogueSelector>();

    if (selector != null && selector.questManager != null)
    {
        QuestManager quest = selector.questManager;

        if (selector.npcType == QuestDialogueSelector.NPCType.Guard)
        {
            if (quest.questState == QuestManager.QuestState.SearchingKey)
                quest.BlockedByGuard();

            else if (quest.questState == QuestManager.QuestState.HasPermit)
                quest.OpenPassage();
        }
        else if (selector.npcType == QuestDialogueSelector.NPCType.Elder)
        {
            if (quest.questState == QuestManager.QuestState.BlockedByGuard)
                quest.GetPermit();
        }
    }

   Debug.Log(
    $"대화 종료 이벤트 실행: {finishedTalk.gameObject.name}"
);

finishedTalk.onDialogueEnd?.Invoke();
}
}
