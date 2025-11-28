using UnityEngine;

/// <summary>
/// Enemy ที่เคลื่อนที่เข้าหาผู้เล่นหรือ AiFriend แบบสุ่ม และโจมตีเมื่อเข้าใกล้
/// จะสุ่มเลือกเป้าหมายใหม่ก็ต่อเมื่อเป้าหมายเดิมตาย
/// </summary>
public class EnemyMovetoPlayer : Enemy
{
    private Character currentTarget; // can be Player or AiFriend

    private void Start()
    {
        SetUP();
        ChooseInitialTarget();
    }

    private void Update()
    {
        // ถ้าเป้าหมายตาย → เลือกใหม่
        if (currentTarget == null || currentTarget.health <= 0)
        {
            ChooseInitialTarget();
            if (currentTarget == null)
            {
                animator.SetBool("Attack", false);
                return;
            }
        }

        // หันหน้าเข้าหาเป้าหมาย
        Turn(currentTarget.transform.position - transform.position);

        // ลดเวลา cooldown การโจมตี
        timer -= Time.deltaTime;

        float dist = Vector3.Distance(transform.position, currentTarget.transform.position);

        if (dist < 2.5f)
        {
            Attack(currentTarget);
        }
        else
        {
            animator.SetBool("Attack", false);
            Vector3 direction = (currentTarget.transform.position - transform.position).normalized;
            Move(direction);
        }
    }


    private void ChooseInitialTarget()
    {
        Player playerObj = FindAnyObjectByType<Player>();
        AiFriend aiFriendObj = FindAnyObjectByType<AiFriend>();

        if (playerObj == null && aiFriendObj == null)
        {
            currentTarget = null;
            return;
        }

        if (playerObj != null && aiFriendObj != null)
        {
            int choice = Random.Range(0, 2); 
            currentTarget = (choice == 0) ? playerObj : aiFriendObj;
        }
        else if (playerObj != null)
        {
            currentTarget = playerObj;
        }
        else if (aiFriendObj != null)
        {
            currentTarget = aiFriendObj;
        }
    }


    private void Attack(Character target)
    {
        if (timer <= 0)
        {

            target.TakeDamage(Damage);


            animator.SetTrigger("Attack");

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
