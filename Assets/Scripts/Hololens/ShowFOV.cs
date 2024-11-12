using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowFOV : MonoBehaviour{
    public float distance = 1.0f;


    void Start(){
        
    }

    void Update(){

    }

    void OnDrawGizmos() {
        Vector3 CameraPosition = this.transform.position;

        Vector3 UpRight = this.GetComponent<Camera>().ViewportToWorldPoint(new Vector3(0, 1, distance));
        Vector3 UpLeft = this.GetComponent<Camera>().ViewportToWorldPoint(new Vector3(1, 1, distance));
        Vector3 BottomRight = this.GetComponent<Camera>().ViewportToWorldPoint(new Vector3(0, 0, distance));
        Vector3 BottomLeft = this.GetComponent<Camera>().ViewportToWorldPoint(new Vector3(1, 0, distance));
        

        Gizmos.color = Color.red;
        Gizmos.DrawLine(UpRight, UpLeft);
        Gizmos.DrawLine(BottomRight, BottomLeft);
        Gizmos.DrawLine(UpRight, BottomRight);
        Gizmos.DrawLine(UpLeft, BottomLeft);

        Gizmos.DrawLine(CameraPosition, UpRight);
        Gizmos.DrawLine(CameraPosition, UpLeft);
        Gizmos.DrawLine(CameraPosition, BottomRight);
        Gizmos.DrawLine(CameraPosition, BottomLeft);
        


    }
}
