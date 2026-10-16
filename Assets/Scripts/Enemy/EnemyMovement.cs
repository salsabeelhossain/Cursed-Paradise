using UnityEngine;
public class EnemyMovement : MonoBehaviour
{
    public float speed;
    private Rigidbody2D rigidBody;
    private PlayerAwareness playerAwareness;
    private Animator animator;
    private Vector2 targetDirection;

    public GameObject[] dropPrefabs;
    [Range(0f, 1f)] public float dropChance = 1f;
    public GameObject deathEffect;
    private bool hasDied;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        playerAwareness = GetComponent<PlayerAwareness>();
        animator = GetComponent<Animator>();
    }
    private void FixedUpdate()
    {
        UpdateTargetDirection();
        MoveEnemy();
        UpdateAnimation();
    }
    private void UpdateTargetDirection()
    {
        if (playerAwareness.AwareOfPlayer)
        {
            targetDirection = playerAwareness.DirectionToPlayer.normalized;
        }
        else
        {
            targetDirection = Vector2.zero;
        }
    }
    private void MoveEnemy()
    {
        if (animator.GetBool("isAttacking"))
        {
            rigidBody.linearVelocity = Vector2.zero;
            return;
        }
        rigidBody.linearVelocity = targetDirection * speed;
    }
    private void UpdateAnimation()
    {
        bool isAttacking = animator.GetBool("isAttacking");
        animator.SetBool(
            "isWalking",
            targetDirection != Vector2.zero && !isAttacking
        );
        if (targetDirection != Vector2.zero)
        {
            animator.SetFloat("InputX", targetDirection.x);
            animator.SetFloat("InputY", targetDirection.y);
            animator.SetFloat("LastInputX", targetDirection.x);
            animator.SetFloat("LastInputY", targetDirection.y);
        }
    }
    public void Die()
    {
        if (hasDied) return;
        hasDied = true;

        if (deathEffect != null)
        {
            GameObject effect = Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(effect, 1.5f);
        }

        if (dropPrefabs.Length > 0 && Random.value <= dropChance)
        {
            GameObject drop = dropPrefabs[Random.Range(0, dropPrefabs.Length)];
            Instantiate(drop, transform.position, Quaternion.identity);
        }

        animator.SetFloat(
            "FinalInputX",
            animator.GetFloat("LastInputX")
        );
        animator.SetFloat(
            "FinalInputY",
            animator.GetFloat("LastInputY")
        );
        animator.SetBool("isDying", true);
        rigidBody.linearVelocity = Vector2.zero;
        enabled = false;
        Destroy(gameObject, 1f);
    }
}