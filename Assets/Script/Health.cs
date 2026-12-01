using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public bool isPlayer = false;
    public float invincibilityTime = 0f; // mets 0.8 pour le joueur

    public UnityEvent<float> onHealthChanged; // valeur entre 0 et 1
    public UnityEvent onDeath;

    float currentHealth;
    float lastHitTime = -999f;
    bool dead;

    public float CurrentHealth => currentHealth;
    public bool IsDead => dead;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (dead) return;
        if (Time.time - lastHitTime < invincibilityTime) return;
        lastHitTime = Time.time;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        Debug.Log(name + " prend " + amount + " dégâts, reste " + currentHealth);
        onHealthChanged?.Invoke(currentHealth / maxHealth);

        if (currentHealth <= 0f)
        {
            dead = true;
            onDeath?.Invoke();
        }
    }

    [ContextMenu("Test : infliger 10 dégâts")]
    void TestDamage()
    {
        TakeDamage(10f);
    }
}