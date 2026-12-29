using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIOptionsPlayerPref : MonoBehaviour
{
    [Header("Persistencia")]
    [SerializeField] private SettingsStorage storage;

    [Header("Referencias de Textos")]
    [SerializeField] private TextMeshProUGUI textoEstado;
    [SerializeField] private TextMeshProUGUI textoPorcentaje;

    [Header("Componentes Visuales y Controles")]
    [SerializeField] private Image imagenFondo;
    [SerializeField] private Slider barraVolumen;
    [SerializeField] private Toggle togglePantallaCompleta;

    [Header("Configuración y Valores Iniciales")]
    [Range(0f, 100f)]
    [SerializeField] private float volumenInicial = 50f;
    [SerializeField] private Color colorActivado = Color.green;
    [SerializeField] private Color colorDesactivado = Color.red;

    private void Start()
    {
        // 1. Carga los valores guardados (si no existen, usa los valores por defecto del Inspector)
        float volumenGuardado = storage.CargarVolumen(volumenInicial / 100f);
        bool pantallaGuardada = storage.CargarPantallaCompleta(togglePantallaCompleta.isOn);

        // 2. Asigna los valores a los componentes de la UI
        barraVolumen.value = volumenGuardado;
        togglePantallaCompleta.isOn = pantallaGuardada;

        // 3. Actualiza la parte visual
        ActualizarVisualVolumen(volumenGuardado);
        ActualizarVisualModo(pantallaGuardada);
    }

    // Conectar al evento OnValueChanged del Slider
    public void CambiarValor(float valor)
    {
        ActualizarVisualVolumen(valor);
        storage.GuardarVolumen(valor); // Guarda automáticamente al mover
    }

    // Conectar al evento OnValueChanged del Toggle
    public void AlternarModo(bool estaActivado)
    {
        ActualizarVisualModo(estaActivado);
        storage.GuardarPantallaCompleta(estaActivado); // Guarda automáticamente al hacer clic
    }

    // Métodos auxiliares para separar lo visual del guardado
    private void ActualizarVisualVolumen(float valor)
    {
        textoPorcentaje.text = Mathf.RoundToInt(valor * 100) + "%";
    }

    private void ActualizarVisualModo(bool estaActivado)
    {
        textoEstado.text = estaActivado ? "Modo: ACTIVADO" : "Modo: APAGADO";
        imagenFondo.color = estaActivado ? colorActivado : colorDesactivado;
    }
}
