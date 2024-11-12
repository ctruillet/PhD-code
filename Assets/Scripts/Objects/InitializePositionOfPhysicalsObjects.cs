using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class InitializePositionOfPhysicalsObjects : MonoBehaviour{
    public bool addPoint = false;
    public bool calculPlane = false;

    public bool createMatchQRGameObject = false;
    public bool hideQRCode = false;

    public string QRCodeData = "";

    public GameObject Objects;

    public Direction direction = Direction.Forward;

    public enum Direction {Right, Up, Forward, Left, Down, Backward};
    public float offSetTranslationX = 0.0f;
    public float offSetTranslationY = 0.0f;
    public float offSetTranslationZ = -0.025f;

    public float offSetRotationX = 0.0f;
    public float offSetRotationY = 0.0f;
    public float offSetRotationZ = 0.0f;

    public GameObject QRCodeOrigin;
    public List<Vector3> listOfPointsOnPlane;

    public FeedBackManager feedBackManager;

    private Vector3 OriginOnPlane;
    private Vector3 n;

    void Start(){
        
    }

    // Update is called once per frame
    void Update(){
        if(addPoint){
            AddPoint();
            this.addPoint = false;
        }

        if(calculPlane){
            CalculPlane();
            this.calculPlane = false;
        }    

        if(createMatchQRGameObject){
            CreateMatchQRGameObject(QRCodeData);
            createMatchQRGameObject = false;
        } 

        if(hideQRCode){
            this.QRCodeOrigin.transform.parent.gameObject.SetActive(!hideQRCode);
        }
    }

    private void AddPoint(){
        if(this.QRCodeOrigin == null){
            this.CreateMatchQRGameObject(QRCodeData);
        }

        if(this.listOfPointsOnPlane.Count >= 3){
            this.CalculPlane();
            return;
        }

        this.listOfPointsOnPlane.Add(this.feedBackManager.Impact);
    }

    private void CalculPlane(){
        // Calcul du plan
        if(this.listOfPointsOnPlane.Count != 3 && this.listOfPointsOnPlane.Count != 0){
            return;
        }

        if(this.listOfPointsOnPlane.Count == 0){
            Vector3 PosOfQR = this.QRCodeOrigin.transform.position;
            this.QRCodeOrigin.transform.position = PosOfQR;
            this.Objects.transform.position = PosOfQR;

            Vector3 n = this.QRCodeOrigin.transform.forward;

            switch(this.direction){
                case Direction.Right:
                    this.Objects.transform.rotation = Quaternion.LookRotation(this.QRCodeOrigin.transform.right, this.QRCodeOrigin.transform.up);
                    break;

                case Direction.Up:
                    this.Objects.transform.rotation = Quaternion.LookRotation(-this.QRCodeOrigin.transform.up, n);
                    break;

                case Direction.Forward:
                    this.Objects.transform.forward = n;
                    break;

                case Direction.Left:
                    this.Objects.transform.right = -n;
                    break;

                case Direction.Down:
                    this.Objects.transform.up = -n;
                    break;

                case Direction.Backward:
                    this.Objects.transform.rotation = Quaternion.LookRotation(-n, -this.QRCodeOrigin.transform.up);
                    break;
            }
            this.Objects.transform.rotation = Quaternion.Euler(
                this.Objects.transform.eulerAngles.x + this.offSetRotationX,
                this.Objects.transform.eulerAngles.y + this.offSetRotationY,
                this.Objects.transform.eulerAngles.z + this.offSetRotationZ);

            this.Objects.transform.position = PosOfQR + 
                                                offSetTranslationX * this.Objects.transform.right + 
                                                offSetTranslationY * this.Objects.transform.up + 
                                                offSetTranslationZ * this.Objects.transform.forward;
            
            // this.Objects.transform.localEulerAngles = this.Objects.transform.localEulerAngles + new Vector3(this.offSetRotationX, this.offSetRotationY, this.offSetRotationZ);
            
            this.feedBackManager.ObjectFeedback.GetComponent<Renderer>().enabled = false;
            this.feedBackManager.enabled = false;

        }else{
            this.Objects.SetActive(true);

            Vector3 A = this.listOfPointsOnPlane[0];
            Vector3 B = this.listOfPointsOnPlane[1];
            Vector3 C = this.listOfPointsOnPlane[2];

            Vector3 n = Vector3.Cross((B-A),(C-B)).normalized;

            Vector3 PosOfQR = this.QRCodeOrigin.transform.position;
            float d = -(n.x*A.x + n.y*A.y + n.z*A.z);

            float lambda = (n.x*PosOfQR.x + n.y*PosOfQR.y + n.z*PosOfQR.z + d) / (n.x*n.x + n.y*n.y + n.z*n.z);
            
            OriginOnPlane = new Vector3(
                PosOfQR.x - lambda * n.x,
                PosOfQR.y - lambda * n.y,
                PosOfQR.z - lambda * n.z);

            // this.QRCodeOrigin.GetComponent<MatchQR>().enabled = false;
            this.QRCodeOrigin.transform.position = OriginOnPlane;

            // Vector3 targetY = n;
            // targetY.y = this.QRCodeOrigin.transform.rotation.eulerAngles.y;
            // this.QRCodeOrigin.transform.rotation = Quaternion.LookRotation(Vector3.forward, targetY);

            // this.Objects.transform.rotation = this.QRCodeOrigin.transform.rotation;


            this.Objects.transform.position = OriginOnPlane;
            // forward : Z objects will be align with
            // upwards : X objects is the cross product between forward and upwards
            
            // Direction : z axis of the objects aligned with DIRECTION of QR Code
            switch(this.direction){
                case Direction.Right:
                    this.Objects.transform.rotation = Quaternion.LookRotation(this.QRCodeOrigin.transform.right, this.QRCodeOrigin.transform.up);
                    // this.Objects.transform.right = n;
                    break;

                case Direction.Up:
                    this.Objects.transform.rotation = Quaternion.LookRotation(-this.QRCodeOrigin.transform.up, n);
                    // this.Objects.transform.up = n;
                    break;

                case Direction.Forward:
                    this.Objects.transform.forward = n;
                    break;

                case Direction.Left:
                    this.Objects.transform.right = -n;
                    break;

                case Direction.Down:
                    this.Objects.transform.up = -n;
                    break;

                case Direction.Backward:
                    this.Objects.transform.rotation = Quaternion.LookRotation(-n, -this.QRCodeOrigin.transform.up);
                    // this.Objects.transform.forward = -n;
                    break;
            }
            this.Objects.transform.rotation = Quaternion.Euler(
                this.Objects.transform.eulerAngles.x + this.offSetRotationX,
                this.Objects.transform.eulerAngles.y + this.offSetRotationY,
                this.Objects.transform.eulerAngles.z + this.offSetRotationZ);

            this.Objects.transform.position = OriginOnPlane + 
                                                offSetTranslationX * this.Objects.transform.right + 
                                                offSetTranslationY * this.Objects.transform.up + 
                                                offSetTranslationZ * this.Objects.transform.forward;
            
            // this.Objects.transform.localEulerAngles = this.Objects.transform.localEulerAngles + new Vector3(this.offSetRotationX, this.offSetRotationY, this.offSetRotationZ);
            
            this.feedBackManager.ObjectFeedback.GetComponent<Renderer>().enabled = false;
            this.feedBackManager.enabled = false;
        }
    }

    public void CreateMatchQRGameObject(string QRCodeData){
        GameObject MatchQRGameObject = new GameObject();
        MatchQRGameObject.name = $"QRCode {QRCodeData}";
        MatchQRGameObject.AddComponent<MatchQR>();
        MatchQRGameObject.GetComponent<MatchQR>().qRCodeData = QRCodeData;
        MatchQRGameObject.GetComponent<MatchQR>().qRCodesVisualizer = GameObject.Find("QRCodesManager").GetComponent<QRTracking.QRCodesVisualizer>();

        this.QRCodeOrigin = MatchQRGameObject;
    }

    void OnDrawGizmos() {
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(OriginOnPlane, OriginOnPlane + n);
        Gizmos.DrawCube(OriginOnPlane, new Vector3(0.01f, 0.01f, 0.01f));
    }

    void OnDrawGizmosSelected() {
        
    }
}
