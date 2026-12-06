using UnityEngine;
using UnityEngine.InputSystem;

public class InvokeExample : MonoBehaviour
{
    private int conteo = 3;

    void Start()
    {
        // 1. INVOKE: Llama a "Explorar" una sola vez después de 4 segundos.
        // Usamos nameof() en lugar de texto plano ("Explotar") para evitar errores de tipeo.
        Invoke(nameof(Explotar), 4f);

        // 2. INVOKEREPEATING: Inicia "CuentaRegresiva" a los 0 segundos (de inmediato)
        // y la repite cada 1 segundo.
        InvokeRepeating(nameof(CuentaRegresiva), 0f, 1f);
    }

    void Update()
    {
        // 3. ISINVOKING: Comprueba si el método "Explotar" sigue pendiente en la cola.
        if (IsInvoking(nameof(Explotar)))
        {
            // Si el jugador presiona Espacio antes de los 4 segundos, desactiva la bomba.
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                // 4. CANCELINVOKE: Detiene TODOS los Invoke pendientes en este script.
                CancelInvoke();
                Debug.Log("¡Bomba desactivada a tiempo!");
            }
        }
    }

    void CuentaRegresiva()
    {
        if (conteo > 0)
        {
            Debug.Log("Explotando en: " + conteo + "... (Presiona ESPACIO para cancelar)");
            conteo--;
        }
    }

    void Explotar()
    {
        // Detenemos la repetición para que no siga contando después de explotar
        CancelInvoke(nameof(CuentaRegresiva));
        Debug.Log(" La bomba explotó.");
    }
}
