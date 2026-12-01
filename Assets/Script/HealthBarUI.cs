using UnityEngine;

public class HealthBarUI : MonoBehaviour
{
    public RectTransform fill;        // la partie colorée qui rétrécit
    public Health health;             // la vie à afficher
    public bool faceCamera = true;    // la barre se tourne vers le joueur
    public bool hideOnDeath = true;

    void Start()
    {
        if (health != null)
        {
            health.onHealthChanged.AddListener(OnChanged);
            health.onDeath.AddListener(OnDeath);
        }
        SetFill(1f);
    }

    void OnChanged(float value)
    {
        SetFill(value);
    }

    void OnDeath()
    {
        if (hideOnDeath) gameObject.SetActive(false);
    }

    void SetFill(float value)
    {
        fill.localScale = new Vector3(Mathf.Clamp01(value), 1f, 1f);
    }

    void LateUpdate()
    {
        if (faceCamera && Camera.main != null)
        {
            transform.forward = transform.position - Camera.main.transform.position;
        }
    }
}