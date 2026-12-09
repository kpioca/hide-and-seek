using UnityEngine;

namespace RoomEditorSystem
{

    /// <summary>
    /// Компонент для точек стыковки дверных проемов
    /// </summary>
    [ExecuteInEditMode]
    public class DoorwaySnapPoint : MonoBehaviour
    {
        [Header("Snap Settings")]
        [SerializeField] private Vector3 _positionOffset = new(-0.75f, 0, 0);
        [SerializeField] private Vector3 _rotationOffset = Vector3.zero;
        [SerializeField] protected GameObject attachedDoor; // Прикрепленная дверь

        /// <summary>
        /// Флаг занятости проема
        /// </summary>
        public bool IsOccupied => attachedDoor != null;

        /// <summary>
        /// Получение позиции стыковки
        /// </summary>
        public Vector3 GetSnapPosition()
        {
            return transform.position + transform.TransformDirection(_positionOffset);
        }

        /// <summary>
        /// Получение поворота стыковки
        /// </summary>
        public Quaternion GetSnapRotation()
        {
            return transform.rotation * Quaternion.Euler(_rotationOffset);
        }

        /// <summary>
        /// Конфигурация двери по проему
        /// </summary>
        public void ConfigureDoor(GameObject door)
        {
            // Сохраняем ссылку на дверь
            attachedDoor = door;

            // Настраиваем дверь в соответствии с проемом
            //
        }

        private void OnDrawGizmos()
        {
            // Визуализация точки стыковки
            Gizmos.color = IsOccupied ? Color.red : Color.green;
            Gizmos.DrawSphere(GetSnapPosition(), 0.1f);
            Gizmos.DrawLine(GetSnapPosition(), GetSnapPosition() + transform.forward * 0.3f);
        }
    }
}