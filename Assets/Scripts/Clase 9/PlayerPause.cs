using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPause : MonoBehaviour
{
    private bool isPaused = false;

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                GameManager.Instance.ResumeGame();
                isPaused = false;
            }
            else
            {
                GameManager.Instance.PauseGame();
                isPaused = true;
            }
        }
    }
}
