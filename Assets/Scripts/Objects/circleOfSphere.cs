using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class circleOfSphere : MonoBehaviour{
    public float radius = 0.125f;
    public float radiusOfSpheres = 0.05f;
    public int nbOfSphere = 13;
    public FeedBackManager.NatureOfObject natureOfObject;
    public Material defaultMaterialPhysicalSphere;
    public Material defaultMaterialVirtualSphere;

    // Start is called before the first frame update
    void Start(){
        // CreateSpheres();        
    }

    // Update is called once per frame
    void Update(){
        
    }

    public void CreateSpheres(){
        int i = 0;
        for (float ang = 0.0f; ang+0.01f < 2 * Mathf.PI; ang+=2*Mathf.PI/this.nbOfSphere){
            CreateSphere(ang, i);
            i++;
        }
    }

    public void DestroySpheres(){
        foreach(Transform child in GetComponentsInChildren<Transform>()){
            // Debug.Log("delete " + child.gameObject.name);
            if(child.gameObject.name == this.gameObject.name)
                continue;

            Destroy(child.gameObject);
        }
    }

    private void CreateSphere(float ang, int number){
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = ((number+10)%this.nbOfSphere).ToString();
        sphere.transform.parent = this.transform;
        sphere.transform.localScale = new Vector3(this.radiusOfSpheres, this.radiusOfSpheres, this.radiusOfSpheres);
        sphere.transform.localPosition = new Vector3(Mathf.Cos(ang) * this.radius, Mathf.Sin(ang) * this.radius, 0);
        sphere.GetComponent<Collider>().isTrigger = true;

        switch(this.natureOfObject){
            case FeedBackManager.NatureOfObject.Physical:
                sphere.GetComponent<Renderer>().material = defaultMaterialPhysicalSphere;
                // sphere.GetComponent<Renderer>().enabled = false;
                break;

            case FeedBackManager.NatureOfObject.Virtual:
                sphere.GetComponent<Renderer>().material = defaultMaterialVirtualSphere;
                break;

        }
        
    }
}
