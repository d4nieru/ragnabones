using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;

public class ModularSpawner : MonoBehaviour
{
    [Header("Configuration du Spawn")]
    [SerializeField, Tooltip("Liste des prefabs � faire appara�tre")]
    private List<GameObject> spawnPrefabs = new List<GameObject>();

    [SerializeField, Tooltip("Nombre minimum d'objets � spawner")]
    private int minSpawnCount = 1;

    [SerializeField, Tooltip("Nombre maximum d'objets � spawner")]
    private int maxSpawnCount = 5;

    [Header("Zone de Spawn")]
    [SerializeField, Tooltip("Type de zone de spawn")]
    private SpawnAreaType areaType = SpawnAreaType.Box;

    [SerializeField, Tooltip("Taille de la zone de spawn (Box/Circle)")]
    private Vector3 spawnAreaSize = new Vector3(10f, 0f, 10f);

    [SerializeField, Tooltip("Rayon pour le spawn circulaire")]
    private float spawnRadius = 5f;

    [Header("Options")]
    [SerializeField, Tooltip("Spawn automatique au Start")]
    private bool spawnOnStart = true;

    [SerializeField, Tooltip("Offset en Y pour le spawn")]
    private float heightOffset = 0f;

    [SerializeField, Tooltip("Parent pour les objets spawn�s")]
    private Transform spawnParent;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    [SerializeField] SO_IntVariable levelCount;

    [SerializeField] SO_AnimationCurve spawnCurve;
    public enum SpawnAreaType
    {
        Box,
        Circle,
        Line
    }

    void Start()
    {
        if (spawnOnStart)
        {
            SpawnObjects();
        }
    }

    /// <summary>
    /// Fait appara�tre les objets selon les param�tres d�finis
    /// </summary>
    public void SpawnObjects()
    {
        if (spawnPrefabs.Count == 0)
        {
            Debug.LogWarning("Aucun prefab d�fini dans le spawner!");
            return;
        }

        int randomValue = Random.Range(minSpawnCount, maxSpawnCount + 1);

        int spawnCount = GetEnemyCountForLevel(randomValue);

        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 spawnPos = GetRandomSpawnPosition();
            GameObject prefab = GetRandomPrefab();

            GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

            if (spawnParent != null)
            {
                obj.transform.SetParent(spawnParent);
            }

            spawnedObjects.Add(obj);
        }

        Debug.Log($"Spawn� {spawnCount} objets");
    }

    /// <summary>
    /// Spawn un nombre sp�cifique d'objets
    /// </summary>
    public void SpawnObjects(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 spawnPos = GetRandomSpawnPosition();
            GameObject prefab = GetRandomPrefab();

            GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

            if (spawnParent != null)
            {
                obj.transform.SetParent(spawnParent);
            }

            spawnedObjects.Add(obj);
        }
    }

    /// <summary>
    /// Spawn un prefab sp�cifique
    /// </summary>
    public GameObject SpawnSpecificPrefab(GameObject prefab, Vector3? position = null)
    {
        Vector3 spawnPos = position ?? GetRandomSpawnPosition();
        GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

        if (spawnParent != null)
        {
            obj.transform.SetParent(spawnParent);
        }

        spawnedObjects.Add(obj);
        return obj;
    }

    /// <summary>
    /// Obtient une position al�atoire selon le type de zone
    /// </summary>
    private Vector3 GetRandomSpawnPosition()
    {
        Vector3 pos = transform.position;

        switch (areaType)
        {
            case SpawnAreaType.Box:
                pos += new Vector3(
                    Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
                    heightOffset,
                    Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2)
                );
                break;

            case SpawnAreaType.Circle:
                Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
                pos += new Vector3(randomCircle.x, heightOffset, randomCircle.y);
                break;

            case SpawnAreaType.Line:
                float randomDist = Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2);
                pos += new Vector3(randomDist, heightOffset, 0);
                break;
        }

        return pos;
    }

    /// <summary>
    /// S�lectionne un prefab al�atoire de la liste
    /// </summary>
    private GameObject GetRandomPrefab()
    {
        return spawnPrefabs[Random.Range(0, spawnPrefabs.Count)];
    }

    /// <summary>
    /// D�truit tous les objets spawn�s
    /// </summary>
    public void ClearSpawnedObjects()
    {
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }
        spawnedObjects.Clear();
    }

    /// <summary>
    /// Respawn tous les objets
    /// </summary>
    public void Respawn()
    {
        ClearSpawnedObjects();
        SpawnObjects();
    }

    // Visualisation dans l'�diteur
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        switch (areaType)
        {
            case SpawnAreaType.Box:
                Gizmos.DrawWireCube(transform.position + Vector3.up * heightOffset,
                    new Vector3(spawnAreaSize.x, 0.1f, spawnAreaSize.z));
                break;

            case SpawnAreaType.Circle:
                DrawCircleGizmo(transform.position + Vector3.up * heightOffset, spawnRadius);
                break;

            case SpawnAreaType.Line:
                Vector3 start = transform.position + Vector3.left * (spawnAreaSize.x / 2) + Vector3.up * heightOffset;
                Vector3 end = transform.position + Vector3.right * (spawnAreaSize.x / 2) + Vector3.up * heightOffset;
                Gizmos.DrawLine(start, end);
                break;
        }
    }

    private void DrawCircleGizmo(Vector3 center, float radius)
    {
        int segments = 36;
        float angle = 0f;
        Vector3 lastPoint = center + new Vector3(radius, 0, 0);

        for (int i = 1; i <= segments; i++)
        {
            angle = i * 360f / segments * Mathf.Deg2Rad;
            Vector3 newPoint = center + new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
            Gizmos.DrawLine(lastPoint, newPoint);
            lastPoint = newPoint;
        }
    }

    private int GetEnemyCountForLevel(int randomValue)
    {
        float curveValue = spawnCurve.Value.Evaluate(levelCount.Value);
        int enemyCount = Mathf.CeilToInt(randomValue * curveValue);
        return enemyCount;
    }
}