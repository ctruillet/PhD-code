using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Utilities;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class vMirrorManager : MonoBehaviour, IMixedRealityInputActionHandler{
    public ExpeManagerOccultation expeManagerOccultation;
    public enum Mode{MOVE, ADJUST, SELECT, HIDE};
    public Mode mode = Mode.MOVE;
    public enum InteractionMode{Sync, Async};
    public InteractionMode interactionMode = InteractionMode.Async;

    public FeedBackManager feedBackManager;
    public Quaternion Hand = new Quaternion();
    private Quaternion RotationOfMirror = new Quaternion();
    public float Gain = 1.0f;
    public float DefaultDistanceFromRayOrigin = 0.5f;
    public Camera MirrorCamera;

    public GameObject Model;


    public int NbInteraction = 0;
    public bool isvMirrorMove = false;



    private void OnEnable(){

    }

    private void OnDisable(){
    }
    
    void Start(){
        MirrorCamera = GameObject.Find("vMirror/Camera").GetComponent<Camera>();
    }


    void Update(){
        switch(mode){
            case Mode.MOVE:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                UpdateHandTransform();
                MoveVMirror();
            break;

            case Mode.ADJUST:
                expeManagerOccultation.IsTechniqueIsInMovement = true;
                AdjustVMirror();
                break;
            
            case Mode.SELECT:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                break;
            
            case Mode.HIDE:
                expeManagerOccultation.IsTechniqueIsInMovement = false;
                break;
        }
    }

    private void UpdateHandTransform(){
        if (HandJointUtils.TryGetJointPose(TrackedHandJoint.Wrist, Handedness.Right, out MixedRealityPose joint)){
            Hand = joint.Rotation;
        }
    }

    private void MoveVMirror(){
        this.gameObject.transform.position = feedBackManager.Origin + DefaultDistanceFromRayOrigin * feedBackManager.Direction;

        Vector3 projectedOrigin = SpaceGeometry.IntersectionPlaneRay(Model.transform.up, Model.transform.position, feedBackManager.Origin, -Model.transform.up);
        Vector3 projectedHead = SpaceGeometry.IntersectionPlaneRay(Model.transform.up, Model.transform.position, CameraCache.Main.transform.position, -Model.transform.up);

        float distanceHandHead = Vector3.Magnitude(projectedOrigin - projectedHead);

        this.gameObject.transform.position = feedBackManager.Origin + (DefaultDistanceFromRayOrigin + Gain * distanceHandHead) * feedBackManager.Direction;

        // this.gameObject.transform.position = feedBackManager.Origin + DefaultDistanceFromRayOrigin * feedBackManager.Direction;

        Vector3 vMirrorProjectionOnModel = SpaceGeometry.IntersectionPlaneRay(Model.transform.up, Model.transform.position, this.gameObject.transform.position, -Model.transform.up);
        Vector3 vMirrorForward = ((vMirrorProjectionOnModel - this.gameObject.transform.position).normalized + (-feedBackManager.Direction).normalized).normalized;

        this.gameObject.transform.rotation = Quaternion.LookRotation(vMirrorForward, Vector3.up);
        RotationOfMirror = this.gameObject.transform.rotation;

        isvMirrorMove = true;

        if(interactionMode == InteractionMode.Sync){
            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.Wrist, Handedness.Right, out MixedRealityPose joint)){
                this.gameObject.transform.rotation = Quaternion.LookRotation(-joint.Forward, joint.Up);
            }
        }
    }

    private void AdjustVMirror(){
        if (HandJointUtils.TryGetJointPose(TrackedHandJoint.Wrist, Handedness.Right, out MixedRealityPose joint)){
            Quaternion rotationOffset = Hand * Quaternion.Inverse(joint.Rotation);
            this.gameObject.transform.rotation = RotationOfMirror * rotationOffset;
        }else{
            return;
        }
    }

    public void AddInteraction(){
        NbInteraction++;
    }
    public void ChangeMaterial(Material m){
        this.gameObject.transform.Find("View/Cadre").GetComponent<Renderer>().material = m;
    }

    public void Reset(){
        NbInteraction = 0;
        SetOnMoveMode();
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

    public void SetOnAdjustMode(){
        this.mode = Mode.ADJUST;
        feedBackManager.IsDoHover = false;

        // Ne pas afficher les buttons
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);

        feedBackManager.layerMask &=  ~(1 << LayerMask.NameToLayer("Objects"));
    }

    public void SetOnSelectMode(){
        feedBackManager.IsDoHover = true;

        // Afficher les buttons
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(true);

        if(this.interactionMode == InteractionMode.Sync){
            GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        }else{
            GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(true);
        }
        
        PlaceMenu();
        this.mode = Mode.SELECT;

        // Selection des Objects possible
        feedBackManager.layerMask |=  1 << LayerMask.NameToLayer("Objects");
    }

    public void PlaceMenu(){
        GameObject buttonCollection = GameObject.Find("Menu/ButtonCollection").gameObject;
        Transform vMirror = this.GetComponent<Transform>();
        buttonCollection.transform.position = vMirror.position - vMirror.right * (3.0f/4.0f) * vMirror.localScale.x;

        buttonCollection.transform.position = vMirror.position - Vector3.Cross(-Vector3.up, feedBackManager.Direction) * (3.0f/4.0f) * vMirror.localScale.x;
        buttonCollection.GetComponent<GridObjectCollection>().UpdateCollection();
    }

    public void OnActionEnded(BaseInputEventData eventData){
        Debug.Log("vMirror Action Ended " + eventData.MixedRealityInputAction.Description + " selectedObject " + eventData.selectedObject);
        if(eventData.MixedRealityInputAction.Description != "Select"){
            return;
        }

        switch(this.mode){
            case Mode.MOVE:
                break;
            case Mode.ADJUST:
                switch(interactionMode){
                    case InteractionMode.Sync:
                        break;
                    case InteractionMode.Async:
                        SetOnSelectMode();
                        break;
                    }
                break;
            case Mode.SELECT:
                break;

            case Mode.HIDE:
                break;
        }
    }

    public void OnActionStarted(BaseInputEventData eventData){
        Debug.Log("vMirror Action Ended " + eventData.MixedRealityInputAction.Description + " selectedObject " + eventData.selectedObject);
        if(eventData.MixedRealityInputAction.Description != "Select"){
            return;
        }
        switch(this.mode){
            case Mode.MOVE:
                AddInteraction();
                switch(interactionMode){
                    case InteractionMode.Sync:
                        SetOnSelectMode();
                        break;
                    case InteractionMode.Async:
                        SetOnAdjustMode();
                        break;
                }
                break;
            case Mode.ADJUST:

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
                        AddInteraction();

                        switch(interactionMode){
                            case InteractionMode.Sync:
                                SetOnSelectMode();
                                break;
                            case InteractionMode.Async:
                                SetOnAdjustMode();
                                break;
                        }

                        break;
                    case Mode.ADJUST:

                        break;
                    case Mode.SELECT:
                        break;

                    case Mode.HIDE:
                        break;
                }
            }else{
                switch(this.mode){
                    case Mode.MOVE:

                        break;
                    case Mode.ADJUST:
                        switch(interactionMode){
                            case InteractionMode.Sync:
                                break;
                            case InteractionMode.Async:
                                SetOnSelectMode();
                                break;
                        }
                        
                        break;
                    case Mode.SELECT:
                        break;

                    case Mode.HIDE:
                        break;
                }
            }
        }
    }

}
