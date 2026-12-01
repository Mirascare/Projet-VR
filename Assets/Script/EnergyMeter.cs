using UnityEngine;
using UnityEngine.Events;

public class EnergyMeter : MonoBehaviour
{
    public static EnergyMeter Instance;

    public float maxEnergy = 100f;
    public UnityEvent<float> onChanged; // valeur entre 0 et 1

    float current;

    void Awake()
    {
        Instance = this;
    }

    public void Add(float amount)
    {
        current = Mathf.Min(maxEnergy, current + amount);
        onChanged?.Invoke(current / maxEnergy);
    }

    public bool TrySpend(float cost)
    {
        if (current < cost) return false;
        current -= cost;
        onChanged?.Invoke(current / maxEnergy);
        return true;
    }
}