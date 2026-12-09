using UnityEngine;

namespace Utilities
{
    public interface IPrefabInstantiator
    {
        GameObject Instantiate(
            GameObject prefab,
            Vector3 position,
            Quaternion rotation,
            Transform parent = null);
    }
}