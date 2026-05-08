using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    private Vector3 moveDir;
    private float speed;
    private ObstacleConfig config;

    [Header("Tracking")]
    public Transform player;
    public float trackingStrength = 0.5f;
    public float destroyDistance = 30f;

    public void Init(Vector3 dir, float moveSpeed, Transform target = null)
    {
        moveDir = dir;
        speed = moveSpeed;
        player = target;

        config = GetComponent<ObstacleConfig>();

        // Destroy(gameObject, 6f); // safety cleanup
    }

    void Update()
    {
        transform.Translate(moveDir * speed * Time.deltaTime, Space.World);

        if (player != null)
        {
            // hanya Hunter yang boleh tracking
            if (config != null && config.type == ObstacleConfig.ObstacleType.Hunter)
            {
                Vector3 toPlayer = (player.position - transform.position).normalized;
                moveDir = Vector3.Lerp(moveDir, toPlayer, trackingStrength * Time.deltaTime);
            }

            float dist = Vector3.Distance(transform.position, player.position);

            if (dist > destroyDistance)
            {
                Destroy(gameObject);
            }
        }
    }
}