using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;

public class StartButton : MonoBehaviour, IMixedRealityFocusHandler, IMixedRealityPointerHandler {
    // Start is called before the first frame update
    public GameObject master;

    void Start(){
        
    }

    // Update is called once per frame
    void Update(){
        
    }

    public void displayButton(){
        this.gameObject.SetActive(true);
    }
    
    public void OnFocusEnter(FocusEventData eventData){
        
    }

    public void OnFocusExit(FocusEventData eventData){

    }

    public void OnPointerClicked(MixedRealityPointerEventData eventData){
        this.gameObject.SetActive(false);
        this.master.GetComponent<Manager>().startExpe();
    }

    public void OnPointerDown(MixedRealityPointerEventData eventData){

    }

    public void OnPointerDragged(MixedRealityPointerEventData eventData){

    }

    public void OnPointerUp(MixedRealityPointerEventData eventData){

    }
}
