using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [Header("Referencias")]
    //public GameObject bulletPrefab;     // El prefab de la bala 
    public Transform bulletPosition;   // Un objeto vacío en la punta del arma

    [Header("Configuración")]
    public float rateOfFire = 0.25f;  // Tiempo mínimo entre disparos (en segundos)
    private float timeUntilNextShot = 0f;

    void Update()
    {
        bool botonPresionado = (Mouse.current != null && Mouse.current.leftButton.isPressed) || (Gamepad.current != null && Gamepad.current.rightTrigger.isPressed);

        if (botonPresionado && Time.time >= timeUntilNextShot)
        {
            Shoot();
            timeUntilNextShot = Time.time + rateOfFire;
        }
    }

    void Shoot()
    {
        //NORMAL: 
        //Instantiate(bulletPrefab, bulletPosition.position, bulletPosition.rotation);

        ////-----------Para OP: 
        GameObject bullet = ObjectPool.Instance.GetPooledObject();
        bullet.transform.position = bulletPosition.position;
        bullet.transform.rotation = bulletPosition.rotation;

        // Copia la rotación del punto de disparo y la inclina 90 grados en X
        bullet.transform.rotation = bulletPosition.rotation * Quaternion.Euler(90f, 0f, 0f);

        // Aseguramos que tome la dirección nueva de puntoDeDisparo
        bullet.GetComponent<Rigidbody>().linearVelocity = bulletPosition.forward * bullet.GetComponent<BulletMovement>().velocity;

        ////!!!! Recordar borrar la variable bulletPrefab, porque ya no la necesitamos
    }
}
