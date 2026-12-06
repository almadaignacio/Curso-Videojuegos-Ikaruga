using UnityEngine;
using UnityEngine.InputSystem;

public class MovementRb : MonoBehaviour
{
    [Header("Configuración")]
    public float velocidad = 6f;
    public float fuerzaSalto = 6f;

    [Header("Detección de Suelo")]
    public float distanciaSuelo = 1.1f; // Ajustar según la altura del personaje

    private Rigidbody rb;
    private Vector2 inputMovimiento;
    private bool quiereSaltar;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Evita que el personaje se vuelque o ruede como una pelota
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        float x = 0f;
        float z = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x = 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) z = -1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) z = 1f;

        // Normalized evita que caminar en diagonal sea más rápido
        inputMovimiento = new Vector2(x, z).normalized;

        // 2. Detectar intención de salto (Espacio)
        if (Keyboard.current.spaceKey.wasPressedThisFrame && EstaEnElSuelo())
        {
            quiereSaltar = true;
        }
    }

    void FixedUpdate()
    {
        // 3. Aplicar movimiento horizontal conservando la velocidad vertical (gravedad/caída)
        Vector3 velocidadDeseada = new Vector3(inputMovimiento.x * velocidad, rb.linearVelocity.y, inputMovimiento.y * velocidad);
        rb.linearVelocity = velocidadDeseada;

        // 4. Aplicar impulso de salto
        if (quiereSaltar)
        {
            // Reiniciamos la velocidad en Y antes de saltar para que el salto siempre tenga la misma altura
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            quiereSaltar = false;
        }
    }

    // Lanza un rayo invisible hacia abajo para saber si toca el piso
    bool EstaEnElSuelo()
    {
        return Physics.Raycast(transform.position, Vector3.down, distanciaSuelo);
    }
}
