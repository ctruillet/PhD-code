using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FeedbackBuildingManager : MonoBehaviour{
    public List<GameObject> Models;
    public FeedBackManager feedBackManager;
    public List<GameObject> buildingsCurrentSelected;
    public List<GameObject> buildingsPreviousSelected;

    public Material ObjectSelectedMaterial;
    public Material ObjectDefaultMaterial;

    void Start(){
        
    }

    void Update(){
        ColorPointedBuilding();
    }

    private void ColorPointedBuilding(){
        buildingsCurrentSelected.Clear();
        if(this.feedBackManager.GetGameObjetsHit()==null || this.feedBackManager.GetGameObjetsHit().Count == 0){
            return;
        }
        foreach(GameObject ObjectHit in this.feedBackManager.GetGameObjetsHit()){
            if(!ObjectHit.CompareTag("InsideBuilding")){
                continue;
            }
            buildingsCurrentSelected.Add(ObjectHit);
            break;
        }

        foreach(GameObject b in buildingsCurrentSelected){
            if(buildingsPreviousSelected.Contains(b)){
                buildingsPreviousSelected.Remove(b);
            }
            b.GetComponent<Renderer>().material = ObjectSelectedMaterial;
        }

        foreach(GameObject b in buildingsPreviousSelected){
            b.GetComponent<Renderer>().material = ObjectDefaultMaterial;
        }

        this.buildingsPreviousSelected.Clear();
        this.buildingsPreviousSelected.AddRange(this.buildingsCurrentSelected);
    }
}
