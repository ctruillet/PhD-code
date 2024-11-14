using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Utilities;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class ARMirrorManager : MonoBehaviour, IMixedRealityInputActionHandler{
    public ExpeManagerOccultation expeManagerOccultation;
    public enum PlacementMode {Free, SemiAutomatic};
    public PlacementMode placementMode = PlacementMode.Free;

    public enum Mode{MOVE, SELECT, ROTATE, ADJUST, HIDE};
    public Mode mode = Mode.MOVE;

    public float distanceFromImpactPoint = 0.5f;
    public float heightFromImpactPoint = 0.3f;
    public float TimeThresholdAdjust = 0.5f;
    public float TimeThresholdMove = 0.5f;

    public FeedBackManager feedBackManager;
    public MouseManager mouseManager;

    public Camera MirrorCamera;

    public int NbInteraction = 0;
    public int NbRotation = 0;

    public bool isvMirrorMove = false;
    public bool isvMirrorRotate = false;
    private Vector3 Rotation;
    private Quaternion RotationOfMirror = new Quaternion();
    public Quaternion Hand = new Quaternion();
    public float TimeClickOnMirror = 0.0f;
    public float TimeClickOnTable = 0.0f;
    public bool IsClickOnMirror = false;
    public bool IsClickOnTable = false;
    public bool WasInAdjustMode = false;


    // public bool IsMirrorInMovement = false;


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
        MirrorCamera = GameObject.Find("ARMirror/Camera").GetComponent<Camera>();
        Rotation = this.gameObject.transform.rotation.eulerAngles;
    }


    void Update(){
        switch (mode){
            case Mode.MOVE:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                UpdateHandTransform();
                feedBackManager.IsDoHover = false;
                switch(placementMode){
                    case PlacementMode.Free:
                        this.GetComponent<MoveAxisConstraint>().enabled = false;
                        break;
                    case PlacementMode.SemiAutomatic:
                        this.GetComponent<MoveAxisConstraint>().enabled = true;
                        if(feedBackManager.GameObjectHit != null && !feedBackManager.isImpactMirror && feedBackManager.GameObjectHit.CompareTag("Table")){
                            PlaceVMirror();
                        }else{
                            // IsOrientationChanged();
                        }
                        break;
                }
                break;
            case Mode.ROTATE:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                feedBackManager.IsDoHover = false;
                

                break;
            case Mode.ADJUST:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                feedBackManager.IsDoHover = false;
                AdjustARMirror();
                break;
                
            case Mode.SELECT:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                UpdateHandTransform();
                isvMirrorMove = false;
                if(feedBackManager.isImpactMirror){
                    if(IsClickOnMirror) {
                        TimeClickOnMirror += Time.deltaTime;
                        
                        if(TimeClickOnMirror > TimeThresholdAdjust){
                            SetOnAdjustMode();
                        }
                    }
                }else{
                    if(IsClickOnTable){
                        TimeClickOnTable += Time.deltaTime;

                        if(TimeClickOnTable > TimeThresholdMove){
                            SetOnMoveMode();
                        }
                    }
                }
                
                break;
            case Mode.HIDE:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                // Hide();
                break;
        }
    }

    private void PlaceVMirror(){
        Vector3 impactPoint = Vector3.zero;
        if(feedBackManager.isImpactMirror){
            impactPoint = feedBackManager.ImpactPointInMirror;
        }else{
            impactPoint = feedBackManager.Impact;
        }
        
        Vector3 projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Vector3.up, impactPoint, feedBackManager.Origin, Vector3.up);
        
        Vector3 projectedRay = Vector3.Normalize(impactPoint - projectedOrigin);

        Vector3 p = impactPoint + distanceFromImpactPoint * projectedRay + heightFromImpactPoint * Vector3.up;

        this.gameObject.transform.position = p;

        Vector3 vMirrorForward = ((impactPoint - this.gameObject.transform.position).normalized + (Camera.main.transform.position - this.gameObject.transform.position).normalized).normalized;

        this.gameObject.transform.rotation = Quaternion.LookRotation(vMirrorForward, Vector3.up);

        isvMirrorMove = true;
        Rotation = this.gameObject.transform.rotation.eulerAngles;
        RotationOfMirror = this.transform.rotation; 


    }

    private void UpdateHandTransform(){
        if (HandJointUtils.TryGetJointPose(TrackedHandJoint.Wrist, Handedness.Right, out MixedRealityPose joint)){
            Hand = joint.Rotation;
        }
    }

    private void AdjustARMirror(){
        if (HandJointUtils.TryGetJointPose(TrackedHandJoint.Wrist, Handedness.Right, out MixedRealityPose joint)){
            // Quaternion rotationOffset = Hand * Quaternion.Inverse(joint.Rotation);
            // this.gameObject.transform.rotation = RotationOfMirror * rotationOffset;
            this.gameObject.transform.rotation = RotationOfMirror * Hand * Quaternion.Inverse(joint.Rotation);
        }else{
            return;
        }
    }

    public void AddInteraction(){
        NbInteraction++;
    }

    public void CheckRotation(){
        if(Rotation != this.gameObject.transform.rotation.eulerAngles){
            NbRotation++;
            isvMirrorRotate = true;
            Rotation = this.gameObject.transform.rotation.eulerAngles;
        }
    }

    public void ChangeMaterial(Material m){
        this.gameObject.transform.Find("View/Cadre").GetComponent<Renderer>().material = m;
    }

    public void Reset(){
        NbInteraction = 0;
        NbRotation = 0;
        WasInAdjustMode = false;
        SetOnMoveMode();
        // vMirrorMenu.GetComponent<InteractableToggleCollection>().CurrentIndex = 1;
        this.gameObject.transform.Find("View").GetComponent<Renderer>().enabled = true;
        this.gameObject.transform.Find("View/Cadre").GetComponent<Renderer>().enabled = true;
        GameObject.Find("Menu/ButtonCollection/Rotate Button").GetComponent<ButtonConfigHelper>().MainLabelText = "Rotate";
    }

    public void Hide(){
        this.mode = Mode.HIDE;
        this.gameObject.transform.position = 10 * Vector3.up;
        this.gameObject.transform.Find("View").GetComponent<Renderer>().enabled = false;
        this.gameObject.transform.Find("View/Cadre").GetComponent<Renderer>().enabled = false;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
    }


    public void SetOnMoveMode(){
        this.mode = Mode.MOVE;
        feedBackManager.IsDoHover = false;

        // Ne pas afficher les buttons
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);

        feedBackManager.layerMask &=  ~(1 << LayerMask.NameToLayer("Objects"));
    }

    public void SetOnRotateMode(){
        this.mode = Mode.ROTATE;
        this.GetComponent<ObjectManipulator>().enabled = true;
        feedBackManager.IsDoHover = true;

        // Ne pas afficher les buttons
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);

        feedBackManager.layerMask &=  ~(1 << LayerMask.NameToLayer("Objects"));
    }

    public void SetOnAdjustMode(){
        this.mode = Mode.ADJUST;
        this.GetComponent<ObjectManipulator>().enabled = true;
        feedBackManager.IsDoHover = true;

        // Ne pas afficher les buttons
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);

        feedBackManager.layerMask &=  ~(1 << LayerMask.NameToLayer("Objects"));
    }

    public void SetOnSelectMode(){
        
        this.GetComponent<ObjectManipulator>().enabled = false;
        feedBackManager.IsDoHover = true;

        // Afficher les buttons
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        // GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(true);
        PlaceMenu();
        this.mode = Mode.SELECT;

        feedBackManager.layerMask |=  1 << LayerMask.NameToLayer("Objects");
    }

    public void PlaceMenu(){
        GameObject buttonCollection = GameObject.Find("Menu/ButtonCollection").gameObject;
        Transform arMirror = this.transform;
        buttonCollection.transform.position = arMirror.position + buttonCollection.transform.right * (7.0f/8.0f) * arMirror.localScale.x;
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
            case Mode.ROTATE:

                break;
            case Mode.SELECT:
                break;

            case Mode.HIDE:
                break;
        }
        
    }

    public void OnButtonAction(JoyConButton button, bool isPressed){
        Debug.Log($"OnButtonAction {this.ToString()} {isPressed}");
        if(button.Equals(JoyConButton.Right)){
            
            if(isPressed){
                switch(this.mode){
                    case Mode.MOVE:
                        if(feedBackManager.GameObjectHit != null && (feedBackManager.GameObjectHit.CompareTag("Object") || feedBackManager.GameObjectHit.CompareTag("Table"))){
                            AddInteraction();
                            SetOnSelectMode();
                        }
                        break;
                    case Mode.ROTATE:

                        break;
                    case Mode.SELECT:
                        if(feedBackManager.GameObjectHit != null && feedBackManager.isImpactMirror){
                            IsClickOnMirror = isPressed;
                            TimeClickOnMirror = 0.0f;
                        }

                        if(feedBackManager.GameObjectHit != null && !feedBackManager.isImpactMirror && (feedBackManager.GameObjectHit.CompareTag("Object") || feedBackManager.GameObjectHit.CompareTag("Table"))){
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
                IsClickOnMirror = isPressed;
                // IsClickOnTable = isPressed;

                switch(this.mode){
                    case Mode.MOVE:
                        if(IsClickOnTable){
                            AddInteraction();
                            SetOnSelectMode();
                            IsClickOnTable = false;
                        }
                        break;

                    case Mode.ROTATE:
                        break;

                    case Mode.SELECT:
                        
                        break;

                    case Mode.ADJUST:
                        AddInteraction();
                        WasInAdjustMode = true;
                        SetOnSelectMode();
                        break;

                    case Mode.HIDE:
                        break;
                }
                TimeClickOnMirror = 0.0f;
                TimeClickOnTable = 0.0f;
            }
        }
    }

}
