
using System.Collections.Generic;
using UnityEngine;

public class ChoiceMemoryManager : MonoBehaviour
{
    public static ChoiceMemoryManager Instance { get; private set; }

    private readonly Dictionary<string, string> memories =
        new Dictionary<string, string>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // 플레이어의 선택 기록
    public void Remember(string memoryId, string choiceId)
    {
        if (string.IsNullOrEmpty(memoryId) ||
            string.IsNullOrEmpty(choiceId))
        {
            Debug.LogWarning("선택 기억 ID가 비어 있습니다.");
            return;
        }

        memories[memoryId] = choiceId;

        Debug.Log($"선택 기억 저장: {memoryId} = {choiceId}");
    }

    // 특정 선택을 했는지 확인
    public bool HasChosen(string memoryId, string choiceId)
    {
        return memories.TryGetValue(memoryId, out string savedChoice)
            && savedChoice == choiceId;
    }

    // 저장된 선택 조회
    public string GetChoice(string memoryId)
    {
        return memories.TryGetValue(memoryId, out string choice)
            ? choice
            : "";
    }

    // 해당 선택 기록이 존재하는지 확인
    public bool HasMemory(string memoryId)
    {
        return memories.ContainsKey(memoryId);
    }

    // 테스트용 기억 초기화
    public void ClearMemories()
    {
        memories.Clear();
        Debug.Log("모든 선택 기억을 초기화했습니다.");
    }

    public Dictionary<string, string> CaptureMemories() => new(memories);

    public void RestoreMemories(Dictionary<string, string> saved)
    {
        memories.Clear();
        foreach (var entry in saved)
            memories.Add(entry.Key, entry.Value);
    }
}
