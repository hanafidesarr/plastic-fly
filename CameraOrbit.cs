using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Transform target;

    [Header("Rotation")]
    public float rotationSpeed = 0.2f;
    public float minPitch = -20f;
    public float maxPitch = 60f;

    [Header("Distance")]
    public float distance = 7f;
    private float targetDistance;
    public float height = 2.5f;

    [Header("Zoom")]
    public float zoomSpeed = 5f;
    public float minDistance = 2f;
    public float maxDistance = 10f;

    [Header("Offset")]
    public float verticalScreenOffset = 0.7f;

    private float yaw = 0f;
    private float pitch = 10f;

    private bool isDragging = false;
    private Vector2 lastTouch;

    void Start()
    {
        targetDistance = distance;
    }

    void Update()
    {
        HandleInput();
        HandleZoom();
    }

    void LateUpdate()
    {
        // 🔥 smooth zoom
        distance = Mathf.Lerp(distance, targetDistance, Time.deltaTime * 6f);

        UpdateCameraPosition();
    }

    void HandleInput()
    {
        // ❗ kalau 2 jari → jangan rotate
        if (Input.touchCount > 1)
        {
            isDragging = false;
            return;
        }

        // ❗ kalau lagi swipe plastic → jangan rotate kamera
        if (PlasticController.isTouchingPlayer)
        {
            isDragging = false;
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            lastTouch = Input.mousePosition;
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            Vector2 current = Input.mousePosition;
            Vector2 delta = current - lastTouch;

            yaw += delta.x * rotationSpeed;

            pitch -= delta.y * rotationSpeed * 0.5f;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            lastTouch = current;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }

    void HandleZoom()
    {
        // ================= MOUSE =================
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            targetDistance -= scroll * zoomSpeed * 5f;
        }

        // ================= MOBILE PINCH =================
        if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            Vector2 prev0 = t0.position - t0.deltaPosition;
            Vector2 prev1 = t1.position - t1.deltaPosition;

            float prevDist = Vector2.Distance(prev0, prev1);
            float currDist = Vector2.Distance(t0.position, t1.position);

            float delta = currDist - prevDist;

            targetDistance -= delta * 0.01f * zoomSpeed;
        }

        // clamp
        targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
    }

    void UpdateCameraPosition()
    {
        if (target == null) return;

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);

        Vector3 offset = rot * new Vector3(0, 0, -distance);
        Vector3 camPos = target.position + offset + Vector3.up * height;

        transform.position = camPos;

        Vector3 lookTarget = target.position + Vector3.up * verticalScreenOffset;
        transform.LookAt(lookTarget);
    }
}