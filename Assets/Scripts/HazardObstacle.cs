using UnityEngine;

public class HazardObstacle : MonoBehaviour
{
    public float rotationDegreesPerSecond = 65f;
    public Vector3 rotationAxis = Vector3.up;
    private Rigidbody rb;

    void Start() => rb = GetComponent<Rigidbody>();

    void FixedUpdate()
    {
        Quaternion delta = Quaternion.Euler(rotationAxis * (rotationDegreesPerSecond * Time.fixedDeltaTime));
        if (rb != null) rb.MoveRotation(rb.rotation * delta);
        else transform.rotation *= delta;
    }
}
