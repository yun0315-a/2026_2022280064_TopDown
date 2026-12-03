
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerStamina : MonoBehaviour
{
    [Header("스태미나 설정")]
    public float maxStamina = 100f;
    public float stamina = 100f;
    public float drainRate = 25f;
    public float recoveryRate = 15f;
    public float unlockStamina = 25f;

    [Header("UI")]
    public Image staminaFill;

    public bool IsRunning { get; private set; }

    private bool exhausted = false;

    void Start()
    {
        stamina = maxStamina;
        UpdateUI();
    }

    public void RestoreStamina(float amount, bool wasExhausted)
    {
        stamina = Mathf.Clamp(amount, 0f, maxStamina);
        exhausted = wasExhausted;
        IsRunning = false;
        UpdateUI();
    }

    public bool IsExhausted => exhausted;

    public void UpdateStamina(bool isMoving)
    {
        Keyboard kb = Keyboard.current;

        bool shiftHeld = kb != null &&
            (kb.leftShiftKey.isPressed ||
             kb.rightShiftKey.isPressed);

        if (exhausted && stamina >= unlockStamina)
            exhausted = false;

        IsRunning = shiftHeld && isMoving &&
                    !exhausted && stamina > 0f;

        if (IsRunning)
        {
            stamina -= drainRate * Time.deltaTime;

            if (stamina <= 0f)
            {
                stamina = 0f;
                exhausted = true;
                IsRunning = false;
            }
        }
        else
        {
            stamina += recoveryRate * Time.deltaTime;
        }

        stamina = Mathf.Clamp(stamina, 0f, maxStamina);
        UpdateUI();
    }

    private void UpdateUI()
{
    if (staminaFill == null) return;

    staminaFill.fillAmount = stamina / maxStamina;
}
}

