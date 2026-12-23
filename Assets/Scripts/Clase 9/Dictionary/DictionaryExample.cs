using System.Collections.Generic;
using UnityEngine;

public class DictionaryExample : MonoBehaviour
{
    // 1. DECLARACIÓN E INICIALIZACIÓN
    // Sintaxis: Dictionary<TipoDeClave, TipoDeValor> nombre = new Dictionary<...>  ();
    // IMPORTANTE: Unity NO muestra los diccionarios en el Inspector por defecto.
    private Dictionary<string, int> inventario = new Dictionary<string, int>();

    // También puedes inicializarlo con datos desde el principio
    private Dictionary<int, string> nombresEnemigos = new Dictionary<int, string>()
    {
        { 1, "Goblin" },
        { 2, "Orco" },
        { 3, "Dragón" }
    };

    void Start()
    {
        // 2. AGREGAR ELEMENTOS (Add)
        // La clave ("Poción", "Flecha") debe ser ÚNICA. Si la repites con Add(), dará error.
        inventario.Add("Poción de vida", 5);
        inventario.Add("Flecha", 30);
        inventario.Add("Llave maestra", 1);

        // 3. AGREGAR O SOBRESCRIBIR DE FORMA SEGURA (Corchetes [])
        // Si la clave no existe, la crea. Si ya existe, actualiza su valor sin dar error.
        inventario["Gema"] = 10;          // Crea "Gema" con valor 10
        inventario["Poción de vida"] = 8; // Cambia el 5 por un 8

        // 4. LEER UN VALOR (Acceso directo)
        // CUIDADO: Si pides una clave que no existe, Unity lanzará un error (KeyNotFoundException).
        int cantidadFlechas = inventario["Flecha"];
        Debug.Log($"Tienes {cantidadFlechas} flechas.");

        // 5. LEER DE FORMA SEGURA (TryGetValue) 
        // Busca la clave; si existe devuelve true y guarda el resultado en la variable 'out'.
        if (inventario.TryGetValue("Escudo", out int cantidadEscudos))
        {
            Debug.Log($"Tienes {cantidadEscudos} escudos.");
        }
        else
        {
            Debug.Log("No tienes ningún escudo en el inventario.");
        }

        // 6. COMPROBAR SI EXISTE UNA CLAVE O VALOR
        if (inventario.ContainsKey("Llave maestra"))
        {
            Debug.Log("¡Puedes abrir la puerta final!");
        }

        if (inventario.ContainsValue(30))
        {
            Debug.Log("Hay algún objeto del que tienes exactamente 30 unidades.");
        }

        // 7. RECORRER TODO EL DICCIONARIO (foreach)
        Debug.Log("--- CONTENIDO DEL INVENTARIO ---");
        // KeyValuePair representa cada pareja de Clave y Valor
        foreach (KeyValuePair<string, int> item in inventario)
        {
            Debug.Log($"Objeto: {item.Key} | Cantidad: {item.Value}");
        }

        // También puedes recorrer solo las claves o solo los valores:
        // foreach (string clave in inventario.Keys) { ... }
        // foreach (int valor in inventario.Values) { ... }

        // 8. ELIMINAR ELEMENTOS Y CONTAR
        inventario.Remove("Flecha"); // Elimina la pareja completa usando su clave
        Debug.Log($"Total de tipos de objetos distintos: {inventario.Count}");

        // 9. VACIAR TODO EL DICCIONARIO
        inventario.Clear();
        Debug.Log($"Objetos tras vaciar: {inventario.Count}");
    }
}
