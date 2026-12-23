using UnityEngine;

public class EjemploOverlap : MonoBehaviour
{
    public float radioExplosion = 5f;

    // Array reutilizable para la versión NonAlloc (evita basura en memoria)
    private Collider[] resultadosBuffer = new Collider[10];

    void Update()
    {
        // Opción A: Simple (crea un array nuevo cada vez que se llama)
        Collider[] objetosDetectados = Physics.OverlapSphere(transform.position, radioExplosion);
        foreach (Collider col in objetosDetectados)
        {
            // Aquí aplicar daño o fuerza
        }

        // Opción B: Optimizada (NonAlloc)
        int cantidad = Physics.OverlapSphereNonAlloc(transform.position, radioExplosion, resultadosBuffer);
        for (int i = 0; i < cantidad; i++)
        {
            Debug.Log("Objeto dentro del área: " + resultadosBuffer[i].name);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.5f); // Naranja semitransparente
        Gizmos.DrawWireSphere(transform.position, radioExplosion);
    }
}
