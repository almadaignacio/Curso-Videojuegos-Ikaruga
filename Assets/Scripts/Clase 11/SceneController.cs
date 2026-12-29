using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    // Cargar escena por índice (Build Profiles / Build Settings)
    public void LoadSceneByIndex(int sceneIndex)
    {
        Time.timeScale = 1f; // Buena práctica: asegurar tiempo normal antes de cambiar de escena
        SceneManager.LoadScene(sceneIndex);
    }

    // Recargar la escena actual (ideal para botones de "Reintentar")
    public void ReloadCurrentScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quitting game...");
    }
}
