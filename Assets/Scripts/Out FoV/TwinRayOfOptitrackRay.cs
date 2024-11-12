using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.Utilities;
using UnityEngine;

public class TwinRayOfOptitrackRay : MonoBehaviour{
    // public GameObject Feedback;
    public FeedBackManager feedBackManagerOptitrack;
    // public FeedBackManager feedBackManagerTwinRay;

    public GameObject feedbackTwinRay;
    public GameObject MockUp;
    public GameObject MockUpHL;

    void Start(){
        
    }


    void Update(){
        if( this.feedBackManagerOptitrack == null ||
            this.feedbackTwinRay == null ||
            this.MockUp == null ||
            this.MockUpHL == null){

            return;
        }

        Vector3 ImpactPointInOptitrack = CalculatePositionOfImpactPointInOptitrack();
        // Vector3 ImpactPoint = CalculatePositionOfImpactPoint(ImpactPointInOptitrack);
        // DrawRay(ImpactPoint);
        DrawRay(ImpactPointInOptitrack);
        // Debug.Log($"CenterOfMockup : {MockUp.transform.position.x} {MockUp.transform.position.y} {MockUp.transform.position.z}");
        
        // Debug.Log($"Impact Point In Optitrack : {ImpactPointInOptitrack.x} {ImpactPointInOptitrack.y} {ImpactPointInOptitrack.z}");

        // Debug.Log($"ImpactPoint : {ImpactPoint}");
        // Debug.Log($"Position Of Feedback : {feedbackTwinRay.transform.position}");
        // Debug.Log($"Position Of Feedback : {feedbackTwinRay.transform.localPosition}");

    }

    private Vector3 CalculatePositionOfImpactPointInOptitrack(){
        Vector3 impactPoint = this.feedBackManagerOptitrack.Impact;
        Vector3 centerOfTargetOptitrack = MockUp.transform.position;

        Vector3 vectorOfimpactPoint = impactPoint - centerOfTargetOptitrack;

        float x = Vector3.Dot(vectorOfimpactPoint, MockUp.transform.right);
        float y = Vector3.Dot(vectorOfimpactPoint, MockUp.transform.up);
        float z = Vector3.Dot(vectorOfimpactPoint, MockUp.transform.forward);


        return new Vector3(x, y, z);
    }

    private Vector3 CalculatePositionOfImpactPoint(Vector3 ImpactPointInOptitrack){
        // Vector3 position = TargetOfRay.transform.position;

        float x = Vector3.Dot(ImpactPointInOptitrack, MockUpHL.transform.right);
        float y = Vector3.Dot(ImpactPointInOptitrack, MockUpHL.transform.up);
        float z = Vector3.Dot(ImpactPointInOptitrack, MockUpHL.transform.forward);

        return new Vector3(x, y, z);
    }

    private void DrawRay(Vector3 ImpactPoint){
        ChangePositionOfObjectFeedback(ImpactPoint);
    }

    private void ChangePositionOfObjectFeedback(Vector3 B){
        // 
        this.feedbackTwinRay.transform.rotation = this.MockUpHL.transform.rotation;
        this.feedbackTwinRay.transform.localPosition = B;
        
        float RadiusOfObjectFeedback = this.feedBackManagerOptitrack.RadiusOfObjectFeedback;
        this.feedbackTwinRay.transform.localScale = new Vector3(RadiusOfObjectFeedback, RadiusOfObjectFeedback, RadiusOfObjectFeedback);
    }
}
