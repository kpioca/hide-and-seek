#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RoomEditorSystem
{

    /// <summary>
    /// Основной класс редактора комнат, предоставляющий инструменты для размещения объектов в сцене
    /// </summary>
    [ExecuteInEditMode]
    public class RoomEditor : MonoBehaviour
    {
        #region Enums
        /// <summary>
        /// Режимы редактирования доступные в редакторе
        /// </summary>
        public enum EditMode
        {
            None,
            /// <summary>
            /// Режим размещения полов
            /// </summary>
            Floor,
            /// <summary>
            /// Режим размещения стен
            /// </summary>
            Wall,
            /// <summary>
            /// Режим размещения дверных проемов
            /// </summary>
            Doorway,
            /// <summary>
            /// Режим размещения дверей
            /// </summary>
            Door,
            /// <summary>
            /// Режим размещения окон
            /// </summary>
            Window,
            /// <summary>
            /// Режим размещения декораций
            /// </summary>
            Decoration,
            /// <summary>
            /// Режим размещения места для разных предметов
            /// </summary>
            ObjectPlace,
            /// <summary>
            /// Режим размещения мест спавна врагов
            /// </summary>
            Spawner
        }
        #endregion

        #region Serialized Fields
        [Header("Editor Settings")]
        [SerializeField] private bool _isActive = true;                           // Флаг активности редактора
        [SerializeField] private RoomGrid _grid;                 // Ссылка на компонент сетки
        [SerializeField] private LayerMask _placementLayer = -1; // Слои для размещения объектов
        [Range(0, 100f)]
        [SerializeField] private float _previewHeightOffset = 0.01f; // Смещение превью над поверхностью

        [Header("Collision Settings")]
        [Range(0, 100f)]
        [SerializeField] private float _collisionThreshold = 0.1f;   // Порог значительного пересечения
        [SerializeField] private LayerMask _collisionCheckLayer = -1; // Слои для проверки коллизий

        [Header("Snapping Settings")]
        [Range(0, 100f)]
        [SerializeField] private float _doorSnapRadius = 1.5f; // Радиус поиска дверных проемов

        [Header("Prefab Lists")]
        [SerializeField] private List<GameObject> _floorPrefabs = new List<GameObject>();
        [SerializeField] private List<GameObject> _wallPrefabs = new List<GameObject>();
        [SerializeField] private List<GameObject> _doorwayPrefabs = new List<GameObject>();
        [SerializeField] private List<GameObject> _doorPrefabs = new List<GameObject>();
        [SerializeField] private List<GameObject> _windowPrefabs = new List<GameObject>();
        [SerializeField] private List<GameObject> _decorationPrefabs = new List<GameObject>();
        [SerializeField] private List<GameObject> _objectPlacePrefabs = new List<GameObject>();
        [SerializeField] private List<GameObject> _spawnerPrefabs = new List<GameObject>();
        #endregion

        #region Private Fields
        private EditMode _currentMode = EditMode.None;           // Текущий режим редактирования
        private Transform _editorRoot;                           // Корневой объект для созданных элементов
        private Dictionary<EditMode, List<GameObject>> _prefabLists; // Словарь префабов по режимам
        private Dictionary<EditMode, int> _currentPrefabIndices; // Текущие индексы префабов
        private GameObject _currentPreview;                      // Текущий объект превью
        private List<Material> _previewMaterials = new List<Material>(); // Материалы превью
        private List<Color> _originalColors = new List<Color>();
        private EditMode _previousMode = EditMode.None;
        private Vector3 _lastPreviewPosition;                    // Последняя позиция превью
        private Quaternion _lastPreviewRotation;                 // Последний поворот превью
        private const float _positionThreshold = 0.001f;         // Порог изменения позиции
        private const float _rotationThreshold = 0.1f;           // Порог изменения поворота
        private float _rotationAngle = 0f;                       // Текущий угол поворота
        private bool _rotationRequested = false;                 // Флаг запроса поворота
        private bool _invertRequested = false;                   // Флаг запроса инвертирования
        private bool _positionUpdatedThisFrame = false;          // Флаг обновления позиции в кадре
        private Vector3 _pendingPreviewPosition;                 // Ожидающая позиция превью
        private Quaternion _pendingPreviewRotation;              // Ожидающий поворот превью
        private bool _hasSignificantCollision = false;           // Флаг значительной коллизии
        private DoorwaySnapPoint _nearestDoorway;                // Ближайший дверной проем
        private bool _invertObject = false;                      // Флаг инвертирования объекта

        #endregion

        #region Properties
        /// <summary>
        /// Текущий режим редактирования
        /// </summary>
        public EditMode CurrentMode
        {
            get => _currentMode;
            set => _currentMode = value;
        }

        /// <summary>
        /// Корневой объект для созданных элементов
        /// </summary>
        public Transform EditorRoot => _editorRoot;
        #endregion

        #region Unity Lifecycle
        /// <summary>
        /// Инициализация при включении компонента
        /// </summary>
        private void OnEnable()
        {
            InitializeEditorRoot();
            InitializeDictionaries();
            SceneView.duringSceneGui += OnSceneGUI;
            //Selection.selectionChanged += OnSelectionChanged;
            EditorApplication.update += OnEditorUpdate;
            Debug.Log("RoomEditor enabled");
        }

        /// <summary>
        /// Очистка при отключении компонента
        /// </summary>
        private void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGUI;
            //Selection.selectionChanged -= OnSelectionChanged;
            EditorApplication.update -= OnEditorUpdate;
            DestroyPreview();
            Debug.Log("RoomEditor disabled");
        }
        #endregion

        #region Initialization Methods
        /// <summary>
        /// Инициализация корневого объекта редактора
        /// </summary>
        private void InitializeEditorRoot()
        {
            // Поиск существующего корневого объекта
            GameObject roomEditor = GameObject.Find("RoomEditorArea");
            if (roomEditor != null)
                _editorRoot = roomEditor.transform;

            // Создание нового, если не найден
            if (_editorRoot == null)
            {
                GameObject rootGO = new GameObject("RoomEditorArea");
                _editorRoot = rootGO.transform;
                _editorRoot.SetParent(null);
                _editorRoot.localPosition = Vector3.zero;
                _editorRoot.localRotation = Quaternion.identity;
                Debug.Log("Created RoomEditorArea");
            }
        }

        /// <summary>
        /// Инициализация словарей префабов
        /// </summary>
        private void InitializeDictionaries()
        {
            _prefabLists = new Dictionary<EditMode, List<GameObject>> {
            { EditMode.Floor, _floorPrefabs },
            { EditMode.Wall, _wallPrefabs },
            { EditMode.Doorway, _doorwayPrefabs },
            { EditMode.Door, _doorPrefabs },
            { EditMode.Window, _windowPrefabs },
            { EditMode.Decoration, _decorationPrefabs },
            { EditMode.ObjectPlace, _objectPlacePrefabs },
            { EditMode.Spawner, _spawnerPrefabs }
        };

            _currentPrefabIndices = new Dictionary<EditMode, int>();
            foreach (EditMode mode in System.Enum.GetValues(typeof(EditMode)))
            {
                if (_prefabLists.ContainsKey(mode))
                {
                    _currentPrefabIndices[mode] = 0;
                }
            }
        }
        #endregion

        #region Event Handlers
        /// <summary>
        /// Обработчик изменения выделения объектов
        /// </summary>
        //private void OnSelectionChanged()
        //{
        //    _isActive = Selection.activeGameObject == gameObject;
        //    if (!_isActive) DestroyPreview();
        //}

        /// <summary>
        /// Обновление в редакторе (вызывается каждый кадр)
        /// </summary>
        private void OnEditorUpdate()
        {
            if (!_isActive)
            {
                DestroyPreview();
                return;
            }

            // Проверка изменения режима
            if (_previousMode != _currentMode)
            {
                DestroyPreview();
                if (_currentMode != EditMode.None)
                {
                    CreatePreview();
                }
                _previousMode = _currentMode;
            }
        }

        /// <summary>
        /// Обработчик событий сцены
        /// </summary>
        private void OnSceneGUI(SceneView sceneView)
        {
            if (!_isActive) return;

            Event e = Event.current;
            HandleKeyboardInput(e);
            HandleMouseWheel(e);

            if (_currentMode != EditMode.None)
            {
                _pendingPreviewPosition = _lastPreviewPosition;
                _pendingPreviewRotation = _lastPreviewRotation;
                _positionUpdatedThisFrame = false;

                UpdatePreview(e, sceneView);
                HandleMouseInput(e);

                // Проверка коллизий при изменении позиции
                if (_positionUpdatedThisFrame)
                {
                    _currentPreview.transform.position = _pendingPreviewPosition;
                    _currentPreview.transform.rotation = _pendingPreviewRotation;

                    CheckSignificantCollision();

                    _lastPreviewPosition = _pendingPreviewPosition;
                    _lastPreviewRotation = _pendingPreviewRotation;

                }

                // Автоматическая стыковка дверей к проемам
                if (_currentMode == EditMode.Door)
                {
                    SnapDoorToDoorway(_currentPreview);
                }
            }

            if (e.type != EventType.Repaint && e.type != EventType.Layout)
            {
                HandleUtility.Repaint();
            }
        }
        #endregion

        #region Preview Methods
        /// <summary>
        /// Создание превью объекта
        /// </summary>
        private void CreatePreview()
        {
            if (_currentMode == EditMode.None)
            {
                DestroyPreview();
                return;
            }

            GameObject prefab = GetCurrentPrefab();
            if (prefab == null) return;

            // Создание нового превью
            _currentPreview = Instantiate(prefab);
            _currentPreview.hideFlags = HideFlags.HideAndDontSave;
            _currentPreview.name = "EditorPreview";

            // Настройка материалов превью
            SetupPreviewMaterials();

            // Отключение коллайдеров
            DisablePreviewColliders();

            // Установка начальной позиции
            _currentPreview.transform.position = Vector3.one * 1000f;
            _lastPreviewPosition = _currentPreview.transform.position;
            _lastPreviewRotation = _currentPreview.transform.rotation;

            // Установка специального слоя для превью
            _currentPreview.layer = 2; // IgnoreRaycast
            SetLayerRecursively(_currentPreview.transform, 2);

            Debug.Log($"Preview created for {_currentMode}");
        }

        private void SetLayerRecursively(Transform parent, int layer)
        {
            parent.gameObject.layer = layer;
            foreach (Transform child in parent)
            {
                SetLayerRecursively(child, layer);
            }
        }

        /// <summary>
        /// Уничтожение превью объекта
        /// </summary>
        private void DestroyPreview()
        {
            if (_currentPreview != null)
            {
                ClearPreviewMaterials();
                DestroyImmediate(_currentPreview);
                Debug.Log("Preview destroyed");
                _currentPreview = null;
            }
        }

        /// <summary>
        /// Обновление превью объекта
        /// </summary>
        private void UpdatePreview(Event e, SceneView sceneView)
        {
            // Создаем превью при необходимости
            if (_currentPreview == null)
            {
                CreatePreview();
                if (_currentPreview == null) return;
            }

            // Получаем позицию мыши
            Vector2 mousePosition = e.mousePosition;
            if (mousePosition.x < 0 || mousePosition.y < 0 ||
                mousePosition.x > sceneView.position.width || mousePosition.y > sceneView.position.height)
            {
                return;
            }

            // Обработка запроса поворота
            if (_rotationRequested)
            {
                _rotationAngle = (_rotationAngle + 90f) % 360f;
                _rotationRequested = false;
                Debug.Log($"Object rotation: {_rotationAngle}°");
            }

            // Обработка запроса инвертирования
            if (_invertRequested)
            {
                _invertObject = !_invertObject;
                _invertRequested = false;
                Debug.Log($"Invert mode: {_invertObject}");
            }

            // Создаем луч от мыши
            Ray ray = HandleUtility.GUIPointToWorldRay(mousePosition);
            Vector3 previewPosition = GetPreviewPosition(ray, sceneView);


            if (_currentMode != EditMode.Decoration)
            {
                previewPosition = _grid.GetNearestPoint2D(previewPosition);
            }
            else previewPosition = _grid.GetNearestPoint3D(previewPosition);

            // Поворот для объектов
            Quaternion previewRotation = Quaternion.Euler(0, _rotationAngle, 0);

            // Добавляем инвертирование в превью
            if (_invertObject)
            {
                previewRotation *= Quaternion.Euler(0, 180f, 0);
            }


            // Обновляем позицию/поворот только при изменениях
            if (Vector3.Distance(previewPosition, _lastPreviewPosition) > _positionThreshold ||
                Quaternion.Angle(previewRotation, _lastPreviewRotation) > _rotationThreshold)
            {
                _pendingPreviewPosition = previewPosition;
                _pendingPreviewRotation = previewRotation;

                _positionUpdatedThisFrame = true;
            }
        }

        /// <summary>
        /// Получение позиции для превью на основе луча
        /// </summary>
        private Vector3 GetPreviewPosition(Ray ray, SceneView sceneView)
        {
            LayerMask layerMask;
            bool isDecorationMode = _currentMode == EditMode.Decoration;

            if (isDecorationMode)
            {
                // Для декораций используем все слои, кроме игнорируемых
                int ignoreRaycastLayer = LayerMask.NameToLayer("Ignore Raycast");
                int editorOnlyLayer = LayerMask.NameToLayer("EditorOnly");
                int mask = 0;
                if (ignoreRaycastLayer != -1) mask |= 1 << ignoreRaycastLayer;
                if (editorOnlyLayer != -1) mask |= 1 << editorOnlyLayer;
                layerMask = ~mask;
            }
            else
            {
                layerMask = _placementLayer;
            }

            // Поиск поверхности для размещения
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
            {
                return hit.point + Vector3.up * _previewHeightOffset;
            }

            // Использование плоскости на уровне сетки
            Plane groundPlane = new Plane(Vector3.up, _grid.transform.position);
            if (groundPlane.Raycast(ray, out float distance))
            {
                Vector3 position = ray.GetPoint(distance);

                return position;
            }

            // Позиция перед камерой
            Vector3 cameraPosition = sceneView.camera.transform.position + sceneView.camera.transform.forward * 5f;

            return cameraPosition;
        }

        #endregion

        #region Material Methods
        /// <summary>
        /// Настройка материалов превью
        /// </summary>
        private void SetupPreviewMaterials()
        {
            ClearPreviewMaterials();
            _originalColors.Clear();

            foreach (Renderer renderer in _currentPreview.GetComponentsInChildren<Renderer>())
            {
                Material[] newMaterials = new Material[renderer.sharedMaterials.Length];

                for (int i = 0; i < renderer.sharedMaterials.Length; i++)
                {
                    Material originalMat = renderer.sharedMaterials[i];
                    Material previewMat = new Material(originalMat);
                    _previewMaterials.Add(previewMat);

                    // Сохранение оригинального цвета
                    _originalColors.Add(GetMaterialColor(originalMat));

                    // Настройка прозрачности
                    SetupMaterialTransparency(previewMat);

                    newMaterials[i] = previewMat;
                }

                renderer.sharedMaterials = newMaterials;
            }
        }

        /// <summary>
        /// Очистка материалов превью
        /// </summary>
        private void ClearPreviewMaterials()
        {
            // Уничтожение созданных материалов
            foreach (Material mat in _previewMaterials)
            {
                if (mat != null)
                {
                    DestroyImmediate(mat);
                }
            }
            _previewMaterials.Clear();
        }

        /// <summary>
        /// Получение цвета материала
        /// </summary>
        private Color GetMaterialColor(Material mat)
        {
            if (mat.HasProperty("_Color"))
            {
                return mat.color;
            }
            else if (mat.HasProperty("_BaseColor"))
            {
                return mat.GetColor("_BaseColor");
            }
            return Color.white;
        }

        /// <summary>
        /// Установка цвета материала
        /// </summary>
        private void SetMaterialColor(Material mat, Color color)
        {
            if (mat.HasProperty("_Color"))
            {
                mat.color = color;
            }
            else if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", color);
            }
        }

        /// <summary>
        /// Настройка прозрачности материала
        /// </summary>
        private void SetupMaterialTransparency(Material mat)
        {
            // Настройка прозрачности для разных шейдеров
            if (mat.HasProperty("_Color"))
            {
                Color color = mat.color;
                color.a = 0.8f;
                mat.color = color;
            }
            else if (mat.HasProperty("_BaseColor")) // Для URP/Lit
            {
                Color color = mat.GetColor("_BaseColor");
                color.a = 0.5f;
                mat.SetColor("_BaseColor", color);
            }

            // Установка режима прозрачного рендеринга
            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 2); // Fade mode
            }
            else if (mat.HasProperty("_Surface")) // Для URP
            {
                mat.SetFloat("_Surface", 1); // Transparent
            }

            // Настройка блендинга
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);

            // Включение ключевых слов для прозрачности
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");

            // Обновление рендер-очереди
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        /// <summary>
        /// Обновление цвета превью на основе состояния коллизий
        /// </summary>
        private void UpdatePreviewColor()
        {
            if (_previewMaterials.Count != _originalColors.Count) return;

            for (int i = 0; i < _previewMaterials.Count; i++)
            {
                if (_hasSignificantCollision)
                {
                    // Красный цвет при коллизии
                    SetMaterialColor(_previewMaterials[i], new Color(1f, 0.2f, 0.2f, 0.7f));
                }
                else
                {
                    // Оригинальный цвет без коллизий
                    SetMaterialColor(_previewMaterials[i],
                        new Color(
                            _originalColors[i].r,
                            _originalColors[i].g,
                            _originalColors[i].b,
                            0.5f
                        )
                    );
                }
            }
        }
        #endregion

        #region Collision Methods
        /// <summary>
        /// Проверка значительных коллизий
        /// </summary>
        private void CheckSignificantCollision()
        {
            if (_currentPreview == null) return;

            bool collisionDetected = false;
            bool hasColliders = false;

            // Создание временных коллайдеров для проверки
            Collider[] tempColliders = CreateTemporaryColliders();

            foreach (Collider col in tempColliders)
            {
                hasColliders = true;

                Bounds bounds = col.bounds;
                Vector3 reducedSize = bounds.size * (1f - _collisionThreshold);
                Bounds reducedBounds = new Bounds(bounds.center, reducedSize);

                Collider[] overlappingColliders = Physics.OverlapBox(
                    reducedBounds.center,
                    reducedBounds.extents,
                    col.transform.rotation,
                    _collisionCheckLayer,
                    QueryTriggerInteraction.Ignore
                );

                foreach (Collider otherCol in overlappingColliders)
                {
                    if (otherCol.transform.IsChildOf(_currentPreview.transform)) continue;

                    collisionDetected = true;
                    break;
                }

                if (collisionDetected) break;
            }

            // Уничтожение временных коллайдеров
            DestroyTemporaryColliders(tempColliders);

            // Обработка отсутствия коллайдеров
            if (!hasColliders)
            {
                collisionDetected = false;
                Debug.LogWarning("No colliders found on preview object. Collision detection disabled.");
            }

            if (_hasSignificantCollision != collisionDetected)
            {
                _hasSignificantCollision = collisionDetected;
                UpdatePreviewColor();
                Debug.Log($"Collision state: {_hasSignificantCollision}");
            }
        }

        /// <summary>
        /// Создание временных коллайдеров для проверки
        /// </summary>
        private Collider[] CreateTemporaryColliders()
        {
            List<Collider> colliders = new List<Collider>();
            GameObject prefab = GetCurrentPrefab();

            if (prefab != null)
            {
                // Создание временного объекта для получения коллайдеров
                GameObject tempObj = Instantiate(prefab, _lastPreviewPosition, _lastPreviewRotation);
                tempObj.hideFlags = HideFlags.HideAndDontSave;

                // Получение всех коллайдеров
                foreach (Collider col in tempObj.GetComponentsInChildren<Collider>())
                {
                    if (col.isTrigger) continue;

                    // Копирование коллайдера на превью
                    Collider newCol = CopyCollider(col, _currentPreview);
                    if (newCol != null) colliders.Add(newCol);
                }

                DestroyImmediate(tempObj);
            }

            return colliders.ToArray();
        }

        /// <summary>
        /// Копирование коллайдера
        /// </summary>
        private Collider CopyCollider(Collider source, GameObject target)
        {
            if (source is BoxCollider box)
            {
                BoxCollider newBox = target.AddComponent<BoxCollider>();
                newBox.center = box.center;
                newBox.size = box.size;
                return newBox;
            }
            else if (source is SphereCollider sphere)
            {
                SphereCollider newSphere = target.AddComponent<SphereCollider>();
                newSphere.center = sphere.center;
                newSphere.radius = sphere.radius;
                return newSphere;
            }
            else if (source is CapsuleCollider capsule)
            {
                CapsuleCollider newCapsule = target.AddComponent<CapsuleCollider>();
                newCapsule.center = capsule.center;
                newCapsule.radius = capsule.radius;
                newCapsule.height = capsule.height;
                newCapsule.direction = capsule.direction;
                return newCapsule;
            }
            else if (source is MeshCollider mesh)
            {
                MeshCollider newMesh = target.AddComponent<MeshCollider>();
                newMesh.sharedMesh = mesh.sharedMesh;
                newMesh.convex = mesh.convex;
                return newMesh;
            }

            return null;
        }

        /// <summary>
        /// Уничтожение временных коллайдеров
        /// </summary>
        private void DestroyTemporaryColliders(Collider[] colliders)
        {
            foreach (Collider col in colliders)
            {
                if (col != null) DestroyImmediate(col);
            }
        }

        /// <summary>
        /// Отключение коллайдеров превью
        /// </summary>
        private void DisablePreviewColliders()
        {
            foreach (Collider col in _currentPreview.GetComponentsInChildren<Collider>())
            {
                col.enabled = false;
            }
        }
        #endregion

        #region Input Handling
        /// <summary>
        /// Обработка ввода с клавиатуры
        /// </summary>
        private void HandleKeyboardInput(Event e)
        {
            if (e.type == EventType.KeyDown)
            {
                // Проверка фокуса в окне сцены
                if (EditorWindow.focusedWindow != SceneView.lastActiveSceneView) return;

                bool keyHandled = false;

                switch (e.keyCode)
                {
                    case KeyCode.Alpha1: SetMode(EditMode.Floor); break;
                    case KeyCode.Alpha2: SetMode(EditMode.Wall); break;
                    case KeyCode.Alpha3: SetMode(EditMode.Doorway); break;
                    case KeyCode.Alpha4: SetMode(EditMode.Door); break;
                    case KeyCode.Alpha5: SetMode(EditMode.Window); break;
                    case KeyCode.Alpha6: SetMode(EditMode.Decoration); break;
                    case KeyCode.Alpha7: SetMode(EditMode.ObjectPlace); break;
                    case KeyCode.Alpha8: SetMode(EditMode.Spawner); break;
                    case KeyCode.Escape: SetMode(EditMode.None); break;
                    case KeyCode.R:
                        if (_currentMode != EditMode.None)
                        {
                            _rotationRequested = true;
                            keyHandled = true;
                        }
                        break;
                    case KeyCode.F: // Клавиша инвертирования (поворот на 180 градусов)
                        _invertRequested = true;
                        keyHandled = true;
                        break;
                }

                if (keyHandled)
                {
                    e.Use();
                }
            }
        }

        /// <summary>
        /// Обработка колесика мыши
        /// </summary>
        private void HandleMouseWheel(Event e)
        {
            if (e.type == EventType.ScrollWheel &&
                _currentMode != EditMode.None)
            {
                float delta = e.delta.y;
                CyclePrefab(delta > 0 ? 1 : -1);
                e.Use();
            }
        }

        /// <summary>
        /// Обработка ввода мыши
        /// </summary>
        private void HandleMouseInput(Event e)
        {
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                if (_currentPreview != null)
                {
                    PlaceElement();
                }
                e.Use();
            }
        }
        #endregion


        #region Placement Methods
        /// <summary>
        /// Размещение элемента в сцене
        /// </summary>
        private void PlaceElement()
        {
            if (_hasSignificantCollision)
            {
                Debug.LogWarning("Cannot place object: significant collision detected!");
                return;
            }
            GameObject prefab = GetCurrentPrefab();
            if (prefab == null) return;

            GameObject newElement = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            newElement.transform.position = _currentPreview.transform.position;
            newElement.transform.rotation = _currentPreview.transform.rotation;

            if (_currentMode == EditMode.Door && _nearestDoorway != null)
            {
                // Настройка двери по проему
                _nearestDoorway.ConfigureDoor(newElement);
                Debug.Log($"Door snapped to doorway: {_nearestDoorway.name}");
            }

            // Присоединение к корневому объекту
            newElement.transform.SetParent(_editorRoot);

            // Регистрация в системе Undo
            Undo.RegisterCreatedObjectUndo(newElement, $"Create {_currentMode}");
            Debug.Log($"Placed: {_currentMode} at {newElement.transform.position}");

            // Обновление превью
            DestroyPreview();
            CreatePreview();

            // Обновляем соединения для всех стен
            UpdateAllWallConnections();
        }

        private void UpdateAllWallConnections()
        {
            WallConnectionPoint[] allPoints = _editorRoot.GetComponentsInChildren<WallConnectionPoint>();
            foreach (var point in allPoints)
            {
                if (point != null)
                {
                    point.CheckConnections();
                }
            }
        }

        /// <summary>
        /// Смена текущего режима
        /// </summary>
        private void SetMode(EditMode newMode)
        {
            if (_currentMode == newMode) return;

            _currentMode = newMode;
            _rotationRequested = false;

            // Сброс угла поворота
            if (newMode == EditMode.None)
            {
                _rotationAngle = 0f;
            }

            Debug.Log($"Switched to mode: {_currentMode}");
        }

        /// <summary>
        /// Циклическое переключение префабов
        /// </summary>
        private void CyclePrefab(int direction)
        {
            if (!_prefabLists.ContainsKey(_currentMode)) return;

            List<GameObject> prefabs = _prefabLists[_currentMode];
            if (prefabs == null || prefabs.Count == 0) return;

            int currentIndex = _currentPrefabIndices[_currentMode];
            int newIndex = (currentIndex + direction + prefabs.Count) % prefabs.Count;
            _currentPrefabIndices[_currentMode] = newIndex;

            Debug.Log($"Switched to prefab {newIndex} in mode {_currentMode}");

            // Обновление превью
            DestroyPreview();
            CreatePreview();
        }

        /// <summary>
        /// Получение текущего префаба
        /// </summary>
        private GameObject GetCurrentPrefab()
        {
            if (_currentMode == EditMode.None)
                return null;

            if (!_prefabLists.ContainsKey(_currentMode)) return null;

            List<GameObject> prefabs = _prefabLists[_currentMode];
            int index = _currentPrefabIndices[_currentMode];

            if (prefabs == null || prefabs.Count == 0) return null;
            if (index < 0 || index >= prefabs.Count) index = 0;

            return prefabs[index];
        }
        #endregion

        #region Door Snapping
        /// <summary>
        /// Пристыковка двери к ближайшему проему
        /// </summary>
        private void SnapDoorToDoorway(GameObject door)
        {
            // Поиск ближайшего дверного проема
            _nearestDoorway = FindNearestDoorway(door.transform.position);

            if (_nearestDoorway != null)
            {
                // Позиционирование двери по проему
                door.transform.position = _nearestDoorway.GetSnapPosition();
                door.transform.rotation = _nearestDoorway.GetSnapRotation();
            }
        }

        /// <summary>
        /// Поиск ближайшего дверного проема
        /// </summary>
        private DoorwaySnapPoint FindNearestDoorway(Vector3 position)
        {
            DoorwaySnapPoint nearest = null;
            float minDistance = Mathf.Infinity;

            // Поиск всех точек стыковки в сцене
            DoorwaySnapPoint[] allSnapPoints = FindObjectsByType<DoorwaySnapPoint>(FindObjectsSortMode.None);

            foreach (DoorwaySnapPoint snapPoint in allSnapPoints)
            {
                // Пропуск занятых проемов
                if (snapPoint.IsOccupied) continue;

                float distance = Vector3.Distance(position, snapPoint.transform.position);
                if (distance < _doorSnapRadius && distance < minDistance)
                {
                    minDistance = distance;
                    nearest = snapPoint;
                }
            }

            return nearest;
        }
        #endregion
    }
}

#endif