using UnityEngine;

public class SpawnerManager : MonoBehaviour
{
    [Header("Cài đặt vật phẩm (ExpOrb)")]
    public GameObject expOrbPrefab;
    public float orbSpawnInterval = 2f;
    public float spawnRadius = 8f;

    [Header("Cài đặt quái vật (Enemy)")]
    public GameObject enemyPrefab;
    public float enemySpawnInterval = 5f;

    private Transform playerTransform;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        // Bắt đầu vòng lặp sinh vật phẩm và quái vật định kỳ
        InvokeRepeating(nameof(SpawnExpOrb), 1f, orbSpawnInterval);
        InvokeRepeating(nameof(SpawnEnemy), 3f, enemySpawnInterval);
    }

    void SpawnExpOrb()
    {
        if (expOrbPrefab == null) return;
        
        Vector2 spawnPos = (playerTransform != null) ? (Vector2)playerTransform.position + Random.insideUnitCircle * spawnRadius : Random.insideUnitCircle * 5f;
        Instantiate(expOrbPrefab, spawnPos, Quaternion.identity);
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        // Sinh quái cách ngẫu nhiên quanh vị trí Player
        Vector2 randomDir = Random.insideUnitCircle.normalized;
        Vector2 spawnPos = (playerTransform != null) ? (Vector2)playerTransform.position + randomDir * 10f : Vector2.zero;
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
