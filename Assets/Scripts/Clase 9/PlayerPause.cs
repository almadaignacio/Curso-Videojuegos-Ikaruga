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
                GameManager2.Instance.ResumeGame();
                isPaused = false;
            }
            else
            {
                GameManager2.Instance.PauseGame();
                isPaused = true;
            }
        }
    }
}
