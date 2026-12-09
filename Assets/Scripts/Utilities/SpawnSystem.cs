using UnityEngine;
using IPrefabInstantiator = Utilities.IPrefabInstantiator;
using Zenject;

public class SpawnSystem
{
    [Inject] private IPrefabInstantiator _prefabInstantiator;
    
    public T SpawnObject<T>(T prefab, Vector3 position, Transform parent = null) where T : Component
    {
        T obj = _prefabInstantiator.Instantiate(prefab.gameObject, position, 
                Quaternion.Euler(0,0,0), parent)
            .GetComponent<T>();
        obj.gameObject.SetActive(true);
        return obj;
    }

    public T SpawnObject<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
    {
        T obj = _prefabInstantiator.Instantiate(prefab.gameObject, position, rotation, parent)
            .GetComponent<T>();
        obj.gameObject.SetActive(true);
        return obj;
    }
    public GameObject SpawnObject(GameObject prefab, Vector3 position, Transform parent = null)
    {
        GameObject obj = _prefabInstantiator.Instantiate(prefab.gameObject, position,
            Quaternion.Euler(0, 0, 0), parent);
        obj.SetActive(true);
        return obj;
    }

    public GameObject SpawnObject(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
    {
        GameObject obj = _prefabInstantiator.Instantiate(prefab.gameObject, position, rotation, parent);
        obj.SetActive(true);
        return obj;
    }

    public GameObject SpawnObject(GameObject prefab, Vector3 position, Vector3 rotation, Transform parent = null)
    {
        GameObject obj = _prefabInstantiator.Instantiate(prefab.gameObject, position, 
            Quaternion.Euler(rotation), parent);
        obj.SetActive(true);
        return obj;
    }

    public void DespawnObject(GameObject obj)
    {
        Object.Destroy(obj);
    }
}
