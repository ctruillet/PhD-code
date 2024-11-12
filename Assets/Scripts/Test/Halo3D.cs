using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Halo3D : MonoBehaviour{
    public GameObject User;
    public GameObject Halo;
    public Material HaloMaterial;
    public Vector3 ProjectionOnFoVPlane;

    [Range(0,50)]
    public int segments = 50;
    public float radius = 5;
    LineRenderer line;

    public Vector3 intersectionRight;
    public Vector3 intersectionLeft;
    public Vector3 intersectionBottom;
    public Vector3 intersectionTop;

    public Vector3 intersection;

     

    void Start(){
        this.GetComponent<LineRenderer>().enabled = true;
        line = gameObject.GetComponent<LineRenderer>();
        line.positionCount =  (segments + 1);
        line.useWorldSpace = true;
        line.startWidth = 0.001f;
        line.endWidth = line.startWidth;
    }

    void Update(){
        CalculateProjectionPointOnFoVPlane();
        if(false){
            // Si on voit l'objet, on ne fait rien
        }else{
            GetIntesectionPointWithFoV();
            UpdateHalo3D();
            DrawCircle();
        }
        
    }

    private void CalculateProjectionPointOnFoVPlane(){
        ProjectionOnFoVPlane = SpaceGeometry.IntersectionPlaneRay(Camera.main.transform.forward, Camera.main.transform.position + 0.3f * Camera.main.transform.forward, this.gameObject.transform.position, Camera.main.transform.forward);
    }

    public void OnDrawGizmos(){
        // Gizmos.DrawCube(this.ProjectionOnFoVPlane, new Vector3(0.1f, 0.1f, 0.1f));
        Gizmos.DrawLine(this.gameObject.transform.position, this.ProjectionOnFoVPlane);

        Gizmos.color = Color.magenta;
        
        // Haut droite
        Gizmos.color = Color.green;
        Gizmos.DrawLine(Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0.3f)), Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0.3f)));
        // Gizmos.DrawSphere(intersectionBottom, 0.005f);

        // Bas gauche
        Gizmos.color = Color.black;
        Gizmos.DrawLine(Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0.3f)), Camera.main.ViewportToWorldPoint(new Vector3(0, 1, 0.3f)));
        // Gizmos.DrawSphere(intersectionLeft, 0.005f);

        // Haut gauche
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 0.3f)), Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0.3f)));
        // Gizmos.DrawSphere(intersectionRight, 0.005f);

        // Bas droite
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 0.3f)), Camera.main.ViewportToWorldPoint(new Vector3(0, 1, 0.3f)));
        // Gizmos.DrawSphere(intersectionTop, 0.005f);


        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(intersection, this.ProjectionOnFoVPlane);
        

    }

    private void GetIntesectionPointWithFoV(){
        Vector3 centerOfFoV = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0.3f));
        Vector3 vectObjectToCenterOfFoV = (centerOfFoV - ProjectionOnFoVPlane).normalized;

        Vector3 vectRightFoV = (Camera.main.transform.up).normalized;
        Vector3 vectLeftFoV = (Camera.main.transform.up).normalized;
        Vector3 vectBottomFoV = (Camera.main.transform.right).normalized;
        Vector3 vectTopFoV = (Camera.main.transform.right).normalized;


        // Debug.Log($"Droite: {Vector3.Dot(vectObjectToCenterOfFoV, vectRightFoV)}");
        // Debug.Log($"Gauche: {Vector3.Dot(vectObjectToCenterOfFoV, vectLeftFoV)}");
        // Debug.Log($"Bas: {Vector3.Dot(vectObjectToCenterOfFoV, vectBottomFoV)}");
        // Debug.Log($"Haut: {Vector3.Dot(vectObjectToCenterOfFoV, vectTopFoV)}");

        if(Vector3.Cross(vectObjectToCenterOfFoV, vectRightFoV).magnitude > 0.01f){
            float t = Vector3.Cross(ProjectionOnFoVPlane - Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0.3f)), vectRightFoV).magnitude / Vector3.Cross(vectObjectToCenterOfFoV, vectRightFoV).magnitude;
            intersectionRight = ProjectionOnFoVPlane + t * vectObjectToCenterOfFoV;

            // Debug.Log($"intersectionRight: {Camera.main.WorldToViewportPoint(intersectionRight)}");
            if( Camera.main.WorldToViewportPoint(intersectionRight).x > 1.01f || Camera.main.WorldToViewportPoint(intersectionRight).x < -0.01f ||
                Camera.main.WorldToViewportPoint(intersectionRight).y > 1.01f || Camera.main.WorldToViewportPoint(intersectionRight).y < -0.01f){
                intersectionRight = Vector3.positiveInfinity;
            }
        }else{
            intersectionRight = Vector3.positiveInfinity;
        }

        if(Vector3.Cross(vectObjectToCenterOfFoV, vectLeftFoV).magnitude > 0.01f){
            float t = Vector3.Cross(ProjectionOnFoVPlane - Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0.3f)), vectLeftFoV).magnitude / Vector3.Cross(vectObjectToCenterOfFoV, vectLeftFoV).magnitude;
            intersectionLeft = ProjectionOnFoVPlane + t * vectObjectToCenterOfFoV;

            // Debug.Log($"intersectionLeft: {Camera.main.WorldToViewportPoint(intersectionLeft)}");
            if( Camera.main.WorldToViewportPoint(intersectionLeft).x > 1.01f || Camera.main.WorldToViewportPoint(intersectionLeft).x < -0.01f ||
                Camera.main.WorldToViewportPoint(intersectionLeft).y > 1.01f || Camera.main.WorldToViewportPoint(intersectionLeft).y < -0.01f){
                intersectionLeft = Vector3.positiveInfinity;
            }
        }else{
            intersectionLeft = Vector3.positiveInfinity;
        }

        if(Vector3.Cross(vectObjectToCenterOfFoV, vectBottomFoV).magnitude > 0.01f){
            float t = Vector3.Cross(ProjectionOnFoVPlane - Camera.main.ViewportToWorldPoint(new Vector3(0, 1, 0.3f)), vectBottomFoV).magnitude / Vector3.Cross(vectObjectToCenterOfFoV, vectBottomFoV).magnitude;
            intersectionBottom = ProjectionOnFoVPlane + t * vectObjectToCenterOfFoV;

            // Debug.Log($"intersectionBottom: {Camera.main.WorldToViewportPoint(intersectionBottom)}");
            if( Camera.main.WorldToViewportPoint(intersectionBottom).x > 1.01f || Camera.main.WorldToViewportPoint(intersectionBottom).x < -0.01f ||
                Camera.main.WorldToViewportPoint(intersectionBottom).y > 1.01f || Camera.main.WorldToViewportPoint(intersectionBottom).y < -0.01f){
                intersectionBottom = Vector3.positiveInfinity;
            }
        }else{
            intersectionBottom = Vector3.positiveInfinity;
        }

        if(Vector3.Cross(vectObjectToCenterOfFoV, vectTopFoV).magnitude > 0.01f){
            float t = Vector3.Cross(ProjectionOnFoVPlane - Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0.3f)), vectTopFoV).magnitude / Vector3.Cross(vectObjectToCenterOfFoV, vectTopFoV).magnitude;
            intersectionTop = ProjectionOnFoVPlane + t * vectObjectToCenterOfFoV;

            // Debug.Log($"intersectionTop: {Camera.main.WorldToViewportPoint(intersectionTop)}");
            if( Camera.main.WorldToViewportPoint(intersectionTop).x > 1.01f || Camera.main.WorldToViewportPoint(intersectionTop).x < -0.01f ||
                Camera.main.WorldToViewportPoint(intersectionTop).y > 1.01f || Camera.main.WorldToViewportPoint(intersectionTop).y < -0.01f){
                intersectionTop = Vector3.positiveInfinity;
            }

        }else{
            intersectionTop = Vector3.positiveInfinity;
        }
    }


    private void UpdateHalo3D(){
        intersection = intersectionRight;


        if(Vector3.Distance(this.gameObject.transform.position, intersectionLeft) < Vector3.Distance(this.gameObject.transform.position, intersection)){
            intersection = intersectionLeft;
        }

        if(Vector3.Distance(this.gameObject.transform.position, intersectionBottom) < Vector3.Distance(this.gameObject.transform.position, intersection)){
            intersection = intersectionBottom;
        }

        if(Vector3.Distance(this.gameObject.transform.position, intersectionTop) < Vector3.Distance(this.gameObject.transform.position, intersection)){
            intersection = intersectionTop;
        }

        radius = Vector3.Distance(ProjectionOnFoVPlane, intersection) + 0.01f;
    }

    private void DrawCircle (){
        float angle = 20f;

        for (int i = 0; i < (segments + 1); i++){
            Vector3 p = ProjectionOnFoVPlane + 
            Camera.main.transform.right * Mathf.Sin (Mathf.Deg2Rad * angle) * radius+ 
            Camera.main.transform.up * Mathf.Cos(Mathf.Deg2Rad * angle) * radius;

            line.SetPosition(i, p);

            angle += 360f / segments;
        }
    }
}