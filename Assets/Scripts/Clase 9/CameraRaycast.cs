using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRaycast : MonoBehaviour
{
    [SerializeField] private float distancia = 10f;

    // Update is called once per frame
    void Update()
    {
        // Verificamos que haya un ratón conectado para evitar errores
        if (Mouse.current == null) return;

        // 1. Leemos la posición actual del cursor con el nuevo Input System
        Vector2 posicionMouse = Mouse.current.position.ReadValue();

        // 2. Convertimos ese punto 2D de la pantalla en un rayo 3D desde la cámara
        Ray ray = Camera.main.ScreenPointToRay(posicionMouse);

        // 3. Lanzamos el rayo y lo dibujamos en la escena
        if (Physics.Raycast(ray, out RaycastHit hit, distancia))
        {
            Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.red);
            Debug.Log("Estás mirando: " + hit.collider.name);
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * distancia, Color.green);
        }
    }
}
