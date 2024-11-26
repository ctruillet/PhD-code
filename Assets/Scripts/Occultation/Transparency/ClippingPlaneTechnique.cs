using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Utilities;
using Unity.VisualScripting;
using UnityEngine;

public class ClippingPlaneTechnique : MonoBehaviour, IMixedRealityInputActionHandler{
    public ExpeManagerOccultation expeManagerOccultation;
    public List<GameObject> NonTransparentObjects = new List<GameObject>();
    public FeedBackManager feedBackManager;

    private Vector3 projectedRay;

    public GameObject ClippingPlane;
    private Vector3 ClippingPlanePosition;

    public MouseManager mouseManager;
    public enum InteractionMode{POINT, SLIDER};
    // public InteractionMode interactionMode = InteractionMode.SLIDER;
    public enum Mode{MOVE, SELECT, ADJUST, HIDE};
    public Mode mode = Mode.MOVE;
    [Range(0.01f, 1f)]
    public float Width = 0.5f;
    private float _Width = 0.5f;
    public float DefaultWidth = 0.5f;
    public int NbInteraction = 0;

    public bool IsClickOnTable = false;
    public float TimeClickOnTable = 0.0f;
    public float TimeThresholdMove = 0.5f;

    public Transform Model;

    public GameObject ClippingPlaneSlider;

    // public bool IsProbeInMouvement = true;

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
        _Width = Width;
        this.NonTransparentObjects.Clear();
        ClippingPlane.SetActive(false);

        
    }

    public void OnDrawGizmosSelected(){
        Vector3 impactPoint = feedBackManager.Impact;

        Vector3 projectedImpact, projectedOrigin, projectedRay;
        projectedImpact = feedBackManager.Impact;
        // projectedImpact = SpaceGeometry.IntersectionPlaneRay(Vector3.up, Model.position, feedBackManager.Origin, feedBackManager.Direction);
        projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Vector3.up, projectedImpact, feedBackManager.Origin, Vector3.up);
        projectedRay = Vector3.Normalize(projectedImpact - projectedOrigin);
        projectedRay = ClippingPlane.transform.forward;

        Gizmos.color = Color.magenta;
        Gizmos.DrawSphere(projectedOrigin, 0.01f);
        Gizmos.DrawCube(projectedImpact, new Vector3(0.005f,0.005f,0.005f));

        
        Gizmos.color = new Color(0, 1, 0, 0.5f);
        Gizmos.DrawCube(impactPoint, new Vector3(0.001f, 0.001f, 0.001f));
        Gizmos.DrawLine(impactPoint + 1*projectedRay, impactPoint - 1*projectedRay);   

        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){

            Vector3 objOnPlane = SpaceGeometry.IntersectionPlaneRay(Vector3.up, projectedImpact, obj.transform.position, Vector3.up);

            Vector3 projectObjOnProjectedRay = SpaceGeometry.ProjectedPointOnRay(projectedRay, projectedImpact, obj.transform.position);

            if(obj.GetComponent<Renderer>() == null){
                if( Vector3.Distance(projectedOrigin, projectObjOnProjectedRay) > Vector3.Distance(projectedOrigin, projectedImpact) && Vector3.Distance(projectObjOnProjectedRay, objOnPlane) < Width/2){
                    Gizmos.color = Color.green;
                    Gizmos.DrawLine(objOnPlane, projectObjOnProjectedRay);
                    Gizmos.DrawCube(objOnPlane, new Vector3(0.005f, 0.005f, 0.005f));
                }else{
                    Gizmos.color = Color.green;
                    Gizmos.DrawLine(objOnPlane, projectObjOnProjectedRay);
                    Gizmos.DrawCube(objOnPlane, new Vector3(0.005f, 0.005f, 0.005f));
                }
            }else{
                Vector3 bounds1 = obj.transform.position + obj.transform.lossyScale.x/2 * obj.transform.right + obj.transform.lossyScale.z/2 * obj.transform.forward;
                Vector3 bounds2 = obj.transform.position + obj.transform.lossyScale.x/2 * obj.transform.right - obj.transform.lossyScale.z/2 * obj.transform.forward;
                Vector3 bounds3 = obj.transform.position - obj.transform.lossyScale.x/2 * obj.transform.right + obj.transform.lossyScale.z/2 * obj.transform.forward;
                Vector3 bounds4 = obj.transform.position - obj.transform.lossyScale.x/2 * obj.transform.right - obj.transform.lossyScale.z/2 * obj.transform.forward;

                
                Vector3[] projectedCorners = new Vector3[4];
                projectedCorners[0] = SpaceGeometry.ProjectedPointOnRay(projectedRay, projectedImpact, bounds1);
                projectedCorners[1] = SpaceGeometry.ProjectedPointOnRay(projectedRay, projectedImpact, bounds2);
                projectedCorners[2] = SpaceGeometry.ProjectedPointOnRay(projectedRay, projectedImpact, bounds3);
                projectedCorners[3] = SpaceGeometry.ProjectedPointOnRay(projectedRay, projectedImpact, bounds4);

                if(Vector3.Distance(projectedOrigin, projectedCorners[0]) > Vector3.Distance(projectedOrigin, projectedImpact)){
                    Gizmos.color = Color.red;
                }else{
                    Gizmos.color = Color.green;
                }    
                Gizmos.DrawLine(bounds1, projectedCorners[0]);   

                if(Vector3.Distance(projectedOrigin, projectedCorners[1]) > Vector3.Distance(projectedOrigin, projectedImpact)){
                    Gizmos.color = Color.red;
                }else{
                    Gizmos.color = Color.green;
                }
                Gizmos.DrawLine(bounds2, projectedCorners[1]);

                if(Vector3.Distance(projectedOrigin, projectedCorners[2]) > Vector3.Distance(projectedOrigin, projectedImpact)){
                    Gizmos.color = Color.red;
                }else{
                    Gizmos.color = Color.green;
                }
                Gizmos.DrawLine(bounds3, projectedCorners[2]);

                if(Vector3.Distance(projectedOrigin, projectedCorners[3]) > Vector3.Distance(projectedOrigin, projectedImpact)){
                    Gizmos.color = Color.red;
                }else{
                    Gizmos.color = Color.green;
                }
                Gizmos.DrawLine(bounds4, projectedCorners[3]);   

                Gizmos.color = Color.blue;

                Gizmos.DrawLine(bounds1, bounds2);
                Gizmos.DrawLine(bounds2, bounds3);
                Gizmos.DrawLine(bounds3, bounds4);
                Gizmos.DrawLine(bounds4, bounds1);
                Gizmos.DrawLine(bounds1, bounds3);

                
                if((Vector3.Distance(projectedOrigin, projectedCorners[0]) > Vector3.Distance(projectedOrigin, projectedImpact) &&
                    Vector3.Distance(projectedOrigin, projectedCorners[1]) > Vector3.Distance(projectedOrigin, projectedImpact) &&
                    Vector3.Distance(projectedOrigin, projectedCorners[2]) > Vector3.Distance(projectedOrigin, projectedImpact) &&
                    Vector3.Distance(projectedOrigin, projectedCorners[3]) > Vector3.Distance(projectedOrigin, projectedImpact)) && 
                    Vector3.Distance(projectObjOnProjectedRay, objOnPlane) < Width/2){

                    Gizmos.color = Color.red;
                    Gizmos.DrawLine(objOnPlane, projectObjOnProjectedRay);
                    Gizmos.DrawCube(objOnPlane, new Vector3(0.005f, 0.005f, 0.005f));
                    // foreach(Vector3 corner in projectedCorners){
                    //     Gizmos.DrawSphere(corner, 0.003f);
                    // }
                }else{
                    Gizmos.color = Color.green;
                    Gizmos.DrawLine(objOnPlane, projectObjOnProjectedRay);
                    Gizmos.DrawCube(objOnPlane, new Vector3(0.005f, 0.005f, 0.005f));
                    foreach(Vector3 corner in projectedCorners){
                        Gizmos.DrawSphere(corner, 0.003f);
                    }
                }
                
            }
        }
    }

    void Update(){
        ClippingPlane.transform.localScale = new Vector3(Width, Width, 0.0001f);
        switch(mode){
            case Mode.MOVE:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                if(feedBackManager.GameObjectHit != null && (feedBackManager.GameObjectHit.CompareTag("Object") || feedBackManager.GameObjectHit.CompareTag("Table"))){
                    this.NonTransparentObjects.Clear();
                    GetObjects(useImpactPoint: true);
                    SetTransparentObjectsUnCollide(true);
                    SetTransparentObjectsRender(true);
                    ClippingPlane.SetActive(true);
                    PlaceClippingPlane();
                    DrawLineRenderer(useImpactPoint: true);
                }else{
                    ClippingPlane.SetActive(false);
                }
                           
                break;

            case Mode.SELECT:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                SetTransparentObjectsUnCollide(true);
                SetTransparentObjectsRender(true);
                if(_Width != Width){
                    _Width = Width;
                    GetObjects(useImpactPoint: false);
                    SetTransparentObjectsUnCollide(true);
                    SetTransparentObjectsRender(true);
                }
                ClippingPlane.SetActive(true);
                DrawLineRenderer(useImpactPoint: false);

                if(IsClickOnTable){
                    TimeClickOnTable += Time.deltaTime;

                    if(TimeClickOnTable > TimeThresholdMove){
                        SetOnMoveMode();
                    }
                }
                break;

            case Mode.ADJUST:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                this.NonTransparentObjects.Clear();
                GetObjects(useImpactPoint: false);
                SetTransparentObjectsUnCollide(true);
                SetTransparentObjectsRender(true);
                ClippingPlane.SetActive(true);
                DrawLineRenderer(useImpactPoint: false);
                break;

            case Mode.HIDE:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                LineRenderer lineRenderer = ClippingPlane.GetComponent<LineRenderer>();
                if(lineRenderer.enabled){
                    lineRenderer.enabled = false;
                }
                break;
        }
    }

    public void Reset(){
        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            if(obj.GetComponent<Renderer>() == null){
                obj.GetComponent<Collider>().enabled = false;
            }

            if(obj.GetComponent<Collider>() == null){
                obj.GetComponent<Collider>().enabled = true;
            }
        }
        this.NonTransparentObjects.Clear();
        SetOnMoveMode();
        this.NbInteraction = 0;
        this.ClippingPlane.SetActive(false);
        // IsProbeInMouvement = true;
        GameObject.Find("Menu/ButtonCollection/Rotate Button").GetComponent<ButtonConfigHelper>().MainLabelText = "Adjust";
        IsClickOnTable = false;
    }

    public void Hide(){
        this.mode = Mode.HIDE;
        
        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            if(obj.GetComponent<Renderer>() == null){
                continue;
            }

            obj.GetComponent<Renderer>().enabled = false;
        }
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        ClippingPlane.SetActive(false);
    }

    private void SetTransparentObjectsRender(bool b){
        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            if(obj.GetComponent<Renderer>() == null){
                continue;
            }

            if(NonTransparentObjects.Contains(obj)){
                obj.GetComponent<Renderer>().enabled = b;
            }else{
                obj.GetComponent<Renderer>().enabled = !b;
            }
        }
    }

    private void SetTransparentObjectsUnCollide(bool b){
        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            if(obj.GetComponent<Collider>() == null){
                continue;
            }

            if(NonTransparentObjects.Contains(obj)){
                obj.GetComponent<Collider>().enabled = b;
            }else{
                obj.GetComponent<Collider>().enabled = !b;
            }
        }
    }

    private void PlaceClippingPlane(){
        // Vector3 projectedImpact = SpaceGeometry.IntersectionPlaneRay(Vector3.up, Model.position, feedBackManager.Origin, feedBackManager.Direction);
        Vector3 projectedImpact = feedBackManager.Impact;
        Vector3 projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Vector3.up, projectedImpact, feedBackManager.Origin, Vector3.up);
        projectedRay = Vector3.Normalize(projectedImpact - projectedOrigin);

        ClippingPlane.transform.position = projectedImpact;
        // ClippingPlane.transform.rotation = Quaternion.LookRotation(projectedRay, Vector3.up);
        ClippingPlane.transform.rotation = Quaternion.LookRotation(Model.transform.forward, Vector3.up);
    }

    private void DrawLineRenderer(bool useImpactPoint){
        LineRenderer lineRenderer = ClippingPlane.GetComponent<LineRenderer>();
        if(!lineRenderer.enabled){
            lineRenderer.enabled = true;
        }
        Vector3 projectedImpact, projectedOrigin, projectedRay;
        if(useImpactPoint){
            projectedImpact = feedBackManager.Impact;
            // projectedImpact = SpaceGeometry.IntersectionPlaneRay(Vector3.up, Model.position, feedBackManager.Origin, feedBackManager.Direction);
            projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Vector3.up, projectedImpact, feedBackManager.Origin, Vector3.up);
            projectedRay = Vector3.Normalize(projectedImpact - projectedOrigin);
        }else{
            projectedImpact = ClippingPlane.transform.position;
            projectedOrigin = ClippingPlane.transform.position - ClippingPlane.transform.forward;
            projectedRay = Vector3.Normalize(projectedImpact - projectedOrigin);
        }

        lineRenderer.positionCount = 4;
        Vector3 p1 = projectedImpact + ClippingPlane.transform.right * Width/2 + projectedRay * 0.01f;
        Vector3 p2 = projectedImpact + ClippingPlane.transform.right * Width/2;
        Vector3 p3 = projectedImpact - ClippingPlane.transform.right * Width/2;
        Vector3 p4 = projectedImpact - ClippingPlane.transform.right * Width/2 + projectedRay * 0.01f;
        lineRenderer.SetPosition(0, p1);
        lineRenderer.SetPosition(1, p2);
        lineRenderer.SetPosition(2, p3);
        lineRenderer.SetPosition(3, p4);


    }

    private void GetObjects(bool useImpactPoint){
        Vector3 p;
        Vector3 projectedImpact, projectedOrigin, projectedRay;
        if(useImpactPoint){
            p = feedBackManager.Impact;
            projectedRay = ClippingPlane.transform.forward;
            projectedImpact = feedBackManager.Impact;
            // projectedImpact = SpaceGeometry.IntersectionPlaneRay(Vector3.up, Model.position, feedBackManager.Origin, feedBackManager.Direction);
            projectedOrigin = SpaceGeometry.ProjectedPointOnRay(projectedRay, projectedImpact, SpaceGeometry.IntersectionPlaneRay(Vector3.up, projectedImpact, feedBackManager.Origin, Vector3.up));
            
        }else{
            p = ClippingPlane.transform.position;
            projectedImpact = ClippingPlane.transform.position;
            projectedOrigin = ClippingPlane.transform.position - ClippingPlane.transform.forward;
            projectedRay = Vector3.Normalize(projectedImpact - projectedOrigin);
        }
        


        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){

            Vector3 objOnPlane = SpaceGeometry.IntersectionPlaneRay(Vector3.up, projectedImpact, obj.transform.position, Vector3.up);

            Vector3 projectObjOnProjectedRay = SpaceGeometry.ProjectedPointOnRay(projectedRay, projectedImpact, obj.transform.position);

            if(obj.GetComponent<Renderer>() == null){
                if( Vector3.Distance(projectedOrigin, projectObjOnProjectedRay) > Vector3.Distance(projectedOrigin, projectedImpact) && Vector3.Distance(projectObjOnProjectedRay, objOnPlane) < Width/2){
                    this.NonTransparentObjects.Add(obj);
                }
            }else{
                Vector3 bounds1 = obj.transform.position + obj.transform.lossyScale.x/2 * obj.transform.right + obj.transform.lossyScale.z/2 * obj.transform.forward;
                Vector3 bounds2 = obj.transform.position + obj.transform.lossyScale.x/2 * obj.transform.right - obj.transform.lossyScale.z/2 * obj.transform.forward;
                Vector3 bounds3 = obj.transform.position - obj.transform.lossyScale.x/2 * obj.transform.right + obj.transform.lossyScale.z/2 * obj.transform.forward;
                Vector3 bounds4 = obj.transform.position - obj.transform.lossyScale.x/2 * obj.transform.right - obj.transform.lossyScale.z/2 * obj.transform.forward;
                
                Vector3[] projectedCorners = new Vector3[4];
                projectedCorners[0] = SpaceGeometry.ProjectedPointOnRay(projectedRay, projectedImpact, bounds1);
                projectedCorners[1] = SpaceGeometry.ProjectedPointOnRay(projectedRay, projectedImpact, bounds2);
                projectedCorners[2] = SpaceGeometry.ProjectedPointOnRay(projectedRay, projectedImpact, bounds3);
                projectedCorners[3] = SpaceGeometry.ProjectedPointOnRay(projectedRay, projectedImpact, bounds4);

                if((Vector3.Distance(projectedOrigin, projectedCorners[0]) > Vector3.Distance(projectedOrigin, projectedImpact) &&
                    Vector3.Distance(projectedOrigin, projectedCorners[1]) > Vector3.Distance(projectedOrigin, projectedImpact) &&
                    Vector3.Distance(projectedOrigin, projectedCorners[2]) > Vector3.Distance(projectedOrigin, projectedImpact) &&
                    Vector3.Distance(projectedOrigin, projectedCorners[3]) > Vector3.Distance(projectedOrigin, projectedImpact)) && 
                    Vector3.Distance(projectObjOnProjectedRay, objOnPlane) < Width/2){
                    this.NonTransparentObjects.Add(obj);
                }
            }
        }
    }
    public void AddInteraction(){
        NbInteraction++;
    }

    public void SetActive(bool active) {
        gameObject.SetActive(active);
        ClippingPlane.SetActive(active);
    }

    public void SetOnMoveMode(){
        Debug.Log($"Set ClippingPlane in Move mode");
        SetTransparentObjectsUnCollide(false);
        this.mode = Mode.MOVE;
        feedBackManager.IsDoHover = false;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        ClippingPlaneSlider.SetActive(false);

        feedBackManager.layerMask &=  ~(1 << LayerMask.NameToLayer("Objects"));
        // ToDo
    }

    public void SetOnSelectMode(){
        Debug.Log($"Set ClippingPlane in Select mode");
        SetTransparentObjectsUnCollide(true);
        
        feedBackManager.IsDoHover = true;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        ClippingPlaneSlider.SetActive(false);

        feedBackManager.layerMask |=  1 << LayerMask.NameToLayer("Objects");
        this.mode = Mode.SELECT;
        PlaceMenu();
    }

    public void PlaceMenu(){
        GameObject buttonCollection = GameObject.Find("Menu/ButtonCollection").gameObject;
        Transform ClippingPlane = this.ClippingPlane.transform;
        buttonCollection.transform.position = ClippingPlane.position + 
                                                ClippingPlane.right * (9.0f/8.0f) * this.Width/2.0f +
                                                ClippingPlane.up * 0.1f;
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
                
                SetTransparentObjectsUnCollide(false);

                if(feedBackManager.GameObjectHit != null && (feedBackManager.GameObjectHit.CompareTag("Object") || feedBackManager.GameObjectHit.CompareTag("Table"))){
                    AddInteraction();
                    SetOnSelectMode();
                }


                break;

            case Mode.SELECT:
                break;

            case Mode.ADJUST:
                break;

            case Mode.HIDE:
                break;
        }
    }

    public void OnButtonAction(JoyConButton button, bool isPressed){
        Debug.Log($"ClippingPlane Button Action {button} ({isPressed}) - {this.mode}");
        if(button.Equals(JoyConButton.Right)){
            if(isPressed){
                switch(this.mode){
                    case Mode.MOVE:
                        // SetOnMoveMode();
                        
                        // SetTransparentObjectsUnCollide(false);

                        if(feedBackManager.GameObjectHit != null && (feedBackManager.GameObjectHit.CompareTag("Object") || feedBackManager.GameObjectHit.CompareTag("Table"))){
                            SetOnSelectMode();
                            AddInteraction();
                        }
                        break;

                    case Mode.SELECT:
                        if(feedBackManager.GameObjectHit != null && (feedBackManager.GameObjectHit.CompareTag("Object") || feedBackManager.GameObjectHit.CompareTag("Table"))){
                            IsClickOnTable = isPressed;
                            TimeClickOnTable = 0.0f;
                        }  
                        break;

                    case Mode.ADJUST:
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

                    case Mode.ADJUST:
                        break;

                    case Mode.HIDE:
                        break;
                }
                IsClickOnTable = isPressed;
                TimeClickOnTable = 0.0f;
            }
        }
    }

    public void SetOnAdjustMode(){
        ClippingPlanePosition = ClippingPlane.transform.position;
        this.mode = Mode.ADJUST;
        ClippingPlaneSlider.SetActive(true);
        ClippingPlaneSlider.GetComponent<PinchSlider>().SliderValue = 0.5f;
        GameObject buttonCollection = GameObject.Find("Menu/ButtonCollection").gameObject;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        ClippingPlaneSlider.transform.position = buttonCollection.transform.position;
        feedBackManager.layerMask &=  ~(1 << LayerMask.NameToLayer("Objects"));
    }

    public void AdjustClippingPlane(float newValue){
        this.ClippingPlane.transform.position = ClippingPlanePosition + ClippingPlane.transform.forward * (newValue-0.5f)/10;
    }
}
