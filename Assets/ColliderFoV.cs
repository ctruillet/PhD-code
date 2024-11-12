using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderFoV : MonoBehaviour{
    public float Distance = 0.3f;
    void Start(){
        
    }

    void Update(){
        this.gameObject.transform.localScale = new Vector3(
            2 * Distance * Mathf.Tan(Camera.main.fieldOfView * Mathf.Deg2Rad / 2) * Camera.main.aspect,
            2 * Distance * Mathf.Tan(Camera.main.fieldOfView * Mathf.Deg2Rad / 2),
            0.005f
        );
        
    }
}
