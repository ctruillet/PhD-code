using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using UnityEngine;
using UnityEngine.UIElements;

public class MouseManager : MonoBehaviour,
    IMixedRealityInputActionHandler{
    public bool isLeftClick = false;
    public bool isRightClick = false;
    public bool isMiddleClick = false;
    public bool isHandClick = false;

    private void OnEnable(){
        // Instruct Input System that we would like to receive all input events of type
        CoreServices.InputSystem?.RegisterHandler<IMixedRealityInputActionHandler>(this);
    }

    private void OnDisable(){
        // This component is being destroyed
        CoreServices.InputSystem?.UnregisterHandler<IMixedRealityInputActionHandler>(this);
    }

    void Start(){
    }

    void Update(){

        if(Input.GetMouseButtonDown(0)){
            isLeftClick = true;
            Debug.Log("Left Click");
        }else if(Input.GetMouseButtonDown(1)){
            isRightClick = true;

        }else if(Input.GetMouseButtonDown(2)){
            isMiddleClick = true;
        }else if(Input.GetKeyDown(KeyCode.H)){
            isHandClick = true;
        }

        if(Input.GetMouseButtonUp(0)){
            isLeftClick = false;
            Debug.Log("End Left Click");
        }else if(Input.GetMouseButtonUp(1)){
            isRightClick = false;

        }else if(Input.GetMouseButtonUp(2)){
            isMiddleClick = false;
        }else if(Input.GetKeyUp(KeyCode.H)){
            isHandClick = false;
        }
    }

    
    public void OnActionEnded(BaseInputEventData eventData){
        // Debug.Log("Action Ended" + eventData.MixedRealityInputAction.Description);
        if(eventData.MixedRealityInputAction.Description == "Select"){
            isHandClick = false;
        }
    }

    public void OnActionStarted(BaseInputEventData eventData){
        // Debug.Log("Action Started" + eventData.MixedRealityInputAction.Description);
        if(eventData.MixedRealityInputAction.Description == "Select"){
            isHandClick = true;
        }
    }
}
