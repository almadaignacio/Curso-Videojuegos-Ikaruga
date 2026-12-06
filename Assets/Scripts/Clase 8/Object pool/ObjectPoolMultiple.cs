using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolMultiple : MonoBehaviour
{
    public static ObjectPoolMultiple Instance { get; private set; }

    [System.Serializable]
    public class PoolItem
    {
        public string tag;          // Nombre identificador (ej: "Bala", "Explosion")
        public GameObject prefab;   // El prefab a instanciar
        public int size;            // Cantidad inicial
    }

    [SerializeField] private List<PoolItem> itemsToPool;

    // Diccionario principal de pools
    private Dictionary<string, List<GameObject>> poolDictionary;
    // Diccionario auxiliar para saber qué prefab original clonar si falta espacio
    private Dictionary<string, GameObject> prefabLookup;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        poolDictionary = new Dictionary<string, List<GameObject>>();
        prefabLookup = new Dictionary<string, GameObject>();

        foreach (PoolItem item in itemsToPool)
        {
            List<GameObject> objectList = new List<GameObject>();

            for (int i = 0; i < item.size; i++)
            {
                GameObject obj = Instantiate(item.prefab, transform);
                obj.SetActive(false);
                objectList.Add(obj);
            }

            poolDictionary.Add(item.tag, objectList);
            prefabLookup.Add(item.tag, item.prefab);
        }
    }

    public GameObject GetPooledObject(string tag)
    {
        // Verificamos que el tag exista para evitar errores
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning($"El pool con el tag '{tag}' no existe.");
            return null;
        }

        List<GameObject> objectList = poolDictionary[tag];

        // Buscamos un objeto disponible
        for (int i = 0; i < objectList.Count; i++)
        {
            if (!objectList[i].activeInHierarchy)
            {
                objectList[i].SetActive(true);
                return objectList[i];
            }
        }

        // Si no hay disponibles, instanciamos uno nuevo usando el prefab original
        GameObject newObj = Instantiate(prefabLookup[tag], transform);
        newObj.SetActive(true);
        objectList.Add(newObj);

        return newObj;
    }
}
