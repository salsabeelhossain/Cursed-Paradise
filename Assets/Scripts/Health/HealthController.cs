using UnityEngine;
using UnityEngine.Events;


public class HealthController : MonoBehaviour
{


   public float currentHealth;
   public float maxHealth;
   public UnityEvent onDied;
   public UnityEvent onHealthChanged;
   public float remainingHealth
   {
       get
       {
           return currentHealth / maxHealth;
       }
   }
   // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Start()
   {
      
   }


   // Update is called once per frame
   void Update()
   {
      
   }

   public void TakeDamage(float damageAmount)
   {
       if (currentHealth == 0)
       {
           return;
       }


       currentHealth -= damageAmount;
       onHealthChanged.Invoke();


       if (currentHealth < 0)
       {
           currentHealth = 0;
       }

       if (currentHealth == 0)
       {
            onDied.Invoke();
       }
   }


   public void AddHealth(float amountToAdd)
   {
       if (currentHealth == maxHealth)
       {
           return;
       }
       currentHealth += amountToAdd;
       onHealthChanged.Invoke();


       if (currentHealth > maxHealth)
       {
           currentHealth = maxHealth;
       }
   }
}
