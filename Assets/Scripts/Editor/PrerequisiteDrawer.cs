using UnityEditor;
using UnityEngine;

// lowkey i just searched up how to do this so if anyone wants to rewrite this feel free to, lol
[CustomPropertyDrawer(typeof(Prerequisite))]
public class PrerequisiteDrawer : PropertyDrawer
{
    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        SerializedProperty type = property.FindPropertyRelative("type");
        SerializedProperty action = property.FindPropertyRelative("action");
        SerializedProperty requiredDay = property.FindPropertyRelative("requiredDay");
        SerializedProperty item = property.FindPropertyRelative("item");
        position.height = EditorGUIUtility.singleLineHeight;

        EditorGUI.PropertyField(position, type);

        position.y += EditorGUIUtility.singleLineHeight + 2;

        switch ((Action.PrerequisiteType)type.enumValueIndex)
        {
            case Action.PrerequisiteType.ActionCompleted:
                EditorGUI.PropertyField(position, action, new GUIContent("Action"));

                break;
            case Action.PrerequisiteType.CurrentDay:
                EditorGUI.PropertyField(
                    position,
                    requiredDay,
                    new GUIContent("Required Day")
                );

                break;
            case Action.PrerequisiteType.ActionNotCompleted:
                EditorGUI.PropertyField(position, action, new GUIContent("Action"));

                break;
            case Action.PrerequisiteType.ItemInInventory:
                EditorGUI.PropertyField(position, item, new GUIContent("Item"));

                break;
            case Action.PrerequisiteType.NoteInNotebook:
                EditorGUI.PropertyField(position, item, new GUIContent("Item"));

                break;
        }

        EditorGUI.EndProperty();
    }


    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return (EditorGUIUtility.singleLineHeight + 2) * 2;
    }
}