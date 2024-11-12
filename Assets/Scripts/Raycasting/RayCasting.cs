using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RayCasting : MonoBehaviour{
    public GameObject GameObjectCollide;
    public bool isCollide = false;
    public ContactPoint contactPoint;

    void Start(){
    }

    void Update(){
        
    }

    void OnTriggerEnter(Collider other) {
        this.GameObjectCollide = other.gameObject;
        
        this.isCollide = true;
    }

    void OnTriggerExit(Collider other) {
        this.GameObjectCollide = null;
        this.isCollide = false;
    }

    void OnCollisionEnter(Collision other){
        this.contactPoint = other.contacts[0];
    }

    void OnCollisionStay(Collision collision){
        // foreach (ContactPoint contact in collision.contacts){
        //     // Debug.Log(contact.thisCollider.name + " hit " + contact.otherCollider.name);
        //     // // Visualize the contact point
        //     Debug.DrawRay(contact.point, contact.normal, Color.white);
        // }
    }

    // void OnCollisionEnter(Collision other) {
    //     this.GameObjectCollide = other.gameObject;
    //     this.isCollide = true;
    // }

    // void OnCollisionExit(Collision other) {
    //     this.GameObjectCollide = null;
    //     this.isCollide = false;
    // }
}
