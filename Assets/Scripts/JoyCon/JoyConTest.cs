// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class JoyConTest : MonoBehaviour{
//     // Start is called before the first frame update
//     void Start(){
        
//     }

//     // Update is called once per frame
//     void Update()
//     {
        
//     }

//     void OnEnable(){
//         /**
//         Pour récupérer les press and release des boutons
//         ButtonAction(JoyConButton button, bool isPressed){}
//         **/
//         JoyConEventManager.buttonAction += ButtonAction;
//         //Pour récupérer les valeurs du joystick
//         JoyConEventManager.joyStickMovement += Movement;
//         //Pour récupérer les valeurs de l'acceleromètre
//         JoyConEventManager.accelerometer += Accelerometer;
//         //Pour récupérer les valeurs du gyroscope
//         JoyConEventManager.gyroscope += Gyroscope;
//         //Pour récupérer les valeurs d'orientation
//         JoyConEventManager.orientation += Orientation;
//     }
// }
