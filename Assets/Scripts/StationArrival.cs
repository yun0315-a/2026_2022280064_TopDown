using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StationArrival : MonoBehaviour
{
    private class Transfer
    {
        public string sceneName;
        public int keys;
        public float stamina = -1f;
        public bool exhausted;
        public int guideReplies;
        public Dictionary<string, string> memories;
    }

    private static Transfer pending;
    [SerializeField] private Inventory inventory;
    [SerializeField] private PlayerStamina stamina;
    [SerializeField] private Talk arrivalTalk;
    [SerializeField] private Transform playerSpawn;
    [SerializeField] private Transform guideSpawn;
    [SerializeField] private PoliceStationTour tour;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetTransfer() => pending = null;

    public static void Capture(string sceneName, GameObject player)
    {
        pending = new Transfer { sceneName = sceneName };
        if (player.TryGetComponent(out Inventory sourceInventory))
            pending.keys = sourceInventory.keys;
        if (player.TryGetComponent(out PlayerStamina sourceStamina))
        {
            pending.stamina = sourceStamina.stamina;
            pending.exhausted = sourceStamina.IsExhausted;
        }
        pending.memories = ChoiceMemoryManager.Instance?.CaptureMemories();
        var sourceTour = FindFirstObjectByType<PoliceStationTour>();
        if (sourceTour != null) pending.guideReplies = sourceTour.GuideReplyCount;
    }

    private IEnumerator Start()
    {
        if (playerSpawn != null && inventory.TryGetComponent(out Rigidbody2D body))
            body.position = playerSpawn.position;
        if (guideSpawn != null) arrivalTalk.transform.position = guideSpawn.position;

        Transfer transfer = pending?.sceneName == gameObject.scene.name ? pending : null;
        if (transfer == null && tour == null) yield break;
        if (transfer != null) pending = null;

        // Wait for the destination player's Start methods to initialize its HUD.
        yield return null;
        if (transfer != null)
        {
            inventory.RestoreKeys(transfer.keys);
            if (transfer.stamina >= 0f) stamina.RestoreStamina(transfer.stamina, transfer.exhausted);
            if (transfer.memories != null && ChoiceMemoryManager.Instance != null)
                ChoiceMemoryManager.Instance.RestoreMemories(transfer.memories);
        }
        if (tour != null) tour.BeginDownstairs(transfer?.guideReplies ?? 0);
        else arrivalTalk.Say();
    }
}
