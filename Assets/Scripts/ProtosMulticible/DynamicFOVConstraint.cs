using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicFOVConstraint : MonoBehaviour{
    public FeedBackManager feedBackManager;

    public Camera Camera;

    public float witdhAroundImpactPoint = 0.20f;
    void Start(){
        this.Camera = this.GetComponent<Camera>();
    }

    void Update(){
        DynamicFoVHandCamera();
    }


    public void DynamicFoVHandCamera(){
        if(this.Camera == null || this.feedBackManager == null)
            return;
        
        float adj = Vector3.Distance(
            this.gameObject.transform.position,
            feedBackManager.Impact + this.gameObject.transform.right * this.witdhAroundImpactPoint/2.0f);

        float FoV = Mathf.Atan2(this.witdhAroundImpactPoint/2.0f, adj);
        this.Camera.fieldOfView = Mathf.Rad2Deg * 2 * FoV;
    }
}
