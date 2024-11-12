using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraConstraint : MonoBehaviour{
    public FeedBackManager feedBackManager;
    public float distanceToPoint;

    public Vector3 Target;

    void Start(){
        
    }

    void Update(){
        
    }

    void OnDrawGizmos(){
        Gizmos.color = Color.red;
        Gizmos.DrawLine(this.transform.position, Target);
    }

}