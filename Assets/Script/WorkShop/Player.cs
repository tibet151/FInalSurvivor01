using System.Collections.Generic;
using UnityEngine;

public class Player : Character
{
    [Header("Hand setting")]
    public Transform RightHand;
    public Transform LeftHand;
    public List<Item> inventory = new List<Item>();

    Vector3 _inputDirection;
    bool _isAttacking = false;
    bool _isInteract = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        health = maxHealth;

        GameManager.Instance.UpdatePlayerHealthBar(health, maxHealth);
    }

    void FixedUpdate()
    {
        Move(_inputDirection);
        Turn(_inputDirection);
        HandleAttack();
        HandleInteract();
    }

    void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        _inputDirection = new Vector3(x, 0, y);

        if (Input.GetMouseButtonDown(0)) _isAttacking = true;
        if (Input.GetKeyDown(KeyCode.E)) _isInteract = true;
    }

    private void HandleAttack()
    {
        if (_isAttacking)
        {
            animator.SetTrigger("Attack");

            var target = InFront as Idestoryable;
            if (target != null)
            {
                if (target is AiFriend)
                {
                    Debug.Log($"{Name} tried to attack AiFriend, but it's protected.");
                }
                else
                {
                    target.TakeDamage(Damage);
                    Debug.Log($"{Name} attacks for {Damage} damage.");
                }
            }

            _isAttacking = false;
        }
    }

    private void HandleInteract()
    {
        if (_isInteract)
        {
            IInteractable target = InFront as IInteractable;
            if (target != null)
            {
                target.Interact(this);
            }

            _isInteract = false;
        }
    }

    public void AddItem(Item item)
    {
        inventory.Add(item);
        Debug.Log($"{Name} added {item.Name} to inventory.");
    }

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);
        GameManager.Instance.UpdatePlayerHealthBar(health, maxHealth);

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        health = 0;
        GameManager.Instance.UpdatePlayerHealthBar(health, maxHealth);
        GameManager.Instance.ShowGameOverUI();
    }

    public override void Heal(int amount)
    {
        base.Heal(amount);
        GameManager.Instance.UpdatePlayerHealthBar(health, maxHealth);
    }
}
