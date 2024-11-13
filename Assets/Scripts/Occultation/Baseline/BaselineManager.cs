using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit.Input;
using UnityEngine;

public class BaselineManager : MonoBehaviour{
    public ExpeManagerOccultation expeManagerOccultation;
    public FeedBackManager feedBackManager;
    public enum Mode{SELECT, HIDE};
    public Mode mode = Mode.SELECT;

    public Transform Model;
    

    void Start(){
        
    }

    void Update(){
        switch(mode){
            case Mode.SELECT:
                break;
            case Mode.HIDE:
                break;
        }
    }

    public void Reset(){
        feedBackManager.layerMask |=  1 << LayerMask.NameToLayer("Objects");
        Model.gameObject.GetComponent<ModelDisplayBehavior>().displayMode = ModelDisplayBehavior.DisplayMode.SOLID;
        feedBackManager.IsDoHover = true;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        this.mode = Mode.SELECT;
    }

    public void Hide(){
        feedBackManager.layerMask &= ~(1 << LayerMask.NameToLayer("Objects"));
        Model.gameObject.GetComponent<ModelDisplayBehavior>().displayMode = ModelDisplayBehavior.DisplayMode.NONE;
        feedBackManager.IsDoHover = false;
        GameObject.Find("Menu/ButtonCollection/Move Button").gameObject.SetActive(false);
        GameObject.Find("Menu/ButtonCollection/Rotate Button").gameObject.SetActive(false);
        this.mode = Mode.HIDE;
    }


    public void SetOnSelectMode(){
        feedBackManager.layerMask |=  1 << LayerMask.NameToLayer("Objects");
        Model.gameObject.GetComponent<ModelDisplayBehavior>().displayMode = ModelDisplayBehavior.DisplayMode.SOLID;
        this.mode = Mode.SELECT;
    }

    public void OnActionEnded(BaseInputEventData eventData){

    }

    public void OnActionStarted(BaseInputEventData eventData){
        // Debug.Log("Action Ended " + eventData.MixedRealityInputAction.Description + " selectedObject " + eventData.selectedObject);
        if(eventData.MixedRealityInputAction.Description != "Select"){
            return;
        }

        switch(this.mode){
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
                    case Mode.SELECT:
                        break;

                    case Mode.HIDE:
                        break;
                }
            }else{

            }
        }
    }

}
