using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GizmosDemo : MonoBehaviour{

    [SerializeField] float EffectRadius = 4f;

    void Start(){
        
    }

    void Update(){
        
    }

    void OnDrawGizmos() {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, EffectRadius);
    }

    void OnDrawGizmosSelected() {
        
    }
}
