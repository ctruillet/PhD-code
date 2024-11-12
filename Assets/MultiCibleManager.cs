using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiCibleManager : MonoBehaviour{


    // PARAMS
    // - Angle Focus view
    // - Camera distance impact Point
    public FeedBackManager feedBackManager;


    void Start(){
        
    }


    void Update(){
        if(this.GetComponent<MouseManager>().isLeftClick){
            this.GetComponent<FeedBackManager>().isDoRaycasting = !this.GetComponent<FeedBackManager>().isDoRaycasting;
            this.GetComponent<MouseManager>().isLeftClick = false;
        }
    }
}
