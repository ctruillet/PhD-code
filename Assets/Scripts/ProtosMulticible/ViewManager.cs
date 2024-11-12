using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;

public class ViewManager : MonoBehaviour{
    public GameObject ActiveView = null;
    public GameObject ViewLeft;
    public GameObject ViewRight;
    public GameObject ViewCenter;
    public GameObject ViewUp;

    public float angle = 62.0f * 2.0f / 4.0f;
    [Range(0.0f, 2.0f)]
    public float distanceToUser = 1.0f;
    public float distanceMaxToActiveView = 0.5f;

    public bool useAutoSize = true;
    [Range(0.0f, 1.0f)]
    public float overlap = 0.5f;
    [Range(0.01f, 0.32f)]
    public float sizeOfViews = Mathf.Tan((62.0f * 2.0f / 4.0f) * Mathf.Deg2Rad);


    void Start(){
        
    }

    void Update(){
        GetActiveView();
        DisplayActiveView();
    }

    public void PlaceViews(){   
        float sizeOfViews;
        float distanceBetweenViews;
        if(useAutoSize){
            sizeOfViews = Mathf.Tan(angle * Mathf.Deg2Rad);
            distanceBetweenViews = Mathf.Tan(angle * Mathf.Deg2Rad);

        }else{
            sizeOfViews = this.sizeOfViews;
            distanceBetweenViews = sizeOfViews;
        }

        // float distanceBetweenViews = Mathf.Tan(angle * Mathf.Deg2Rad);

        Vector3 pCenter = Camera.main.transform.position + Camera.main.transform.forward * this.distanceToUser;
        Vector3 pLeft = pCenter - Camera.main.transform.right * (1-overlap) * distanceBetweenViews + Camera.main.transform.forward * 0.01f;
        Vector3 pRight = pCenter + Camera.main.transform.right * (1-overlap) * distanceBetweenViews + Camera.main.transform.forward * 0.01f;
        Vector3 pUp = pCenter + Camera.main.transform.up * (1-overlap) * distanceBetweenViews + Camera.main.transform.forward * 0.01f;

        ViewCenter.transform.localScale = new Vector3(sizeOfViews, sizeOfViews, 0.001f);
        ViewLeft.transform.localScale = new Vector3(sizeOfViews, sizeOfViews, 0.001f);
        ViewRight.transform.localScale = new Vector3(sizeOfViews, sizeOfViews, 0.001f);
        ViewUp.transform.localScale = new Vector3(sizeOfViews, sizeOfViews, 0.001f);

        ViewCenter.transform.position = pCenter;
        ViewLeft.transform.position = pLeft;
        ViewRight.transform.position = pRight;
        ViewUp.transform.position = pUp;

        ViewCenter.transform.LookAt(Camera.main.transform);
        ViewLeft.transform.LookAt(Camera.main.transform);
        ViewRight.transform.LookAt(Camera.main.transform);
        ViewUp.transform.LookAt(Camera.main.transform);

    }

    public void GetActiveView(){
        float distanceToViewCenter = Vector3.Distance(
            Camera.main.WorldToViewportPoint(ViewCenter.transform.position), 
            new Vector3(0.5f, 0.5f, Camera.main.WorldToViewportPoint(ViewCenter.transform.position).z));
        float distanceToViewLeft = Vector3.Distance(
            Camera.main.WorldToViewportPoint(ViewLeft.transform.position), 
            new Vector3(0.5f, 0.5f, Camera.main.WorldToViewportPoint(ViewLeft.transform.position).z));
        float distanceToViewRight = Vector3.Distance(
            Camera.main.WorldToViewportPoint(ViewRight.transform.position), 
            new Vector3(0.5f, 0.5f, Camera.main.WorldToViewportPoint(ViewRight.transform.position).z));
        float distanceToViewUp = Vector3.Distance(
            Camera.main.WorldToViewportPoint(ViewUp.transform.position), 
            new Vector3(0.5f, 0.5f, Camera.main.WorldToViewportPoint(ViewUp.transform.position).z));

        float minDistance = Mathf.Min(distanceToViewCenter, distanceToViewLeft, distanceToViewRight, distanceToViewUp);

        if(minDistance > distanceMaxToActiveView){
            ActiveView = null;
            return;
        }

        foreach (float d in new[] {distanceToViewCenter, distanceToViewLeft, distanceToViewRight, distanceToViewUp}){
            if (d == minDistance){
                if (d == distanceToViewCenter){
                    ActiveView = ViewCenter;
                }else if (d == distanceToViewLeft){
                    ActiveView = ViewLeft;
                }else if (d == distanceToViewRight){
                    ActiveView = ViewRight;
                }else if (d == distanceToViewUp){
                    ActiveView = ViewUp;
                }
            }
        }
    }
    
    public void DisplayActiveView(){
        foreach(GameObject view in new[] {ViewCenter, ViewLeft, ViewRight, ViewUp}){  
            foreach(Transform t in view.GetComponentsInChildren<Transform>()){
                if(view == ActiveView){
                    if(t.name.Contains("Preview")){
                        t.GetComponent<MeshRenderer>().enabled = false;
                    }else{
                        t.GetComponent<MeshRenderer>().enabled = true;
                    }
                }else{
                    if(t.name.Contains("Preview")){
                        t.GetComponent<MeshRenderer>().enabled = true;
                    }else{
                        t.GetComponent<MeshRenderer>().enabled = false;
                    }
                }
                
            }
        }
    }
}
