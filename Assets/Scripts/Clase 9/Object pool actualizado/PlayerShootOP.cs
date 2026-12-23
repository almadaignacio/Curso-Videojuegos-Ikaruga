using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShootOP : MonoBehaviour
{
    [Header("Referencias")]
    public Transform bulletPosition;   // Un objeto vacío en la punta del arma

    [Header("Configuración")]
    public float rateOfFire = 0.25f;
    private float timeUntilNextShot = 0f;

    void Update()
    {
        bool botonPresionado = (Mouse.current != null && Mouse.current.leftButton.isPressed) ||
                               (Gamepad.current != null && Gamepad.current.rightTrigger.isPressed);

        if (botonPresionado && Time.time >= timeUntilNextShot)
        {
            Shoot();
            timeUntilNextShot = Time.time + rateOfFire;
        }
    }

    void Shoot()
    {
        // 1. Pedimos la bala al ObjectPoolMultiple usando su tag
        GameObject bullet = ObjectPoolMultiple.Instance.GetPooledObject("bullet");

        if (bullet != null)
        {
            // 2. Posicionamos y rotamos la bala (inclinada 90° en X como tenías antes)
            bullet.transform.position = bulletPosition.position;
            bullet.transform.rotation = bulletPosition.rotation * Quaternion.Euler(90f, 0f, 0f);

            // 3. Le damos la velocidad hacia adelante según la orientación del cañón
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            BulletMovement bulletScript = bullet.GetComponent<BulletMovement>();

            rb.angularVelocity = Vector3.zero;
            rb.linearVelocity = bulletPosition.forward * bulletScript.velocity;
        }
    }
}
