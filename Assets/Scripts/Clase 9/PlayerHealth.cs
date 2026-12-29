using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    // Método exigido por la interfaz IDamageable
    public void TakeDamage(int amount)
    {
        // Delegamos el descuento de vida al GameManager que ya tenemos
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TakeDamage(amount);
            Debug.Log("Player recibió " + amount + " de daño. Vida actual: " + GameManager.Instance.currentHealth);
        }
    }
}
