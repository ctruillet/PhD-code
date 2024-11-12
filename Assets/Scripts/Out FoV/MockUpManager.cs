using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MockUpManager : MonoBehaviour{
    public List<GameObject> MockUps;
    public FeedBackManager feedBackManager;
    public Material ObjectSelectedMaterial;
    public Material ObjectDefaultMaterial;
    public List<string> buildingsSelected;

    private Material materialOfObjectToSelect;

    void Start(){
        
    }

    void Update(){
        ColorPointedBuilding();
    }

    private void ColorPointedBuilding(){
        buildingsSelected.Clear();

        foreach(GameObject ObjectHit in this.feedBackManager.GetGameObjetsHit()){
            if(!(
                ObjectHit.CompareTag("Object") ||
                ObjectHit.CompareTag("BigObject_Near") ||
                ObjectHit.CompareTag("BigObject_Far") ||
                ObjectHit.CompareTag("SmallObject_Near") ||
                ObjectHit.CompareTag("SmallObject_Far")
                )){
                continue;
            }
            buildingsSelected.Add(ObjectHit.transform.name);
            break;
        }

        GameObject ObjectToSelect = this.GetComponent<ExpeOutOfFoVManager>().ObjectToSelect;
        if(ObjectToSelect != null && !ObjectToSelect.GetComponent<Renderer>().sharedMaterial.Equals(ObjectSelectedMaterial))
            this.materialOfObjectToSelect = ObjectToSelect.GetComponent<Renderer>().sharedMaterial;


        // if(this.feedBackManager.GetGameObjetsHit().Count > 0)
        //     buildingsSelected.Add((this.feedBackManager.GetGameObjetsHit()[0] as GameObject).transform.name);       

        foreach(GameObject Mockup in MockUps){
            foreach(Transform building in Mockup.GetComponentsInChildren<Transform>()){
                if(!(
                    building.CompareTag("Object") ||
                    building.CompareTag("BigObject_Near") ||
                    building.CompareTag("BigObject_Far") ||
                    building.CompareTag("SmallObject_Near") ||
                    building.CompareTag("SmallObject_Far")
                    )){
                    continue;
                }

                if(!buildingsSelected.Contains(building.name)){ // Le batiment n'est pas touché
                    // Si le batiment est l'objet a selectionner
                    if(ObjectToSelect != null && building.name.Equals(ObjectToSelect.name)){
                        ObjectToSelect.GetComponent<Renderer>().sharedMaterial = this.materialOfObjectToSelect;
                    }else{
                        building.GetComponent<Renderer>().sharedMaterial = ObjectDefaultMaterial;
                    }
                }else{ // Le batiment est touché
                    if(ObjectToSelect != null && building.name.Equals(ObjectToSelect.name)){
                        if(!ObjectToSelect.GetComponent<Renderer>().sharedMaterial.Equals(ObjectSelectedMaterial)){
                            building.GetComponent<Renderer>().sharedMaterial = ObjectSelectedMaterial;
                        }
                    }else{
                        building.GetComponent<Renderer>().sharedMaterial = ObjectSelectedMaterial;
                    }
                }
            }
        }
    }

    private void ColorPointedBuildingv2(){
        buildingsSelected.Clear();

        HashSet<string> allowedTags = new(){
            "Object", "BigObject_Near", "BigObject_Far",
            "SmallObject_Near", "SmallObject_Far"
        };

        foreach (GameObject objectHit in this.feedBackManager.GetGameObjetsHit()){
            if (allowedTags.Contains(objectHit.tag)){
                buildingsSelected.Add(objectHit.transform.name);
                break;
            }
        }

        GameObject objectToSelect = this.GetComponent<ExpeOutOfFoVManager>().ObjectToSelect;
        Material objectDefaultMaterial = ObjectDefaultMaterial;
        Material objectSelectedMaterial = ObjectSelectedMaterial;
        Material objectToSelectMaterial = null;

        if (objectToSelect != null){
            Renderer objectToSelectRenderer = objectToSelect.GetComponent<Renderer>();
            objectToSelectMaterial = objectToSelectRenderer.sharedMaterial;

            if (!objectToSelectMaterial.Equals(objectSelectedMaterial)){
                objectToSelectMaterial = objectSelectedMaterial;
            }
        }

        foreach (GameObject mockup in MockUps){
            if(!mockup.name.Contains(this.gameObject.GetComponent<ExpeOutOfFoVManager>().orientationOfMockup.ToString()))
                continue;
            else{
                foreach (Transform building in mockup.GetComponentsInChildren<Transform>()){
                    if (allowedTags.Contains(building.tag)){
                        Renderer buildingRenderer = building.GetComponent<Renderer>();
                        Material buildingMaterial = objectSelectedMaterial;

                        if (!buildingsSelected.Contains(building.name)){
                            if (objectToSelect != null && building.name.Equals(objectToSelect.name)){
                                buildingMaterial = objectToSelectMaterial;
                            }else{
                                buildingMaterial = objectDefaultMaterial;
                            }
                        }

                        buildingRenderer.sharedMaterial = buildingMaterial;
                    }
                }
            } 
        }
    }
}
