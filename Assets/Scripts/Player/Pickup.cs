using UnityEngine;

public class Pickup : MonoBehaviour
{
    public enum PickupType { Health, Speed }
    public PickupType type;

    public float healAmount;
    public float speedMultiplier;
    public float duration;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;

        PlayerMovement player = collision.GetComponent<PlayerMovement>();
        if (player == null) return;

        if (type == PickupType.Health)
        {
            HealthController health = collision.GetComponent<HealthController>();
            if (health == null) return;

            float before = health.currentHealth;
            health.AddHealth(healAmount);
            float gained = health.currentHealth - before;

            if (gained > 0)
            {
                UIManager.instance.ShowMessage("+" + Mathf.RoundToInt(gained) + " Health");
            }
            else
            {
                UIManager.instance.ShowMessage("Health Full");
            }
        }
        else
        {
            player.ApplySpeedBoost(speedMultiplier, duration);
            UIManager.instance.ShowMessage("Speed Up!");
        }

        collected = true;
        Destroy(gameObject);
    }
}