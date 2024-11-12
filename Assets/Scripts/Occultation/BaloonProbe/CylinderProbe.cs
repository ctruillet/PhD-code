using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CylinderProbe : MonoBehaviour{
    public FeedBackManager feedBackManager;
    public float distanceAroundImpactPoint = 0.5f;
    public float maxHeightOfProbe = 0.3f;
    public float offset = 0.1f;

    public List<GameObject> objects = new List<GameObject>();
    public List<GameObject> ProbeObjects = new List<GameObject>();

    private GameObject Probe;

    void Start(){
        Probe = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Probe.name = "Probe";
        Probe.AddComponent<MeshRenderer>();
        Probe.GetComponent<CapsuleCollider>().enabled = false;
        Probe.GetComponent<Renderer>().enabled = true;
        Material m = new Material(Shader.Find("Standard"));
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent;
        m.color = new Color(1, 1, 1, 0.1f);
        Probe.GetComponent<Renderer>().material = m;
    }

    void Update(){
        Probe.transform.localScale = new Vector3(2*distanceAroundImpactPoint, 0.01f, 2*distanceAroundImpactPoint);

        // Reafficher les objets de l'itération avant
        DisplayObjects();

        // Detruire les anciens objets baloon
        DestroyProbeObjects();

        // Recuperer les objets autour du point d'impact
        GetObjectsAroundImpactPoint();

        // Creer des objects baloon à la place
        CreateProbeObjects();

        // Ne plus afficher les objets
        UndisplayObjects();

        // Les placer autour du point d'impact
        PlaceProbeObjects();
        DisplayProbe();
    }

    void OnDrawGizmosSelected(){
        Gizmos.color = new Color(1, 0, 0, 0.5f);
        Gizmos.DrawSphere(this.feedBackManager.Impact, this.distanceAroundImpactPoint);

        Gizmos.color = new Color(0, 1, 0, 0.5f);
        Gizmos.DrawRay(this.feedBackManager.Impact, Vector3.ProjectOnPlane(this.feedBackManager.Direction, Vector3.up).normalized);   
    }

    public void DisplayObjects(){
        // foreach(GameObject obj in objects){
        //     // obj.GetComponent<Renderer>().enabled = true;
        //     Material m = obj.GetComponent<Renderer>().material;
        //     m.SetOverrideTag("RenderType", "");
        //     m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.One);
        //     m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.Zero);
        //     m.SetInt("_ZWrite", 1);
        //     m.DisableKeyword("_ALPHATEST_ON");
        //     m.DisableKeyword("_ALPHABLEND_ON");
        //     m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        //     m.renderQueue = -1;
        //     m.color = new Color(m.color.r, m.color.g, m.color.b, 1);
        //     obj.GetComponent<Renderer>().material = new Material(m);
        // }
        objects.Clear();
    }

    public void DestroyProbeObjects(){
        foreach(GameObject obj in ProbeObjects){
            Destroy(obj);
        }
        ProbeObjects.Clear();
    }

    public void GetObjectsAroundImpactPoint(){
        Vector3 impactPoint = this.feedBackManager.Impact;

        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            // Debug.Log(obj.name);
            float distance = Vector3.Distance(obj.transform.position, impactPoint);
            if(distance < this.distanceAroundImpactPoint){
                objects.Add(obj);
            }
        }
    }

    public void UndisplayObjects(){
        // foreach(GameObject obj in objects){
        //     // obj.GetComponent<Renderer>().enabled = false;
        //     Material m = obj.GetComponent<Renderer>().material;
        //     m.SetOverrideTag("RenderType", "Transparent");
        //     m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
        //     m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        //     m.SetInt("_ZWrite", 0);
        //     m.DisableKeyword("_ALPHATEST_ON");
        //     m.EnableKeyword("_ALPHABLEND_ON");
        //     m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        //     m.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent;
        //     m.color = new Color(m.color.r, m.color.g, m.color.b, 0.5f);
        //     obj.GetComponent<Renderer>().material = new Material(m);

        // }
    }

    public void CreateProbeObjects(){
        foreach(GameObject obj in this.objects){
            GameObject probeObject = Instantiate(obj, obj.transform.position, obj.transform.rotation);
            probeObject.tag = "BaloonObject";
            probeObject.GetComponent<Renderer>().enabled = true;
            probeObject.GetComponent<Collider>().enabled = false;
            ProbeObjects.Add(probeObject);
        }
    }

    public void PlaceProbeObjects(){
        Vector3 projectedRayOnPlane = Vector3.ProjectOnPlane(this.feedBackManager.Direction, Vector3.up).normalized;

        foreach(GameObject obj in ProbeObjects){
            float x = Vector3.Distance(
                this.feedBackManager.Impact,
                this.feedBackManager.Impact + Vector3.Project(
                    obj.transform.position-this.feedBackManager.Impact, 
                    projectedRayOnPlane)) * 
                Vector3.Dot(
                    projectedRayOnPlane, 
                    Vector3.Project(
                        obj.transform.position-this.feedBackManager.Impact, 
                        projectedRayOnPlane).normalized);

            float y = this.maxHeightOfProbe/(2*this.distanceAroundImpactPoint) * x + this.maxHeightOfProbe/2;

            obj.transform.localPosition += distanceAroundImpactPoint * y * Vector3.up;
            obj.transform.localPosition += offset * Vector3.up;
            // obj.transform.localPosition += obj.transform.localScale.y/2 * Vector3.up;

            
        }
    }

    public void DisplayProbe(){
        if(this.ProbeObjects.Count > 0){
            Probe.GetComponent<Renderer>().enabled = true;
            Probe.transform.position = this.feedBackManager.Impact;
        }else{
            Probe.GetComponent<Renderer>().enabled = false;
        }
    }
}
