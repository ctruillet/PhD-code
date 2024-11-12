using UnityEngine;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using System;


[CustomEditor(typeof(CamerasManager))]
public class CameraManagerEditor : Editor{
    public override void OnInspectorGUI() {
        CamerasManager script = (CamerasManager)target;

        GUILayout.BeginVertical();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Distance au point d'impact");
        script.distanceToPoint = EditorGUILayout.Slider(script.distanceToPoint, 0.01f, 1.0f);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Niveau de zoom");
        script.zoom = EditorGUILayout.Slider(script.zoom, 0.01f, 1.0f);
        GUILayout.EndHorizontal();


        GUILayout.EndVertical();

        DrawDefaultInspector();


    }
}
