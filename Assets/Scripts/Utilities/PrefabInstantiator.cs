using UnityEngine;
using Zenject;

namespace Utilities
{
    public sealed class PrefabInstantiator: IPrefabInstantiator
    {
        [Inject] private readonly DiContainer _container;
        
        public GameObject Instantiate(GameObject prefab, Vector3 position, 
            Quaternion rotation, Transform parent = null)
        {
            return _container.InstantiatePrefab(
                prefab, position, rotation, parent);
        }
    }
}