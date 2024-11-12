using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceObjectAtImpactPoint : MonoBehaviour{
    public FeedBackManager feedBackManager;
    public MouseManager mouseManager;

    public GameObject objectToPlace;

    // Start is called before the first frame update
    void Start(){
        
    }

    // Update is called once per frame
    void Update(){
        if(mouseManager.isRightClick){
            objectToPlace.transform.position = feedBackManager.Impact;
            mouseManager.isRightClick = false;
        }
        
    }
}
