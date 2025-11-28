using UnityEngine;

public class Enemy : Character
{
    // ✅ Fixed spelling of enum values
    protected enum State { idle, chase, attack, death }

    [SerializeField]
    protected float TimeToAttack = 1f;   // ✅ made protected so subclasses can access
    protected State currentState = State.idle;
    protected float timer = 0f;

    protected Player player;

    private void Start()
    {
        SetUP(); // ตั้งค่า health = maxHealth
        player = FindAnyObjectByType<Player>();
    }

    private void Update()
    {
        if (player == null)
        {
            animator.SetBool("Attack", false);
            return;
        }

        Turn(player.transform.position - transform.position);
        timer -= Time.deltaTime;

        if (GetDistanPlayer() < 1.5f)
        {
            Attack(player);
        }
        else
        {
            animator.SetBool("Attack", false);
        }
    }

    protected override void Turn(Vector3 direction)
    {
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = lookRotation;
    }

    protected virtual void Attack(Player _player)
    {
        if (timer <= 0)
        {
            _player.TakeDamage(Damage);
            animator.SetBool("Attack", true);
            timer = TimeToAttack;
        }
    }

    public override void TakeDamage(int damageAmount)
    {
        base.TakeDamage(damageAmount);
        if (health <= 0)
        {
            GetComponent<EnemyDrop>()?.DropLoot();
            Destroy(gameObject);
        }
    }
}
