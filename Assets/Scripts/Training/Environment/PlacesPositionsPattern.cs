using UnityEngine;

public class PlacesPositionsPattern : MonoBehaviour
{
    [SerializeField] private Transform[] _places;
    public Transform[] Places => _places;
}
