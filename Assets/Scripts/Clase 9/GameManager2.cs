using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

// Enum global: accesible desde cualquier script del proyecto
public enum EstadoPartida
{
    Jugando,
    Pausa,
    Victoria,
    GameOver
}

public class GameManager2 : MonoBehaviour
{
    public static GameManager2 Instance;
    public bool isGamePaused;
    public int score;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Puntaje: " + score);
    }

    public void PauseGame()
    {
        isGamePaused = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isGamePaused = false;
        Time.timeScale = 1f;
    }
}
