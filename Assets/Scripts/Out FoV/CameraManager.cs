using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour{ 
    public CameraOrigin cameraOrigin = CameraOrigin.Head;
    public GameObject Cameras;
    public GameObject ActiveCamera = null;
    public GameObject CamerasTextures;

    public bool changeCamera = false;


    public float WidthHandCamera = 20.0f;

    // [HideInInspector]
    [HideInInspector]
    public enum CameraOrigin{Head, Above, Baseline}
    [HideInInspector]
    public enum CameraDestination{Overview, Focus}

    void Start(){
        this.DisableAllCameras();        
    }

    void Update(){
        if(changeCamera){
            DisableAllCameras(); // -> change to desactivate only camera concerned
            EnableCamera(this.cameraOrigin);
            changeCamera = false;
        }

        if(this.ActiveCamera != null && this.ActiveCamera.name.Contains("Head")){
            DynamicFoVHandCamera();
        }

        if(this.ActiveCamera != null && this.ActiveCamera.name.Contains("Above")){
            GetFoVTopCamera();
        }
        
    }

    public void DisableAllCameras(){
        foreach(Transform camera in this.Cameras.GetComponentsInChildren<Transform>()){
            if(camera.name == this.Cameras.name)
                continue;
            camera.gameObject.GetComponent<Camera>().enabled = false;
        }
        this.ActiveCamera = null;
    }

    public void EnableCamera(CameraOrigin cameraOrigin){
        Debug.Log($"Activate Camera {cameraOrigin}");

        this.cameraOrigin = cameraOrigin;

        foreach(Transform camera in this.Cameras.GetComponentInChildren<Transform>()){
            if(camera.name == this.Cameras.name)
                continue;

            if(camera.name == $"{cameraOrigin} - {gameObject.GetComponent<ExpeOutOfFoVManager>().orientationOfMockup}"){
                    this.ActiveCamera = camera.gameObject;
                    camera.gameObject.GetComponent<Camera>().enabled = true;
                    Debug.Log($"\t Found Camera {camera.name}");
                    break;
            }
        } 
    }

    public void DynamicFoVHandCamera(){
        GameObject ActiveMockup = null;
        foreach(GameObject mockup in this.GetComponent<ExpeOutOfFoVManager>().ListOfMockUps){
            if(mockup.name.Contains(this.GetComponent<ExpeOutOfFoVManager>().orientationOfMockup.ToString())){
                ActiveMockup = mockup;
                break;
            }
        }

        if(ActiveMockup==null)
            return;
        
        float d = Vector3.Distance(ActiveMockup.transform.position, this.GetComponent<FeedBackManager>().Impact);
        float FoV = Mathf.Atan(d + this.WidthHandCamera/2.0f) - Mathf.Atan(d - this.WidthHandCamera/2.0f);
        this.ActiveCamera.GetComponent<Camera>().fieldOfView = Mathf.Rad2Deg * FoV;

        // Debug.Log($"CAMERA HEAD {d} {FoV * Mathf.Rad2Deg}");
    }

    public void GetFoVTopCamera(){
        GameObject ActiveMockup = null;
        foreach(GameObject mockup in this.GetComponent<ExpeOutOfFoVManager>().ListOfMockUps){
            if(mockup.name.Contains(this.GetComponent<ExpeOutOfFoVManager>().orientationOfMockup.ToString())){
                ActiveMockup = mockup;
                break;
            }
        }

        if(ActiveMockup==null)
            return;
        
        float d = WidthHandCamera;
        float h = 1;
        float FoV = 2 * Mathf.Atan(d/2*h);
        this.ActiveCamera.GetComponent<Camera>().fieldOfView = Mathf.Rad2Deg * FoV;
    }

    public void DisableCamera(){
        this.ActiveCamera.GetComponent<Camera>().enabled = false;
    }

    public void ReEnableCamera(){
        this.ActiveCamera.GetComponent<Camera>().enabled = true;
    }
}
