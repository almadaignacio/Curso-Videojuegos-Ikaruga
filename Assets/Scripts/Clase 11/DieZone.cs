using UnityEngine;
using UnityEngine.SceneManagement;

public class DieZone : MonoBehaviour
{
    [Header("Configuración de Escena")]
    [Tooltip("Índice de la escena en Build Profiles / Build Settings")]
    [SerializeField] private int indiceEscena;

    // Opción 1: Si el Collider NO tiene marcado "Is Trigger" (Colisión física)
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene(indiceEscena);
        }
    }

    // Opción 2: Si el Collider SÍ tiene marcado "Is Trigger" (Zona atravesable)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(indiceEscena);
        }
    }
}
