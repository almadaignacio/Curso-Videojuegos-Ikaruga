using Unity.VisualScripting;
using UnityEngine;

public class RaycastExample : MonoBehaviour
{
    [SerializeField] private float distancia = 10f;
    public Transform enemy;

    // Update is called once per frame
    void Update()
    {
        // 1. Creamos el rayo desde el objeto hacia su frente
        Ray ray = new Ray(transform.position, transform.forward);

        // 2. Lanzamos el rayo físico
        if (Physics.Raycast(ray, out RaycastHit hit, distancia))
        {
            // Si choca: dibujamos una línea ROJA exacta hasta el punto de impacto
            Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.red);
            Debug.Log("Impacto: " + hit.collider.name);
        }
        else
        {
            // Si no choca: dibujamos una línea VERDE con la distancia máxima
            Debug.DrawRay(ray.origin, ray.direction * distancia, Color.green);
            Debug.DrawLine(ray.origin, enemy.position, Color.green, 3f);
        }
    }
}
