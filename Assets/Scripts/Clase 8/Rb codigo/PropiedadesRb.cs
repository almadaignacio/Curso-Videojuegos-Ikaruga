using UnityEngine;
using UnityEngine.InputSystem;

public class PropiedadesRb : MonoBehaviour
{
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current == null) return;

        // TECLA 5: Activar / Desactivar Gravedad
        if (Keyboard.current.digit5Key.wasPressedThisFrame)
        {
            rb.useGravity = !rb.useGravity;
            Debug.Log("Gravedad: " + rb.useGravity);
        }

        // TECLA 6: Activar / Desactivar Kinematic (Ignora fuerzas y gravedad)
        if (Keyboard.current.digit6Key.wasPressedThisFrame)
        {
            rb.isKinematic = !rb.isKinematic;
            Debug.Log("Is Kinematic: " + rb.isKinematic);
        }

        // TECLA 7: Aumentar Fricción con el aire (Damping)
        if (Keyboard.current.digit7Key.wasPressedThisFrame)
        {
            rb.linearDamping = 3f;
            rb.angularDamping = 3f;
            Debug.Log("Fricción alta activada");
        }

        // TECLA 8: Quitar Fricción con el aire (Damping en 0)
        if (Keyboard.current.digit8Key.wasPressedThisFrame)
        {
            rb.linearDamping = 0f;
            rb.angularDamping = 0f;
            Debug.Log("Sin fricción (resbala)");
        }

        // TECLA 9: Congelar Rotación (Evita que el objeto se vuelque)
        if (Keyboard.current.digit9Key.wasPressedThisFrame)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            Debug.Log("Rotación congelada");
        }

        // TECLA 0: Liberar todas las restricciones y despertar físicas
        if (Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            rb.constraints = RigidbodyConstraints.None;
            rb.WakeUp();
            Debug.Log("Restricciones liberadas");
        }
    }
}
