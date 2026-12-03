using UnityEngine;
public class Door : MonoBehaviour
{
    public Transform target;
    public GameObject prompt;
    public DialogueBox dialogueBox;
    public int needKeys = 0;
    public Talk lockedTalk;
    [SerializeField] private SceneMove stairsTransition;
    private Transform player;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            prompt.SetActive(true);
            dialogueBox.nearDoor = this;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(false);
            if (dialogueBox.nearDoor == this) dialogueBox.nearDoor = null;
        }
    }
    private void Update()
    {
        if (stairsTransition != null && dialogueBox.nearDoor == this)
            prompt.SetActive(stairsTransition.CanEnter);
    }

    public void Use()
    {
        if (stairsTransition != null)
        {
            if (player != null) stairsTransition.Enter(player.gameObject);
            return;
        }
        Inventory inventory = player.GetComponent<Inventory>();
        if (inventory.keys >= needKeys)
        {
            player.position = target.position;
        }
        else { lockedTalk.Say(); }
    }
}
