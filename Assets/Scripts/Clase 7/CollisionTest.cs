using UnityEngine;

public class CollisionTest : MonoBehaviour
{    
    // ==========================================
    // 1. COLLISIONS
    // ==========================================


    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("[COLLISION ENTER] El Player acaba de chocar contra: " + gameObject.name);
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("[COLLISION STAY] El Player sigue tocando a: " + gameObject.name);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("[COLLISION EXIT] El Player dejó de tocar a: " + gameObject.name);
        }
    }

    // ==========================================
    // 2. TRIGGERS (Zonas que se atraviesan)
    // ==========================================

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("[TRIGGER ENTER] El Player entró en la zona: " + gameObject.name);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("[TRIGGER STAY] El Player está dentro de la zona: " + gameObject.name);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("[TRIGGER EXIT] El Player salió de la zona: " + gameObject.name);
        }
    }
}
