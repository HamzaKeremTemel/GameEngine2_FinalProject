using UnityEngine;

public class HazardObstacle : MonoBehaviour
{
    public float rotationDegreesPerSecond = 65f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float angle = rotationDegreesPerSecond * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, angle, 0f));
    }
}
