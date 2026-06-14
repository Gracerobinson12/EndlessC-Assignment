using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    [Header("Movement")]
    public float acceleration = 5f;
    public float deceleration = 5f;
    public float maxSpeed = 6f;
    public float turnSpeed = 200f;

    [Header("Audio")]
    public AudioSource bumpSource;
    public AudioClip bumpClip;

    Rigidbody2D rb;
    Vector2 moveInput;
    float currentSpeed = 0f;

    // Oil spill slow state
    float slowMultiplier = 1f;
    float slowTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        // Update slow timer
        if (slowTimer > 0f)
        {
            slowTimer -= Time.fixedDeltaTime;
            if (slowTimer <= 0f)
                slowMultiplier = 1f;
        }

        float effectiveMax = maxSpeed * slowMultiplier;

        float moveAmount = moveInput.y;
        if (moveAmount != 0)
        {
            currentSpeed += moveAmount * acceleration * Time.fixedDeltaTime;
            currentSpeed = Mathf.Clamp(currentSpeed, -effectiveMax, effectiveMax);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, deceleration * Time.fixedDeltaTime);
        }

        float turnAmount = -moveInput.x * turnSpeed * Time.fixedDeltaTime;
        // Reduce turning when slow-affected
        rb.MoveRotation(rb.rotation + turnAmount * slowMultiplier);
        rb.linearVelocity = transform.up * currentSpeed;
    }

    void Update() { }

    /// <summary>Called by OilSpill to temporarily reduce speed.</summary>
    public void ApplySlow(float multiplier, float duration)
    {
        slowMultiplier = multiplier;
        slowTimer = duration;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // Bump on cone/rock collisions
        if (col.gameObject.CompareTag("Obstacle"))
        {
            currentSpeed *= 0.3f;
            if (bumpSource != null && bumpClip != null)
                bumpSource.PlayOneShot(bumpClip);
        }
    }
}
