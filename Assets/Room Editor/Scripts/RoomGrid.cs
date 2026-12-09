using UnityEngine;

namespace RoomEditorSystem
{
    [ExecuteInEditMode]
    public class RoomGrid : MonoBehaviour
    {
        [Range(0, 10f)]
        [SerializeField] private float _gridSize = 0.5f;
        public float GridSize => _gridSize;

        public Vector3 GetNearestPoint2D(Vector3 position)
        {
            position -= transform.position;

            int x = Mathf.RoundToInt(position.x / _gridSize);
            int y = 0; // 2D сетка в плоскости XZ
            int z = Mathf.RoundToInt(position.z / _gridSize);

            return new Vector3(x * _gridSize, y * _gridSize, z * _gridSize) + transform.position;
        }

        public Vector3 GetNearestPoint3D(Vector3 position)
        {
            position -= transform.position;

            int x = Mathf.RoundToInt(position.x / _gridSize);
            int y = Mathf.RoundToInt(position.y / _gridSize);
            int z = Mathf.RoundToInt(position.z / _gridSize);

            return new Vector3(x * _gridSize, position.y, z * _gridSize) + transform.position;
        }

        /*
        void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            int size = 100;
            for (int x = -size; x <= size; x++)
            {
                for (int z = -size; z <= size; z++)
                {
                    Vector3 point = GetNearestPoint(transform.position +
                        new Vector3(x * _gridSize, 0, z * _gridSize));
                    Gizmos.DrawWireCube(point, new Vector3(_gridSize, 0.1f, _gridSize));
                }
            }
        }
        */
    }
}