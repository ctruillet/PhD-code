using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JoyConEventManager : MonoBehaviour
{
    public delegate void JoyConButtonAction(JoyConButton buttonName, bool down);
    public static event JoyConButtonAction buttonAction;

    public delegate void JoyConJoyStickMovement(Vector2 v);
    public static event JoyConJoyStickMovement joyStickMovement;

    public delegate void JoyConAccelerometer(Vector3 v);
    public static event JoyConAccelerometer accelerometer;

    public delegate void JoyConGyroscope(Vector3 v);
    public static event JoyConGyroscope gyroscope;

    public delegate void JoyConOrientation(Quaternion q);
    public static event JoyConOrientation orientation;
    private List<Joycon> joycons;
    public int jc_ind = 0;


    bool UpButtonIsPressed = false;
    bool RightButtonIsPressed = false;
    bool DownButtonIsPressed = false;
    bool LeftButtonIsPressed = false;
    bool HomeButtonIsPressed = false;
    bool PlusButtonIsPressed = false;
    bool MinusButtonIsPressed = false;
    // bool PlusOrMinusButtonArePressed = false;
    bool JoyStickButtonIsPressed = false;
    bool UpShoulderButtonIsPressed = false;
    bool DownShoulderButtonIsPressed = false;
    bool InsideRightButtonIsPressed = false;
    bool InsideLeftButtonIsPressed = false;
    
    // Start is called before the first frame update
    void Start(){
        joycons = JoyconManager.Instance.j;
		if (joycons.Count < jc_ind+1){
			Destroy(gameObject);
		}
        
    }

    // Update is called once per frame
    void Update(){
        if (joycons.Count > 0){
            Joycon j = joycons [jc_ind];

            //Button pressed
            if (j.GetButtonDown(Joycon.Button.DPAD_DOWN) && !DownButtonIsPressed){
                DownButtonIsPressed = true;
                buttonAction(JoyConButton.Down, DownButtonIsPressed);
            }
            if (j.GetButtonDown(Joycon.Button.DPAD_RIGHT) && !RightButtonIsPressed){
                RightButtonIsPressed = true;
                buttonAction.Invoke(JoyConButton.Right, RightButtonIsPressed);
            }
            if (j.GetButtonDown(Joycon.Button.DPAD_UP) && !UpButtonIsPressed){
                UpButtonIsPressed = true;
                buttonAction.Invoke(JoyConButton.Up, UpButtonIsPressed);
            }
            if (j.GetButtonDown(Joycon.Button.DPAD_LEFT) && !LeftButtonIsPressed){
                LeftButtonIsPressed = true;
                buttonAction.Invoke(JoyConButton.Left, LeftButtonIsPressed);
            }
            if (j.GetButtonDown(Joycon.Button.HOME) && !HomeButtonIsPressed){
                HomeButtonIsPressed = true;
                buttonAction.Invoke(JoyConButton.Home, HomeButtonIsPressed);
            }
            if (j.GetButtonDown(Joycon.Button.MINUS) && !MinusButtonIsPressed){
                MinusButtonIsPressed = true;
                buttonAction.Invoke(JoyConButton.Minus, MinusButtonIsPressed);
            }
            if (j.GetButtonDown(Joycon.Button.PLUS) && !PlusButtonIsPressed){
                PlusButtonIsPressed = true;
                buttonAction.Invoke(JoyConButton.Plus, PlusButtonIsPressed);
            }
            if (j.GetButtonDown(Joycon.Button.STICK) && !JoyStickButtonIsPressed){
                JoyStickButtonIsPressed = true;
                buttonAction.Invoke(JoyConButton.JoyStick, JoyStickButtonIsPressed);
            }
            if (j.GetButtonDown(Joycon.Button.SHOULDER_1) && !UpShoulderButtonIsPressed){
                UpShoulderButtonIsPressed = true;
                buttonAction.Invoke(JoyConButton.UpShoulder, UpShoulderButtonIsPressed);
            } 
            if (j.GetButtonDown(Joycon.Button.SHOULDER_2) && !DownShoulderButtonIsPressed){
                DownShoulderButtonIsPressed = true;
                buttonAction.Invoke(JoyConButton.DownShoulder, DownShoulderButtonIsPressed);
            }
            if (j.GetButtonDown(Joycon.Button.SR) && !InsideRightButtonIsPressed){
                InsideRightButtonIsPressed = true;
                buttonAction.Invoke(JoyConButton.InsideRight, InsideRightButtonIsPressed);
            }
            if (j.GetButtonDown(Joycon.Button.SL) && !InsideLeftButtonIsPressed){
                InsideLeftButtonIsPressed = true;
                buttonAction.Invoke(JoyConButton.InsideLeft, InsideLeftButtonIsPressed);
            }

            //Button released
            if (j.GetButtonUp(Joycon.Button.DPAD_DOWN) && DownButtonIsPressed){
                DownButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.Down, DownButtonIsPressed);
            }
            if (j.GetButtonUp(Joycon.Button.DPAD_RIGHT) && RightButtonIsPressed){
                RightButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.Right, RightButtonIsPressed);
            }
            if (j.GetButtonUp(Joycon.Button.DPAD_UP) && UpButtonIsPressed){
                UpButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.Up, UpButtonIsPressed);
            }
            if (j.GetButtonUp(Joycon.Button.DPAD_LEFT) && LeftButtonIsPressed){
                LeftButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.Left, LeftButtonIsPressed);
            }
            if (j.GetButtonUp(Joycon.Button.HOME) && HomeButtonIsPressed){
                HomeButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.Home, HomeButtonIsPressed);
            }
            if (j.GetButtonUp(Joycon.Button.MINUS) && MinusButtonIsPressed){
                MinusButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.Minus, MinusButtonIsPressed);
            }
            if (j.GetButtonUp(Joycon.Button.PLUS) && PlusButtonIsPressed){
                PlusButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.Plus, PlusButtonIsPressed);
            }
            if (j.GetButtonUp(Joycon.Button.STICK) && JoyStickButtonIsPressed){
                JoyStickButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.JoyStick, JoyStickButtonIsPressed);
            }
            if (j.GetButtonUp(Joycon.Button.SHOULDER_1) && UpShoulderButtonIsPressed){
                UpShoulderButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.UpShoulder, UpShoulderButtonIsPressed);
            } 
            if (j.GetButtonUp(Joycon.Button.SHOULDER_2) && DownShoulderButtonIsPressed){
                DownShoulderButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.DownShoulder, DownShoulderButtonIsPressed);
            }
            if (j.GetButtonUp(Joycon.Button.SR) && InsideRightButtonIsPressed){
                InsideRightButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.InsideRight, InsideRightButtonIsPressed);
            }
            if (j.GetButtonUp(Joycon.Button.SL) && InsideLeftButtonIsPressed){
                InsideLeftButtonIsPressed = false;
                buttonAction.Invoke(JoyConButton.InsideLeft, InsideLeftButtonIsPressed);
            }


            joyStickMovement?.Invoke(new Vector2(j.GetStick()[0], j.GetStick()[1]));

            accelerometer?.Invoke(j.GetAccel());

            gyroscope?.Invoke(j.GetGyro());

            orientation?.Invoke(j.GetVector());

        }   



    }
}
