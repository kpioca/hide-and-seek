using Agents;
using Grpc.Core;
using UnityEngine;

[CreateAssetMenu(fileName = "EntityFabric", menuName = "HideAndSeek/New EntityFabric")]
public class EntityFabric : ScriptableObject
{
    [SerializeField] private SeekerView _seekerPrefab;
    [SerializeField] private HiderView _hiderPrefab;
    
    public SeekerView SpawnSeeker(Vector3 position, Quaternion rotation, Transform parent, 
        SpawnSystem spawnSystem)
    {
        SeekerView seeker = spawnSystem.SpawnObject(_seekerPrefab, position, rotation, parent);
        return seeker;
    }

    public HiderView SpawnHider(Vector3 position, Quaternion rotation, Transform parent,
        SpawnSystem spawnSystem)
    {
        HiderView hider = spawnSystem.SpawnObject(_hiderPrefab, position, rotation, parent);
        return hider;
    }
}
