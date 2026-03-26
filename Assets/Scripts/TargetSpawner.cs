using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public GameObject targetPrefab;
    public Transform[] spawnPoints;
    public float spawnInterval = 3f;
    public float destroyAfterSeconds = 10f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnTarget), 2f, spawnInterval);
    }

    void SpawnTarget()
    {
        if (targetPrefab == null)
        {
            Debug.LogWarning("No hay targetPrefab asignado en el Spawner.");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("No hay spawnPoints asignados en el Spawner.");
            return;
        }

        int index = Random.Range(0, spawnPoints.Length);

        GameObject newTarget = Instantiate(
            targetPrefab,
            spawnPoints[index].position,
            spawnPoints[index].rotation
        );

        Destroy(newTarget, destroyAfterSeconds);
    }
}