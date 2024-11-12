using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BesideConstraint : CameraConstraint{
    void Start(){
        
    }

    void Update(){
        if(feedBackManager == null)
            return;
            
        Target = feedBackManager.ImpactPointInGameObject;
        Vector3 position = this.transform.position;

        position = this.Target + distanceToPoint * (this.Target - feedBackManager.Origin).normalized;
        position.y = feedBackManager.Origin.y;

        this.transform.position = position;
    }
}
