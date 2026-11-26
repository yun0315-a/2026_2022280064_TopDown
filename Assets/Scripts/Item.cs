
using UnityEngine;

public class Item : MonoBehaviour
{
    [Header("퀘스트 설정")]
    public bool isVillageKey = false;
    public QuestManager questManager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Inventory inventory = other.GetComponent<Inventory>();

        if (inventory == null)
            return;

        // 촌장의 열쇠라면 퀘스트 상태 확인
        if (isVillageKey)
        {
            if (questManager == null)
            {
                Debug.LogWarning("QuestManager가 연결되지 않았습니다.");
                return;
            }

            if (questManager.questState !=
                QuestManager.QuestState.PassageOpened)
            {
                Debug.Log("아직 촌장의 열쇠를 획득할 수 없습니다.");
                return;
            }

            if (questManager.hasVillageKey)
                return;

            questManager.GetVillageKey();

            if (!questManager.hasVillageKey)
                return;
        }

        // 기존 인벤토리에 열쇠 추가
        inventory.AddKey();

        Destroy(gameObject);
    }
}
