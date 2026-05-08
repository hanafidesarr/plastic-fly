using UnityEngine;

public class ObstacleConfig : MonoBehaviour
{
    [Header("TYPE (WAJIB)")]
    public ObstacleType type;

    public enum ObstacleType
    {
        Hunter, // mengejar player (bahaya)
        Runner  // hanya lewat (non-agresif)
    }

    [Header("Movement Settings")]
    [Tooltip("Kecepatan obstacle")]
    public float moveSpeed = 5f;

    [Range(0,1)]
    [Tooltip("Peluang obstacle langsung ke player")]
    public float directHitChance = 0.3f;

    [Tooltip("Seberapa kuat tracking ke player")]
    public float trackingStrength = 0.5f;

    [Tooltip("Jarak destroy dari player")]
    public float destroyDistance = 30f;

    [Header("Runner Settings (optional)")]
    [Tooltip("Dipakai jika type = Runner")]
    public Vector3 fixedDirection = Vector3.right;

    [Header("Spawn Override (optional)")]
    [Tooltip("-1 = pakai default spawner")]
    // JARAK KAMERA KE OBSTACLE
    public float spawnDistanceOverride = -1f;

    // JARAK INTERVAL MUNCULNYA KE OBSTACLE
    [Tooltip("-1 = pakai default spawner")]
    public float spawnIntervalOverride = -1f;
}