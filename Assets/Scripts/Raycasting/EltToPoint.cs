using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;
using System;

public class EltToPoint : MonoBehaviour, IMixedRealityFocusHandler, IMixedRealityPointerHandler {
    public Material material_Idle;
    public Material material_OnHover;
    public bool isFocus = false;
    private DateTime timeOfFocus;
    private double duree = 0;
    public GameObject manager;


    // Start is called before the first frame update
    void Start(){
        
    }

    // Update is called once per frame
    void Update(){
        if (this.isFocus){
            this.duree = (DateTime.Now - this.timeOfFocus).Seconds + (DateTime.Now - this.timeOfFocus).Milliseconds/1000.0;

            // Dwell pointing - 1s
            if (this.duree >= 1.0){
                this.manager.GetComponent<Manager>().stopTimer();
            }
        }
    }

    public void init(){
        GetComponent<Renderer>().material = material_Idle;
        this.isFocus = false;
        this.gameObject.SetActive(true);
    }

    void IMixedRealityFocusHandler.OnFocusEnter(FocusEventData eventData){
        print("Pointer is focusing " + this.gameObject.name);
        
        GetComponent<Renderer>().material = material_OnHover;

        // Quand on focus l'objet, on lance un timer
        this.isFocus = true;
        this.timeOfFocus = DateTime.Now;
    }

    void IMixedRealityFocusHandler.OnFocusExit(FocusEventData eventData){
        GetComponent<Renderer>().material = material_Idle;
        this.isFocus = false;
    }

    void IMixedRealityPointerHandler.OnPointerDown(MixedRealityPointerEventData eventData) { 
        
    }
    void IMixedRealityPointerHandler.OnPointerUp(MixedRealityPointerEventData eventData) { 

    }

    void IMixedRealityPointerHandler.OnPointerDragged(MixedRealityPointerEventData eventData) { }

    void IMixedRealityPointerHandler.OnPointerClicked(MixedRealityPointerEventData eventData) { }
}
