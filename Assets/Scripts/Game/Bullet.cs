using UnityEngine;
public class Bullet : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyMovement enemy =
            collision.GetComponent<EnemyMovement>();
        if (enemy != null)
        {
            enemy.Die();
            Destroy(gameObject);
        }
    }
}