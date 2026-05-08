using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class PlasticWave : MonoBehaviour
{
    public float waveSpeed = 1f;
    public float waveAmount = 0.15f;

    public float flutterSpeed = 3f;
    public float flutterAmount = 0.1f;

    public float chaosAmount = 0.2f; // 🔥 random gerakan tiap vertex

    private Mesh mesh;
    private Vector3[] baseVertices;
    private Vector3[] vertices;

    private Rigidbody rb;

    void Start()
    {
        MeshFilter mf = GetComponent<MeshFilter>();

        mesh = Instantiate(mf.mesh);
        mf.mesh = mesh;

        baseVertices = mesh.vertices;
        vertices = new Vector3[baseVertices.Length];

        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float time = Time.time;
        float speed = rb != null ? rb.linearVelocity.magnitude : 0f;

        float intensity = Mathf.Lerp(0.2f, 1f, Mathf.InverseLerp(0f, 2f, speed));

        Vector3 windDir = Vector3.forward;
        if (rb != null && speed > 0.1f)
            windDir = rb.linearVelocity.normalized;

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 v = baseVertices[i];

            float heightMask = Mathf.InverseLerp(-0.5f, 0.5f, v.y);

            // 🌊 wave utama
            float wave = Mathf.Sin(time * waveSpeed + v.y * 2f) * waveAmount;

            // 🍃 flutter random
            float flutter = (Mathf.PerlinNoise(
                v.x + time * flutterSpeed,
                v.y
            ) - 0.5f) * flutterAmount;

            // 🔥 CHAOS (ini kunci biar “bebas”)
            Vector3 chaos = new Vector3(
                Mathf.PerlinNoise(v.x + time, v.y) - 0.5f,
                Mathf.PerlinNoise(v.y + time, v.z) - 0.5f,
                Mathf.PerlinNoise(v.z + time, v.x) - 0.5f
            ) * chaosAmount;

            // 🎯 deform
            Vector3 offset =
                transform.right * wave +
                windDir * flutter +
                chaos;

            float area = Mathf.Lerp(0.4f, 1.2f, heightMask);

            vertices[i] = v + offset * intensity * area;
        }

        mesh.vertices = vertices;
        mesh.RecalculateNormals();
    }
}