using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    public bool ownerIsPlayer = true;
    public float baseDamage = 5f;
    public float minSpeed = 1.5f;       // vitesse minimale pour faire mal (m/s)
    public float damagePerSpeed = 4f;   // dégâts bonus par m/s
    public float cooldown = 0.4f;
    public float energyGain = 8f;       // énergie gagnée si le joueur touche
    public bool debugLog = true;

    Vector3 lastPos;
    Vector3 velocity;
    float nextHitTime;

    void Start()
    {
        lastPos = transform.position;
    }

    void FixedUpdate()
    {
        velocity = (transform.position - lastPos) / Time.fixedDeltaTime;
        lastPos = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        TryHit(other);
    }

    void OnCollisionEnter(Collision collision)
    {
        TryHit(collision.collider);
    }

    void TryHit(Collider other)
    {
        if (Time.time < nextHitTime) return;

        Health target = other.GetComponentInParent<Health>();
        if (target == null) return;
        if (target.isPlayer == ownerIsPlayer) return; // pas de tir allié

        float speed = velocity.magnitude;
        if (speed < minSpeed)
        {
            if (debugLog) Debug.Log("Coup trop lent : " + speed.ToString("F2") + " m/s");
            return;
        }

        float damage = baseDamage + speed * damagePerSpeed;
        target.TakeDamage(damage);
        nextHitTime = Time.time + cooldown;

        if (ownerIsPlayer && EnergyMeter.Instance != null)
        {
            EnergyMeter.Instance.Add(energyGain);
        }
    }
}