#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RoomEditorSystem
{
    [ExecuteInEditMode]

    public class WallConnectionPoint : MonoBehaviour
    {
        [SerializeField] private bool _isLeft;
        public bool IsLeft
        {
            get => _isLeft;
            set => _isLeft = value;
        }
        [SerializeField] private List<WallConnectionPoint> _connectedPoints = new List<WallConnectionPoint>();
        [SerializeField] private WallSegment _wallSegment;
        [SerializeField] private GameObject _currentPillar;

        private RoomEditor _roomEditor => _wallSegment.RoomEditor;
        [Header("Collider Settings")]
        [SerializeField] private float _colliderRadius = 0.3f;
        private SphereCollider _collider;
        private const float _connectionRadius = 0.3f;
        private const float _angleThreshold = 5f;
        [Header("Pillar Settings")]
        private static Dictionary<Vector3, GameObject> _cornerPillars = new Dictionary<Vector3, GameObject>();
        private const float _cornerThreshold = 0.1f;

        public void Initialize(RoomEditor roomEditor)
        {
            _wallSegment = GetComponentInParent<WallSegment>();
        }

        public void CheckConnections()
        {
            Collider[] hitColliders = Physics.OverlapSphere(
                transform.position,
                _colliderRadius
            );

            List<WallConnectionPoint> newConnections = new List<WallConnectionPoint>();

            foreach (Collider col in hitColliders)
            {
                WallConnectionPoint otherPoint = col.GetComponent<WallConnectionPoint>();
                if (otherPoint != null && otherPoint != this &&
                    otherPoint._wallSegment != _wallSegment)
                {
                    // Проверяем угол между стенами
                    Vector3 thisWallDir = _wallSegment.transform.forward;
                    Vector3 otherWallDir = otherPoint._wallSegment.transform.forward;
                    float angle = Vector3.Angle(thisWallDir, otherWallDir);

                    // Угол должен быть 90±5 градусов
                    if (Mathf.Abs(angle - 90) < _angleThreshold)
                    {
                        newConnections.Add(otherPoint);
                    }
                }
            }

            // Обновляем соединения
            UpdateConnections(newConnections);
            UpdatePillar();
        }

        private void UpdateConnections(List<WallConnectionPoint> newConnections)
        {
            // Удаляем устаревшие соединения
            List<WallConnectionPoint> toRemove = new List<WallConnectionPoint>();
            foreach (WallConnectionPoint existing in _connectedPoints)
            {
                if (!newConnections.Contains(existing))
                {
                    toRemove.Add(existing);
                }
            }

            foreach (WallConnectionPoint remove in toRemove)
            {
                RemoveConnection(remove);
            }

            // Добавляем новые соединения
            foreach (WallConnectionPoint newConn in newConnections)
            {
                if (!_connectedPoints.Contains(newConn))
                {
                    AddConnection(newConn);
                }
            }
        }
        private void AddConnection(WallConnectionPoint other)
        {
            if (!_connectedPoints.Contains(other))
            {
                _connectedPoints.Add(other);
                other._connectedPoints.Add(this);
            }
        }

        private void RemoveConnection(WallConnectionPoint other)
        {
            if (_connectedPoints.Contains(other))
            {
                _connectedPoints.Remove(other);
                other._connectedPoints.Remove(this);
            }
        }

        public void ClearConnections()
        {
            foreach (WallConnectionPoint conn in new List<WallConnectionPoint>(_connectedPoints))
            {
                RemoveConnection(conn);
            }
        }

        private void UpdatePillar()
        {
            // Условия для удаления столбика
            if (_currentPillar != null && (_connectedPoints.Count != 1 || !IsValidCorner()))
            {
                RemovePillar();
            }

            // Условия для создания столбика
            if (_connectedPoints.Count == 1 && _currentPillar == null && IsValidCorner())
            {
                CreatePillar();
            }
        }

        private bool IsValidCorner()
        {
            if (_connectedPoints.Count != 1) return false;

            WallConnectionPoint otherPoint = _connectedPoints[0];
            return otherPoint._connectedPoints.Count == 1;
        }

        private void CreatePillar()
        {
            WallConnectionPoint otherPoint = _connectedPoints[0];
            Vector3 cornerPosition = CalculateCornerPosition(otherPoint);
            //Vector3Int gridPosition = WorldToGridPosition(cornerPosition);
            Vector3 gridPosition = cornerPosition;

            // Проверяем, не существует ли уже столбик для этого угла
            if (_cornerPillars.ContainsKey(gridPosition))
            {
                _currentPillar = _cornerPillars[gridPosition];
                otherPoint._currentPillar = _currentPillar;
                return;
            }

            // Выбираем случайный префаб
            GameObject pillarPrefab = GetRandomPillarPrefab(otherPoint);
            if (pillarPrefab == null) return;

            // Создаем и позиционируем столбик
            _currentPillar = PrefabUtility.InstantiatePrefab(pillarPrefab) as GameObject;
            _currentPillar.transform.position = cornerPosition;
            _currentPillar.transform.SetParent(_roomEditor.EditorRoot);

            // Настраиваем ориентацию
            Quaternion pillarRotation = CalculatePillarRotation(otherPoint);
            _currentPillar.transform.rotation = pillarRotation;

            // Регистрируем столбик
            _cornerPillars[gridPosition] = _currentPillar;
            otherPoint._currentPillar = _currentPillar;
        }

        private Vector3 CalculateCornerPosition(WallConnectionPoint otherPoint)
        {
            Vector3 thisPos = transform.position;
            Vector3 otherPos = otherPoint.transform.position;

            // Рассчитываем точку пересечения "наружных" граней
            Vector3 cornerPos = new Vector3(
                (thisPos.x + otherPos.x) / 2f,
                (thisPos.y + otherPos.y) / 2f,
                (thisPos.z + otherPos.z) / 2f
            );

            return cornerPos;
        }

        private GameObject GetRandomPillarPrefab(WallConnectionPoint otherPoint)
        {
            List<GameObject> availablePrefabs = new List<GameObject>();
            availablePrefabs.AddRange(_wallSegment.PillarPrefabs);
            availablePrefabs.AddRange(otherPoint._wallSegment.PillarPrefabs);

            if (availablePrefabs.Count == 0) return null;

            return availablePrefabs[Random.Range(0, availablePrefabs.Count)];
        }

        private Quaternion CalculatePillarRotation(WallConnectionPoint otherPoint)
        {
            Vector3 thisDir = _wallSegment.transform.forward;
            Vector3 otherDir = otherPoint._wallSegment.transform.forward;

            // Определяем тип соединения для текущей стены
            string thisType = GetConnectionType(thisDir, _isLeft);
            // Определяем тип соединения для другой стены
            string otherType = GetConnectionType(otherDir, otherPoint._isLeft);

            // Создаем нормализованный ключ, не зависящий от порядка
            string normalizedKey = CreateNormalizedKey(thisType, otherType);

            // Возвращаем поворот на основе ключа
            switch (normalizedKey)
            {
                case "A_C": // (East-Left/West-Right) && (North-Left/South-Right)
                    Debug.Log("ROTATION (0, -90, 0)");
                    return Quaternion.Euler(0, -90, 0);

                case "A_D": // (East-Left/West-Right) && (North-Right/South-Left)
                    Debug.Log("ROTATION (0, 0, 0)");
                    return Quaternion.Euler(0, 0, 0);

                case "B_C": // (East-Right/West-Left) && (North-Left/South-Right)
                    Debug.Log("ROTATION (0, 180, 0)");
                    return Quaternion.Euler(0, 180, 0);

                case "B_D": // (East-Right/West-Left) && (North-Right/South-Left)
                    Debug.Log("ROTATION (0, 90, 0)");
                    return Quaternion.Euler(0, 90, 0);

                default:
                    Debug.LogWarning($"Unknown connection type: {normalizedKey}");
                    return Quaternion.Euler(0, 0, 0);
            }
        }

        // Создаем нормализованный ключ, не зависящий от порядка
        private string CreateNormalizedKey(string type1, string type2)
        {
            // Определяем группу для каждого типа
            string group1 = GetConnectionGroup(type1);
            string group2 = GetConnectionGroup(type2);

            // Сортируем группы в алфавитном порядке
            string[] groups = { group1, group2 };
            Array.Sort(groups);
            return $"{groups[0]}_{groups[1]}";
        }

        // Определяем группу соединения
        private string GetConnectionGroup(string connectionType)
        {
            switch (connectionType)
            {
                case "East-Left":
                case "West-Right":
                    return "A"; // Первая группа

                case "East-Right":
                case "West-Left":
                    return "B"; // Вторая группа

                case "North-Left":
                case "South-Right":
                    return "C"; // Третья группа

                case "North-Right":
                case "South-Left":
                    return "D"; // Четвертая группа

                default:
                    return "Unknown";
            }
        }

        // Вспомогательная функция для определения типа соединения
        private string GetConnectionType(Vector3 direction, bool isLeftPoint)
        {
            if (direction == Vector3.right)
            {
                Debug.Log($"East | {(isLeftPoint ? "Left" : "Right")}");
                return isLeftPoint ? "East-Left" : "East-Right";
            }
            if (direction == Vector3.left)
            {
                Debug.Log($"West | {(isLeftPoint ? "Left" : "Right")}");
                return isLeftPoint ? "West-Left" : "West-Right";
            }
            if (direction == Vector3.forward)
            {
                Debug.Log($"North | {(isLeftPoint ? "Left" : "Right")}");
                return isLeftPoint ? "North-Left" : "North-Right";
            }
            if (direction == Vector3.back)
            {
                Debug.Log($"South | {(isLeftPoint ? "Left" : "Right")}");
                return isLeftPoint ? "South-Left" : "South-Right";
            }

            return "Unknown";
        }


        private void RemovePillar()
        {
            if (_currentPillar == null) return;

            // Удаляем из глобального реестра
            Vector3 gridPos = _currentPillar.transform.position;
            //Vector3Int gridPos = WorldToGridPosition(currentPillar.transform.position);
            if (_cornerPillars.ContainsKey(gridPos))
            {
                _cornerPillars.Remove(gridPos);
            }

            // Уничтожаем объект
            DestroyImmediate(_currentPillar);
            _currentPillar = null;
        }

        private void EnsureCollider()
        {
            if (_collider == null)
            {
                _collider = gameObject.GetComponent<SphereCollider>();
                if (_collider == null)
                {
                    _collider = gameObject.AddComponent<SphereCollider>();
                }
                _collider.isTrigger = true;
                _collider.radius = _colliderRadius;
                _collider.enabled = true;
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = _connectedPoints.Count == 1 ? Color.green :
                           _connectedPoints.Count > 1 ? Color.red : Color.yellow;
            Gizmos.DrawSphere(transform.position, 0.1f);
            Gizmos.DrawWireSphere(transform.position, _connectionRadius);
        }

        private void OnDestroy()
        {
            RemovePillar();
            foreach (var point in new List<WallConnectionPoint>(_connectedPoints))
            {
                RemoveConnection(point);
            }
        }

        private void OnValidate()
        {
            EnsureCollider();
            if (gameObject.name == "LeftConnection")
                _isLeft = true;
        }
    }
}
#endif
