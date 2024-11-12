using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.Utilities;
using UnityEngine;

public class TrackJoint : MonoBehaviour{
    public TrackedHandJoint trackedHandJoint;
    public Handedness handedness = Handedness.Right;

    void Start(){
        
    }

    void Update(){
        if (HandJointUtils.TryGetJointPose(this.trackedHandJoint, this.handedness, out MixedRealityPose joint)) {
            this.gameObject.transform.position = joint.Position;
            this.gameObject.transform.rotation = joint.Rotation;
        }
        
    }
}
