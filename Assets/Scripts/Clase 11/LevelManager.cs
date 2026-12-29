using UnityEngine;
using UnityEngine.SceneManagement;  // Necesario para cambiar escenas

public class LevelManager : MonoBehaviour
{

    private void Start()
    {
        // Libera el cursor para que pueda moverse por toda la pantalla
        Cursor.lockState = CursorLockMode.None;

        // Hace visible el puntero del mouse
        Cursor.visible = true;

        // Asegura que el tiempo corra normal (por si venías de una pausa)
        Time.timeScale = 1f;
    }

    // El método DEBE ser 'public' para aparecer en el Inspector
    public void CargarEscena(int numeroEscena)
    {
        SceneManager.LoadScene(numeroEscena);
    }

    public void SalirDelJuego()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego..."); // Para probar en el editor
    }

    // --- ACTIVAR Y DESACTIVAR PANELES ---
    public void Activar(GameObject panel)
    {
        panel.SetActive(true);
    }

    public void Desactivar(GameObject panel)
    {
        panel.SetActive(false);
    }

    // Si está prendido lo apaga, si está apagado lo prende
    public void Alternar(GameObject panel)
    {
        panel.SetActive(!panel.activeSelf);
    }
}
