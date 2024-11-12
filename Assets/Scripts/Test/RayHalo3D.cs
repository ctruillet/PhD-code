using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RayHalo3D : MonoBehaviour{

    public enum RayType{Halo3D, NewHalo3D};
    public RayType rayType = RayType.Halo3D;
    public GameObject surface;
    public FeedBackManager feedBackManager;

    public Dictionary<GameObject, Vector3> NearObjects = new Dictionary<GameObject, Vector3>();
    // public List<GameObject> NearObjects;
    // public List<Vector3> NearObjectsPoints;

    public List<Vector3> HaloPoints;

    private Vector3 ImpactPointOnSurface;

    [Range(0,50)]
    public int HaloSegments = 50;
    public float HaloRadius = 0.1f;

    public float DistanceInFoV = 0.3f;
    public GameObject FoVGameObject;

    void Start(){
        HaloPoints.Clear();
        NearObjects.Clear();
    }

    void Update(){
        DestroyAllHalo();
        CalculateProjectionofImpactPointOnSurface();
        CheckObjectsAroundImpactPoint();
        HaloPoints.Clear();
        foreach(KeyValuePair<GameObject, Vector3> obj in this.NearObjects){
            switch(this.rayType){
                case RayType.Halo3D:
                    DrawHaloOfObject(obj.Key, obj.Value);
                    break;
                case RayType.NewHalo3D:
                    // TODO
                    break;
            }

        }
    }

    private void CheckObjectsAroundImpactPoint(){
        // ToDo Manage objets that are in the ray


        this.NearObjects.Clear();

        foreach (var hitObject in Physics.OverlapSphere(ImpactPointOnSurface, HaloRadius)){
            if(hitObject.gameObject.tag != "Object")
                continue;

            this.NearObjects.Add(hitObject.gameObject, hitObject.ClosestPoint(ImpactPointOnSurface));
        }
    }

    private void DestroyAllHalo(){
        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            if(NearObjects.ContainsKey(obj))
                continue;
            Destroy(GameObject.Find($"Halo of {obj.name}"));
        }
    }

    private void DrawHaloOfObject(GameObject obj, Vector3 hitPoint){
        GameObject halo;
        if(GameObject.Find($"Halo of {obj.name}") != null){
            halo = GameObject.Find($"Halo of {obj.name}");
        }else{
            halo = new($"Halo of {obj.name}");
            halo.transform.parent = this.gameObject.transform;
            halo.AddComponent<LineRenderer>();
        }
        
        LineRenderer line = halo.GetComponent<LineRenderer>();
        line.positionCount =  (HaloSegments + 1);
        line.useWorldSpace = true;
        line.startWidth = 0.008f;
        line.endWidth = line.startWidth;

        float angle = 20f;


        Vector3 objOnSurface = CalculateProjectionofPointOnSurface(hitPoint);
        // Calculer le vecteur du point d'impact du rayon à l'objet
        Vector3 vectorFromImpactPointToObj = objOnSurface - ImpactPointOnSurface;

        float widthFoV = Mathf.Abs(Vector3.Dot(Camera.main.transform.right, Camera.main.ScreenToWorldPoint(new Vector3(1.0f, 0.0f, DistanceInFoV))));
        float heightFoV = Mathf.Abs(Vector3.Dot(Camera.main.transform.up, Camera.main.ScreenToWorldPoint(new Vector3(0.0f, 1.0f, DistanceInFoV))));

        float xSign = (Vector3.Dot(vectorFromImpactPointToObj, surface.transform.right) / HaloRadius)/Mathf.Abs(Vector3.Dot(vectorFromImpactPointToObj, surface.transform.right) / HaloRadius);
        float ySign = (Vector3.Dot(vectorFromImpactPointToObj, surface.transform.forward) / HaloRadius)/Mathf.Abs(Vector3.Dot(vectorFromImpactPointToObj, surface.transform.forward) / HaloRadius);
        xSign = float.IsNaN(xSign) ? 1 : xSign;
        ySign = float.IsNaN(ySign) ? 1 : ySign;

        float xOnFoV = widthFoV * xSign * (1 + Mathf.Abs((Vector3.Dot(vectorFromImpactPointToObj, surface.transform.right) / HaloRadius)));
        float yOnFoV = heightFoV * ySign * (1 +  Mathf.Abs((Vector3.Dot(vectorFromImpactPointToObj, surface.transform.forward) / HaloRadius)));
        // Debug.Log($"width : {widthFoV} xOnFoV: {xOnFoV} \nheight : {heightFoV} yOnFoV: {yOnFoV}");
        
        // HaloCenter n'est pas à la bonne distance
        Vector3 HaloCenter = Camera.main.transform.position + 
            Camera.main.transform.forward * DistanceInFoV + 
            Camera.main.transform.right * xOnFoV + 
            Camera.main.transform.up * yOnFoV;

        // Debug.Log($"HaloCenter: {HaloCenter} Camera: {Camera.main.transform.position} distance : {Vector3.Distance(HaloCenter, Camera.main.transform.position)}");

        float radius = Vector3.Distance(GetIntersectionWithFoV(HaloCenter), HaloCenter) + 0.01f;;
        // Debug.Log($"radius: {radius}");
        // float radius = Mathf.Sqrt(Mathf.Pow((xOnFoV - 0.95f * widthFoV),2) + Mathf.Pow((yOnFoV - 0.95f * heightFoV),2)); // ToDo
        
        for (int i = 0; i < (HaloSegments + 1); i++){
            Vector3 p = Camera.main.transform.position + 
            Camera.main.transform.forward * DistanceInFoV + 
            Camera.main.transform.right * (
                Mathf.Sin(Mathf.Deg2Rad * angle) * radius + 
                xOnFoV
                )+ 
            Camera.main.transform.up * (
                Mathf.Cos(Mathf.Deg2Rad * angle) * radius +
                yOnFoV);

            line.SetPosition(i, p);

            angle += 360f / HaloSegments;
        }

        HaloPoints.Add(HaloCenter);
    }

    private Vector3 CalculateProjectionofImpactPointOnSurface(){
        Vector3 p = SpaceGeometry.IntersectionPlaneRay(
            this.surface.transform.up, 
            this.surface.transform.position, 
            this.feedBackManager.Origin, 
            this.feedBackManager.Direction);
        ImpactPointOnSurface = p;
        return p;
    }

    private Vector3 CalculateProjectionofPointOnSurface(Vector3 buildingPoint){
        Vector3 p = SpaceGeometry.IntersectionPlaneRay(
            this.surface.transform.up, 
            this.surface.transform.position, 
            buildingPoint, 
            this.surface.transform.up);
        return p;
    }

    private Vector3 GetIntersectionWithFoV(Vector3 p){
        Vector3 intersection = FoVGameObject.GetComponent<Collider>().ClosestPoint(p);
        return intersection;
    }

    private Vector3 GetIntesectionPointWithFoV(Vector3 p){
        Vector3 centerOfFoV = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, DistanceInFoV));
        Vector3 vectObjectToCenterOfFoV = (centerOfFoV - p).normalized;

        Vector3 intersectionRight;
        Vector3 intersectionLeft;
        Vector3 intersectionBottom;
        Vector3 intersectionTop;

        Vector3 vectRightFoV = (Camera.main.transform.up).normalized;
        Vector3 vectLeftFoV = (Camera.main.transform.up).normalized;
        Vector3 vectBottomFoV = (Camera.main.transform.right).normalized;
        Vector3 vectTopFoV = (Camera.main.transform.right).normalized;

        if(Vector3.Cross(vectObjectToCenterOfFoV, vectRightFoV).magnitude > 0.01f){
            float t = Vector3.Cross(p - Camera.main.ViewportToWorldPoint(new Vector3(0, 0, DistanceInFoV)), vectRightFoV).magnitude / Vector3.Cross(vectObjectToCenterOfFoV, vectRightFoV).magnitude;
            intersectionRight = p + t * vectObjectToCenterOfFoV;

            // Debug.Log($"intersectionRight: {Camera.main.WorldToViewportPoint(intersectionRight)}");
            if( Camera.main.WorldToViewportPoint(intersectionRight).x > 1.01f || Camera.main.WorldToViewportPoint(intersectionRight).x < -0.01f ||
                Camera.main.WorldToViewportPoint(intersectionRight).y > 1.01f || Camera.main.WorldToViewportPoint(intersectionRight).y < -0.01f){
                intersectionRight = Vector3.positiveInfinity;
            }
        }else{
            intersectionRight = Vector3.positiveInfinity;
        }

        if(Vector3.Cross(vectObjectToCenterOfFoV, vectLeftFoV).magnitude > 0.01f){
            float t = Vector3.Cross(p - Camera.main.ViewportToWorldPoint(new Vector3(1, 0, DistanceInFoV)), vectLeftFoV).magnitude / Vector3.Cross(vectObjectToCenterOfFoV, vectLeftFoV).magnitude;
            intersectionLeft = p + t * vectObjectToCenterOfFoV;

            // Debug.Log($"intersectionLeft: {Camera.main.WorldToViewportPoint(intersectionLeft)}");
            if( Camera.main.WorldToViewportPoint(intersectionLeft).x > 1.01f || Camera.main.WorldToViewportPoint(intersectionLeft).x < -0.01f ||
                Camera.main.WorldToViewportPoint(intersectionLeft).y > 1.01f || Camera.main.WorldToViewportPoint(intersectionLeft).y < -0.01f){
                intersectionLeft = Vector3.positiveInfinity;
            }
        }else{
            intersectionLeft = Vector3.positiveInfinity;
        }

        if(Vector3.Cross(vectObjectToCenterOfFoV, vectBottomFoV).magnitude > 0.01f){
            float t = Vector3.Cross(p - Camera.main.ViewportToWorldPoint(new Vector3(0, 1, DistanceInFoV)), vectBottomFoV).magnitude / Vector3.Cross(vectObjectToCenterOfFoV, vectBottomFoV).magnitude;
            intersectionBottom = p + t * vectObjectToCenterOfFoV;

            // Debug.Log($"intersectionBottom: {Camera.main.WorldToViewportPoint(intersectionBottom)}");
            if( Camera.main.WorldToViewportPoint(intersectionBottom).x > 1.01f || Camera.main.WorldToViewportPoint(intersectionBottom).x < -0.01f ||
                Camera.main.WorldToViewportPoint(intersectionBottom).y > 1.01f || Camera.main.WorldToViewportPoint(intersectionBottom).y < -0.01f){
                intersectionBottom = Vector3.positiveInfinity;
            }
        }else{
            intersectionBottom = Vector3.positiveInfinity;
        }

        if(Vector3.Cross(vectObjectToCenterOfFoV, vectTopFoV).magnitude > 0.01f){
            float t = Vector3.Cross(p - Camera.main.ViewportToWorldPoint(new Vector3(0, 0, DistanceInFoV)), vectTopFoV).magnitude / Vector3.Cross(vectObjectToCenterOfFoV, vectTopFoV).magnitude;
            intersectionTop = p + t * vectObjectToCenterOfFoV;

            // Debug.Log($"intersectionTop: {Camera.main.WorldToViewportPoint(intersectionTop)}");
            if( Camera.main.WorldToViewportPoint(intersectionTop).x > 1.01f || Camera.main.WorldToViewportPoint(intersectionTop).x < -0.01f ||
                Camera.main.WorldToViewportPoint(intersectionTop).y > 1.01f || Camera.main.WorldToViewportPoint(intersectionTop).y < -0.01f){
                intersectionTop = Vector3.positiveInfinity;
            }

        }else{
            intersectionTop = Vector3.positiveInfinity;
        }

        Vector3 intersection = intersectionRight;


        if(Vector3.Distance(this.gameObject.transform.position, intersectionLeft) < Vector3.Distance(this.gameObject.transform.position, intersection)){
            intersection = intersectionLeft;
        }

        if(Vector3.Distance(this.gameObject.transform.position, intersectionBottom) < Vector3.Distance(this.gameObject.transform.position, intersection)){
            intersection = intersectionBottom;
        }

        if(Vector3.Distance(this.gameObject.transform.position, intersectionTop) < Vector3.Distance(this.gameObject.transform.position, intersection)){
            intersection = intersectionTop;
        }

        // Debug.Log($"intersections : \nintersectionRight: {intersectionRight} \nintersectionLeft: {intersectionLeft} \nintersectionBottom: {intersectionBottom} \nintersectionTop: {intersectionTop} \nintersection: {intersection}");

        // Debug.DrawLine(p, intersectionRight, Color.blue, 0.1f);
        // Debug.DrawLine(p, intersectionLeft, Color.gray, 0.1f);
        // Debug.DrawLine(p, intersectionBottom, Color.green, 0.1f);
        // Debug.DrawLine(p, intersectionTop, Color.yellow, 0.1f);

        Debug.DrawLine(p, intersection, Color.red, 0.1f);

        return intersection;
    }

    public void OnDrawGizmos(){
        Gizmos.DrawSphere(ImpactPointOnSurface, 0.05f);
        Gizmos.color = new Color(1, 0, 0, 0.2f);
        Gizmos.DrawSphere(ImpactPointOnSurface, HaloRadius);

        Gizmos.color = Color.cyan;
        foreach(Vector3 point in HaloPoints){
            Gizmos.DrawSphere(point, 0.005f);
        }

        Gizmos.color = Color.green;
        foreach(KeyValuePair<GameObject, Vector3> obj in this.NearObjects){
            // Gizmos.DrawCube(obj.Value, new Vector3(0.1f, 0.1f, 0.1f));
            Gizmos.DrawLine(obj.Value, obj.Value + Vector3.up * 1.0f);
        }
    }
}