using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptitrackPositionAndOrientation : MonoBehaviour{
    public Vector3 offsetPosition = new Vector3(0.0f, 0.0f, 0.0f);
    public Vector3 offsetRotation = new Vector3(0.0f, 0.0f, 0.0f);

    void Start(){

    }

    void Update(){

    }

    public void SetPosition(Vector3 position){
        gameObject.transform.localPosition = position + offsetPosition;
    }

    public void setOrientation(Vector3 orientation){
        gameObject.transform.localEulerAngles = orientation + offsetRotation;
    }

    public void setQuaternionOrientation(Quaternion orientation){
        gameObject.transform.localRotation = orientation;
    }
}