using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public enum GameState { Playing, Paused, Victory, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public GameState currentState = GameState.Playing;
    public bool isGamePaused;
    public int score;
    public TextMeshProUGUI scoreText;

    [Header("Health System")]
    public int maxHealth = 100;
    public int currentHealth;
    public Slider healthSlider;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
        UpdateScoreUI();
    }

    // --- CONTROL DE PAUSAS ---

    public void PauseGame()
    {
        isGamePaused = true;
        currentState = GameState.Paused;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isGamePaused = false;
        currentState = GameState.Playing;
        Time.timeScale = 1f;
    }

    // --- LÓGICA DE PUNTAJE ---
    public void AddScore(int amount)
    {
        if (currentState != GameState.Playing) return;

        score += amount;
        UpdateScoreUI(); // 3. Actualizamos la UI cada vez que sumamos puntos
        Debug.Log("Score: " + score);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    // --- LÓGICA DE VIDA ---

    public void TakeDamage(int amount)
    {
        if (currentState != GameState.Playing) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // 3. Actualizas el Slider al recibir daño
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            GameOver();
        }
    }

    public void Heal(int amount)
    {
        if (currentState != GameState.Playing) return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // 4. Actualizas el Slider al curarte
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
    }

    private void GameOver()
    {
        currentState = GameState.GameOver;
        Debug.Log("Game Over!");
        SceneManager.LoadScene(2);
    }

}
