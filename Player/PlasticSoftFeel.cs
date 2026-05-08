using UnityEngine;

public class PlasticSoftFeel : MonoBehaviour
{
    public Rigidbody rb;

    [Header("Wobble")]
    public float wobbleSpeed = 1.2f;
    public float wobbleAmount = 0.08f;

    [Header("Flutter")]
    public float flutterSpeed = 2f;
    public float flutterAmount = 1.5f;

    [Header("Calm Settings")]
    public float minVelocity = 0.3f;   // ⬅️ kalau lebih kecil dari ini → efek hampir mati
    public float groundDamping = 0.2f; // ⬅️ redam saat dekat tanah

    private Vector3 originalScale;

    void Start()
    {
        if (rb == null)
            rb = GetComponentInParent<Rigidbody>();

        originalScale = transform.localScale;
    }

    void LateUpdate()
    {
        float time = Time.time;
        float speed = rb.linearVelocity.magnitude;

        // ================= INTENSITY BASED ON SPEED =================
        float intensity = Mathf.InverseLerp(0, 2f, speed); 
        // 0 = diam → 1 = cepat

        // kalau hampir diam → reduce drastis
        if (speed < minVelocity)
            intensity *= 0.2f;

        // kalau hampir menyentuh tanah → redam
        if (Mathf.Abs(rb.linearVelocity.y) < 0.1f)
            intensity *= groundDamping;

        // ================= WOBBLE =================
        float wobble = Mathf.Sin(time * wobbleSpeed) * wobbleAmount * intensity;

        Vector3 targetScale = new Vector3(
            originalScale.x + wobble,
            originalScale.y - wobble * 0.5f,
            originalScale.z + wobble
        );

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * 3f
        );

        // ================= FLUTTER =================
        float flutterX = Mathf.Sin(time * flutterSpeed) * flutterAmount * intensity;
        float flutterZ = Mathf.Cos(time * flutterSpeed * 1.3f) * flutterAmount * intensity;

        transform.localRotation *= Quaternion.Euler(
            flutterX * Time.deltaTime,
            0,
            flutterZ * Time.deltaTime
        );

        // ================= FOLLOW DIRECTION =================
        if (speed > 0.2f)
        {
            Vector3 dir = rb.linearVelocity.normalized;

            Quaternion targetRot = Quaternion.LookRotation(-dir);

            Quaternion localTarget = Quaternion.Inverse(rb.transform.rotation) * targetRot;

            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                localTarget,
                Time.deltaTime * 1.5f * intensity
            );
        }
    }
}