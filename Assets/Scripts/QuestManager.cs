
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public enum QuestState
    {
        NotStarted,
        SearchingKey,
        BlockedByGuard,
        HasPermit,
        PassageOpened,
        Completed
    }

    [Header("퀘스트 진행 상태")]
    public QuestState questState = QuestState.NotStarted;

    [Header("퀘스트 전용 아이템")]
    public bool hasVillageKey = false;
    public bool hasPermit = false;

    [Header("플레이어 인벤토리")]
    public Inventory playerInventory;

    public void StartQuest()
    {
        if (questState != QuestState.NotStarted)
            return;

        questState = QuestState.SearchingKey;

        Debug.Log("퀘스트 시작: 촌장의 열쇠 찾기");
    }

    public void BlockedByGuard()
    {
        if (questState != QuestState.SearchingKey)
            return;

        questState = QuestState.BlockedByGuard;

        Debug.Log("경비원에게 막혔습니다. 촌장에게 돌아가세요.");
    }

    public void GetPermit()
    {
        if (questState != QuestState.BlockedByGuard)
            return;

        hasPermit = true;
        questState = QuestState.HasPermit;

        Debug.Log("촌장의 통행 허가서를 획득했습니다!");
    }

    public void OpenPassage()
    {
        if (questState != QuestState.HasPermit || !hasPermit)
            return;

        questState = QuestState.PassageOpened;

        Debug.Log("경비원이 통행을 허가했습니다.");
    }

    public void GetVillageKey()
    {
        if (questState != QuestState.PassageOpened)
            return;

        if (hasVillageKey)
            return;

        hasVillageKey = true;

        Debug.Log("촌장의 열쇠를 획득했습니다!");
    }

    public void ReturnVillageKey()
    {
        if (questState != QuestState.PassageOpened)
            return;

        if (!hasVillageKey)
        {
            Debug.Log("촌장의 열쇠를 가지고 있지 않습니다.");
            return;
        }

        if (playerInventory == null)
        {
            Debug.LogWarning("플레이어 인벤토리가 연결되지 않았습니다.");
            return;
        }

        if (!playerInventory.RemoveKey())
        {
            Debug.LogWarning("인벤토리에 열쇠가 없습니다.");
            return;
        }

        hasVillageKey = false;
        questState = QuestState.Completed;

        Debug.Log("퀘스트 완료! 촌장에게 열쇠를 반환했습니다.");
    }
    public void CompleteQuest()
{
    if (questState != QuestState.PassageOpened)
        return;

    if (!hasVillageKey)
        return;

    questState = QuestState.Completed;

    Debug.Log("퀘스트 완료! 다음 내용을 진행하세요.");
}

    public bool CanPass()
    {
        return hasPermit &&
            (questState == QuestState.HasPermit ||
             questState == QuestState.PassageOpened ||
             questState == QuestState.Completed);
    }

    public bool CanReturnKey()
    {
        return questState == QuestState.PassageOpened
            && hasVillageKey;
    }
}
