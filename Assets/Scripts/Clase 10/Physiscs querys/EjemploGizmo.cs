using UnityEngine;

public class EjemploGizmo : MonoBehaviour
{
    public float rangoDeteccion = 5f;
    public Vector3 tamañoZona = new Vector3(3f, 2f, 3f);

    // Se dibuja solo al seleccionar el objeto
    private void OnDrawGizmosSelected()
    {
        // 1. Esfera de detección (Color amarillo)
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);

        // 2. Rayo frontal de visión (Color rojo)
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * rangoDeteccion);

        // 3. Cubo rotado junto con el objeto (Color verde semitransparente)
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
        Gizmos.DrawCube(Vector3.zero, tamañoZona);
    }
}
