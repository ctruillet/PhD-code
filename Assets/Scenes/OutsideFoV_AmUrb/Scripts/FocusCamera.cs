using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FocusCamera : MonoBehaviour{
    public Camera Camera;
    public GameObject RayImpact;
    void Start(){
        Camera = GetComponent<Camera>();
    }


    void Update(){
        if(RayImpact == null)
            return;
            
        float d = Vector3.Distance(Camera.transform.position, RayImpact.transform.position);
        float FoV = Mathf.Atan(d + 0.1f) - Mathf.Atan(d - 0.1f);
        Camera.fieldOfView = Mathf.Rad2Deg * FoV;
    }
}
