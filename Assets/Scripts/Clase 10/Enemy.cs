using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Enemy Stats")]
    public int maxHealth = 50;
    protected int currentHealth; // 'protected' permite que los hijos lo lean y modifiquen
    public int contactDamage = 10;
    public int scoreValue = 100;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }

    // Implementación de IDamageable (virtual permite que los hijos la personalicen)
    public virtual void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log(gameObject.name + " recibió " + amount + " de daño. Vida restante: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        // Sumamos puntos al GameManager antes de destruir al enemigo
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
        }

        Destroy(gameObject);
    }

    // --- DAÑO AL TOCAR AL JUGADOR ---
    // Usa OnCollisionEnter si los colliders son sólidos, o OnTriggerEnter si es Trigger
    private void OnCollisionEnter(Collision collision)
    {
        // Verificamos que sea el Player para que los enemigos no se dañen entre sí
        if (collision.gameObject.CompareTag("Player"))
        {
            // Preguntamos si el objeto tocado implementa IDamageable
            if (collision.gameObject.TryGetComponent(out IDamageable damageableTarget))
            {
                damageableTarget.TakeDamage(contactDamage);
            }
        }
    }


}
