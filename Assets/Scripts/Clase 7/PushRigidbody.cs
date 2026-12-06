using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PushRigidbody : MonoBehaviour
{
    [Header("Configuración de Empuje")]
    [Tooltip("Fuerza base con la que el personaje empuja los objetos")]
    public float fuerzaEmpuje = 5.0f;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        // Ignorar si no tiene Rigidbody o si es Kinematic
        if (body == null || body.isKinematic)
        {
            return;
        }

        // Evitar empujar el suelo o cajas hacia abajo al caer encima
        if (hit.moveDirection.y < -0.3f)
        {
            return;
        }

        // Dirección horizontal del impacto
        Vector3 direccionEmpuje = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);

        // Aplicamos velocidad en Unity 6 dividida por la masa para que objetos pesados cuesten más
        body.linearVelocity = direccionEmpuje * (fuerzaEmpuje / body.mass);


    }

    private void OnTriggerEnter(Collider other)
    {
        // Forma RECOMENDADA (Óptima)
        if (other.CompareTag("Player"))
        {
            Debug.Log("¡El jugador ha cruzado la zona!");
        }

        // Forma NO RECOMENDADA (Consume más memoria)
        // if (other.gameObject.tag == "Player") { ... }
    }
}
