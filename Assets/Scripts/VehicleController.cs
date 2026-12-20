using UnityEngine;

public class VehicleController : MonoBehaviour
{
    public float accelerationForce = 24f;
    public float maxSpeed = 11.5f;
    public float turnRotationSpeed = 65f;
    public float brakeDamping = 7f;
    public Vector3 cameraOffset = new Vector3(0f, 5.2f, -9.5f);
    public AudioSource idleAudio;
    public AudioSource driveAudio;
    public AudioClip crashSound;
    private Rigidbody rb;
    private float lastCrashTime;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, -0.35f, -0.15f);
    }

    void FixedUpdate()
    {
        if (!GameManager.Instance.isGameActive)
        {
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, 6f * Time.fixedDeltaTime);
            return;
        }
        if (transform.position.y < -0.65f)
        {
            GameManager.Instance.EndGame(false);
            return;
        }

        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");
        float speedLimit = maxSpeed;
        if (v < 0f) speedLimit = maxSpeed * 0.6f;

        if (rb.linearVelocity.magnitude < speedLimit)
            rb.AddForce(transform.forward * (v * accelerationForce), ForceMode.Acceleration);
        if (Input.GetKey(KeyCode.Space))
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, brakeDamping * Time.fixedDeltaTime);
        if (Mathf.Abs(h) > 0.05f && (rb.linearVelocity.magnitude > 0.35f || Mathf.Abs(v) > 0.05f))
        {
            float turnFactor = Mathf.Clamp(rb.linearVelocity.magnitude / 2.2f, 0.25f, 1f);
            float dir = 1f;
            if (Vector3.Dot(rb.linearVelocity, transform.forward) < -0.5f) dir = -1f;
            float angle = h * dir * turnRotationSpeed * turnFactor * Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, angle, 0f));
        }
        if (Vector3.Angle(transform.up, Vector3.up) > 12f)
            rb.AddTorque(Vector3.Cross(transform.up, Vector3.up) * 35f, ForceMode.Acceleration);
        rb.AddForce(Vector3.down * 15f, ForceMode.Acceleration);
        float speedRatio = Mathf.Clamp01(rb.linearVelocity.magnitude / maxSpeed);
        idleAudio.volume = Mathf.Lerp(0.28f, 0.04f, speedRatio * 1.4f);
        idleAudio.pitch = Mathf.Lerp(0.95f, 1.15f, speedRatio);
        driveAudio.volume = Mathf.Lerp(0f, 0.34f, Mathf.Clamp01((speedRatio - 0.05f) * 1.3f));
        driveAudio.pitch = Mathf.Lerp(0.85f, 1.30f, speedRatio);
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Ground") || col.gameObject.GetComponent<CargoItem>() != null || (col.rigidbody != null && !col.rigidbody.isKinematic && col.rigidbody.mass < 50f)) return;
        float impact = col.relativeVelocity.magnitude;
        if (impact < 3.5f || Time.time - lastCrashTime < 0.35f) return;
        lastCrashTime = Time.time;

        AudioSource.PlayClipAtPoint(crashSound, transform.position, Mathf.Clamp01(impact / 8f) * 0.85f);

        float power = Mathf.Clamp((impact - 3f) * 0.55f, 0.8f, 4.8f);
        Vector3 launchDir = (-col.GetContact(0).normal * 0.55f + Vector3.up * 0.95f).normalized;
        foreach (CargoItem crate in FindObjectsByType<CargoItem>())
        {
            if (crate.isLost || Vector3.Distance(crate.transform.position, transform.position) > 4f) continue;
            Rigidbody crb = crate.GetComponent<Rigidbody>();
            Vector3 spread = new Vector3(Random.Range(-0.35f, 0.35f), Random.Range(0.05f, 0.35f), Random.Range(-0.25f, 0.25f));
            crb.AddForce((launchDir + spread) * (power + 1.1f), ForceMode.VelocityChange);
            crb.AddTorque(Random.insideUnitSphere * (power * 1.8f), ForceMode.VelocityChange);
        }
    }

    void LateUpdate()
    {
        bool paused = Time.timeScale == 0f;
        idleAudio.mute = paused;
        driveAudio.mute = paused;
        Vector3 back = transform.forward;
        back.y = 0f;
        back.Normalize();
        Vector3 target = transform.position + Vector3.up * cameraOffset.y + back * cameraOffset.z;
        Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, target, 8f * Time.deltaTime);
        Camera.main.transform.LookAt(transform.position + Vector3.up * 1.2f);
    }
}
