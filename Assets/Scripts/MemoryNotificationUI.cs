
using System.Collections;
using UnityEngine;
using TMPro;

public class MemoryNotificationUI : MonoBehaviour
{
    [Header("UI")]
    public CanvasGroup canvasGroup;
    public TMP_Text notificationText;

    [Header("애니메이션 설정")]
    public float fadeInTime = 0.3f;
    public float stayTime = 1.5f;
    public float fadeOutTime = 1.2f;

    private Coroutine currentRoutine;

    void Awake()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void Show(string characterName)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        string particle = GetParticle(characterName);

        notificationText.text =
            $"{characterName}{particle} 당신의 선택을 기억할 것입니다.";

        currentRoutine = StartCoroutine(PlayNotification());
    }

    IEnumerator PlayNotification()
    {
        float time = 0f;
        canvasGroup.alpha = 0f;

        // 페이드 인
        while (time < fadeInTime)
        {
            time += Time.unscaledDeltaTime;
            canvasGroup.alpha =
                Mathf.Clamp01(time / Mathf.Max(fadeInTime, 0.001f));

            yield return null;
        }

        canvasGroup.alpha = 1f;

        // 잠시 유지
        yield return new WaitForSecondsRealtime(stayTime);

        // 페이드 아웃
        time = 0f;

        while (time < fadeOutTime)
        {
            time += Time.unscaledDeltaTime;
            canvasGroup.alpha =
                1f - Mathf.Clamp01(
                    time / Mathf.Max(fadeOutTime, 0.001f)
                );

            yield return null;
        }

        canvasGroup.alpha = 0f;
        currentRoutine = null;
    }

    string GetParticle(string name)
    {
        if (string.IsNullOrEmpty(name))
            return "는";

        char last = name[name.Length - 1];

        if (last >= '가' && last <= '힣')
            return (last - '가') % 28 == 0 ? "는" : "은";

        return "는";
    }
}
