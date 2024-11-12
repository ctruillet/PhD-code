using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisocclusionCamera : MonoBehaviour{

    public FeedBackManager feedBackManager;
    public float OcclusionScore;
    private Camera MainCamera;
    public List<Vector3> pointsAroundImpact = new List<Vector3>();


    void Start(){
        this.MainCamera = Camera.main;

    }


    void Update(){
        CalculateOcclusionScore();
        
    }

    public float GetOcclusionScore(){
        return OcclusionScore;
    }

    private void CalculateOcclusionScore(){
        // Récuperer les points autour du point d'impact du rayon
        this.pointsAroundImpact = this.feedBackManager.pointsAroundImpact;

        float score = 0;

        foreach(Vector3 point in pointsAroundImpact){
            if(isPointVisibleByCamera(this.MainCamera, point)){
                continue;
            }else{
                if(isPointVisibleByCamera(this.GetComponent<Camera>(), point)){
                    score += 1;
                }
            }
            
        }

        OcclusionScore = score / pointsAroundImpact.Count;
    }
    private bool isPointVisibleByCamera(Camera camera, Vector3 point){
        if(Physics.Linecast(camera.transform.position, point, out RaycastHit hit)){
            if(point != hit.point){
                return false;
            }
            // if(Vector3.Distance(point, hit.point) < 0.005f)
            return true;
        }
        return false;
    }
}
