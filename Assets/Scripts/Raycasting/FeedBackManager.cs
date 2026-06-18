using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.Utilities;
using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem.EnhancedTouch;
using System.Linq;
using Unity.VisualScripting;
using Microsoft.MixedReality.Toolkit;


public class FeedBackManager : MonoBehaviour, IMixedRealityInputActionHandler{
    public enum Feedback{None, Ray, Object, Cursor};
    
    public Feedback feedback;

    public enum NatureOfObject{Virtual, Physical};
    public enum OriginOfRay{Hand, Top, HandOptitrack, Fingers};
    public OriginOfRay originOfRay = OriginOfRay.Hand;
    public GameObject HandOptitrack;

    public TrackedHandJoint trackedHandJoint1 = TrackedHandJoint.IndexTip;
    public TrackedHandJoint trackedHandJoint2 = TrackedHandJoint.IndexMiddleJoint;
    public LayerMask layerMask;
    public bool ignoreSpatialAwarness = false;
    public bool isDoRaycasting = true;

    [Header ("Eyes")]
    public bool useEyes = false;
    public bool setEyesPosition = false;
    public Vector3 EyesPosition = Vector3.positiveInfinity;


    // Hand
    [Header("Hand")]
    public Handedness Handedness = Handedness.Right;

    [Header("Ray")]
    public float MaxDistanceOfRay = 2.3f;
    public float DistanceOriginRay = -0.1f;
    public float RadiusOfRay = 0.003f;
    public float RadiusOfEndRay = 0.008f;
    public float DistanceThreshold = 0.1f;


    [Header("RayFeedback")]
    public GameObject RayFeedback;
    public GameObject MirrorRayFeedback;
    public GameObject ARPortalRayFeedback;
    public float RadiusOfRayFeedback = 0.008f;
    public Material RayMaterial;
    public Material RayPinchMaterial;

    [Header("ObjectFeedback")]
    public GameObject ObjectFeedback;
    public float RadiusOfObjectFeedback = 0.008f;


    [Header("1 Euro Filter")]
    public bool Use1EuroFilter = true;
    public float FilterFrequency = 120.0f;
    private OneEuroFilter<Vector3> Vector3Filter;

    [Header("Points Around Impact")]
    public bool getPointsAroundImpactPoint = false;
    [Range(1, 25)]
    public int step = 20;
    public float distanceMax = 0.1f;
    public List<Vector3> pointsAroundImpact = new List<Vector3>();

    // Ray
    public Vector3 Origin;
    public Vector3 OriginInMirror;
    public Vector3 Direction;
    public Vector3 ProjectedDirection;
    public Vector3 Impact;
    public Vector3 ImpactPointInGameObject;
    public Vector3 ImpactPointInMirror;
    public Vector3 ImpactPointInARPortal;
    public bool isImpactMirror;
    public bool isImpactARPortal;

    public List<GameObject> GameObjetsHit;
    public List<RaycastHit> DirectRaycastsHit = new List<RaycastHit>();
    public GameObject GameObjectHit;

    [HideInInspector]
    public RaycastHit hit;


    [Header("MATERIAL FEEDBACK")]
    public bool IsDoHover = false;
    public Material HoverMaterial;
    [HideInInspector]
    public Material ParkingMaterial;

    
    private void OnEnable(){
        // Instruct Input System that we would like to receive all input events of type
        CoreServices.InputSystem?.RegisterHandler<IMixedRealityInputActionHandler>(this);
    }

    private void OnDisable(){
        // This component is being destroyed
        CoreServices.InputSystem?.UnregisterHandler<IMixedRealityInputActionHandler>(this);
    }

    void Start(){
        this.Vector3Filter = new OneEuroFilter<Vector3>(this.FilterFrequency);
        this.ObjectFeedback.SetActive(true);
        this.RayFeedback.SetActive(true);

        // layerMask = 1 << 32;
        // layerMask = ~layerMask;

        // defaultLayerMask = ~(1 << 32);
    }


    void Update(){
        if(ignoreSpatialAwarness){
            layerMask &= ~(1 << LayerMask.NameToLayer("Spatial Awareness"));
        }else{
            layerMask |= (1 << LayerMask.NameToLayer("Spatial Awareness"));
        }


        if(IsDoHover && GameObjectHit != null && GameObjectHit.GetComponent<Renderer>() != null && (GameObjectHit.CompareTag("Object") || GameObjectHit.CompareTag("ProbeObject"))){
            if(GameObjectHit.GetComponent<Renderer>().material.Equals(this.gameObject.GetComponent<ExpeManagerOccultation>().ObjectGoodSelectMaterial)){
                return;
            }
            GameObjectHit.GetComponent<Renderer>().material = ParkingMaterial;
            foreach(Transform obj in GameObjectHit.transform){
                if(obj.gameObject.layer.Equals(LayerMask.NameToLayer("Camera 2"))){
                    continue;
                }
                obj.GetComponent<Renderer>().material = ParkingMaterial;
            }
            if(GameObject.FindObjectOfType<StairProbe>() != null){
                GameObject.FindObjectOfType<StairProbe>().GetProbeObjectFromObject(GameObjectHit).GetComponent<Renderer>().material = ParkingMaterial;
            }
            ParkingMaterial = null;
            
        }
        if(!IsDoHover && ParkingMaterial != null && GameObjectHit != null && (GameObjectHit.CompareTag("Object") || GameObjectHit.CompareTag("ProbeObject"))){
            GameObjectHit.GetComponent<Renderer>().material = ParkingMaterial;
            foreach(Transform obj in GameObjectHit.transform){
                if(obj.gameObject.layer.Equals(LayerMask.NameToLayer("Camera 2"))){
                    continue;
                }
                obj.GetComponent<Renderer>().material = ParkingMaterial;
            }
            if(GameObject.FindObjectOfType<StairProbe>() != null){
                GameObject.FindObjectOfType<StairProbe>().GetProbeObjectFromObject(GameObjectHit).GetComponent<Renderer>().material = ParkingMaterial;
            }
            ParkingMaterial = null;
        }

        if(isDoRaycasting){
            this.RayCasting();
            this.RaycastAll();
        }

        if(setEyesPosition){
            this.EyesPosition = this.HandOptitrack.transform.position;
            setEyesPosition = false;
        }

        switch(this.feedback){
            case Feedback.Ray:
                this.RayFeedback.SetActive(true);
                if(isImpactMirror){
                    this.MirrorRayFeedback.SetActive(true);
                }else{
                    this.MirrorRayFeedback.SetActive(false);
                }

                if(isImpactARPortal){
                    this.ARPortalRayFeedback.SetActive(true);
                }else{
                    this.ARPortalRayFeedback.SetActive(false);
                }

                this.ObjectFeedback.SetActive(false);
                break;

            case Feedback.Object:
                this.ObjectFeedback.SetActive(true);
                this.RayFeedback.SetActive(false);
                this.MirrorRayFeedback.SetActive(false);
                break;

            case Feedback.Cursor:
                this.ObjectFeedback.SetActive(false);
                this.RayFeedback.SetActive(false);
                this.MirrorRayFeedback.SetActive(false);
                break;
            case Feedback.None:
                this.ObjectFeedback.SetActive(false);
                this.RayFeedback.SetActive(false);
                this.MirrorRayFeedback.SetActive(false);
                break;
            default:
                break;
        }

        if(getPointsAroundImpactPoint){
            GetPointsAroundImpactPoint(this.step, this.distanceMax);
        }

        GetImpactPointInGameObject();

        if(GameObjectHit != null && GameObjectHit.GetComponent<Renderer>() != null && (GameObjectHit.CompareTag("Object") || GameObjectHit.CompareTag("ProbeObject"))){
            ParkingMaterial = GameObjectHit.GetComponent<Renderer>().sharedMaterial;
            if(IsDoHover){
                GameObjectHit.GetComponent<Renderer>().material = HoverMaterial;
                foreach(Transform obj in GameObjectHit.transform){
                    if(obj.gameObject.layer.Equals(LayerMask.NameToLayer("Camera 2"))){
                        continue;
                    }
                    obj.GetComponent<Renderer>().material = HoverMaterial;
                }
            }
            
        }
        
    }

    public Vector3 GetImpact(){
        if(isImpactMirror){
            return this.ImpactPointInMirror;
        }else if(isImpactARPortal){
            return this.ImpactPointInARPortal;
        }else{
            return this.Impact;
        }
    }

    public List<GameObject> GetGameObjetsHit(){
        return this.GameObjetsHit;
    }


    // void OnDrawGizmos() {   
    //     Gizmos.DrawCube(this.Origin, new Vector3(0.05f, 0.05f, 0.05f));
    //     Gizmos.DrawLine(this.Origin, this.Impact);
        
    //     if(getPointsAroundImpactPoint){
    //         Gizmos.color = Color.red;
    //         foreach(Vector3 point in this.pointsAroundImpact){
    //             Gizmos.DrawLine(this.Impact, point);
    //             Gizmos.DrawSphere(point, 0.005f);
    //         }
    //     }
    // }
    public bool HandObserver(){
        return (PointerUtils.GetPointer<IMixedRealityPointer>(this.Handedness) != null);
    }

    public Vector3 HandInFoV(){
        if(PointerUtils.GetPointer<IMixedRealityPointer>(this.Handedness) != null)
            return Camera.main.WorldToViewportPoint(PointerUtils.GetPointer<IMixedRealityPointer>(this.Handedness).Position);

        return Vector3.one * -1;
    }

    public bool isRayOnFoV(){
        float delta = (this.Impact - this.Origin).magnitude/100.0f;
        for (int i=0; i<100; i++){
            Vector3 P = this.Origin + i*delta * this.Direction;
            Vector3 P_FoV = Camera.main.WorldToViewportPoint(P);
            if(!((P_FoV.x > 0.0f && P_FoV.x < 1.0f) && P_FoV.y > 0.0f && P_FoV.y < 1.0f)){
                return false;
            }
        }

        return true;
    }

    private void RayCasting(){
        IMixedRealityPointer pointer = PointerUtils.GetPointer<IMixedRealityPointer>(Handedness);
        if(pointer != null){
            pointer.SphereCastRadius = RadiusOfRay;
            pointer.PrioritizedLayerMasksOverride = new LayerMask[]{layerMask};
        }
        
        bool isPointerAvailable = pointer != null;
        bool isOptitrackHand = originOfRay is OriginOfRay.HandOptitrack;
        // MaxDistanceOfRay = Vector3.Distance(Impact, Origin);

        if (isPointerAvailable || isOptitrackHand){
            SetVisibilityOfFeedback(true);

            if (Use1EuroFilter){
                Direction = Vector3Filter.Filter(Direction);
            }

            if (isOptitrackHand){
                Origin = HandOptitrack.transform.position;
                Vector3 FingerPosition = HandOptitrack.transform.position + HandOptitrack.transform.forward * 0.04f;
                
                if(useEyes){
                    Origin = EyesPosition;
                    Direction = (FingerPosition - EyesPosition).normalized;
                }else{
                    Direction = HandOptitrack.transform.forward;
                }
                
                bool raycastHit;
                raycastHit = Physics.SphereCast(Origin, RadiusOfRay, Direction, out hit, MaxDistanceOfRay, layerMask);


                Impact = raycastHit ? hit.point : Origin + MaxDistanceOfRay * Direction;
                Direction = (Impact - Origin).normalized;
                ProjectedDirection = (Impact - SpaceGeometry.IntersectionPlaneRay(Vector3.up, Impact, Origin, Vector3.up)).normalized;
            }else{
                switch (originOfRay){
                    case OriginOfRay.Hand:
                    case OriginOfRay.Top:
                        Origin = pointer.Position;
                        
                        if(useEyes){
                            EyesPosition = Camera.main.transform.position;
                            Direction = (Origin - EyesPosition).normalized;
                            ProjectedDirection = (Impact - SpaceGeometry.IntersectionPlaneRay(Vector3.up, Impact, Origin, Vector3.up)).normalized;
                                
                            if(Physics.SphereCast(Origin, RadiusOfRay, Direction, out hit, MaxDistanceOfRay, layerMask)){
                                Impact = hit.point;
                                GameObjectHit = hit.transform.gameObject;

                                isImpactMirror = GameObjectHit.CompareTag("Mirror");
                                isImpactARPortal = GameObjectHit.CompareTag("ARPortal");
                            }else{
                                Impact = Origin + MaxDistanceOfRay * Direction;
                                GameObjectHit = null;
                                isImpactMirror = false;
                                isImpactARPortal = false;
                            }

                            foreach(RaycastHit hit in DirectRaycastsHit){
                                if(hit.transform != null && hit.transform.gameObject.CompareTag("ARPortal")){
                                    isImpactARPortal = true;
                                    GameObjectHit = hit.transform.gameObject;
                                    Impact = hit.point;
                                    break;
                                }
                            }
                        }else{
                            if(Physics.SphereCast(Origin, RadiusOfRay, Direction, out hit, MaxDistanceOfRay, layerMask)){
                                GameObjectHit = hit.transform.gameObject;
                                isImpactMirror = GameObjectHit.CompareTag("Mirror");
                                isImpactARPortal = GameObjectHit.CompareTag("ARPortal");
                            }else{
                                GameObjectHit = null;
                                isImpactMirror = false;
                                isImpactARPortal = false;
                            }

                            Impact = pointer.BaseCursor.Position;
                            Direction = (Impact - Origin).normalized;
                            ProjectedDirection = (Impact - SpaceGeometry.IntersectionPlaneRay(Vector3.up, Impact, Origin, Vector3.up)).normalized;

                            foreach(RaycastHit hit in DirectRaycastsHit){
                                if(hit.transform != null && hit.transform.gameObject.CompareTag("ARPortal")){
                                    isImpactARPortal = true;
                                    GameObjectHit = hit.transform.gameObject;
                                    Impact = hit.point;
                                    break;
                                }
                            }
                        }

                        if(isImpactMirror){
                            DoMirrorRaycasting(GameObjectHit);
                        }

                        if(isImpactARPortal){
                            DoARPortalRaycasting(GameObjectHit, GameObject.Find("ARPortalCamera").GetComponent<Camera>());
                        }
                        break;

                    case OriginOfRay.Fingers:
                        if (HandJointUtils.TryGetJointPose(trackedHandJoint1, Handedness, out MixedRealityPose joint1) &&
                            HandJointUtils.TryGetJointPose(trackedHandJoint2, Handedness, out MixedRealityPose joint2))
                        {
                            Origin = (joint1.Position + joint2.Position) / 2.0f;
                            Direction = joint1.Position - joint2.Position;
                            ProjectedDirection = (Impact - SpaceGeometry.IntersectionPlaneRay(Vector3.up, Impact, Origin, Vector3.up)).normalized;
                        }
                        break;
                }
            }
            ChangePositionOfFeedback();
        }else{
            SetVisibilityOfFeedback(false);
        }
    }

    private void ChangePositionOfFeedback(){
        switch(this.feedback){
            case Feedback.Ray:
                switch(this.originOfRay){
                    case OriginOfRay.Hand:
                        // ChangePositionOfRayFeedback(this.Origin + this.Direction * 0.15f, this.Impact + this.Direction * 0.005f);
                        
                        if(useEyes){
                            ChangePositionOfRayFeedback(this.Origin, this.Impact);
                        }else{
                            ChangePositionOfRayFeedback(this.Origin + this.Direction * this.DistanceOriginRay, this.Impact);
                        }
                        break;

                    case OriginOfRay.Top:
                        Vector3 posOfActiveCamera2 = this.GetComponent<CameraManager>().ActiveCamera.transform.position;
                        ChangePositionOfRayFeedback(posOfActiveCamera2 + 0.01f * this.GetComponent<CameraManager>().ActiveCamera.transform.up, this.Impact + this.Direction * 0.005f);
                        break;
                    
                    case OriginOfRay.HandOptitrack:
                        if(useEyes){    
                            ChangePositionOfRayFeedback(this.Origin + 0.3f * Vector3.down, this.Impact + this.Direction * 0.005f);
                        }else{
                            ChangePositionOfRayFeedback(this.Origin, this.Impact + this.Direction * 0.005f);
                        }
                        
                        break;
                }
                
                break;

            case Feedback.Object:
                ChangePositionOfObjectFeedback(this.Origin, this.Impact);
                break;
            case Feedback.None:
                break;
        }

    }
    private void ChangePositionOfRayFeedback(Vector3 A, Vector3 B){
        if(Vector3.Distance(A, B) < DistanceThreshold){
            this.RayFeedback.GetComponent<Renderer>().enabled = false;
            foreach(Transform child in this.RayFeedback.transform){
                child.GetComponent<Renderer>().enabled = false;
            }
            return;
        }else{
            this.RayFeedback.GetComponent<Renderer>().enabled = true;
            foreach(Transform child in this.RayFeedback.transform){
                child.GetComponent<Renderer>().enabled = true;
            }
        }
        this.RayFeedback.transform.position = (A + B)/2.0f;
        this.RayFeedback.transform.up = B - A;
        this.RayFeedback.transform.localScale = new Vector3(
            this.RadiusOfRayFeedback, 
            (B - A).magnitude/2.0f, 
            this.RadiusOfRayFeedback);
        
        foreach(Transform child in this.RayFeedback.transform){
            child.localScale = new Vector3(1, this.RadiusOfRayFeedback, 1);
            if(child.name.Equals("End")){
                child.localScale = new Vector3(
                    this.RadiusOfEndRay/this.RadiusOfRayFeedback, 
                    this.RadiusOfEndRay/((B - A).magnitude/2.0f), 
                    this.RadiusOfEndRay/this.RadiusOfRayFeedback);
            }
        }
        // if(isImpactMirror){
        //     ChangePositionOfMirrorRayFeedback(B, ImpactPointInMirror);
        // }
        
    }
    private void ChangePositionOfObjectFeedback(Vector3 A, Vector3 B){
        this.ObjectFeedback.transform.position = B;
        this.ObjectFeedback.transform.localScale = new Vector3(RadiusOfObjectFeedback, this.RadiusOfObjectFeedback, RadiusOfObjectFeedback);
    }
    private void SetVisibilityOfFeedback(bool visibility){
        switch(this.feedback){
            case Feedback.Ray:
                SetVisibilityOfRayFeedback(visibility);

                if(isImpactMirror){
                    SetVisibilityOfMirrorRayFeedback(visibility);
                }else{
                    SetVisibilityOfMirrorRayFeedback(!visibility);
                }

                if(isImpactARPortal){
                    SetVisibilityOfARPortalRayFeedback(visibility);
                }else{
                    SetVisibilityOfARPortalRayFeedback(!visibility);
                }

                SetVisibilityOfObjectFeedback(!visibility);
                break;
            case Feedback.Object:
                SetVisibilityOfObjectFeedback(visibility);
                SetVisibilityOfRayFeedback(!visibility);
                SetVisibilityOfMirrorRayFeedback(!visibility);
                break;
            case Feedback.Cursor:
                SetVisibilityOfObjectFeedback(!visibility);
                SetVisibilityOfRayFeedback(!visibility);
                SetVisibilityOfMirrorRayFeedback(!visibility);
                break;
            case Feedback.None: 
                SetVisibilityOfObjectFeedback(!visibility);
                SetVisibilityOfRayFeedback(!visibility);

                if(isImpactMirror){
                    SetVisibilityOfMirrorRayFeedback(!visibility);
                }else{
                    SetVisibilityOfMirrorRayFeedback(!visibility);
                }

                if(isImpactARPortal){
                    SetVisibilityOfARPortalRayFeedback(!visibility);
                }else{
                    SetVisibilityOfARPortalRayFeedback(!visibility);
                }
                break;
        }
    }
    private void SetVisibilityOfRayFeedback(bool visibility){
        if(this.RayFeedback.GetComponent<Renderer>().enabled != visibility)
            this.RayFeedback.GetComponent<Renderer>().enabled = visibility;
            foreach(Transform child in this.RayFeedback.transform){
                child.GetComponent<Renderer>().enabled = visibility;
            }
    }

    private void SetVisibilityOfMirrorRayFeedback(bool visibility){
        if(this.MirrorRayFeedback.GetComponent<Renderer>().enabled != visibility)
            this.MirrorRayFeedback.GetComponent<Renderer>().enabled = visibility;
            foreach(Transform child in this.MirrorRayFeedback.transform){
                child.GetComponent<Renderer>().enabled = visibility;
            }
    }

    private void SetVisibilityOfARPortalRayFeedback(bool visibility){
        if(this.ARPortalRayFeedback.GetComponent<Renderer>().enabled != visibility)
            this.ARPortalRayFeedback.GetComponent<Renderer>().enabled = visibility;
            foreach(Transform child in this.ARPortalRayFeedback.transform){
                child.GetComponent<Renderer>().enabled = visibility;
            }
    }
    private void SetVisibilityOfObjectFeedback(bool visibility){
        if(this.ObjectFeedback.GetComponent<Renderer>().enabled != visibility)
            this.ObjectFeedback.GetComponent<Renderer>().enabled = visibility;
    }
    private void RaycastAll(){
        this.GameObjetsHit.Clear();
        this.DirectRaycastsHit.Clear();

        RaycastHit [] hits;
        
        hits = Physics.SphereCastAll(this.Origin, this.RadiusOfRay, this.Direction, this.MaxDistanceOfRay, layerMask);

        foreach(RaycastHit hit in hits){
            this.GameObjetsHit.Add(hit.transform.gameObject);
            this.DirectRaycastsHit.Add(hit);
        }
    }
    private void GetPointsAroundImpactPoint(int step, float distanceMax){
        // Récuperer les points autour du point d'impact du rayon
        this.pointsAroundImpact.Clear();
        
        for(float theta = 0; theta < 2 * Mathf.PI; theta+= 2 * Mathf.PI/step){
            for(float phi = 0; phi < 2 * Mathf.PI; phi+= 2 * Mathf.PI/step){
                float x = Mathf.Sin(theta) * Mathf.Cos(phi);
                float y = Mathf.Sin(theta) * Mathf.Sin(phi);
                float z = Mathf.Cos(theta);
                Vector3 direction = new Vector3(x, y, z);

                if (Physics.Raycast(this.GetImpact(), direction, out RaycastHit hit, distanceMax, layerMask)){
                    this.pointsAroundImpact.Add(hit.point);
                }
            }
        }
    }
    private void GetImpactPointInGameObject(){
        if(this.GameObjectHit != null && this.GameObjetsHit.Count > 0){
            if(GameObjectHit.CompareTag("Object")){
                this.ImpactPointInGameObject = new Vector3(
                    this.GameObjectHit.transform.position.x, 
                    this.GetImpact().y, 
                    this.GameObjectHit.transform.position.z);
            }else{
                this.ImpactPointInGameObject = GetImpact();
            }
            
        }else{
            this.ImpactPointInGameObject = GetImpact();
        }
    }

    void OnDrawGizmos(){
        if(!isImpactMirror)
            return;
        GameObject camera = GameObject.Find("ARMirror").GetComponentInChildren<Camera>().gameObject;
        GameObject mirror = GameObject.Find("ARMirror");
        
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(camera.transform.position + camera.transform.forward, 0.004f);
        Vector3 CameraFoVTopRight = camera.transform.position + camera.transform.forward + 0.15f * camera.transform.up + 0.15f * camera.transform.right;
        Vector3 CameraFoVTopLeft = camera.transform.position + camera.transform.forward + 0.15f * camera.transform.up - 0.15f * camera.transform.right;
        Vector3 CameraFoVBottomRight = camera.transform.position + camera.transform.forward - 0.15f * camera.transform.up + 0.15f * camera.transform.right;
        Vector3 CameraFoVBottomLeft = camera.transform.position + camera.transform.forward - 0.15f * camera.transform.up - 0.15f * camera.transform.right;

        Gizmos.DrawLine(CameraFoVTopRight, CameraFoVTopLeft);
        Gizmos.DrawLine(CameraFoVTopLeft, CameraFoVBottomLeft);
        Gizmos.DrawLine(CameraFoVBottomLeft, CameraFoVBottomRight);
        Gizmos.DrawLine(CameraFoVBottomRight, CameraFoVTopRight);
        Gizmos.DrawLine(CameraFoVTopLeft, CameraFoVBottomRight);
        Gizmos.DrawLine(CameraFoVTopRight, CameraFoVBottomLeft);

        // Vector3 p = SpaceGeometry.IntersectionPlaneRay(camera.transform.forward, camera.transform.position + camera.transform.forward, Origin, Direction);
        // Gizmos.color = Color.green;
        // Gizmos.DrawSphere(p, 0.004f);
        Vector3 impactInMirror = new Vector3(
            mirror.transform.InverseTransformPoint(Impact).x * mirror.transform.localScale.x,
            mirror.transform.InverseTransformPoint(Impact).y * mirror.transform.localScale.y,
            mirror.transform.InverseTransformPoint(Impact).z * mirror.transform.localScale.z);


        Vector3 p = camera.transform.position + camera.transform.forward + impactInMirror.x * camera.transform.right + impactInMirror.y * camera.transform.up;
        Gizmos.DrawSphere(Impact, 0.004f);
        Gizmos.DrawLine(Impact, p);
        Gizmos.DrawCube(p, new Vector3(0.004f, 0.004f, 0.004f));

        // Debug.Log($"IMPACT IN MIRROR {impactInMirror}");
    }

    private void DoMirrorRaycasting(GameObject mirror){
        if(!isImpactMirror)
            return;

        // Debug
        GameObject camera = mirror.transform.parent.GetComponentInChildren<Camera>().gameObject;
        // TEST

        Vector3 impactInMirror = new Vector3(
            mirror.transform.parent.InverseTransformPoint(Impact).x * mirror.transform.parent.localScale.x,
            mirror.transform.parent.InverseTransformPoint(Impact).y * mirror.transform.parent.localScale.y,
            mirror.transform.parent.InverseTransformPoint(Impact).z * mirror.transform.parent.localScale.z);


        Vector3 impactInCameraFoV = camera.transform.position + camera.transform.forward + impactInMirror.x * camera.transform.right + impactInMirror.y * camera.transform.up;


        Vector3 cameraPosition = camera.transform.position;
        Vector3 mirrorDirection = (impactInCameraFoV - cameraPosition).normalized;
        

        Vector3 correctedImpactOnMirror = SpaceGeometry.IntersectionPlaneRay(
            GameObject.Find("ARMirror").transform.forward, 
            GameObject.Find("ARMirror").transform.position, 
            impactInCameraFoV, 
            mirrorDirection);
        

        if(Physics.SphereCast(correctedImpactOnMirror, RadiusOfRay, mirrorDirection, out hit, 2 * MaxDistanceOfRay, layerMask)){
            GameObjectHit = hit.transform.gameObject;
            ImpactPointInMirror = hit.point;
        }else{
            GameObjectHit = null;
            ImpactPointInMirror = correctedImpactOnMirror + 2 * MaxDistanceOfRay * mirrorDirection;
        }

        this.GameObjetsHit.Clear();
        RaycastHit [] hits;   
        hits = Physics.SphereCastAll(correctedImpactOnMirror, RadiusOfRay, mirrorDirection, MaxDistanceOfRay, layerMask);
        foreach(RaycastHit hit in hits){
            this.GameObjetsHit.Add(hit.transform.gameObject);
        }

        ChangePositionOfMirrorRayFeedback(Impact, ImpactPointInMirror);
    }

    private void ChangePositionOfMirrorRayFeedback(Vector3 A, Vector3 B){
        this.MirrorRayFeedback.transform.position = (A + B)/2.0f;
        this.MirrorRayFeedback.transform.up = B - A;
        this.MirrorRayFeedback.transform.localScale = new Vector3(
            this.RadiusOfRayFeedback, 
            (B - A).magnitude/2.0f, 
            this.RadiusOfRayFeedback);
        
        foreach(Transform child in this.MirrorRayFeedback.transform){
            child.localScale = new Vector3(1, this.RadiusOfRayFeedback, 1);
            if(child.name.Equals("End")){
                child.localScale = new Vector3(
                    this.RadiusOfEndRay/this.RadiusOfRayFeedback, 
                    this.RadiusOfEndRay/((B - A).magnitude/2.0f), 
                    this.RadiusOfEndRay/this.RadiusOfRayFeedback);
            }
        }
    }

    private void DoARPortalRaycasting(GameObject arPortal, Camera arPortalCamera){
        if(!isImpactARPortal)
            return;

        Vector3 localImpact = arPortal.transform.InverseTransformPoint(Impact);
        localImpact = new Vector3(localImpact.x, localImpact.y, 0);

        float theta = arPortalCamera.fieldOfView * Mathf.Deg2Rad / 2;
        float newX = - 2 * localImpact.x * Mathf.Tan(theta) * 0.01f;
        float newY = - 2 * localImpact.y * Mathf.Tan(theta) * 0.01f;

        Vector3 arPortalRay = arPortalCamera.transform.right * newX + 
                         arPortalCamera.transform.up * newY + 
                         arPortalCamera.transform.forward * 0.01f;
        arPortalRay = arPortalRay.normalized;

        LayerMask arPortalLayerMask = layerMask;
        arPortalLayerMask &= ~(1 << LayerMask.NameToLayer("ARPortal"));

        if(Physics.SphereCast(arPortalCamera.transform.position, RadiusOfRay, arPortalRay, out hit, 2 * MaxDistanceOfRay, arPortalLayerMask)){
            GameObjectHit = hit.transform.gameObject;
            ImpactPointInARPortal = hit.point;
        }else{
            GameObjectHit = null;
            ImpactPointInARPortal = arPortalCamera.transform.position + 2 * MaxDistanceOfRay * arPortalRay;
        }

        this.GameObjetsHit.Clear();
        RaycastHit [] hits;   
        hits = Physics.SphereCastAll(arPortalCamera.transform.position, RadiusOfRay, arPortalRay, MaxDistanceOfRay, arPortalLayerMask);
        foreach(RaycastHit hit in hits){
            this.GameObjetsHit.Add(hit.transform.gameObject);
        }

        ChangePositionOfARPortalRayFeedback(arPortalCamera.transform.position, ImpactPointInARPortal);
    }

    private void ChangePositionOfARPortalRayFeedback(Vector3 A, Vector3 B){
        this.ARPortalRayFeedback.transform.position = (A + B)/2.0f;
        this.ARPortalRayFeedback.transform.up = B - A;
        this.ARPortalRayFeedback.transform.localScale = new Vector3(
            this.RadiusOfRayFeedback, 
            (B - A).magnitude/2.0f, 
            this.RadiusOfRayFeedback);
        
        foreach(Transform child in this.ARPortalRayFeedback.transform){
            child.localScale = new Vector3(1, this.RadiusOfRayFeedback, 1);
            if(child.name.Equals("End")){
                child.localScale = new Vector3(
                    this.RadiusOfEndRay/this.RadiusOfRayFeedback, 
                    this.RadiusOfEndRay/((B - A).magnitude/2.0f), 
                    this.RadiusOfEndRay/this.RadiusOfRayFeedback);
            }
        }
    }

    public void ChangeMaterialOfRay(Material m){
        this.RayFeedback.GetComponent<Renderer>().material = m;
        this.MirrorRayFeedback.GetComponent<Renderer>().material = m;
    }

    public void OnActionStarted(BaseInputEventData eventData){
        if(eventData.MixedRealityInputAction.Description.Equals("Grip Press")){
            ChangeMaterialOfRay(RayPinchMaterial);
        }
    }

    public void OnActionEnded(BaseInputEventData eventData){
        if(eventData.MixedRealityInputAction.Description.Equals("Grip Press")){
            ChangeMaterialOfRay(RayMaterial);
        }
    }
}