using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class graph : MonoBehaviour{
    // Start is called before the first frame update
    public LineRenderer lineRenderer;
    public float[] values;

    void Start(){
        this.lineRenderer = this.gameObject.GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update(){
        this.lineRenderer.positionCount = values.Length;
        for (int i=0; i < values.Length; i++){
            this.lineRenderer.SetPosition(i, new Vector3(i, values[i], 0));
        }
    }
}
