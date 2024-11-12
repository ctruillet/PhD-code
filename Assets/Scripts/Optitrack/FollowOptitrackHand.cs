using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowOptitrackHand : MonoBehaviour{
    public GameObject hand;

    public Vector3 offsetTranslation = new Vector3(0.0f, 0.0f, 0.0f);
    public Quaternion offsetRotation = new Quaternion(0.0f, 0.0f, 0.0f, 0.0f);

    // Transform Matrix
    //      Planche (Optitrack) -> Planche (Hololens)
    //      Planche (Hololens)  -> Hand (Hololens) (via translation between Planche (Optitrack) and Hand (Optitrack))
    public Matrix4x4 transformMatrix = Matrix4x4.identity;

    public Vector3 OptitrackHandPosition = new Vector3(0.0f, 0.0f, 0.0f);
    public Vector3 OptitrackHandOrientation = new Vector3(0.0f, 0.0f, 0.0f);

    public Vector3 OptitrackPlanchePosition = new Vector3(0.0f, 0.0f, 0.0f);
    public Vector3 OptitrackPlancheOrientation = new Vector3(0.0f, 0.0f, 0.0f);

    public GameObject Planche = null;
    public Vector3 HololensPlanchePosition = new Vector3(0.0f, 0.0f, 0.0f);
    public Vector3 HololensPlancheOrientation = new Vector3(0.0f, 0.0f, 0.0f);

    void Start(){
        this.hand = GameObject.Find("Hand");
    }

    void Update(){
        this.getHololensPlanchePositionAndOrientation();
        this.setTransformMatrix();
        this.setPositionAndOrientationOfHand();
    }

    public void setPositionAndOrientationOfHand(){
        this.hand.transform.position = this.HololensPlanchePosition + (Vector3)(this.transformMatrix.GetPosition());
        // Debug.Log("MOVE2" + this.HololensPlanchePosition);
        this.hand.transform.rotation = this.transformMatrix.rotation;
    }

    public void setTransformMatrix(){
        Vector3 translation = this.OptitrackHandPosition - this.OptitrackPlanchePosition;
        Vector3 rotation = this.HololensPlancheOrientation + this.OptitrackHandOrientation - this.OptitrackPlancheOrientation;

       // Debug.Log("MOVE" + translation);
        
        this.transformMatrix.SetTRS(translation, Quaternion.Euler(rotation.x, rotation.y, rotation.z), new Vector3(1,1,1));
    }

    public void setOptitrackHandPositionAndOrientation(Vector3 position, Vector3 orientation){
        this.OptitrackHandPosition = position;
        this.OptitrackHandOrientation = orientation;
    }
   
    public void setOptitrackPlanchePositionAndOrientation(Vector3 position, Vector3 orientation){
        this.OptitrackPlanchePosition = position;
        this.OptitrackPlancheOrientation = orientation;
    }

    public void getHololensPlanchePositionAndOrientation(){
        if (this.Planche == null) {
            GameObject.Find("Planche");
        }else{
            this.HololensPlanchePosition = this.Planche.transform.position + new Vector3(0.1625f,0.05f,-0.005f);
            this.HololensPlancheOrientation = this.Planche.transform.rotation.eulerAngles;
        }
    }
}
