using UnityEngine;

public class BulletMovementOP : MonoBehaviour
{
    public float velocity = 20f;
    public float lifetime = 3f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        // Reinicia físicas y programa su desactivación automática
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = transform.forward * velocity;

        Invoke(nameof(DisableBullet), lifetime);
    }

    private void OnDisable()
    {
        // Cancela el Invoke pendiente para evitar que se apague antes de tiempo al reciclarse
        CancelInvoke();
    }

    void OnCollisionEnter(Collision collision)
    {
        // 1. Pedimos la explosión al pool
        GameObject explosion = ObjectPoolMultiple.Instance.GetPooledObject("explosion");

        if (explosion != null)
        {
            // Obtenemos el punto exacto del impacto y la dirección hacia afuera de la superficie
            ContactPoint contacto = collision.contacts[0];
            explosion.transform.position = contacto.point;
            explosion.transform.rotation = Quaternion.LookRotation(contacto.normal);
        }

        // 2. Desactivamos la bala para devolverla al pool
        DisableBullet();
    }

    private void DisableBullet()
    {
        gameObject.SetActive(false);
    }
}
