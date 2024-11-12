using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;

public class HandRay : MonoBehaviour {



    // Update is called once per frame
    void Update(){
        this.transform.position = PointerUtils.GetPointer<IMixedRealityPointer>(Microsoft.MixedReality.Toolkit.Utilities.Handedness.Right).BaseCursor.Position;

        
        Debug.Log(PointerUtils.GetPointer<IMixedRealityPointer>(Microsoft.MixedReality.Toolkit.Utilities.Handedness.Right).BaseCursor.Position);
    }
}
