using UnityEngine;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using System;


[CustomEditor(typeof(ViewManager))]
public class ViewManagerEditor : Editor{
    public float angle = 0.0f;

    public override void OnInspectorGUI() {
        ViewManager script = (ViewManager)target;
        Color GUIColorDefault = GUI.backgroundColor;

        GUILayout.BeginVertical();



        if(GUILayout.Button("Place Views")){
            script.PlaceViews();

        }



        GUILayout.EndVertical();

        GUILayout.Label("Parametres");
        DrawDefaultInspector();


    }
}
