using UnityEngine;

public class EjemploCheck : MonoBehaviour
{
    public float radioSuelo = 0.4f;
    public LayerMask capaSuelo; // Seleccionar en el Inspector qué capas cuentan como suelo
    public bool estaEnElSuelo;

    void Update()
    {
        // Solo devuelve true o false
        estaEnElSuelo = Physics.CheckSphere(transform.position, radioSuelo, capaSuelo);
    }

    void OnDrawGizmos()
    {
        // Cambia de color en tiempo real según si detecta suelo o no
        Gizmos.color = estaEnElSuelo ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, radioSuelo);
    }
}
