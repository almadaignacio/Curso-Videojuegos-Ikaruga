using UnityEngine;
using UnityEngine.UI;


public class PlayerHUD : MonoBehaviour
{
    [Header("UI References")]
    public Slider healthSlider;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            // Inicializamos el slider con los valores actuales del GameManager
            UpdateHealthBar(GameManager.Instance.currentHealth, GameManager.Instance.maxHealth);

            // Nos suscribimos al evento para escuchar futuros cambios
            //GameManager.Instance.OnHealthChanged += UpdateHealthBar;
        }
    }

    private void OnDestroy()
    {
        // Muy importante: desuscribirse al cambiar de escena para evitar errores
        if (GameManager.Instance != null)
        {
            //GameManager.Instance.OnHealthChanged -= UpdateHealthBar;
        }
    }

    private void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }
}
