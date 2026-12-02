using UnityEngine;

public class SafeSpot : MonoBehaviour
{
    public SpawnEnemy enemySpawner;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            enemySpawner.isSpawning = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            enemySpawner.isSpawning = true;
        }
    }
}

