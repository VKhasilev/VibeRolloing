using UnityEngine;

/// <summary>
/// Spawns a set of random cube obstacles on the plane for the ball to avoid.
/// Place this on an empty GameObject in the scene; it runs once at Start.
/// </summary>
public class ObstacleSpawner : MonoBehaviour
{
    [Header("Spawn Area")]
    [Tooltip("Center of the spawn area (e.g. ground center).")]
    [SerializeField] private Transform areaCenter;

    [Tooltip("Half-size of the rectangular area (X and Z).")]
    [SerializeField] private Vector2 areaSize = new Vector2(8f, 8f);

    [Header("Obstacles")]
    [Tooltip("Number of obstacle cubes to spawn.")]
    [SerializeField] private int obstacleCount = 8;

    [Tooltip("Minimum scale of each cube (uniform XZ).")]
    [SerializeField] private Vector3 minScale = new Vector3(0.8f, 0.8f, 0.8f);

    [Tooltip("Maximum scale of each cube (uniform XZ).")]
    [SerializeField] private Vector3 maxScale = new Vector3(2f, 2f, 2f);

    [Tooltip("Layer name for obstacles (optional).")]
    [SerializeField] private string obstacleLayerName = "Default";

    [Header("Clear Zone")]
    [Tooltip("Radius around spawn center where no obstacles are placed (for player start).")]
    [SerializeField] private float clearRadius = 2.5f;

    private void Start()
    {
        SpawnObstacles();
    }

    public void SpawnObstacles()
    {
        Vector3 center = areaCenter != null ? areaCenter.position : Vector3.zero;
        float minX = center.x - areaSize.x;
        float maxX = center.x + areaSize.x;
        float minZ = center.z - areaSize.y;
        float maxZ = center.z + areaSize.y;

        for (int i = 0; i < obstacleCount; i++)
        {
            Vector3 pos;
            int attempts = 0;
            do
            {
                pos = new Vector3(
                    Random.Range(minX, maxX),
                    center.y,
                    Random.Range(minZ, maxZ)
                );
                attempts++;
            } while (Vector3.SqrMagnitude(pos - center) < clearRadius * clearRadius && attempts < 50);

            Vector3 scale = new Vector3(
                Random.Range(minScale.x, maxScale.x),
                Random.Range(minScale.y, maxScale.y),
                Random.Range(minScale.z, maxScale.z)
            );

            // Place so cube base sits on ground (plane y=0)
            pos.y = center.y + scale.y * 0.5f;
            CreateObstacle(pos, scale);
        }
    }

    private void CreateObstacle(Vector3 position, Vector3 scale)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Obstacle";
        cube.transform.SetParent(transform);
        cube.transform.position = position;
        cube.transform.localScale = scale;

        int layer = LayerMask.NameToLayer(obstacleLayerName);
        if (layer >= 0)
            cube.layer = layer;
    }
}
