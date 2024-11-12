using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.Utilities;
using UnityEngine;

public class FocusView_Ray : MonoBehaviour{
    public enum RayType { Arm, EyesToFinger};
    public Handedness Handedness = Handedness.Right;
    public RayType rayType = RayType.Arm;
    public GameObject FocusView;
    private Vector3 position;
    private Vector3 direction;

    public FocusView_Ray(Vector3 position, Vector3 direction){
        this.position = position;
        this.direction = direction;
    }

    void Start(){
        
    }

    void Update(){
        IMixedRealityPointer pointer = PointerUtils.GetPointer<IMixedRealityPointer>(Handedness);
        bool isPointerAvailable = pointer != null;

        if(!isPointerAvailable){
            return;
        }

        Vector3 Origin = pointer.Position;
        Vector3 Impact = pointer.BaseCursor.Position;

        switch(rayType){
            case RayType.Arm:
                this.transform.position = Impact;
                break;

            case RayType.EyesToFinger:
                Vector3 Eyes = Camera.main.transform.position + 0.1f * Camera.main.transform.forward; 
                Vector3 Direction = (Origin - Eyes).normalized;
                if(Physics.SphereCast(Origin, 0.003f, Direction, out RaycastHit hit, 2.0f)){
                    Impact = hit.point;
                }else{
                    Impact = Origin + 2.0f * Direction;
                }

                break;
        }

        this.transform.position = Impact;


        if(isRayImpactOutsideFoV(Impact)){
            FocusView.SetActive(true);
        }else{
            FocusView.SetActive(false);
        }
    }

    public bool isRayImpactOutsideFoV(Vector3 Impact){
        Vector3 RayImpactInFoV = Camera.main.WorldToViewportPoint(Impact);
        return RayImpactInFoV.x < 0 || RayImpactInFoV.x > 1 || RayImpactInFoV.y < 0 || RayImpactInFoV.y > 1;
    }
}
