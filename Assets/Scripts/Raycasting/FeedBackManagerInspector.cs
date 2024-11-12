// using UnityEngine;
// using UnityEditor;
// using UnityEditor.UIElements;
// using UnityEngine.UIElements;
// using System;


// [CustomEditor(typeof(FeedBackManager))]
// public class FeedBackManagerEditor : Editor{

//     public bool isButton2Toggle = false;

//     public override void OnInspectorGUI() {
//         FeedBackManager script = (FeedBackManager)target;
//         Color GUIColorDefault = GUI.backgroundColor;

//         GUILayout.BeginHorizontal();

//         GUI.backgroundColor = script.isDoRaycasting ? Color.green : Color.red;
//         if(GUILayout.Button("Do Raycasting")){
//             script.isDoRaycasting = !script.isDoRaycasting;

//         }
//         GUI.backgroundColor = GUIColorDefault;


//         GUI.backgroundColor = isButton2Toggle ? Color.green : Color.red;
//         if(GUILayout.Button("Button 2")){
//             isButton2Toggle = !isButton2Toggle;
//         }
//         GUI.backgroundColor = GUIColorDefault;

//         GUILayout.EndHorizontal();

//         DrawDefaultInspector();


//     }
// }
