using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("References")]
    private Transform player;
    private Camera cam;

    [Header("Default Settings")]
    [Range(0,1)]
    public float directHitChance = 0.3f;

    public float moveSpeed = 5f;

    [Header("Spawn Settings")]
    public GameObject[] obstacles;
    public float spawnHeightInterval = 10f;
    public float spawnDistanceFromCamera = 40f;

    private float nextSpawnHeight;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p != null)
            player = p.transform;

        cam = Camera.main;

        nextSpawnHeight = player.position.y + spawnHeightInterval;
    }

    void Update()
    {
        if (player.position.y >= nextSpawnHeight)
        {
            SpawnObstacle();
            nextSpawnHeight += spawnHeightInterval;
        }
    }

    void SpawnObstacle()
    {
        if (player == null || cam == null || obstacles.Length == 0)
            return;

        // =====================
        // SPAWN POSITION
        // =====================
        Vector3 forward = cam.transform.forward;
        Vector3 right = cam.transform.right;
        Vector3 up = cam.transform.up;

        Vector3 center = cam.transform.position + forward * spawnDistanceFromCamera;

        Vector3 spawnPos =
            center +
            right * Random.Range(-3f, 3f) +
            up * Random.Range(-2f, 2f);
        // Vector3 spawnPos = cam.ViewportToWorldPoint(new Vector3(
        //     Random.Range(0.2f, 0.8f), // dalam layar
        //     Random.Range(0.3f, 0.8f), // jangan terlalu bawah
        //     40f // JAUH dari camera (ini kunci)
        // ));
        // =====================
        // SPAWN PREFAB
        // =====================
        GameObject prefab = obstacles[Random.Range(0, obstacles.Length)];
        GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

        // =====================
        // CONFIG
        // =====================
        ObstacleConfig config = obj.GetComponent<ObstacleConfig>();

        float speed = moveSpeed;
        float hitChance = directHitChance;
        float tracking = 0.5f;

        if (config != null)
        {
            speed = config.moveSpeed;
            hitChance = config.directHitChance;
            tracking = config.trackingStrength;
        }

        // =====================
        // OBSTACLE TYPE LOGIC
        // =====================
        Vector3 dir;

        if (config != null && config.type == ObstacleConfig.ObstacleType.Runner)
        {
            // RUNNER → hanya lewat
            dir = config.fixedDirection.normalized;
        }
        else
        {
            // HUNTER → agresif ke player
            if (Random.value < hitChance)
            {
                dir = (player.position - spawnPos).normalized;
            }
            else
            {
                Vector3 offset = new Vector3(
                    Random.Range(-1.5f, 1.5f),
                    Random.Range(-1f, 1f),
                    Random.Range(-1.5f, 1.5f)
                );

                dir = ((player.position + offset) - spawnPos).normalized;
            }
        }

        // =====================
        // MOVEMENT
        // =====================
        ObstacleMover mover = obj.GetComponent<ObstacleMover>();
        if (mover == null)
            mover = obj.AddComponent<ObstacleMover>();

        mover.Init(dir, speed, player);

        // override tracking dari config
        if (config != null)
        {
            mover.trackingStrength = config.trackingStrength;
            mover.destroyDistance = config.destroyDistance;
        }

        obj.transform.rotation = Quaternion.LookRotation(dir);
    }
}