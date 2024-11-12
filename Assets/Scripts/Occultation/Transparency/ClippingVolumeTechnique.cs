using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ClippingVolumeTechnique : MonoBehaviour{
    public List<GameObject> TransparentObjects = new List<GameObject>();
    public FeedBackManager feedBackManager;

    private Vector3 projectedRay;

    private GameObject Volume;
    public float width = 0.5f;
    public float depth = 0.5f;
    public float height = 0.5f;
    [Range(0, 1)]
    public float VolumeTransparency = 0.1f;
    [Range(0, 1)]
    public float TransparentObjectsTransparency = 0.1f;

    public MouseManager mouseManager;
    public enum Mode{SELECT, SLIDE};
    public Mode mode = Mode.SLIDE;
    private Vector3 Impact;
    private bool isRayHit = false;
    void Start(){
        // Clipping Plane
        Volume = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Volume.name = "Volume_ClippingPlane";
        Volume.transform.localScale = new Vector3(width, height, depth);
        Volume.AddComponent<Renderer>();
        Destroy(Volume.GetComponent<BoxCollider>());

        Material m = new(Shader.Find("Standard"));
        m.SetOverrideTag("RenderType", "TransparentCutout");
        m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent;
        m.color = new Color(1, 1, 1, VolumeTransparency);
        Volume.GetComponent<Renderer>().material = new Material(m);

        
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
                SetTransparentObjectsCollide(false);
            }else{
                mode = Mode.SELECT;
                SetTransparentObjectsCollide(true);
            }
            mouseManager.isHandClick = false;
        }

        switch(mode){
            case Mode.SELECT:
                if(isRayHit){
                    DrawVolume();
                }else{
                    Volume.GetComponent<Renderer>().enabled = false;
                }
                break;
            case Mode.SLIDE:
                this.Impact = feedBackManager.Impact;
                SetObjectsUntransparent();
                this.TransparentObjects.Clear();

                // Recuperer la position du point d'impact
                GetObjects();

                // Afficher Clipping Plane

                if(feedBackManager.GameObjectHit != null){
                    isRayHit = true;
                    DrawVolume();
                }else{
                    isRayHit = false;
                    Volume.GetComponent<Renderer>().enabled = false;
                }
                
                // Récuperer les objets entre l'U et le point d'impact

                SetObjectsTransparent();
                break;
        }


    }

    private void SetTransparentObjectsCollide(bool b){
        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            if(obj.GetComponent<Collider>() == null){
                continue;
            }

            if(TransparentObjects.Contains(obj)){
                obj.GetComponent<Collider>().enabled = b;
            }else{
                obj.GetComponent<Collider>().enabled = !b;
            }
        }
    }



    private void GetObjects(){
        Vector3 impactPoint = feedBackManager.Impact;

        Vector3 projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Vector3.up, impactPoint, feedBackManager.Origin, Vector3.up);
        projectedRay = Vector3.Normalize(impactPoint - projectedOrigin);

        Volume.transform.position = impactPoint + depth/2 * projectedRay;
        Volume.transform.rotation = Quaternion.LookRotation(projectedRay, Vector3.up);

        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){

            Vector3 objOnPlane = SpaceGeometry.IntersectionPlaneRay(Vector3.up, impactPoint, obj.transform.position, Vector3.up);

            Vector3 projectObjOnProjectedRay = SpaceGeometry.ProjectedPointOnRay(projectedRay, impactPoint, obj.transform.position);

            if( Vector3.Distance(feedBackManager.Origin, projectObjOnProjectedRay) > Vector3.Distance(feedBackManager.Origin, impactPoint) &&
                Vector3.Distance(objOnPlane, projectObjOnProjectedRay) < this.width/2 &&
                Vector3.Distance(impactPoint, projectObjOnProjectedRay) < this.depth){
                this.TransparentObjects.Add(obj);

            }
        }
    }

    private void SetObjectsTransparent(){
        foreach(GameObject obj in TransparentObjects){
            if(obj.GetComponent<Renderer>() == null){
                continue;
            }

            if(!obj.CompareTag("Object"))
                continue;

            obj.GetComponent<Renderer>().enabled = true;

            Material m = obj.GetComponent<Renderer>().material;
            m.SetOverrideTag("RenderType", "Transparent");
            m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_ALPHATEST_ON");
            m.EnableKeyword("_ALPHABLEND_ON");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent;
            m.color = new Color(m.color.r, m.color.g, m.color.b, TransparentObjectsTransparency);
            obj.GetComponent<Renderer>().material = m;
        }
    }

    private void SetObjectsUntransparent(){
        foreach(GameObject obj in TransparentObjects){
            if(obj.GetComponent<Renderer>() == null){
                continue;
            }

            if(!obj.CompareTag("Object"))
                continue;

            obj.GetComponent<Renderer>().enabled = false;

                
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

    private void DrawVolume(){
        Volume.GetComponent<Renderer>().enabled = true;
        Volume.transform.position = this.Impact + Vector3.up * Volume.transform.localScale.y/2;
        // Debug.Log(ClippingPlane.transform.localScale);
        Volume.transform.rotation = Quaternion.LookRotation(projectedRay, Vector3.up);
        Volume.transform.localScale = new Vector3(width, height, depth);
        Volume.GetComponent<Renderer>().material.color = new Color(1, 1, 1, VolumeTransparency);
    }
}
