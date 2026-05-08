using UnityEngine;

public class PlasticController : MonoBehaviour
{
    public Rigidbody rb;
    public Transform goal; // tong sampah
    public static bool isTouchingPlayer = false;

    public WindSystem[] winds;

    Vector2 startTouch;
    bool isSwiping = false;
    public float touchRadius = 200f;

    public float swipeForce = 5f;
    public float minSwipeDistance = 50f;

    [Header("Movement")]
    public float forwardSpeed = 1.5f;
    public float liftForce = 0.35f;

    [Header("Wind")]
    public float windMultiplier = 0.3f; // lebih ringan

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Setup physics ringan
        rb.useGravity = true;
        rb.linearDamping = 0.8f;
        rb.angularDamping = 0.5f;
    }

    void Start()
    {
        // Physics.gravity = new Vector3(0, -6f, 0);
        Physics.gravity = new Vector3(0, -4.5f, 0);
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
    }

    void Update()
    {
        HandleInput();
    }

    void FixedUpdate()
    {
        ApplyMovement();
    }

    // ================= INPUT =================
    void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            // if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.CompareTag("Player"))
            // {
            //     isTouchingPlayer = true;
            //     startTouch = Input.mousePosition;
            //     isSwiping = true;
            // }
            // else
            // {
            //     isTouchingPlayer = false;
            //     isSwiping = false;
            // }
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);

            // jarak antara touch dan posisi plastic di layar
            float dist = Vector2.Distance(Input.mousePosition, screenPos);

            // radius swipe (ini yang bikin area lebih luas)
            

            if (dist < touchRadius)
            {
                isTouchingPlayer = true;
                startTouch = Input.mousePosition;
                isSwiping = true;
            }
            else
            {
                isTouchingPlayer = false;
                isSwiping = false;
            }
        }

        if (Input.GetMouseButtonUp(0) && isSwiping)
        {
            Vector2 endTouch = Input.mousePosition;
            Vector2 swipe = endTouch - startTouch;

            if (swipe.magnitude >= minSwipeDistance)
            {
                ApplySwipe(swipe.normalized);
            }

            isSwiping = false;
            isTouchingPlayer = false;
        }
    }

    // ================= MOVEMENT (OPTIMIZED) =================
    void ApplyMovement()
    {
        Vector3 totalForce = Vector3.zero;

        // FORWARD
        totalForce += Vector3.forward * forwardSpeed;

        // LIFT (floating effect)
        float floatEffect = Mathf.Sin(Time.time * 2f) * 0.3f;
        totalForce += Vector3.up * (liftForce + floatEffect);

        // WIND
        Vector3 totalWind = Vector3.zero;

        for (int i = 0; i < winds.Length; i++)
        {
            if (winds[i] == null) continue;
            totalWind += winds[i].GetWind() * winds[i].weight;
        }

        totalForce += totalWind * windMultiplier;

        // GOAL ASSIST
        if (goal != null)
        {
            Vector3 dir = goal.position - transform.position;

            if (dir.sqrMagnitude < 9f) // lebih cepat dari magnitude
            {
                totalForce += dir.normalized * 2f;
            }
        }

        // APPLY SEKALI SAJA
        // rb.AddForce(totalForce, ForceMode.Acceleration);
        rb.AddForce(totalForce * 1.3f, ForceMode.Acceleration);
    }

    // ================= SWIPE =================
    void ApplySwipe(Vector2 swipe)
    {

        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 dir =
            camRight * swipe.x +
            camForward * swipe.y; // ✅ FIX DI SINI

        if (swipe.y > 0)
            dir += Vector3.up * 0.5f;
        else
            dir += Vector3.down * 0.2f;

        rb.linearVelocity += dir.normalized * 2.5f;
        rb.AddForce(dir.normalized * swipeForce, ForceMode.Impulse);
        
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Obstacle"))
        {
            Rigidbody rb = GetComponent<Rigidbody>();

            // efek pelan
            rb.linearVelocity *= 0.5f;

            // dorongan balik
            rb.AddForce(-col.contacts[0].normal * 6f, ForceMode.Impulse);

            Debug.Log("KENA OBSTACLE!");
        }
    }
}