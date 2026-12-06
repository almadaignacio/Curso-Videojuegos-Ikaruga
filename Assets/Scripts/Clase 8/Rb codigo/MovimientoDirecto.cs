using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoDirecto : MonoBehaviour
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

        // 1. VELOCIDAD LINEAL DIRECTA (Flechas Izquierda / Derecha)
        float moverX = 0f;
        if (Keyboard.current.leftArrowKey.isPressed) moverX = -1f;
        if (Keyboard.current.rightArrowKey.isPressed) moverX = 1f;

        rb.linearVelocity = new Vector3(moverX * 8f, rb.linearVelocity.y, 0f);

        // 2. VELOCIDAD DE ROTACIÓN DIRECTA (Flecha Arriba)
        if (Keyboard.current.upArrowKey.isPressed)
        {
            rb.angularVelocity = new Vector3(0f, 5f, 0f);
        }

        // 3. MOVER POSICIÓN RESPETANDO COLISIONES (Mantener tecla W)
        if (Keyboard.current.wKey.isPressed)
        {
            Vector3 nuevaPos = transform.position + transform.forward * 5f * Time.fixedDeltaTime;
            rb.MovePosition(nuevaPos);
        }

        // 4. ROTAR SUAVEMENTE RESPETANDO FÍSICAS (Mantener tecla R)
        if (Keyboard.current.rKey.isPressed)
        {
            Quaternion rotacionExtra = Quaternion.Euler(0f, 100f * Time.fixedDeltaTime, 0f);
            rb.MoveRotation(rb.rotation * rotacionExtra);
        }
    }
}
