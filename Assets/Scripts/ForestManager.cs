using UnityEngine;
using System.Collections.Generic;

public class ForestManager : MonoBehaviour
{
    [Header("Setup Riferimenti")]
    public PlayerController player;
    public Transform playerTransform; // Serve per darlo all'AI dei nemici
    public GameObject blockWall; // Il muro invisibile che impedirà di tornare indietro

    [Header("Spawn Nemici")]
    public GameObject enemyPrefab;
    public int enemiesToSpawn; // Quanti nemici vuoi far apparire
    public Transform[] spawnPoints; // Metti qui i punti dove vuoi farli nascere

    private List<EnemyHealth> spawnedEnemies = new List<EnemyHealth>();

    public void ActivateForest(Transform newRespawn)
    {
        // 1. Aggiorna il checkpoint
        player.SetRespawnPoint(newRespawn.position);

        // 2. Attiva il muro dietro il player per non farlo tornare indietro
        if (blockWall != null) blockWall.SetActive(true);

        // 3. Spawna i nemici
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            // Evitiamo errori se chiedi più nemici dei punti di spawn disponibili
            if (i < spawnPoints.Length)
            {
                GameObject enemy = Instantiate(enemyPrefab, spawnPoints[i].position, Quaternion.identity);

                // Assegna il target all'AI (lo script Pathfinding che usi)
                enemy.GetComponent<EnemyAI>().target = playerTransform;

                // Salvalo nella lista per poterlo distruggere dopo
                spawnedEnemies.Add(enemy.GetComponent<EnemyHealth>());
            }
        }
    }

    public void ClearForest()
    {
        // 4. Uccidi tutti i nemici rimasti attivando la loro animazione
        foreach (EnemyHealth enemy in spawnedEnemies)
        {
            if (enemy != null && enemy.enabled) // Se esiste ed è ancora vivo
            {
                enemy.Die();
            }
        }
        spawnedEnemies.Clear();
    }
}
