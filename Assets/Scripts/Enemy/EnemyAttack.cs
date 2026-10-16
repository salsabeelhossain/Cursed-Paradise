using UnityEngine;
public class EnemyAttack : MonoBehaviour
{
    public float damageAmount;
    private Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerMovement>())
        {
            animator.SetBool("isAttacking", true);
            animator.SetFloat(
                "AttackInputX",
                animator.GetFloat("LastInputX")
            );
            animator.SetFloat(
                "AttackInputY",
                animator.GetFloat("LastInputY")
            );
            HealthController healthController =
                collision.gameObject.GetComponent<HealthController>();
            if (healthController != null)
            {
                healthController.TakeDamage(damageAmount);
            }
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerMovement>())
        {
            animator.SetBool("isAttacking", false);
        }
    }
}