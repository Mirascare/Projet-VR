using UnityEngine;

public class ExitZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Health h = other.GetComponentInParent<Health>();
        if (h != null && h.isPlayer && LevelManager.Instance != null)
        {
            LevelManager.Instance.ExitReached();
        }
    }
}