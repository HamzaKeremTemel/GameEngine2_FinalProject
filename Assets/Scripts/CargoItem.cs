using UnityEngine;

public class CargoItem : MonoBehaviour
{
    public string groundTag = "Ground";
    public bool isLost = false;
    public AudioClip dropSound;

    void Update()
    {
        if (!isLost && transform.position.y < -2.5f) MarkLost();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isLost && collision.gameObject.CompareTag(groundTag) && collision.transform.root.GetComponent<VehicleController>() == null)
            MarkLost();
    }

    void MarkLost()
    {
        isLost = true;
        if (dropSound != null) AudioSource.PlayClipAtPoint(dropSound, transform.position, 0.75f);
        if (GameManager.Instance != null) GameManager.Instance.OnCargoLost();
    }
}
