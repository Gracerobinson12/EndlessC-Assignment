using UnityEngine;

/// <summary>
/// Slows down the car temporarily when driven over.
/// </summary>
public class OilSpill : MonoBehaviour
{
    public float slowMultiplier = 0.35f;
    public float slowDuration = 2.5f;

    void OnTriggerEnter2D(Collider2D other)
    {
        CarController car = other.GetComponent<CarController>();
        if (car != null)
            car.ApplySlow(slowMultiplier, slowDuration);
    }
}
