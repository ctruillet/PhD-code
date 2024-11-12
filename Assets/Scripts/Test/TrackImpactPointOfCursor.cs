using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.Utilities;

public class TrackImpactPointOfCursor : MonoBehaviour{
    public Handedness Handedness = Handedness.Right;
    // Start is called before the first frame update
    void Start(){
        
    }

    // Update is called once per frame
    void Update(){
        this.transform.position = PointerUtils.GetPointer<IMixedRealityPointer>(this.Handedness).BaseCursor.Position;;
    }
}
