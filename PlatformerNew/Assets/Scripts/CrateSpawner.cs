using UnityEngine;

public class CrateSpawner : MonoBehaviour
{
    public GameObject cratePrefab;
    public float spawnCooldown = 3f;
    public float minSpawnX = -8f;
    public float maxSpawnX = 8f;
    public float spawnY = 8f;

    private float spawnTimer;

    void Update()
    { 
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            float spawnX = Random.Range(minSpawnX, maxSpawnX);
            Instantiate(cratePrefab, new Vector3(spawnX, spawnY, 0f), Quaternion.identity);
            spawnTimer = spawnCooldown;
     
        }
    }
}

