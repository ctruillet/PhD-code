using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static SpaceGeometry;

public class vMirrorCameraConstraint : MonoBehaviour{
    public Transform Player;
    public Transform Mirror;

    void Start(){
        this.Player = Camera.main.transform;
        this.Mirror = this.transform.parent;
    }

    void OnDrawGizmosSelected(){
        // GameObject camera = this.GetComponent<Camera>().gameObject;
        // Gizmos.color = Color.red;
        // Gizmos.DrawLine(this.Mirror.position, this.Mirror.position + camera.transform.right);
        // Gizmos.color = Color.blue;
        // Gizmos.DrawLine(this.Mirror.position, this.Mirror.position + camera.transform.forward);
        // Gizmos.color = Color.green;
        // Gizmos.DrawLine(this.Mirror.position, this.Mirror.position + camera.transform.up);
    }

    void Update(){
        Vector3 v = this.Mirror.position - this.Player.position;
        Vector3 PlayerProjection = IntersectionPlaneRay(this.Mirror.transform.forward, this.Mirror.position, this.Player.position, -this.Mirror.transform.forward);
        Vector3 vPlayer = this.Mirror.position + v + 2 * (PlayerProjection - this.Mirror.position);
        vPlayer = this.Mirror.position + Vector3.Normalize(vPlayer - this.Mirror.position);

        this.transform.position = vPlayer;
        this.transform.rotation = Quaternion.LookRotation((this.Mirror.position - this.transform.position).normalized, this.Mirror.up);
        // this.transform.LookAt(this.Mirror.position);

        // FOV

        // this.GetComponent<Camera>().transform.rotation = Mirror.Find("View").rotation;

        this.GetComponent<Camera>().fieldOfView = 2 * Mathf.Atan(this.Mirror.transform.localScale.x/2) * Mathf.Rad2Deg;
    }
}
