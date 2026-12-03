using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneMove : MonoBehaviour
{
    public string sceneName;
    [SerializeField] private bool requireUnlock;
    [SerializeField] private bool requireInteraction;
    [SerializeField] private bool transferPlayerState;
    [Min(0f)] [SerializeField] private float fadeSeconds;
    private bool unlocked;
    private bool loading;
    private float fadeAlpha;

    public void Unlock() => unlocked = true;
    public bool CanEnter => !loading && (!requireUnlock || unlocked);

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!requireInteraction) Enter(other.gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!requireInteraction && requireUnlock && unlocked) Enter(other.gameObject);
    }

    public void Enter(GameObject player)
    {
        if (!CanEnter || player == null || !player.CompareTag("Player")) return;
        if (transferPlayerState) StationArrival.Capture(sceneName, player);
        Go();
    }

    public void Go()
    {
        if (!CanEnter) return;
        loading = true;
        if (fadeSeconds > 0f) StartCoroutine(FadeAndLoad());
        else Load();
    }

    private IEnumerator FadeAndLoad()
    {
        float elapsed = 0f;
        while (elapsed < fadeSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeAlpha = Mathf.Clamp01(elapsed / fadeSeconds);
            yield return null;
        }
        Load();
    }

    private void OnGUI()
    {
        if (fadeAlpha <= 0f || Event.current.type != EventType.Repaint) return;
        Color previous = GUI.color;
        int previousDepth = GUI.depth;
        GUI.depth = -100;
        GUI.color = new Color(0f, 0f, 0f, fadeAlpha);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = previous;
        GUI.depth = previousDepth;
    }

    private void Load()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
