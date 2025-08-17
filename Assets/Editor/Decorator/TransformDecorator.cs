using System;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

[CustomEditor(typeof(RectTransform))]
public class RectTransformDecorator : DecoratorEditor
{
    public RectTransformDecorator() : base("RectTransformEditor") { }
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (EditorInstance.serializedObject.targetObject is not RectTransform rectTransform) return;
        
        AddComponentButton<Animator>(rectTransform, "添加动画状态机");
    }

    private void AddComponentButton<T>(RectTransform rectTransform, string desc) where T : Behaviour
    {
        if (rectTransform.GetComponent<T>() != null && Attribute.IsDefined(typeof(T), typeof(DisallowMultipleComponent)))
        {
            return;
        }

        ForceAddComponentButton<T>(rectTransform, desc);
    }

    private void ForceAddComponentButton<T>(RectTransform rectTransform, string desc) where T : Behaviour
    {
        if (GUILayout.Button(desc))
        {
            Undo.AddComponent<T>(rectTransform.gameObject);
        }
    }
}