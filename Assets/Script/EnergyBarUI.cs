using UnityEngine;

public class EnergyBarUI : MonoBehaviour
{
    public RectTransform fill;

    void Start()
    {
        SetFill(0f);
        if (EnergyMeter.Instance != null)
        {
            EnergyMeter.Instance.onChanged.AddListener(SetFill);
        }
    }

    void SetFill(float value)
    {
        fill.localScale = new Vector3(Mathf.Clamp01(value), 1f, 1f);
    }
}