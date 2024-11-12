using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFOVManager : MonoBehaviour{ 
    public GameObject Cameras;
    public GameObject ActiveCamera = null;
    public bool changeCamera = false;

    public enum CameraMode {Inside, Beside};
    public CameraMode cameraMode = CameraMode.Inside;
    public GameObject model;
    public float WidthHandCamera = 20.0f;


    void Start(){
        this.DisableAllCameras();        
    }

    void Update(){
        if(changeCamera){
            DisableAllCameras(); // -> change to desactivate only camera concerned
            EnableCamera(this.cameraMode);
            changeCamera = false;
        }

        DynamicFoVHandCamera();
        
        
    }

    public void DisableAllCameras(){
        foreach(Transform camera in this.Cameras.GetComponentsInChildren<Transform>()){
            if(camera.name == this.Cameras.name)
                continue;
            camera.gameObject.GetComponent<Camera>().enabled = false;
        }
        this.ActiveCamera = null;
    }

    public void EnableCamera(CameraMode cameraMode){
        Debug.Log($"Activate Camera {cameraMode}");

        this.cameraMode = cameraMode;

        foreach(Transform camera in this.Cameras.GetComponentInChildren<Transform>()){
            if(camera.name == this.Cameras.name)
                continue;

            if(camera.name == $"{cameraMode}"){
                this.ActiveCamera = camera.gameObject;
                camera.gameObject.GetComponent<Camera>().enabled = true;
                Debug.Log($"\t Found Camera {camera.name}");
                break;
            }
        } 
    }

    public void DynamicFoVHandCamera(){
        GameObject ActiveMockup = this.model;

        if(ActiveMockup==null)
            return;

        float d = Vector3.Distance(ActiveMockup.transform.position, this.GetComponent<FeedBackManager>().Impact);
        float FoV = Mathf.Atan(d + this.WidthHandCamera/2.0f) - Mathf.Atan(d - this.WidthHandCamera/2.0f);
        this.ActiveCamera.GetComponent<Camera>().fieldOfView = Mathf.Rad2Deg * FoV;
    }

    public void GetFoVTopCamera(){
        GameObject ActiveMockup = this.model;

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
