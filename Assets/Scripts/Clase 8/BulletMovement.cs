using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    public float velocity = 20f;
    public float lifetime = 3f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        ////------Normal:
        //// Impulsa la bala hacia adelante (eje Z local) usando linearVelocity
        //rb.linearVelocity = transform.forward * velocity;

        //// Destruye la bala automáticamente para liberar memoria
        //Destroy(gameObject, lifetime);
        //------
    }

    //---------Para OP:

    private void OnEnable()
    {
        // Impulsa la bala hacia adelante (eje Z local) usando linearVelocity
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = transform.forward * velocity;

        Invoke(nameof(DisableBullet), lifetime);
    }

    //---------------------

    void OnCollisionEnter(Collision collision)
    {
        // Destruye o la desactiva la bala al chocar con cualquier objeto con Collider
        //Destroy(gameObject);

        //-----Para OP:
        DisableBullet();
        //-------
    }

    private void DisableBullet()
    {
        gameObject.SetActive(false);
    }
}
