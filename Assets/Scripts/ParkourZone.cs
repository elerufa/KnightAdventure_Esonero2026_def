using UnityEngine;

public class ParkourZone : MonoBehaviour
{
    public enum ZoneType { StartParkour, EndParkour }

    [Header("Impostazioni Trigger")]
    [Tooltip("StartParkour ferma il bambino. EndParkour lo fa riapparire.")]
    public ZoneType zoneType;

    [Tooltip("Se è un EndParkour, dove deve apparire il bambino?")]
    public Transform spawnPoint;

    private ChildAI childAI;

    void Start()
    {
        // Trova in automatico il bambino nella scena all'avvio
        childAI = Object.FindFirstObjectByType<ChildAI>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Controlla se a toccare il trigger è stato il Player
        if (collision.CompareTag("Player") && childAI != null)
        {
            if (zoneType == ZoneType.StartParkour)
            {
                // Dice al bambino di fermarsi e aspettare
                childAI.SetParkourWait(true);
            }
            else if (zoneType == ZoneType.EndParkour)
            {
                // Se non è stato assegnato un punto di spawn, usa la posizione del trigger stesso
                Transform pointToSpawn = (spawnPoint != null) ? spawnPoint : transform;

                // Chiama il bambino a sé e lo rimette in movimento
                childAI.TeleportAfterParkour(pointToSpawn);
            }
        }
    }
}
