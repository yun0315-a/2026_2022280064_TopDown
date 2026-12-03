using UnityEngine;

public class RestrictedDoor : MonoBehaviour
{
    [SerializeField] private bool restricted = true;
    [SerializeField] private Collider2D blocker;
    [SerializeField] private Collider2D interactionTrigger;
    [SerializeField] private Talk notice;

    private void Awake() => SetRestricted(restricted);

    public void SetRestricted(bool value)
    {
        restricted = value;
        blocker.enabled = value;
        interactionTrigger.enabled = value;
        notice.enabled = value;
        if (!value)
        {
            if (notice.prompt != null) notice.prompt.SetActive(false);
            if (notice.dialogueBox != null && notice.dialogueBox.nearTalk == notice)
                notice.dialogueBox.nearTalk = null;
        }
    }
}
