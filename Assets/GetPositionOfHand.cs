using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetPositionOfHand : MonoBehaviour{
    public GameObject Hand;
    public bool click = false;
    // Start is called before the first frame update
    void Start(){
        
    }

    // Update is called once per frame
    void Update(){
        if(click) {
            click = false;
            Debug.Log($"OPTITRACk {Hand.transform.position.x} {Hand.transform.position.y} {Hand.transform.position.z}");
        }
        
    }
}
