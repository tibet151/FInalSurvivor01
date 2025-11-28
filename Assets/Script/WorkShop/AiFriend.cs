using UnityEngine;
using UnityEngine.AI;
using TMPro; // For TextMeshPro UI

public class AiFriend : Character
{
    public enum AiMode { Follow, Attack }

    [Header("AiFriend Settings")]
    public AiMode currentMode = AiMode.Follow;

    public float detectionRange = 12f;       // Enemy detection range
    public float attackRange = 1.5f;         // Attack distance
    public float attackCooldown = 1f;        // Seconds between attacks
    public float maxDistanceFromPlayer = 15f;// If too far, return to player (only in Follow mode)

    [Header("Regen Settings")]
    public int regenAmount = 5;              // HP gained per tick
    public float regenInterval = 2f;         // Seconds between regen ticks
    private float regenTimer = 0f;

    [Header("UI")]
    public TextMeshProUGUI modeText; // Assign in Inspector

    private Enemy currentTarget;
    private NavMeshAgent agent;
    private float attackTimer = 0f;
    private NavigationScript navFollow; // reference to follow script
    private Player player;

    void Start()
    {
        SetUP();

        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        navFollow = GetComponent<NavigationScript>();
        player = FindAnyObjectByType<Player>();

        if (agent == null)
        {
            Debug.LogError("NavMeshAgent missing on AiFriend!");
        }

        agent.autoBraking = true;

        // Initialize stopping distance based on starting mode
        agent.stoppingDistance = (currentMode == AiMode.Follow)
            ? (navFollow != null ? navFollow.followDistance : 2f)
            : attackRange - 0.2f;

        UpdateModeUI();
        GameManager.Instance.UpdateAiFriendHealthBar(health, maxHealth); // initialize HP bar
    }

    void Update()
    {
        attackTimer -= Time.deltaTime;
        regenTimer -= Time.deltaTime;
        UpdateLocomotionAnimation();

        if (player == null) return;

        // 🔄 Toggle mode with B key
        if (Input.GetKeyDown(KeyCode.B))
        {
            currentMode = (currentMode == AiMode.Follow) ? AiMode.Attack : AiMode.Follow;
            Debug.Log($"AiFriend switched to {currentMode} mode.");
            UpdateModeUI();

            // Set stopping distance only when mode changes
            agent.stoppingDistance = (currentMode == AiMode.Follow)
                ? (navFollow != null ? navFollow.followDistance : 2f)
                : attackRange - 0.2f;
        }

        if (currentMode == AiMode.Follow)
        {
            HandleFollowMode();
            HandleRegen(); // 🌱 regen only in follow mode
        }
        else if (currentMode == AiMode.Attack)
        {
            HandleAttackMode();
        }
    }

    private void HandleFollowMode()
    {
        if (navFollow != null && !navFollow.enabled)
            navFollow.enabled = true;

        currentTarget = null;
    }

    private void HandleAttackMode()
    {
        if (currentTarget == null || currentTarget.health <= 0)
        {
            currentTarget = FindNearestEnemy();
        }

        if (currentTarget != null)
        {
            if (navFollow != null && navFollow.enabled)
                navFollow.enabled = false;

            float distToEnemy = Vector3.Distance(transform.position, currentTarget.transform.position);

            if (distToEnemy > attackRange)
            {
                GoTo(currentTarget.transform.position);
            }
            else
            {
                Attack(currentTarget);
            }
        }
        else
        {
            agent.ResetPath();
            animator.SetBool("Run", false);
        }
    }

    private void HandleRegen()
    {
        if (regenTimer <= 0f)
        {
            if (health < maxHealth)
            {
                Heal(regenAmount);
                Debug.Log($"{Name} regenerates {regenAmount} HP. Current HP: {health}/{maxHealth}");
            }
            regenTimer = regenInterval;
        }
    }

    private void GoTo(Vector3 targetPos)
    {
        if (agent == null) return;
        agent.isStopped = false;
        agent.SetDestination(targetPos);
        animator.SetBool("Run", true);
    }

    private Enemy FindNearestEnemy()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        Enemy nearest = null;
        float minDist = Mathf.Infinity;

        foreach (Enemy e in enemies)
        {
            if (e == null || e.health <= 0) continue;

            float dist = Vector3.Distance(transform.position, e.transform.position);
            if (dist < detectionRange && dist < minDist)
            {
                minDist = dist;
                nearest = e;
            }
        }
        return nearest;
    }

    private void Attack(Enemy enemy)
    {
        if (enemy == null) return;

        agent.isStopped = true;

        if (attackTimer <= 0f)
        {
            animator.SetTrigger("Attack");
            enemy.TakeDamage(Damage);
            Debug.Log($"{Name} attacks {enemy.Name} for {Damage} damage.");
            attackTimer = attackCooldown;
        }
    }

    private void UpdateLocomotionAnimation()
    {
        if (animator == null || agent == null) return;

        float speed = agent.velocity.magnitude;
        animator.SetBool("Run", speed > 0.1f);
    }

    private void UpdateModeUI()
    {
        if (modeText != null)
        {
            modeText.text = $"AiFriend Mode: {currentMode}";
            modeText.color = (currentMode == AiMode.Follow) ? Color.green : Color.red;
        }
    }

    // 🩸 Damage + Death handling
    public override void TakeDamage(int amount)
    {
        health -= amount;
        GameManager.Instance.UpdateAiFriendHealthBar(health, maxHealth);

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        health = 0;
        GameManager.Instance.UpdateAiFriendHealthBar(health, maxHealth);
        Debug.Log($"{Name} has died!");
        GameManager.Instance.ShowGameOverUI();
    }

    public override void Heal(int amount)
    {
        base.Heal(amount);
        GameManager.Instance.UpdateAiFriendHealthBar(health, maxHealth);
    }
}
