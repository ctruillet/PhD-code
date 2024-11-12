using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TransparentSlider : MonoBehaviour{
    public float transparency = 0.3f;
    public List<GameObject> transparentObjects = new List<GameObject>();
    public FeedBackManager feedBackManager;

    private Vector3 projectedRay;

    private GameObject ClippingPlane;
    public Vector3 clippingPlaneScale = new(0.5f, 0.5f, 0.01f);
    [Range(0, 1)]
    public float clippingPlaneTransparency = 0.1f;
    public float lineRendererWidth = 0.005f;

    private LineRenderer lineRenderer;
    public MouseManager mouseManager;
    public enum Mode{SELECT, SLIDE};
    public Mode mode = Mode.SLIDE;
    private Vector3 Impact;
    private bool isRayHit = false;
    void Start(){
        // Clipping Plane
        ClippingPlane = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ClippingPlane.name = "ClippingPlane";
        ClippingPlane.transform.localScale = clippingPlaneScale;
        ClippingPlane.AddComponent<Renderer>();
        Destroy(ClippingPlane.GetComponent<BoxCollider>());

        Material m = new(Shader.Find("Standard"));
        m.SetOverrideTag("RenderType", "TransparentCutout");
        m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent;
        m.color = new Color(1, 1, 1, clippingPlaneTransparency);
        ClippingPlane.GetComponent<Renderer>().material = new Material(m);

        // Projected Ray
        lineRenderer = this.GetComponent<LineRenderer>();
        
    }

    public void OnDrawGizmosSelected(){
        Vector3 impactPoint = feedBackManager.Impact;

        Vector3 projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Vector3.up, impactPoint, feedBackManager.Origin, Vector3.up);
        Vector3 projectedRay = Vector3.Normalize(impactPoint - projectedOrigin);

        Gizmos.color = new Color(0, 1, 0, 0.5f);
        Gizmos.DrawCube(impactPoint, new Vector3(0.05f, 0.05f, 0.05f));
        Gizmos.DrawSphere(projectedOrigin, 0.05f);
        Gizmos.DrawLine(impactPoint + 1*projectedRay, impactPoint - 1*projectedRay);   

        Gizmos.color = new Color(1, 0, 0, 0.5f);

        int i = 0;

        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            Gizmos.color = Color.HSVToRGB((float)i/GameObject.FindGameObjectsWithTag("Object").Length, 1, 1);
            i++;
            Vector3 objOnPlane = SpaceGeometry.IntersectionPlaneRay(Vector3.up, impactPoint, obj.transform.position, Vector3.up);
            Gizmos.DrawSphere(objOnPlane, 0.01f);

            Vector3 projectObjOnProjectedRay = SpaceGeometry.ProjectedPointOnRay(projectedRay, impactPoint, obj.transform.position);

            // Vector3 projectedObj = SpaceGeometry.IntersectionPlaneRay(Vector3.up, impactPoint, Vector3.Project(Vector3.ProjectOnPlane(objOnPlane, Vector3.up), projectedRay), Vector3.up);
            Gizmos.DrawCube(projectObjOnProjectedRay, new Vector3(0.01f, 0.01f, 0.01f));

            Gizmos.DrawLine(objOnPlane, projectObjOnProjectedRay);
        }
    }
    void Update(){
        if(mouseManager.isHandClick){
            if(mode == Mode.SELECT){
                mode = Mode.SLIDE;
                setTransparentObjectsCollide(true);
            }else{
                mode = Mode.SELECT;
                setTransparentObjectsCollide(false);
            }
            mouseManager.isHandClick = false;
        }

        switch(mode){
            case Mode.SELECT:
                if(isRayHit){
                    DrawClippingPlane();
                    DrawProjectedRay();
                }else{
                    ClippingPlane.GetComponent<Renderer>().enabled = false;
                    lineRenderer.enabled = false;
                }
                break;
            case Mode.SLIDE:
                this.Impact = feedBackManager.Impact;
                SetObjectsUntransparent();
                this.transparentObjects.Clear();

                // Recuperer la position du point d'impact
                GetObjects();

                // Afficher Clipping Plane

                if(feedBackManager.GameObjectHit != null){
                    isRayHit = true;
                    DrawClippingPlane();
                    DrawProjectedRay();
                }else{
                    isRayHit = false;
                    ClippingPlane.GetComponent<Renderer>().enabled = false;
                    lineRenderer.enabled = false;
                }
                
                // Récuperer les objets entre l'U et le point d'impact

                SetObjectsTransparent();
                break;
        }


    }

    private void setTransparentObjectsCollide(bool b){
        foreach(GameObject obj in transparentObjects){
            obj.GetComponent<Collider>().enabled = b;
        }
    }



    private void GetObjects(){

        Vector3 projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Vector3.up, this.Impact, feedBackManager.Origin, Vector3.up);
        
        projectedRay = Vector3.Normalize(this.Impact - projectedOrigin);

        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){

            // Vector3 objOnPlane = SpaceGeometry.IntersectionPlaneRay(Vector3.up, impactPoint, obj.transform.position, Vector3.up);

            Vector3 projectObjOnProjectedRay = SpaceGeometry.ProjectedPointOnRay(projectedRay, this.Impact, obj.transform.position);


            if(Vector3.Distance(feedBackManager.Origin, projectObjOnProjectedRay) < Vector3.Distance(feedBackManager.Origin, this.Impact)){
                this.transparentObjects.Add(obj);
            }
  
        }
    }

    private void SetObjectsTransparent(){
        foreach(GameObject obj in transparentObjects){
            if(obj.GetComponent<Renderer>() == null){
                continue;
            }

            if(!obj.CompareTag("Object"))
                continue;

            Material m = obj.GetComponent<Renderer>().material;
            m.SetOverrideTag("RenderType", "Transparent");
            m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_ALPHATEST_ON");
            m.EnableKeyword("_ALPHABLEND_ON");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent;
            m.color = new Color(m.color.r, m.color.g, m.color.b, transparency);
            obj.GetComponent<Renderer>().material = m;
        }
    }

    private void SetObjectsUntransparent(){
        foreach(GameObject obj in transparentObjects){
            if(obj.GetComponent<Renderer>() == null){
                continue;
            }

            if(!obj.CompareTag("Object"))
                continue;

                
            Material m = obj.GetComponent<Renderer>().material;
            m.SetOverrideTag("RenderType", "");
            m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.One);
            m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.Zero);
            m.SetInt("_ZWrite", 1);
            m.DisableKeyword("_ALPHATEST_ON");
            m.DisableKeyword("_ALPHABLEND_ON");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = -1;
            m.color = new Color(m.color.r, m.color.g, m.color.b, 1);
            obj.GetComponent<Renderer>().material = new Material(m);
        }
    }

    private void DrawClippingPlane(){
        ClippingPlane.GetComponent<Renderer>().enabled = true;
        ClippingPlane.transform.position = this.Impact + Vector3.up * ClippingPlane.transform.localScale.y/2;
        // Debug.Log(ClippingPlane.transform.localScale);
        ClippingPlane.transform.rotation = Quaternion.LookRotation(projectedRay, Vector3.up);
        ClippingPlane.transform.localScale = clippingPlaneScale;
        ClippingPlane.GetComponent<Renderer>().material.color = new Color(1, 1, 1, clippingPlaneTransparency);
    }

    private void DrawProjectedRay(){
        lineRenderer.enabled = true;
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, this.Impact - 0.5f * projectedRay);
        lineRenderer.SetPosition(1, this.Impact + 0.5f * projectedRay);
        lineRenderer.startWidth = lineRendererWidth;
        lineRenderer.endWidth = lineRendererWidth;

    }
}
