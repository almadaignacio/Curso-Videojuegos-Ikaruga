using UnityEngine;
using UnityEngine.InputSystem;

public class AplicarFuerzas : MonoBehaviour
{
    private Rigidbody rb;
    public float fuerza;
    float radio = 5f;
    float potencia = 600f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (Keyboard.current != null)
        {
            // SALTO (Impulse:1)
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                rb.AddForce(Vector3.up * fuerza, ForceMode.Impulse);
            }

            // ACELERACIÓN CONTINUA (Force: mientras se mantenga 2)
            if (Keyboard.current.digit2Key.isPressed)
            {
                rb.AddForce(Vector3.up * fuerza, ForceMode.Force);
            }

            // EXPLOSIÓN (Onda expansiva al presionar 3)
            if (Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                rb.AddExplosionForce(600f, transform.position, fuerza);
                Explosion();
            }

            // ROTACIÓN FÍSICA (Torque: gira mientras se mantenga 4)
            if (Keyboard.current.digit4Key.isPressed)
            {
                rb.AddTorque(Vector3.up * fuerza);
            }
        }
    }

    private void Explosion() 
    {
        // 1. Detecta todos los colliders dentro de un radio de 5 metros
        Collider[] objetosCercanos = Physics.OverlapSphere(transform.position, radio);

        // 2. Aplica la fuerza de explosión a cada uno que tenga Rigidbody
        foreach (Collider objeto in objetosCercanos)
        {
            Rigidbody rbCercano = objeto.GetComponent<Rigidbody>();
            if (rbCercano != null)
            {
                rbCercano.AddExplosionForce(potencia, transform.position, radio);
            }
        }
    }
}
