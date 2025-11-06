using System.Collections; 
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ObjectSpawner : MonoBehaviour
{
    [Header("Prefabs để Spawn")]
    
    [SerializeField]
    private GameObject[] asteroidPrefabs; 

    [SerializeField]
    private GameObject starPrefab;     

    [Header("Tần suất Spawn (giây)")]
    [SerializeField]
    private float asteroidSpawnRate = 2.0f; 

    [SerializeField]
    private float starSpawnRate = 5.0f; 

    private BoxCollider2D spawnZone;

    void Start()
    {
        spawnZone = GetComponent<BoxCollider2D>();

        StartCoroutine(SpawnAsteroidRoutine());
        StartCoroutine(SpawnRoutine(starPrefab, starSpawnRate));
    }
    
    private IEnumerator SpawnAsteroidRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(asteroidSpawnRate);

            int randomIndex = Random.Range(0, asteroidPrefabs.Length);
            
            GameObject randomAsteroidPrefab = asteroidPrefabs[randomIndex];

            Vector2 spawnPosition = GetRandomSpawnPoint();

            // Quaternion.identity: "không xoay"
            Instantiate(randomAsteroidPrefab, spawnPosition, Quaternion.identity);
        }
    }


    private IEnumerator SpawnRoutine(GameObject prefabToSpawn, float spawnRate)
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnRate);

            Vector2 spawnPosition = GetRandomSpawnPoint();

            Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
        }
    }

    private Vector2 GetRandomSpawnPoint()
    {
        Bounds bounds = spawnZone.bounds;

        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        
        float randomY = Random.Range(bounds.min.y, bounds.max.y);

        return new Vector2(randomX, randomY);
    }
}