using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptitrackManager : MonoBehaviour{
    public GameObject[] listOfGameObject;
    // Start is called before the first frame update
    void Start(){
        
    }

    // Update is called once per frame
    void Update(){
    }

    public void SetPosition(string name, Vector3 position){

        for(int i = 0; i<listOfGameObject.Length; i++){
            if(name.Equals(listOfGameObject[i].name)){
                if(!listOfGameObject[i].activeSelf){
                    listOfGameObject[i].SetActive(true);
                }
                listOfGameObject[i].GetComponent<OptitrackPositionAndOrientation>().SetPosition(position);
            }
        }
    }

    public void setOrientation(string name, Vector3 orientation){
        for(int i = 0; i<listOfGameObject.Length; i++){
            if(name.Equals(listOfGameObject[i].name)){
                listOfGameObject[i].GetComponent<OptitrackPositionAndOrientation>().setOrientation(orientation);
            }
        }
    }

    public void setQuaternionOrientation(string name, Quaternion orientation){
        for(int i = 0; i<listOfGameObject.Length; i++){
            if(name.Equals(listOfGameObject[i].name)){
                listOfGameObject[i].GetComponent<OptitrackPositionAndOrientation>().setQuaternionOrientation(orientation);
            }
        }
    }
}
