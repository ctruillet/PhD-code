using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.Utilities;
using UnityEngine;

public class GlobalHandListener : MonoBehaviour,
    // IMixedRealitySourceStateHandler, // Handle source detected and lost
    IMixedRealityInputHandler // handle input events
{
    private void OnEnable(){
        // Instruct Input System that we would like to receive all input events of type
        // IMixedRealitySourceStateHandler and IMixedRealityHandJointHandler
        // CoreServices.InputSystem?.RegisterHandler<IMixedRealitySourceStateHandler>(this);
        // CoreServices.InputSystem?.RegisterHandler<IMixedRealityHandJointHandler>(this);
        CoreServices.InputSystem?.RegisterHandler<IMixedRealityInputActionHandler>(this);
    }

    private void OnDisable(){
        // This component is being destroyed
        // Instruct the Input System to disregard us for input event handling
        // CoreServices.InputSystem?.UnregisterHandler<IMixedRealitySourceStateHandler>(this);
        // CoreServices.InputSystem?.UnregisterHandler<IMixedRealityHandJointHandler>(this);
        CoreServices.InputSystem?.UnregisterHandler<IMixedRealityInputActionHandler>(this);
    }

    public void OnInputUp(InputEventData eventData){
        Debug.Log("Input Up: " + eventData.MixedRealityInputAction.Description);
        // throw new System.NotImplementedException();
    }

    public void OnInputDown(InputEventData eventData){
        Debug.Log("Input Down: " + eventData.MixedRealityInputAction.Description);
        // throw new System.NotImplementedException();
    }
}
