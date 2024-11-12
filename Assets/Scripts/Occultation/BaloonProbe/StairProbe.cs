using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Utilities;
using UnityEngine;

public class StairProbe : MonoBehaviour, IMixedRealityInputActionHandler{
    public ExpeManagerOccultation expeManagerOccultation;
    public FeedBackManager feedBackManager;
    public float Width = 0.5f;
    private float _Width = 0.5f;
    public float DefaultWidth = 0.1f;
    public float Depth = 0.5f;
    private float _Depth = 0.5f;
    public float DefaultDepth = 0.1f;
    public float MaxHeightOfProbe = 0.3f;
    private float _MaxHeightOfProbe = 0.3f;
    public float DefaultMaxHeightOfProbe = 0.3f;
    public float offset = 0.1f;
    private Vector3 p;

    private Vector3 projectedRay;

    public List<GameObject> Objects = new List<GameObject>();
    public List<GameObject> ProbeObjects = new List<GameObject>();

    private GameObject Probe;

    
    public enum Mode{SELECT, MOVE, ROTATE, HIDE};
    public Mode mode = Mode.MOVE;
    public MouseManager mouseManager;   
    public Transform Model;

    public int NbInteraction = 0;

    // public bool IsProbeInMouvement = false;

    public Material LineRendererMaterial;

    public GameObject AscendingProbeSlider;



    private void OnEnable(){
        // Instruct Input System that we would like to receive all input events of type
        // CoreServices.InputSystem?.RegisterHandler<IMixedRealityInputActionHandler>(this);
        // JoyConEventManager.buttonAction += OnButtonAction;
    }

    private void OnDisable(){
        // This component is being destroyed
        // CoreServices.InputSystem?.UnregisterHandler<IMixedRealityInputActionHandler>(this);
    }

    void Start(){
        Probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Probe.transform.position = new Vector3(0, 0, -10);
        Probe.name = "Probe";
        Probe.AddComponent<Renderer>();
        Probe.GetComponent<BoxCollider>().enabled = false;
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
        Probe.AddComponent<LineRenderer>();

        _Width = Width;
        _Depth = Depth;
        _MaxHeightOfProbe = MaxHeightOfProbe;
    }


    void Update(){
        Probe.transform.localScale = new Vector3(Width, 0.01f, Mathf.Sqrt(Mathf.Pow(Depth, 2.0f) + Mathf.Pow(MaxHeightOfProbe, 2.0f)));
        Probe.transform.position = p + Depth/2 * projectedRay + (MaxHeightOfProbe/2 + offset) * Vector3.up ;
        Probe.transform.rotation = Quaternion.LookRotation(projectedRay, Vector3.up);
        Probe.transform.Rotate(-Mathf.Atan(MaxHeightOfProbe/Depth)*Mathf.Rad2Deg, 0, 0);

        switch(mode){
            case Mode.SELECT:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                feedBackManager.IsDoHover = true;
                DrawLineRenderer();
                if(_Width != Width || _Depth != Depth || _MaxHeightOfProbe != MaxHeightOfProbe){
                    _Width = Width;
                    _Depth = Depth;
                    _MaxHeightOfProbe = MaxHeightOfProbe;
                    Objects.Clear();
                    DestroyProbeObjects();
                    GetObjects(useImpactPoint: false);
                    CreateProbeObjects();
                    PlaceProbeObjects(useImpactPoint: false);
                    UpdateMaterialOfProbeObjects();
                    SetProbeObjectCollide(true);
                    SetProbeObjectSolidMaterial();
                }

                UpdateMaterialOfProbeObjects();
                SetProbeObjectSolidMaterial();

                break;
            case Mode.ROTATE:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                feedBackManager.IsDoHover = false;
                DrawLineRenderer();
                if(_Width != Width || _Depth != Depth || _MaxHeightOfProbe != MaxHeightOfProbe){
                    _Width = Width;
                    _Depth = Depth;
                    _MaxHeightOfProbe = MaxHeightOfProbe;
                    Objects.Clear();
                    DestroyProbeObjects();
                    GetObjects(useImpactPoint: false);
                    CreateProbeObjects();
                    PlaceProbeObjects(useImpactPoint: false);
                    UpdateMaterialOfProbeObjects();
                    SetProbeObjectCollide(true);
                    SetProbeObjectSolidMaterial();
                }
                break;
            case Mode.MOVE:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                feedBackManager.IsDoHover = false;
                DrawLineRenderer();
                SetProbeObjectCollide(false);
                if(feedBackManager.GameObjectHit != null){
                    p = feedBackManager.Impact;
                    Probe.transform.localScale = new Vector3(Width, 0.01f, Mathf.Sqrt(Mathf.Pow(Depth, 2.0f) + Mathf.Pow(MaxHeightOfProbe, 2.0f)));

                    Objects.Clear();

                    // Destroy ProbeObjects
                    DestroyProbeObjects();

                    // Get new ProbeObjects
                    GetObjects(useImpactPoint: true);

                    CreateProbeObjects();
                    PlaceProbeObjects(useImpactPoint: true);
                    SetProbeObjectTransparentMaterial();

                    if(feedBackManager.GameObjectHit.Equals(GameObject.Find("Consigne"))){
                        Probe.GetComponent<Renderer>().enabled = false;
                        Probe.GetComponent<LineRenderer>().enabled = false;
                    }else{
                        Probe.GetComponent<Renderer>().enabled = true;
                        Probe.GetComponent<LineRenderer>().enabled = true;
                    }

                }else{
                    SetProbeObjectTransparentMaterial();
                }


                // Display ProbeObjects
                break;
            case Mode.HIDE:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                break;
        }
    }

    public void Reset(){
        NbInteraction = 0;
        SetOnMoveMode();
        SetProbeObjectCollide(false);
        DestroyProbeObjects();
        Objects.Clear();
        if(Probe != null && Probe.GetComponent<Renderer>() != null && !Probe.GetComponent<Renderer>().enabled){
            Probe.GetComponent<Renderer>().enabled = true;
        }
        GameObject.Find("Menu/ButtonCollection/Rotate Button").GetComponent<ButtonConfigHelper>().MainLabelText = "Rotate";
    }

    private void DrawLineRenderer(){
        LineRenderer lineRenderer = Probe.GetComponent<LineRenderer>();
        if(!lineRenderer.enabled){
            lineRenderer.enabled = true;
        }
        lineRenderer.positionCount = 4;
        lineRenderer.startWidth = 0.001f;
        lineRenderer.endWidth = 0.001f;
        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;
        lineRenderer.material = LineRendererMaterial;
        lineRenderer.loop = true;

        // Vector3 BottomRight = Probe.transform.position + Probe.transform.right * Probe.transform.localScale.x/2 - Probe.transform.forward * Probe.transform.localScale.z/2;
        // Vector3 BottomLeft =  Probe.transform.position - Probe.transform.right * Probe.transform.localScale.x/2 - Probe.transform.forward * Probe.transform.localScale.z/2;
        // Vector3 UpRight = Probe.transform.position + Probe.transform.right * Probe.transform.localScale.x/2 + Probe.transform.forward * Probe.transform.localScale.z/2;
        // Vector3 UpLeft = Probe.transform.position - Probe.transform.right * Probe.transform.localScale.x/2 + Probe.transform.forward * Probe.transform.localScale.z/2;

        Vector3 BottomRight = SpaceGeometry.IntersectionPlaneRay(
            Model.up, 
            Model.position, 
            Probe.transform.position + Probe.transform.right * Probe.transform.localScale.x/2 - Probe.transform.forward * Probe.transform.localScale.z/2, 
            -Model.up);
        Vector3 BottomLeft = SpaceGeometry.IntersectionPlaneRay(
            Model.up, 
            Model.position, 
            Probe.transform.position - Probe.transform.right * Probe.transform.localScale.x/2 - Probe.transform.forward * Probe.transform.localScale.z/2, 
            -Model.up);
        Vector3 UpRight = SpaceGeometry.IntersectionPlaneRay(
            Model.up, 
            Model.position, 
            Probe.transform.position + Probe.transform.right * Probe.transform.localScale.x/2 + Probe.transform.forward * Probe.transform.localScale.z/2, 
            -Model.up);
        Vector3 UpLeft = SpaceGeometry.IntersectionPlaneRay(
            Model.up, 
            Model.position, 
            Probe.transform.position - Probe.transform.right * Probe.transform.localScale.x/2 + Probe.transform.forward * Probe.transform.localScale.z/2, 
            -Model.up);

        lineRenderer.SetPosition(0, BottomRight + 0.001f * Vector3.up);
        lineRenderer.SetPosition(1, BottomLeft + 0.001f * Vector3.up);
        lineRenderer.SetPosition(2, UpLeft + 0.001f * Vector3.up);
        lineRenderer.SetPosition(3, UpRight + 0.001f * Vector3.up);
    }

    private void SetProbeObjectCollide(bool b){
        if(b){
            GameObject.Find("Manager").GetComponent<FeedBackManager>().layerMask |=  1 << LayerMask.NameToLayer("Probe");
        }else{
            GameObject.Find("Manager").GetComponent<FeedBackManager>().layerMask &=  ~(1 << LayerMask.NameToLayer("Probe"));
        }
    }

    public void SetProbeObjectSolidMaterial(){
        foreach(GameObject obj in ProbeObjects){
            obj.GetComponent<Renderer>().enabled = true;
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

    public void DestroyProbeObjects(){
        foreach(GameObject obj in ProbeObjects){
            Destroy(obj);
        }
        ProbeObjects.Clear();
    }

    public void SetProbeObjectTransparentMaterial(){
        foreach(GameObject obj in ProbeObjects){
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
            m.color = new Color(m.color.r, m.color.g, m.color.b, 0.5f);
            obj.GetComponent<Renderer>().material = new Material(m);
        }
    }

    public void GetObjects(bool useImpactPoint){
        // Vector3 p;
        if(useImpactPoint){
            // p = feedBackManager.Impact;
            Vector3 projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Vector3.up, p, feedBackManager.Origin, Vector3.up);
            projectedRay = Vector3.Normalize(p - projectedOrigin);
            Probe.transform.position = p + Depth/2 * projectedRay + (MaxHeightOfProbe/2 + offset) * Vector3.up ;
            Probe.transform.rotation = Quaternion.LookRotation(projectedRay, Vector3.up);
            Probe.transform.Rotate(-Mathf.Atan(MaxHeightOfProbe/Depth)*Mathf.Rad2Deg, 0, 0);
        }else{
            // p = Probe.transform.position - Probe.transform.localScale.z/2 * Probe.transform.forward;
            Vector3 projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Vector3.up, p, Probe.transform.position - Probe.transform.localScale.z * Probe.transform.forward, Vector3.up);
            projectedRay = Vector3.Normalize(p - projectedOrigin);

            Probe.transform.position = p + Depth/2 * projectedRay + (MaxHeightOfProbe/2 + offset) * Vector3.up ;
            Probe.transform.rotation = Quaternion.LookRotation(projectedRay, Vector3.up);
            Probe.transform.Rotate(-Mathf.Atan(MaxHeightOfProbe/Depth)*Mathf.Rad2Deg, 0, 0);
        }

        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){

            Vector3 objOnPlane = SpaceGeometry.IntersectionPlaneRay(Vector3.up, p, obj.transform.position, Vector3.up);

            Vector3 projectObjOnProjectedRay = SpaceGeometry.ProjectedPointOnRay(projectedRay, p, obj.transform.position);

            if( Vector3.Distance(feedBackManager.Origin, projectObjOnProjectedRay) > Vector3.Distance(feedBackManager.Origin, p) &&
                Vector3.Distance(objOnPlane, projectObjOnProjectedRay) < this.Width/2 &&
                Vector3.Distance(p, projectObjOnProjectedRay) < this.Depth){
                this.Objects.Add(obj);

            }

        }
    }

    public void CreateProbeObjects(){
        foreach(GameObject obj in this.Objects){
            GameObject probeObject = Instantiate(obj);
            foreach(Transform child in probeObject.transform){
                Destroy(child.gameObject);
            }
            probeObject.name = $"{obj.name} Probe";

            probeObject.layer = LayerMask.NameToLayer("Probe");
            probeObject.tag = "ProbeObject";
            probeObject.transform.localScale = 1.0001f * obj.transform.lossyScale;

            probeObject.transform.position = obj.transform.position;
            probeObject.transform.rotation = obj.transform.rotation;
            
            if(probeObject.GetComponent<Collider>() != null){
                probeObject.GetComponent<Collider>().enabled = true;
            }else{
                probeObject.AddComponent<Collider>();
            }

            if(probeObject.GetComponent<Renderer>() != null){
                probeObject.GetComponent<Renderer>().enabled = true;
            }else{
                probeObject.AddComponent<Renderer>();
            }
            probeObject.GetComponent<Renderer>().material = obj.GetComponent<Renderer>().material;

            // Debug.Log($"Probe {probeObject.name} - material {probeObject.GetComponent<Renderer>().material} - color {probeObject.GetComponent<Renderer>().material.color}");
            Material m = probeObject.GetComponent<Renderer>().material;
            if(m.color.Equals(feedBackManager.HoverMaterial.color)){
                // Debug.Log("Change material Hover");
                probeObject.GetComponent<Renderer>().material = feedBackManager.ParkingMaterial;
            }

            ProbeObjects.Add(probeObject);
        }
    }

    public void PlaceProbeObjects(bool useImpactPoint){
        // Vector3 p;
        // if(useImpactPoint){
        //     p = feedBackManager.Impact;
        // }else{
        //     p = Probe.transform.position - Probe.transform.localScale.z/2 * Probe.transform.forward;
        // }

        
        foreach(GameObject probeObj in ProbeObjects){
            if(probeObj.GetComponent<Renderer>() != null){
                probeObj.GetComponent<Renderer>().enabled = true;
            }
            
            Vector3 projectObjOnProjectedRay = SpaceGeometry.ProjectedPointOnRay(projectedRay, p, probeObj.transform.position);
            float x = Vector3.Distance(p, projectObjOnProjectedRay);

            float y = this.MaxHeightOfProbe/(this.Depth) * x;
            probeObj.transform.localPosition += y * Vector3.up;
            probeObj.transform.localPosition += offset * Vector3.up;          
        }
    }

    public void OnDrawGizmosSelected(){
        Vector3 impactPoint = feedBackManager.Impact;

        Vector3 projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Vector3.up, impactPoint, feedBackManager.Origin, Vector3.up);
        Vector3 projectedRay = Vector3.Normalize(impactPoint - projectedOrigin);

        Gizmos.color = new Color(0, 1, 0, 0.5f);
        Gizmos.DrawCube(impactPoint, new Vector3(0.05f, 0.05f, 0.05f));
        // Gizmos.DrawSphere(projectedOrigin, 0.05f);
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

    public void UpdateMaterialOfProbeObjects(){
        foreach(GameObject probeObject in ProbeObjects){
            int indexOfProbeObject = ProbeObjects.IndexOf(probeObject);

            if(indexOfProbeObject < 0 || indexOfProbeObject > Objects.Count - 1){
                continue;
            }

            if(probeObject.GetComponent<Renderer>() == null){
                continue;
            }

            if(!probeObject.Equals(feedBackManager.GameObjectHit)){
                probeObject.GetComponent<Renderer>().material = Objects[indexOfProbeObject].GetComponent<Renderer>().material;
                // Debug.Log($"Update material {probeObject.name} - {probeObject.GetComponent<Renderer>().material} - {probeObject.GetComponent<Renderer>().material.color}");
            }
        }
    }

    public GameObject GetObjectFromProbeObject(GameObject probeObject){
        int indexOfProbeObject = ProbeObjects.IndexOf(probeObject);

        if(indexOfProbeObject < 0 || indexOfProbeObject > Objects.Count - 1){
            return probeObject;
        }

        return Objects[indexOfProbeObject];
    }

    public GameObject GetProbeObjectFromObject(GameObject Object){
        int indexOfObject = Objects.IndexOf(Object);
        // Debug.Log($" --> {indexOfObject}");
        if(indexOfObject < 0 || indexOfObject > ProbeObjects.Count - 1){
            // Debug.Log($" --> return {Object.name}");
            return Object;
        }
        if(ProbeObjects.Count == 0){
            // Debug.Log($" --> return {Object.name}");
            return Object;
        }
        // Debug.Log($" --> return {ProbeObjects[indexOfObject].name}");
        return ProbeObjects[indexOfObject];
    }

    public void Hide(){
        mode = Mode.HIDE;
        Probe.transform.position = Camera.main.transform.position - 10 * Camera.main.transform.forward;
        Objects.Clear();
        DestroyProbeObjects();
        ProbeObjects.Clear();
        Probe.GetComponent<Renderer>().enabled = false;
        Probe.GetComponent<LineRenderer>().enabled = false;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        AscendingProbeSlider.SetActive(false);
    }

    public void SetOnMoveMode(){

        this.mode = Mode.MOVE;
        feedBackManager.IsDoHover = false;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        AscendingProbeSlider.SetActive(false);

        feedBackManager.layerMask &= ~(1 << LayerMask.NameToLayer("Objects"));

        SetProbeObjectCollide(false);
        SetProbeObjectTransparentMaterial();
    }

    public void SetOnSelectMode(){

        this.mode = Mode.SELECT;
        feedBackManager.IsDoHover = true;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(true);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        AscendingProbeSlider.SetActive(false);

        feedBackManager.layerMask &= ~(1 << LayerMask.NameToLayer("Objects"));

        SetProbeObjectCollide(true);
        SetProbeObjectSolidMaterial();

        PlaceMenu();
    }

    public void PlaceMenu(){
        GameObject buttonCollection = GameObject.Find("Menu/ButtonCollection").gameObject;
        Transform StairProbe = this.Probe.transform;
        buttonCollection.transform.position = StairProbe.position + 
                                                StairProbe.right * (9.0f/8.0f) * this.Width/2.0f + 
                                                Vector3.up * 0.1f;
        buttonCollection.GetComponent<GridObjectCollection>().UpdateCollection();
    }

    public void OnActionEnded(BaseInputEventData eventData){

    }

    public void OnActionStarted(BaseInputEventData eventData){
        // Debug.Log("Action Ended " + eventData.MixedRealityInputAction.Description + " selectedObject " + eventData.selectedObject);
        if(eventData.MixedRealityInputAction.Description != "Select"){
            return;
        }

        switch(this.mode){
            case Mode.MOVE:
                if(feedBackManager.GameObjectHit != null && (feedBackManager.GameObjectHit.CompareTag("Object") || feedBackManager.GameObjectHit.CompareTag("Table"))){
                    SetOnSelectMode();
                    NbInteraction++;
                }
                break;

            case Mode.SELECT:
                break;

            case Mode.ROTATE:
                break;

            case Mode.HIDE:
                break;
        }
    }

    public void OnButtonAction(JoyConButton button, bool isPressed){
        if(button.Equals(JoyConButton.Right)){
            if(isPressed){
                switch(this.mode){
                    case Mode.MOVE:
                        if(feedBackManager.GameObjectHit != null && (feedBackManager.GameObjectHit.CompareTag("Object") || feedBackManager.GameObjectHit.CompareTag("Table"))){
                            SetOnSelectMode();
                            NbInteraction++;
                        }
                        break;

                    case Mode.SELECT:
                        break;

                    case Mode.ROTATE:
                        break;

                    case Mode.HIDE:
                        break;
                }
            }else{

            }
        }
    }

    public void SetOnRotateMode(){
        this.mode = Mode.ROTATE;
        AscendingProbeSlider.SetActive(true);
        AscendingProbeSlider.GetComponent<PinchSlider>().SliderValue = Mathf.Atan(MaxHeightOfProbe/Depth) / (Mathf.PI/2);
        GameObject buttonCollection = GameObject.Find("Menu/ButtonCollection").gameObject;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        AscendingProbeSlider.transform.position = buttonCollection.transform.position;
        feedBackManager.layerMask &= ~(1 << LayerMask.NameToLayer("Objects"));
    }

    public void ChangeRotation(float newValue){
        this.MaxHeightOfProbe = Mathf.Tan(newValue * Mathf.PI/2) * Depth;
    }
}
