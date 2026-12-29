using UnityEngine;

public class BulletMovementOP : MonoBehaviour
{
    public float velocity = 20f;
    public float lifetime = 3f;
    public int damage = 20; // Daño que inflige esta bala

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
        // Evitamos que la bala se auto-destruya o dañe al jugador si rozan al disparar
        if (collision.gameObject.CompareTag("Player")) return;

        // 1. Verificamos si el objeto golpeado implementa la interfaz IDamageable
        if (collision.gameObject.TryGetComponent(out IDamageable damageableTarget))
        {
            damageableTarget.TakeDamage(damage);
        }

        // 2. Pedimos la explosión al pool (ocorre choque contra enemigo o contra pared)
        GameObject explosion = ObjectPoolMultiple.Instance.GetPooledObject("explosion");

        if (explosion != null)
        {
            // Obtenemos el punto exacto del impacto y la dirección hacia afuera de la superficie
            ContactPoint contacto = collision.contacts[0];
            explosion.transform.position = contacto.point;
            explosion.transform.rotation = Quaternion.LookRotation(contacto.normal);
        }

        // 3. Desactivamos la bala para devolverla al pool
        DisableBullet();
    }

    private void DisableBullet()
    {
        gameObject.SetActive(false);
    }
}
