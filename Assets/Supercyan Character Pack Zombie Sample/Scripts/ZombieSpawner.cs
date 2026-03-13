using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public int zombieCount = 10;
    public float spawnRange = 20f;

    void Start()
    {
        for (int i = 0; i < zombieCount; i++)
        {
            SpawnZombie();
        }
    }

    public void SpawnZombie()
    {
        Vector3 randomPos = new Vector3(
            Random.Range(-spawnRange, spawnRange),
            0.5f,
            Random.Range(-spawnRange, spawnRange)
        );

        Instantiate(zombiePrefab, randomPos, Quaternion.identity);
    }
}