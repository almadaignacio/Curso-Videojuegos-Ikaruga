using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuController : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject playerObject;

    [Header("Cursor Settings")]
    [SerializeField] private bool lockCursorWhenPlaying = false; // Actívalo si tu juego es 3D FPS/TPS

    void Start()
    {
        // Asegura que el nivel arranque despausado y con el panel cerrado
        Resume();
    }

    void Update()
    {
        // Detectar tecla Escape
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (GameManager.Instance != null)
            {
                // Solo pausar/despausar si estamos jugando o en pausa
                if (GameManager.Instance.currentState == GameState.Playing ||
                    GameManager.Instance.currentState == GameState.Paused)
                {
                    TogglePause();
                }
            }
        }
    }

    public void TogglePause()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGamePaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Pause()
    {
        // 1. Avisar al GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseGame();
        }

        // 2. Manejar UI y Player local de esta escena
        if (pausePanel != null) pausePanel.SetActive(true);
        if (playerObject != null) playerObject.SetActive(false);

        // 3. Liberar cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        // 1. Avisar al GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResumeGame();
        }

        // 2. Manejar UI y Player local de esta escena
        if (pausePanel != null) pausePanel.SetActive(false);
        if (playerObject != null) playerObject.SetActive(true);

        // 3. Configurar cursor según el tipo de juego
        if (lockCursorWhenPlaying)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
