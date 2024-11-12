using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamerasManager : MonoBehaviour{ 
    public List<GameObject> Cameras = new List<GameObject>();
    private float _distanceToPoint = 0.2f;
    public float distanceToPoint{
        get{
            return _distanceToPoint;
        }
        set{
            _distanceToPoint = value;
            if(Cameras.Count > 0){
                foreach(GameObject camera in Cameras){
                    camera.GetComponent<CameraConstraint>().distanceToPoint = value;
                }
            }
            
        } 
    }

    private float _zoom = 0.2f;
    public float zoom{
        get{
            return _zoom;
        }
        set{
            _zoom = value;
            if(Cameras.Count > 0){
                foreach(GameObject camera in Cameras){
                    camera.GetComponent<DynamicFOVConstraint>().witdhAroundImpactPoint = value;
                }
            }
        } 
    }


    void Start(){
        distanceToPoint = 0.2f;
    }

    void Update(){
  
        
    }

}
