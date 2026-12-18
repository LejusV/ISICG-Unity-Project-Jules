using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [System.Serializable]
    public class SpawnArea
    {
        public Transform area;
        public float width = 4f;
        public float length = 15f;
    }

    [Header("References")]
    [SerializeField] private EnemyAI enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private SpawnArea[] spawnAreas;

    [Header("Spawn Settings")]
    [SerializeField] private float minPlayerDistance = 10f;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private int maxEnemies = 25;
    [SerializeField] private int maxAttempts = 30;

    [Header("Surface Detection")]
    [SerializeField] private LayerMask roofLayer;
    [SerializeField] private float raycastHeight = 5f;
    [SerializeField] private float spawnOffset = 0.1f;

    private void Start()
    {
        StartSpawningEnemies();
    }

    /// <summary>
    /// Increase the difficuly of ennemies (they spawn at a faster rate)
    /// </summary>
    public void IncreaseDifficulty()
    {
        StopSpawningEnemies();
        spawnInterval *= 0.5f;
        StartSpawningEnemies();
    }

    /// <summary>
    /// Start the spawning of enemies
    /// </summary>
    private void StartSpawningEnemies()
    {
        InvokeRepeating(
            nameof(TrySpawnEnemy),
            spawnInterval,
            spawnInterval
        );
    }

    /// <summary>
    /// Stop the spawning of enemies
    /// </summary>
    private void StopSpawningEnemies()
    {
        CancelInvoke(nameof(TrySpawnEnemy));
    }

    /// <summary>
    /// Logic to try and spawn an enemy within a computed restricted area
    /// </summary>
    private void TrySpawnEnemy()
    {
        if (CountEnemies() >= maxEnemies)
            return;

        int i;
        for (i = 0; i < maxAttempts; i++)
        {
            int randIndex = Random.Range(0, spawnAreas.Length);
            SpawnArea spawnArea = spawnAreas[randIndex];

            Vector3 localPoint = new(Random.Range(-spawnArea.width / 2f, spawnArea.width / 2f), 0f, Random.Range(-spawnArea.length / 2f, spawnArea.length / 2f));
            Vector3 worldPoint = spawnArea.area.TransformPoint(localPoint);
            Vector3 up = spawnArea.area.up;

            if (Physics.Raycast(worldPoint + up * raycastHeight, -up, out RaycastHit hit, raycastHeight * 2f, roofLayer))
            {
                if (Vector3.Dot(hit.normal, up) >= 0.8f)
                {
                    if (Vector3.Distance(hit.point, player.position) >= minPlayerDistance)
                    {
                        Vector3 forward = Vector3.ProjectOnPlane(spawnArea.area.forward, hit.normal).normalized;
                        Quaternion rotation = Quaternion.LookRotation(forward, hit.normal);

                        EnemyAI newEnemy = Instantiate(enemyPrefab, hit.point + hit.normal * spawnOffset, rotation);
                        newEnemy.Player = GetComponent<PlayerController>();
                        newEnemy.transform.SetParent(GameManager.Instance.Trains[randIndex].transform, true);
                        GameManager.Instance.AddEnemy(newEnemy.GetComponent<EnemyController>());
                        return;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Counts the number of enemies currently present on the scene
    /// </summary>
    /// <returns>the current enemies count</returns>
    private int CountEnemies()
    {
        return FindObjectsByType<EnemyAI>(FindObjectsInactive.Exclude).Length;
    }
}