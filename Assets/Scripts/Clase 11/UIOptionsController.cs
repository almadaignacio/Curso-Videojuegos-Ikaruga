
using UnityEngine;
using UnityEngine.UI; // Necesario para Image, Slider, Toggle, etc.
using TMPro;          // Necesario para TextMeshPro

public class UIOptionsController : MonoBehaviour
{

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
        // Sincroniza el Slider (que va de 0 a 1) con el valor inicial (0 a 100)
        barraVolumen.value = volumenInicial / 100f;

        // Actualiza los textos y colores desde el primer segundo
        CambiarValor(barraVolumen.value);
        AlternarModo(togglePantallaCompleta.isOn);
    }

    // 1. Para Slider o Scrollbar (reciben un float)
    public void CambiarValor(float valor)
    {
        textoPorcentaje.text = Mathf.RoundToInt(valor * 100) + "%";
    }

    // 2. Para Toggle (recibe un bool)
    public void AlternarModo(bool estaActivado)
    {
        textoEstado.text = estaActivado ? "Modo: ACTIVADO" : "Modo: APAGADO";
        imagenFondo.color = estaActivado ? colorActivado : colorDesactivado;
    }
}
