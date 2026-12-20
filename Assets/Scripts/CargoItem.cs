using UnityEngine;

public class CargoItem : MonoBehaviour
{
    public bool isLost = false;
    public AudioClip dropSound;

    void Update()
    {
        if (!isLost && transform.position.y < -2.5f) MarkLost();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isLost && collision.gameObject.CompareTag("Ground") && collision.transform.root.GetComponent<VehicleController>() == null)
            MarkLost();
    }

    void MarkLost()
    {
        isLost = true;
        AudioSource.PlayClipAtPoint(dropSound, transform.position, 0.75f);
        GameManager.Instance.OnCargoLost();
    }
}
