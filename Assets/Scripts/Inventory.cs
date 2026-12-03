
using UnityEngine;
using TMPro;

public class Inventory : MonoBehaviour
{
    public int keys = 0;
    public TMP_Text keyText;

    public void AddKey()
    {
        keys += 1;
        UpdateUI();
    }

    public void RestoreKeys(int count)
    {
        keys = Mathf.Max(0, count);
        UpdateUI();
    }

    // 열쇠 반환 또는 사용
    public bool RemoveKey()
    {
        if (keys <= 0)
            return false;

        keys -= 1;
        UpdateUI();

        return true;
    }

    void UpdateUI()
    {
        if (keyText != null)
        {
            keyText.text = "열쇠 " + keys;
        }
    }

    void Start()
    {
        UpdateUI();
    }
}
