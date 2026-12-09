using UnityEditor;
using UnityEngine;

namespace RoomEditorSystem
{

#if UNITY_EDITOR
    [CustomEditor(typeof(RoomEditor))]
    public class RoomEditorInspector : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            RoomEditor editor = (RoomEditor)target;

            GUILayout.Space(20);
            EditorGUILayout.LabelField("Editor Tools", EditorStyles.boldLabel);

            GUILayout.BeginHorizontal();
            DrawToolButton("Floor", RoomEditor.EditMode.Floor, editor);
            DrawToolButton("Wall", RoomEditor.EditMode.Wall, editor);
            DrawToolButton("Doorway", RoomEditor.EditMode.Doorway, editor);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            DrawToolButton("Door", RoomEditor.EditMode.Door, editor);
            DrawToolButton("Window", RoomEditor.EditMode.Window, editor);
            DrawToolButton("Decoration", RoomEditor.EditMode.Decoration, editor);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            DrawToolButton("ObjectPlace", RoomEditor.EditMode.ObjectPlace, editor);
            DrawToolButton("Spawner", RoomEditor.EditMode.Spawner, editor);
            GUILayout.EndHorizontal();

            GUILayout.Space(10);
            if (GUILayout.Button("Clear Room", GUILayout.Height(30)))
            {
                if (EditorUtility.DisplayDialog("Clear Room",
                    "Delete all room elements?", "Yes", "No"))
                {
                    ClearRoom(editor.EditorRoot);
                }
            }
        }

        void DrawToolButton(string label, RoomEditor.EditMode mode,
                           RoomEditor editor, Color? color = null)
        {
            GUI.color = editor.CurrentMode == mode ? Color.green :
                        color ?? Color.white;

            if (GUILayout.Button(label, GUILayout.Height(40)))
            {
                editor.CurrentMode = mode;
            }

            GUI.color = Color.white;
        }

        void ClearRoom(Transform roomParent)
        {
            while (roomParent.childCount > 0)
            {
                Transform child = roomParent.GetChild(0);
                Undo.DestroyObjectImmediate(child.gameObject);
            }
        }
    }
}
#endif
