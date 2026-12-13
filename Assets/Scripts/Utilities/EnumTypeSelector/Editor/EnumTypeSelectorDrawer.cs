using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Assets.Scripts.EnumTypeSelector
{
    /// <summary>
    /// Отрисовка <see cref="EnumTypeSelector"/> в Inspector: выпадающий список всех типов enum,
    /// сгруппированный по пространствам имён. Применяется к каждому элементу массива/списка,
    /// поэтому выбор типа работает и внутри коллекций.
    /// </summary>
    [CustomPropertyDrawer(typeof(EnumTypeSelector))]
    public sealed class EnumTypeSelectorDrawer : PropertyDrawer
    {
        private const string TypeFieldName = "_assemblyQualifiedName";

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty typeProperty = property.FindPropertyRelative(TypeFieldName);
            if (typeProperty == null)
            {
                EditorGUI.LabelField(position, label, new GUIContent($"Поле '{TypeFieldName}' не найдено"));
                return;
            }

            using (new EditorGUI.PropertyScope(position, label, property))
            {
                Rect contentRect = EditorGUI.PrefixLabel(position, label);

                string assemblyQualifiedName = typeProperty.stringValue;
                Type currentType = EnumTypeSelector.ResolveType(assemblyQualifiedName);

                GUIContent buttonContent = new GUIContent(
                    currentType != null ? currentType.FullName : "None",
                    currentType != null ? currentType.AssemblyQualifiedName : "Тип enum не выбран");

                if (EditorGUI.DropdownButton(contentRect, buttonContent, FocusType.Keyboard))
                {
                    ShowTypeMenu(contentRect, typeProperty);
                }
            }
        }

        private static void ShowTypeMenu(Rect rect, SerializedProperty typeProperty)
        {
            SerializedObject serializedObject = typeProperty.serializedObject;
            string propertyPath = typeProperty.propertyPath;

            GenericMenu menu = new GenericMenu();
            menu.AddItem(
                new GUIContent("None"),
                string.IsNullOrEmpty(typeProperty.stringValue),
                () => Apply(serializedObject, propertyPath, null));
            menu.AddSeparator(string.Empty);

            foreach (Type type in GetEnumTypes())
            {
                Type capturedType = type;
                menu.AddItem(
                    new GUIContent(GetMenuPath(capturedType)),
                    typeProperty.stringValue == capturedType.AssemblyQualifiedName,
                    () => Apply(serializedObject, propertyPath, capturedType));
            }

            menu.DropDown(rect);
        }

        private static void Apply(SerializedObject serializedObject, string propertyPath, Type type)
        {
            if (serializedObject == null || serializedObject.targetObject == null)
                return;

            SerializedProperty property = serializedObject.FindProperty(propertyPath);
            if (property == null)
                return;

            property.stringValue = type?.AssemblyQualifiedName;
            serializedObject.ApplyModifiedProperties();
        }

        private static string GetMenuPath(Type type)
        {
            string fullName = type.FullName ?? type.Name;
            return fullName.Replace('.', '/').Replace('+', '/');
        }

        private static IReadOnlyList<Type> GetEnumTypes()
        {
            List<Type> result = new List<Type>();

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException e)
                {
                    types = e.Types;
                }
                catch
                {
                    continue;
                }

                foreach (Type type in types)
                {
                    if (type != null && type.IsEnum)
                        result.Add(type);
                }
            }

            result.Sort((a, b) => string.Compare(a.FullName, b.FullName, StringComparison.OrdinalIgnoreCase));
            return result;
        }
    }
}
