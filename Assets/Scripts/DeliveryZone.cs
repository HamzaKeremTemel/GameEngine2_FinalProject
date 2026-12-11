using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameActive &&
            GameManager.Instance.remainingCargo >= GameManager.Instance.minimumQuota &&
            other.GetComponentInParent<VehicleController>() != null)
            GameManager.Instance.EndGame(true);
    }
}
