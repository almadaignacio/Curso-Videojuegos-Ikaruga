using UnityEngine;

public class EjemploShapeCast : MonoBehaviour
{
    public float radioEsfera = 0.5f;
    public float distancia = 8f;

    void Update()
    {
        // Proyecta una esfera hacia adelante
        if (Physics.SphereCast(transform.position, radioEsfera, transform.forward, out RaycastHit hit, distancia))
        {
            Debug.Log("SphereCast detectó: " + hit.collider.name);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Vector3 puntoFinal = transform.position + transform.forward * distancia;

        Gizmos.DrawWireSphere(transform.position, radioEsfera); // Inicio
        Gizmos.DrawLine(transform.position, puntoFinal);       // Trayectoria
        Gizmos.DrawWireSphere(puntoFinal, radioEsfera);        // Fin
    }
}
