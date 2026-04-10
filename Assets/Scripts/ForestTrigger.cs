using UnityEngine;

public class ForestTrigger : MonoBehaviour
{
    public bool isEntrance;
    public ForestManager manager;
    public Transform checkpointPosition; //sia per l'entrata che per l'uscita

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (isEntrance)
            {
                manager.ActivateForest(checkpointPosition);
            }
            else
            {
                manager.ClearForest();

                if (checkpointPosition != null)
                {
                    manager.player.SetRespawnPoint(checkpointPosition.position);
                }
            }

            // Disattiva questo trigger così non scatta due volte
            GetComponent<Collider2D>().enabled = false;
        }
    }
}

