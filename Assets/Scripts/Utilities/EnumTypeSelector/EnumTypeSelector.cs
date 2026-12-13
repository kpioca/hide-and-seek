using System;
using UnityEngine;

namespace Assets.Scripts.EnumTypeSelector
{
    /// <summary>
    /// Сериализуемый селектор типа-перечисления (enum). Хранит тип по его
    /// assembly-qualified имени, поэтому сериализуется как обычное поле и работает
    /// в том числе внутри массивов и списков.
    /// </summary>
    [Serializable]
    public sealed class EnumTypeSelector : IEquatable<EnumTypeSelector>
    {
        [SerializeField] private string _assemblyQualifiedName;

        public EnumTypeSelector()
        {
        }

        public EnumTypeSelector(Type enumType)
        {
            SetType(enumType);
        }

        /// <summary>Выбранный тип перечисления или null, если тип не выбран или не найден.</summary>
        public Type EnumType => ResolveType(_assemblyQualifiedName);

        /// <summary>Выбран ли корректный тип перечисления.</summary>
        public bool IsValid => EnumType != null && EnumType.IsEnum;

        /// <summary>Полное имя выбранного типа (или сырое имя, если тип не удалось загрузить).</summary>
        public string TypeName => EnumType?.FullName ?? _assemblyQualifiedName ?? string.Empty;

        /// <summary>Устанавливает тип перечисления. Передавайте null, чтобы сбросить выбор.</summary>
        public void SetType(Type enumType)
        {
            if (enumType != null && !enumType.IsEnum)
                throw new ArgumentException($"Тип '{enumType}' не является перечислением (enum).", nameof(enumType));

            _assemblyQualifiedName = enumType?.AssemblyQualifiedName;
        }

        /// <summary>
        /// Восстанавливает тип по assembly-qualified имени. Если имя сборки изменилось,
        /// ищет тип по полному имени среди всех загруженных сборок.
        /// </summary>
        public static Type ResolveType(string assemblyQualifiedName)
        {
            if (string.IsNullOrEmpty(assemblyQualifiedName))
                return null;

            Type type = Type.GetType(assemblyQualifiedName);
            if (type != null)
                return type;

            string fullName = assemblyQualifiedName;
            int commaIndex = fullName.IndexOf(',');
            if (commaIndex >= 0)
                fullName = fullName.Substring(0, commaIndex);

            foreach (System.Reflection.Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type candidate = assembly.GetType(fullName);
                if (candidate != null)
                    return candidate;
            }

            return null;
        }

        public bool Equals(EnumTypeSelector other)
        {
            if (other is null)
                return false;

            return string.Equals(_assemblyQualifiedName, other._assemblyQualifiedName, StringComparison.Ordinal);
        }

        public override bool Equals(object obj) => Equals(obj as EnumTypeSelector);

        public override int GetHashCode() => _assemblyQualifiedName?.GetHashCode() ?? 0;

        public override string ToString() => EnumType?.Name ?? "None";

        public static bool operator ==(EnumTypeSelector left, EnumTypeSelector right) =>
            ReferenceEquals(left, null) ? ReferenceEquals(right, null) : left.Equals(right);

        public static bool operator !=(EnumTypeSelector left, EnumTypeSelector right) => !(left == right);
    }
}
