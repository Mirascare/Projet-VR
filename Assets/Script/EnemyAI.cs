using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public Transform visual;            // le modèle 3D, enfant de l'ennemi
    public float speed = 1.5f;
    public float attackRange = 1.4f;
    public float attackDamage = 8f;
    public float attackCooldown = 1.8f;
    public float windUpTime = 0.6f;     // temps d'annonce du coup

    NavMeshAgent agent;
    Animator anim;
    Renderer[] rends;
    Color[] baseColors;
    Health myHealth;
    Health playerHealth;
    Transform target;
    Vector3 visualStartPos;
    float nextAttackTime;
    bool attacking;
    bool dead;
    bool hasSpeed, hasAttack, hasDie;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
        agent.stoppingDistance = attackRange * 0.8f;

        anim = GetComponentInChildren<Animator>();
        if (anim != null && anim.runtimeAnimatorController == null)
        {
            anim.enabled = false;
            anim = null;
        }
        if (anim != null)
        {
            hasSpeed = HasParam("Speed");
            hasAttack = HasParam("Attack");
            hasDie = HasParam("Die");
        }

        rends = GetComponentsInChildren<Renderer>();
        baseColors = new Color[rends.Length];
        for (int i = 0; i < rends.Length; i++)
        {
            Material m = rends[i].material;
            baseColors[i] = HasColor(m) ? m.color : Color.white;
        }

        if (visual != null) visualStartPos = visual.localPosition;

        myHealth = GetComponent<Health>();
        target = Camera.main.transform;

        foreach (Health h in FindObjectsByType<Health>(FindObjectsSortMode.None))
        {
            if (h.isPlayer) playerHealth = h;
        }
        myHealth.onDeath.AddListener(Die);
    }

    bool HasParam(string paramName)
    {
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.name == paramName) return true;
        }
        return false;
    }

    bool HasColor(Material m)
    {
        return m.HasProperty("_BaseColor") || m.HasProperty("_Color");
    }

    void SetTint(bool warning)
    {
        for (int i = 0; i < rends.Length; i++)
        {
            Material m = rends[i].material;
            if (HasColor(m)) m.color = warning ? Color.red : baseColors[i];
        }
    }

    void Update()
    {
        if (dead || target == null) return;

        // petit rebond de marche si aucune animation de marche n'est pilotable
        if (visual != null && !hasSpeed)
        {
            float moving = agent.velocity.magnitude > 0.1f ? 1f : 0f;
            float bob = Mathf.Abs(Mathf.Sin(Time.time * 7f)) * 0.05f * moving;
            visual.localPosition = visualStartPos + Vector3.up * bob;
        }

        if (attacking) return;

        Vector3 flatTarget = new Vector3(target.position.x, transform.position.y, target.position.z);
        float distance = Vector3.Distance(transform.position, flatTarget);

        if (distance <= attackRange)
        {
            agent.isStopped = true;
            transform.LookAt(flatTarget);
            if (Time.time >= nextAttackTime)
            {
                StartCoroutine(Attack());
            }
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(flatTarget);
        }

        if (hasSpeed) anim.SetFloat("Speed", agent.velocity.magnitude);
    }

    IEnumerator Attack()
    {
        attacking = true;
        nextAttackTime = Time.time + attackCooldown;
        if (hasAttack) anim.SetTrigger("Attack");
        SetTint(true); // signal visuel : le coup arrive

        yield return new WaitForSeconds(windUpTime);

        SetTint(false);

        // le coup touche seulement si le joueur est encore à portée
        if (!dead && playerHealth != null)
        {
            Vector3 flatTarget = new Vector3(target.position.x, transform.position.y, target.position.z);
            if (Vector3.Distance(transform.position, flatTarget) <= attackRange + 0.3f)
            {
                playerHealth.TakeDamage(attackDamage);
            }
        }
        attacking = false;
    }

    void Die()
    {
        dead = true;
        StopAllCoroutines();
        SetTint(false);
        agent.enabled = false;
        if (hasDie) anim.SetTrigger("Die");
        else transform.rotation = Quaternion.Euler(85f, transform.eulerAngles.y, 0f); // tombe à plat
        if (LevelManager.Instance != null) LevelManager.Instance.EnemyDied();
        Destroy(gameObject, 3f);
    }
}