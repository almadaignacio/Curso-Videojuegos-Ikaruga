using UnityEngine;

public class SettingsStorage : MonoBehaviour
{
    private const string KEY_VOLUMEN = "Opciones_Volumen";
    private const string KEY_PANTALLA = "Opciones_PantallaCompleta";

    // --- VOLUMEN (Float) ---
    public void GuardarVolumen(float valor)
    {
        PlayerPrefs.SetFloat(KEY_VOLUMEN, valor);
        PlayerPrefs.Save();
    }

    public float CargarVolumen(float valorPorDefecto)
    {
        return PlayerPrefs.GetFloat(KEY_VOLUMEN, valorPorDefecto);
    }

    // --- PANTALLA COMPLETA (Bool convertido a Int) ---
    public void GuardarPantallaCompleta(bool estaActivado)
    {
        PlayerPrefs.SetInt(KEY_PANTALLA, estaActivado ? 1 : 0);
        PlayerPrefs.Save();
    }

    public bool CargarPantallaCompleta(bool valorPorDefecto)
    {
        int defaultInt = valorPorDefecto ? 1 : 0;
        return PlayerPrefs.GetInt(KEY_PANTALLA, defaultInt) == 1;
    }
}
