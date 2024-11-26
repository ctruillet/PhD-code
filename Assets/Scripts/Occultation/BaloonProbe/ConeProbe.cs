using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Utilities;
using UnityEngine;

public class ConeProbe : MonoBehaviour{
    public ExpeManagerOccultation expeManagerOccultation;
    public FeedBackManager feedBackManager;
    public float Radius = 0.5f;
    public float Height = 0.3f;
    public float CutOff = 0.95f;

    public GameObject prefab; 

    public List<GameObject> Objects = new List<GameObject>();
    public List<GameObject> ProbeObjects = new List<GameObject>();

    private Vector3 p;

    private Vector3 projectedRay;

    private GameObject Probe;
    public GameObject CutoffProbe;
    public Material ProbeMaterial;

    public enum Mode{SELECT, MOVE, ROTATE, HIDE};
    public Mode mode = Mode.MOVE;
    // public MouseManager mouseManager;   
    public Transform Model;

    public bool IsClickOnTable = false;
    public float TimeClickOnTable = 0.0f;
    public float TimeThresholdMove = 0.5f;


    public int NbInteraction = 0;
    public Material LineRendererMaterial;


    void Start(){
        if(Probe == null){
            CreateProbe();
        }
    }

    void Update(){
        if(Probe != null){
            GameObject cutoff = Probe.transform.Find("cutoff").gameObject;
            cutoff.transform.localPosition = new Vector3(0, CutOff, 0);
        }
        


        switch(mode){
            case Mode.SELECT:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                if(Probe == null){
                    CreateProbe();
                }
                feedBackManager.IsDoHover = true;
                DrawLineRenderer();

                UpdateMaterialOfProbeObjects();
                SetProbeObjectSolidMaterial();

                if(IsClickOnTable){
                    TimeClickOnTable += Time.deltaTime;

                    if(TimeClickOnTable > TimeThresholdMove){
                        SetOnMoveMode();
                    }
                }
                break;

             case Mode.ROTATE:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                if(Probe == null){
                    CreateProbe();
                }
                feedBackManager.IsDoHover = false;
                DrawLineRenderer();
                break;
            case Mode.MOVE:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                if(Probe == null){
                    CreateProbe();
                }
                feedBackManager.IsDoHover = false;
                DrawLineRenderer();
                SetProbeObjectCollide(false);
                if(feedBackManager.GameObjectHit != null){
                    p = feedBackManager.Impact;
                    Probe.transform.localScale = 2 * Radius * Vector3.one;

                    Objects.Clear();

                    // Destroy ProbeObjects
                    DestroyProbeObjects();

                    // Get new ProbeObjects
                    if(!feedBackManager.GameObjectHit.Equals(GameObject.Find("Consigne"))){
                        GetObjects(useImpactPoint: true);
                    }

                    CreateProbeObjects();
                    PlaceProbeObjects(useImpactPoint: true);
                    // SetProbeObjectTransparentMaterial();

                    if(feedBackManager.GameObjectHit.Equals(GameObject.Find("Consigne"))){
                        Probe.GetComponent<Renderer>().enabled = false;
                        Probe.GetComponent<LineRenderer>().enabled = false;
                    }else{
                        Probe.GetComponent<Renderer>().enabled = true;
                        Probe.GetComponent<LineRenderer>().enabled = true;
                    }

                }else{
                    // SetProbeObjectTransparentMaterial();
                }
                break;
            case Mode.HIDE:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                feedBackManager.IsDoHover = false;

                if(Probe != null){
                    Destroy(Probe);
                    Probe = null;
                }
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
        IsClickOnTable = false;
    }

    private void CreateProbe(){
        if (prefab != null){
            // Instancier le prefab à la position spécifiée
            Probe = Instantiate(prefab, new Vector3(0, 0, 0), Quaternion.identity);
        }else{
            Debug.LogWarning("Aucun prefab assigné pour l'objet !");
        }

        Probe.name = "Probe";
        Probe.transform.localScale = new Vector3(this.Radius/2, this.Height, this.Radius/2);
        if(Probe.GetComponent<Renderer>() != null){
            Probe.GetComponent<Renderer>().enabled = false;
        }
        Probe.AddComponent<LineRenderer>();

    
        


        // Probe = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        // Probe.name = "Probe";
        // Probe.AddComponent<MeshRenderer>();
        // Probe.GetComponent<SphereCollider>().enabled = false;
        // Probe.GetComponent<Renderer>().enabled = true;
        // // Material m = new Material(Shader.Find("Standard"));
        // // m.SetOverrideTag("RenderType", "Transparent");
        // // m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
        // // m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        // // m.SetInt("_ZWrite", 0);
        // // m.DisableKeyword("_ALPHATEST_ON");
        // // m.EnableKeyword("_ALPHABLEND_ON");
        // // m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        // // m.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent;
        // // m.color = new Color(1, 1, 1, 0.1f);
        // // Probe.GetComponent<Renderer>().material = m;
        // Probe.GetComponent<Renderer>().material = ProbeMaterial;
        // Probe.AddComponent<LineRenderer>();
        // Probe.transform.localScale = 2 * Radius * Vector3.one;

        // _Radius = Radius;
    }

    private void DrawLineRenderer(){

        if(Probe.GetComponent<LineRenderer>() == null){
            Probe.AddComponent<LineRenderer>();
        }
        LineRenderer lineRenderer = Probe.GetComponent<LineRenderer>();

        if(!lineRenderer.enabled){
            lineRenderer.enabled = true;
        }
        lineRenderer.positionCount = 50;
        lineRenderer.startWidth = 0.001f;
        lineRenderer.endWidth = 0.001f;
        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;
        lineRenderer.material = LineRendererMaterial;
        lineRenderer.loop = true;

        for(int i = 0; i < lineRenderer.positionCount; i++){
            lineRenderer.SetPosition(i, p + new Vector3(
                Radius * Mathf.Cos(2 * Mathf.PI * i / lineRenderer.positionCount), 
                0, 
                Radius * Mathf.Sin(2 * Mathf.PI * i / lineRenderer.positionCount)));
        }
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

    void OnDrawGizmosSelected(){
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(p, 0.005f);

        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            Vector3 objOnPlane = SpaceGeometry.IntersectionPlaneRay(Vector3.up, p, obj.transform.position, Vector3.up);

            if(Vector3.Distance(objOnPlane, p) < this.Radius){
                Gizmos.color = Color.green;
            }else{
                Gizmos.color = Color.red;
            }
            Gizmos.DrawLine(objOnPlane, p);
        }
        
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
            Probe.transform.position = p;
            Probe.transform.rotation = Quaternion.LookRotation(projectedRay, Vector3.up);
        }else{
            // p = Probe.transform.position - Probe.transform.localScale.z/2 * Probe.transform.forward;
            Vector3 projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Vector3.up, p, Probe.transform.position - Probe.transform.localScale.z * Probe.transform.forward, Vector3.up);
            projectedRay = Vector3.Normalize(p - projectedOrigin);

            Probe.transform.position = p;
        }

        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            Vector3 objOnPlane = SpaceGeometry.IntersectionPlaneRay(Vector3.up, p, obj.transform.position, Vector3.up);

            if(Vector3.Distance(objOnPlane, p) < this.Radius){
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
        foreach(GameObject probeObj in ProbeObjects){
            if(probeObj.GetComponent<Renderer>() != null){
                probeObj.GetComponent<Renderer>().enabled = true;
            }
            
            Vector3 projectObjOnProjectedRay = SpaceGeometry.ProjectedPointOnRay(projectedRay, p, probeObj.transform.position);

            float distance = Vector3.Distance(p, probeObj.transform.position);
            // probeObj.transform.localPosition += Radius * (probeObj.transform.position - p);


            // ADD MAX (couper le cone)
            float heightOnCone = (-(this.Height/this.Radius) * distance + this.Height);
            heightOnCone = Mathf.Min(heightOnCone, (float)(CutOff * Height));
            probeObj.transform.localPosition += heightOnCone * Vector3.up;

            // probeObj.transform.localPosition += Radius * Mathf.Cos(distance * Mathf.PI / (2 * Radius)) * Vector3.up;     
            // probeObj.transform.localPosition += probeObj.transform.localScale.y * Vector3.up;  

            // probeObj.transform.localPosition += probeObj.transform.localScale.y/2 * Vector3.up;           
        }
    }


    public void AddInteraction(){
        NbInteraction++;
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
        Objects.Clear();
        DestroyProbeObjects();
        ProbeObjects.Clear();
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);

        Destroy(Probe);
        Probe = null;
    }

    public void SetOnMoveMode(){

        this.mode = Mode.MOVE;
        feedBackManager.IsDoHover = false;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);

        feedBackManager.layerMask &= ~(1 << LayerMask.NameToLayer("Objects"));

        SetProbeObjectCollide(false);
        // SetProbeObjectTransparentMaterial();
    }

    public void SetOnSelectMode(){
        feedBackManager.IsDoHover = true;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        SetProbeObjectCollide(true);
        SetProbeObjectSolidMaterial();

        PlaceMenu();

        

        this.mode = Mode.SELECT;

        feedBackManager.layerMask &= ~(1 << LayerMask.NameToLayer("Objects"));

       
    }

    public void PlaceMenu(){
        GameObject buttonCollection = GameObject.Find("Menu/ButtonCollection").gameObject;
        Transform Probe = this.Probe.transform;
        buttonCollection.transform.position = Probe.position + 
                                            buttonCollection.transform.right * (11.0f/8.0f) * this.Radius/2.0f + 
                                            Vector3.up * 0.15f;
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
                    AddInteraction();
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
                            AddInteraction();
                        }
                        break;

                    case Mode.SELECT:
                        if(feedBackManager.GameObjectHit != null && (feedBackManager.GameObjectHit.CompareTag("Object") || feedBackManager.GameObjectHit.CompareTag("ProbeObject") || feedBackManager.GameObjectHit.CompareTag("Table"))){
                            IsClickOnTable = isPressed;
                            TimeClickOnTable = 0.0f;
                        }  
                        break;

                    case Mode.ROTATE:
                        break;

                    case Mode.HIDE:
                        break;
                }
            }else{
                switch(this.mode){
                    case Mode.MOVE:
                        if(IsClickOnTable){
                            AddInteraction();
                            SetOnSelectMode();
                            IsClickOnTable = false;
                        }
                        break;

                    case Mode.SELECT:
                        
                        break;

                    case Mode.ROTATE:
                        break;

                    case Mode.HIDE:
                        break;
                }
                IsClickOnTable = isPressed;
                TimeClickOnTable = 0.0f;
            }
        }
    }

    public void SetOnRotateMode(){
        this.mode = Mode.ROTATE;
        GameObject buttonCollection = GameObject.Find("Menu/ButtonCollection").gameObject;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        feedBackManager.layerMask &= ~(1 << LayerMask.NameToLayer("Objects"));
    }
    
}
