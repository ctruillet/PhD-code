using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.Utilities;
using UnityEngine;
using UnityEngine.UIElements;

public class arPortalManager : MonoBehaviour{
    public ExpeManagerOccultation expeManagerOccultation;

    public enum Mode{MOVE, SELECT, HIDE};
    public Mode mode = Mode.MOVE;

    public FeedBackManager feedBackManager;
    public MouseManager mouseManager;

    public int NbInteraction = 0;
    // public bool isArPortalMove = false;
    public bool isFixedDistanceFromImpact = true;
    public float DistanceFromImpactPoint = 0.1f;
    public float DistanceFromOrigin = 0.1f;
    
    public float HeightFromRay = 0.05f;
    public bool isAlignToRay = true;

    // Camera
    public Camera ARPortalCamera;
    public float FoV = 60.0f;
    public Vector3 CameraOffset = new(0, 0.5f, 0);
    
    private Vector3 CameraReferencePosition;

    // Portal
    public GameObject ARPortal;
    public float SizeOfPortal = 0.15f;
    public float alpha = 0.3f;

    public bool IsClickOnTable = false;
    public float TimeClickOnTable = 0.0f;
    public float TimeThresholdMove = 0.5f;

    private void OnEnable(){
        // JoyConEventManager.buttonAction += OnButtonAction;
    }

    private void OnDisable(){
    }
    

    void Start(){
        
    }

    public void OnDrawGizmos(){
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(ARPortalCamera.transform.position, 0.001f);
        Gizmos.DrawRay(ARPortalCamera.transform.position, ARPortalCamera.transform.forward);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(feedBackManager.Origin, feedBackManager.Impact);
        Gizmos.DrawCube(feedBackManager.Impact, new Vector3(0.001f, 0.001f, 0.001f));

        Vector3 localImpact = ARPortal.transform.InverseTransformPoint(feedBackManager.Impact);
        localImpact = new Vector3(localImpact.x, localImpact.y, 0);

        float theta = ARPortalCamera.fieldOfView * Mathf.Deg2Rad / 2;
        float newX = - 2 * localImpact.x * Mathf.Tan(theta) * 0.01f;
        float newY = - 2 * localImpact.y * Mathf.Tan(theta) * 0.01f;
        Debug.Log($"newX {localImpact.x} newY {localImpact.y}");

        Vector3 newRay = ARPortalCamera.transform.right * newX + 
                         ARPortalCamera.transform.up * newY + 
                         ARPortalCamera.transform.forward * 0.01f;
        Debug.Log($"newRay {newRay}");
        

        RaycastHit hit;
        if(Physics.Raycast(ARPortalCamera.transform.position, newRay.normalized, out hit)){
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(hit.point, 0.001f);
            Gizmos.DrawRay(ARPortalCamera.transform.position, newRay.normalized);
        }else{
            Gizmos.color = Color.magenta;
            Gizmos.DrawRay(ARPortalCamera.transform.position, newRay.normalized);
        }
        

    }

    void Update(){
        ARPortal.transform.localScale = new Vector3(SizeOfPortal, SizeOfPortal, 0.001f);
        ARPortalCamera.fieldOfView = this.FoV;

        switch(mode){
            case Mode.MOVE:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                if(feedBackManager.GameObjectHit != null){
                    GetCameraReferencePosition();
                    PlaceArPortal();
                    MoveArPortalCamera();
                }else{
                    // isArPortalMove = false;
                }

                if(feedBackManager.GameObjectHit != null && feedBackManager.GameObjectHit.Equals(GameObject.Find("Consigne"))){
                    ARPortal.GetComponent<Renderer>().enabled = false;
                    ARPortal.transform.Find("Cadre").GetComponent<Renderer>().enabled = false;
                }else{
                    ARPortal.GetComponent<Renderer>().enabled = true;
                    ARPortal.transform.Find("Cadre").GetComponent<Renderer>().enabled = true;
                }

                break;
            case Mode.SELECT:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                // isArPortalMove = false;

                if(IsClickOnTable){
                    TimeClickOnTable += Time.deltaTime;

                    if(TimeClickOnTable > TimeThresholdMove){
                        SetOnMoveMode();
                    }
                }

                break;
            case Mode.HIDE:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                break;
        }

    }

    private void PlaceArPortal(){
        // isArPortalMove = true;
        Vector3 impactPoint = feedBackManager.Impact;

        Vector3 portalPosition;

        if(isFixedDistanceFromImpact){
            portalPosition = impactPoint - feedBackManager.Direction * DistanceFromImpactPoint;
            DistanceFromOrigin = Vector3.Distance(portalPosition, feedBackManager.Origin);
        }else{
            portalPosition = feedBackManager.Origin + feedBackManager.Direction * DistanceFromOrigin;
            DistanceFromImpactPoint = Vector3.Distance(portalPosition, feedBackManager.Impact);
        }
        
        ARPortal.transform.position = portalPosition;
        if(isAlignToRay){
            ARPortal.transform.rotation = Quaternion.LookRotation(feedBackManager.Direction, -Vector3.up);
        }else{
            ARPortal.transform.rotation = Quaternion.LookRotation(-Vector3.up, -feedBackManager.Direction);
        }
        
        ARPortal.transform.position -= ARPortal.transform.up * HeightFromRay;
    }

    public void ChangeMaterial(Material m){
         ARPortal.transform.Find("Cadre").GetComponent<Renderer>().material = m;
    }

    public void AddInteraction(){
        NbInteraction++;
    }

    public void Reset(){
        NbInteraction = 0;
        SetOnMoveMode();
        // vMirrorMenu.GetComponent<InteractableToggleCollection>().CurrentIndex = 1;
        ARPortal.GetComponent<Renderer>().enabled = true;
        ARPortal.transform.Find("Cadre").GetComponent<Renderer>().enabled = true;
        IsClickOnTable = false;
    }

    public void Hide(){
        this.mode = Mode.HIDE;
        this.gameObject.transform.position = 10 * Vector3.up;
        ARPortal.GetComponent<Renderer>().enabled = false;
        ARPortal.transform.Find("Cadre").GetComponent<Renderer>().enabled = false;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
    }


    public void SetOnMoveMode(){
        this.mode = Mode.MOVE;
        feedBackManager.IsDoHover = false;
        ARPortal.GetComponent<BoxCollider>().enabled = false;

        Material m = ARPortal.GetComponent<Renderer>().material;
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
         m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent;
        m.color = new Color(m.color.r, m.color.g, m.color.b, alpha);
        ARPortal.GetComponent<Renderer>().material = m;

        // Ne pas afficher les buttons
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);

        feedBackManager.layerMask &=  ~(1 << LayerMask.NameToLayer("Objects"));
    }

    public void SetOnSelectMode(){
        feedBackManager.IsDoHover = true;
        ARPortal.GetComponent<BoxCollider>().enabled = true;

        Material m = ARPortal.GetComponent<Renderer>().material;
        m.SetOverrideTag("RenderType", "");
        m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.One);
        m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.Zero);
        m.SetInt("_ZWrite", 1);
        m.DisableKeyword("_ALPHATEST_ON");
        m.DisableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = -1;
        m.color = new Color(m.color.r, m.color.g, m.color.b, 1);
        ARPortal.GetComponent<Renderer>().material = new Material(m);

        // Afficher les buttons
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        PlaceMenu();
        this.mode = Mode.SELECT;

       feedBackManager.layerMask |=  1 << LayerMask.NameToLayer("Objects");
    }

    public void PlaceMenu(){
        GameObject buttonCollection = GameObject.Find("Menu/ButtonCollection").gameObject;
        buttonCollection.transform.position = ARPortal.transform.position - ARPortal.transform.right * (3.0f/4.0f) * ARPortal.transform.localScale.x;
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
                    AddInteraction();
                    SetOnSelectMode();
                }
                break;
            case Mode.SELECT:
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
                            AddInteraction();
                            SetOnSelectMode();
                        }
                        break;

                    case Mode.SELECT:
                        if( feedBackManager.GameObjectHit != null &&  
                            (feedBackManager.GameObjectHit.CompareTag("Object") || feedBackManager.GameObjectHit.CompareTag("Table"))){
                            IsClickOnTable = isPressed;
                            TimeClickOnTable = 0.0f;
                        }  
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

                    case Mode.HIDE:

                        break;
                }
                IsClickOnTable = isPressed;
                TimeClickOnTable = 0.0f;

            }
        }
    }

    private void GetCameraReferencePosition(){
        CameraReferencePosition = feedBackManager.Impact + 
                                CameraOffset.x * Vector3.Cross(feedBackManager.ProjectedDirection, Vector3.up) +
                                CameraOffset.y * Vector3.up + 
                                CameraOffset.z * feedBackManager.ProjectedDirection;
    }

    public void MoveArPortalCamera(){
        // Position de la camera pour le mode 2D
        ARPortalCamera.transform.position = CameraReferencePosition;
        ARPortalCamera.transform.rotation = Quaternion.LookRotation(
            (feedBackManager.Impact - ARPortalCamera.transform.position).normalized, 
            feedBackManager.ProjectedDirection);
        
        
    }
}
