#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;

namespace RoomEditorSystem
{
    [ExecuteInEditMode]
    public class WallSegment : MonoBehaviour
    {
        [SerializeField] private RoomEditor _roomEditor;
        public RoomEditor RoomEditor => _roomEditor;
        [Header("Connection Points")]
        [SerializeField] private WallConnectionPoint _leftConnection;
        [SerializeField] private WallConnectionPoint _rightConnection;

        [Header("Corner Pillars")]
        [SerializeField] private List<GameObject> _pillarPrefabs = new List<GameObject>();
        public IReadOnlyList<GameObject> PillarPrefabs => _pillarPrefabs;

        private void InitializeConnectionPoints()
        {
            _leftConnection.Initialize(_roomEditor);
            _rightConnection.Initialize(_roomEditor);
        }

        private void OnDestroy()
        {
            // При удалении стены очищаем точки соединения
            if (_leftConnection != null)
            {
                DestroyImmediate(_leftConnection.gameObject);
                _leftConnection.ClearConnections();
            }
            if (_rightConnection != null)
            {
                DestroyImmediate(_rightConnection.gameObject);
                _rightConnection.ClearConnections();
            }
        }

        private void OnValidate()
        {
            if (_roomEditor == null)
                _roomEditor = (RoomEditor)FindFirstObjectByType(typeof(RoomEditor));

            Transform leftTrans = transform.Find("LeftConnection");
            if (_leftConnection == null && leftTrans == null)
            {
                GameObject leftPoint = new GameObject("LeftConnection");
                leftPoint.transform.SetParent(transform);
                if (TryGetComponent(out Collider collider))
                {
                    // Получаем размеры коллайдера в мировых координатах
                    Vector3 worldSize = collider.bounds.size;
                    // Преобразуем мировые размеры в локальные относительно родителя
                    Vector3 localSize = transform.InverseTransformVector(worldSize);
                    leftPoint.transform.localPosition = -Vector3.right * localSize.x;
                }
                else leftPoint.transform.localPosition = Vector3.zero;
                _leftConnection = leftPoint.AddComponent<WallConnectionPoint>();
                _leftConnection.IsLeft = true;
            }
            else if (leftTrans != null)
            {
                _leftConnection = leftTrans.GetComponent<WallConnectionPoint>();
            }

            Transform rightTrans = transform.Find("RightConnection");
            if (_rightConnection == null && rightTrans == null)
            {
                GameObject rightPoint = new GameObject("RightConnection");
                rightPoint.transform.SetParent(transform);
                rightPoint.transform.localPosition = Vector3.zero;
                _rightConnection = rightPoint.AddComponent<WallConnectionPoint>();
                _rightConnection.IsLeft = false;
            }
            else if (rightTrans != null)
            {
                _rightConnection = rightTrans.GetComponent<WallConnectionPoint>();
            }

            InitializeConnectionPoints();

        }
    }
}
#endif