using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;

public class ExpeManagerOccultation : mqttController, IMixedRealityInputActionHandler{
    [Header("PARAMETRES DE L'EXPE")]
    public string NAME_EXPE = "Occultation";
    public string UserID = "0";
    public enum STATE{WAITING, MQTT, SETUP, TRAINING, EXPERIMENT ,END}
    public enum ACTION{MOVEMENT, SELECTION, WAITING, END}
    public STATE State = STATE.WAITING;
    public ACTION Action = ACTION.WAITING;
    public enum TI{ARMirror, ARPortal, VMirror, ClippingPlane, AscendingProbe, BalloonProbe, Baseline, ConeProbe}
    public TI Technique = TI.ARMirror;
    public enum SELECTION_MODE{PINCH, CONTROLLER};
    public SELECTION_MODE SelectionMode = SELECTION_MODE.CONTROLLER;
    private STATE PreviousState = STATE.WAITING;
    public GameObject ARMirrorGameObject;
    public GameObject ARPortalGameObject;
    public GameObject VMirrorGameObject;
    public GameObject ClippingPlaneGameObject;
    public GameObject StairProbeGameObject;
    public GameObject BalloonProbeGameObject;
    public GameObject ConeProbeGameObject;
    public FeedBackManager FeedBackManager;

    [Header("INFORMATIONS")]
    public TextMeshPro TextInfo;
    public TextMeshPro DebugText;
    public GameObject ConsigneGameObject;
    public bool PlaceConsigne = false;
    public Vector3 ConsignePosition = new Vector3(0,0,1.5f);
    public GameObject Menu;
    public bool PlaceMenu = false;
    public Vector3 MenuPosition = new Vector3(-.3f,0,1.5f);
    public GameObject NextObject_Text;
    public GameObject CurrentObject_Text;
    public GameObject HeadZone = null;
    public bool DoPlaceHeadZone = false;

    [Header("ADMIN")]
    public bool GoToNextTarget = false;
    public bool Click = false;
    public bool TargetChaining = false;
    public int NbTargetChaining = 2;
    public int NbTargetChainingDone = 0;



    [Header("TACHE")]
    public List<GameObject> CurrentTargets = new();
    private bool IsCurrentTargetsListGenerated = false;
    public GameObject GameObjectTarget = null;
    public List<GameObject> GameObjectsTargets = new(); // TargetChaining
    public List<GameObject> GameObjectsTargetsDone = new(); // TargetChaining
    public GameObject TargetJustPointedAt = null;
    public GameObject TargetJustSelected = null;
    public int IndexTarget = 0;
    public bool IsInSelection = false;
    public bool IsTargetGoodSelected = false;
    public float FalsePositiveSecurity = 0.3f;
    // private float TimeDelayFalsePositive = 0f;
    public bool IsTechniqueIsInMovement = false;
    private bool IsSendLogSelectionNeedToBeSend = false;
    public bool IsOrWasInMoveState = false;

    [Header("DONNEES")]
    public float TimeExpe = 0;
    public float TimeToSelect = 0;
    public float TimeInWait = 0;
    public float TimeToSeeTarget = 0;
    public bool IsTargetSeen = false;
    public float TimeInMoveState = 0;
    public float TimeInFirstMoveState = 0;
    public float TimeInMoveStateSinceLastSelection = 0;
    public float TimeInSelectState = 0;
    public float TimeInFirstSelectState = 0;
    public float TimeInSelectStateSinceLastSelection = 0;
    public float TimeSinceLastSelection = 0;
    public float arMirrorTimeInRotationState = 0;
    public float vMirrorTimeInAdjustState = 0;
    public int NbBadSelection = 0;
    private Vector3 PositionOfImpactPointOnPress;
    public float DistanceDueToPinch = 0.0f;

    public int NbRayOnConsigne = 0;
    public bool IsRayOnConsigne = false;

    [Header("FACTEURS")]
    public GameObject Model;
    public int NbRepetition = 3;
    public int NbTrials = 10;
    

    [Header("PROPERTIES")]
    public Material ObjectToSelectMaterial;
    public Material NextObjectToSelectMaterial;
    public Material ObjectGoodSelectMaterial;
    public Material ObjectBadSelectMaterial;
    public Material ObjectDefaultMaterial;

    public List<GameObject> Targets_Far = new();
    public List<GameObject> Targets_Middle = new();
    public List<GameObject> Targets_Near = new();

    [Header("LOG")]
    public mqttReceiver mqttReceiver;
    public bool IsMQTTConnected = false;
    private float TimeToConnectMQTT = 0;
    private readonly List<string> MQTTmsgs = new List<string>();

    public float DelayMsg = 0.200f;
    private float TimeLogMsg = 0;
    private InCameraDetector inCameraDetector;

    private bool IsInteractWithSlider = false;

    private void OnEnable(){
        // Instruct Input System that we would like to receive all input events of type
        CoreServices.InputSystem?.RegisterHandler<IMixedRealityInputActionHandler>(this);

        JoyConEventManager.buttonAction += OnButtonAction;
    }

    private void OnDisable(){
        // This component is being destroyed
        CoreServices.InputSystem?.UnregisterHandler<IMixedRealityInputActionHandler>(this);
    }
    

    void Start(){
        State = STATE.WAITING;
        Action = ACTION.WAITING;
        GoToNextTarget = false;
        Click = false;
        IndexTarget = 0;

        inCameraDetector = GetComponent<InCameraDetector>();
    }

    void Update(){
        // Changement d'état
        if(State != PreviousState){
            // if(!IsMQTTConnected && PreviousState != STATE.WAITING){
            //     State = PreviousState;
            //     return;
            // }
            Debug.Log("State changed to " + State);

            PreviousState = State;
            IsCurrentTargetsListGenerated = false;

            if(!IsCurrentTargetsListGenerated){
                GenerateRandomCurrentTargetList(State, NbRepetition);
            }

            switch(State){
                case STATE.WAITING:
                    break;
                case STATE.MQTT:
                    break;
                case STATE.SETUP:
                    SetTI();
                    PlaceHeadZone();
                    break;
                case STATE.TRAINING:
                case STATE.EXPERIMENT:
                    Action = ACTION.WAITING;
                    break;
                case STATE.END:
                    break;
            }

            ResetData();

            IndexTarget = 0;
            if(CurrentTargets.Count > 0){

                if(TargetChaining){
                    GameObjectsTargetsDone.Clear();
                    NbTargetChainingDone = 0;
                    if(GameObjectsTargets != null && GameObjectsTargets.Count > 0){
                        foreach(GameObject target in GameObjectsTargets){
                            target.GetComponent<Renderer>().material = ObjectDefaultMaterial;
                            foreach(Transform obj in target.transform){
                                obj.GetComponent<Renderer>().material = ObjectDefaultMaterial;
                            }
                        }
                    }
                    GameObjectsTargets.Clear();

                    for(int i=0; i<NbTargetChaining; i++){
                        if(IndexTarget+i < CurrentTargets.Count){
                            GameObjectsTargets.Add(CurrentTargets[IndexTarget+i]);
                        }
                    }
                    switch(Technique){
                        case TI.ARMirror:
                        case TI.VMirror:
                        case TI.ARPortal:
                        case TI.ClippingPlane:
                        case TI.Baseline:
                            inCameraDetector.SetTarget(GameObjectsTargets);
                            break;
                        case TI.AscendingProbe:
                            List<GameObject> l1 = new List<GameObject>();
                            foreach(GameObject t in GameObjectsTargets){
                                l1.Add(StairProbeGameObject.GetComponent<StairProbe>().GetProbeObjectFromObject(t));
                            }
                            inCameraDetector.SetTarget(l1);
                            break;
                        case TI.BalloonProbe:
                            List<GameObject> l2 = new List<GameObject>();
                            foreach(GameObject t in GameObjectsTargets){
                                l2.Add(BalloonProbeGameObject.GetComponent<BalloonProbe>().GetProbeObjectFromObject(t));
                            }
                            inCameraDetector.SetTarget(l2);
                            break;
                        case TI.ConeProbe:
                            List<GameObject> l3 = new List<GameObject>();
                            foreach(GameObject t in GameObjectsTargets){
                                l3.Add(ConeProbeGameObject.GetComponent<ConeProbe>().GetProbeObjectFromObject(t));
                            }
                            inCameraDetector.SetTarget(l3);
                            break;
                    }

                    // UpdateInstruction();

                    for (int i = 0; i < GameObjectsTargets.Count; i++) {
                        var material = (i == 0) ? ObjectToSelectMaterial : NextObjectToSelectMaterial;
                        var target = GameObjectsTargets[i];
                        target.GetComponent<Renderer>().material = material;
                        foreach (Transform obj in target.transform) {
                            obj.GetComponent<Renderer>().material = material;
                        }
                    }
                    
                }else{
                    if(GameObjectTarget != null){
                        GameObjectTarget.GetComponent<Renderer>().material = ObjectDefaultMaterial;
                        foreach(Transform obj in GameObjectTarget.transform){
                            obj.GetComponent<Renderer>().material = ObjectDefaultMaterial;
                        }
                    }

                    GameObjectTarget = CurrentTargets[IndexTarget];
                    var target = GameObjectTarget;
                    switch(Technique){
                        case TI.ARMirror:
                        case TI.VMirror:
                        case TI.ARPortal:
                        case TI.ClippingPlane:
                        case TI.Baseline:
                            inCameraDetector.SetTarget(target);
                            break;
                        case TI.AscendingProbe:
                            inCameraDetector.SetTarget(StairProbeGameObject.GetComponent<StairProbe>().GetProbeObjectFromObject(target));
                            break;
                        case TI.BalloonProbe:
                            inCameraDetector.SetTarget(BalloonProbeGameObject.GetComponent<BalloonProbe>().GetProbeObjectFromObject(target));
                            break;
                        case TI.ConeProbe:
                            inCameraDetector.SetTarget(ConeProbeGameObject.GetComponent<ConeProbe>().GetProbeObjectFromObject(target));
                            break;
                    }

                    // UpdateInstruction();
                

                    GameObjectTarget.GetComponent<Renderer>().material = ObjectToSelectMaterial;
                    foreach(Transform obj in GameObjectTarget.transform){
                        obj.GetComponent<Renderer>().material = ObjectToSelectMaterial;
                    }
                }               
            }else{
                Debug.Log("No target found");
            }
        }

        if(PlaceConsigne){
            PlaceConsigne = false;
            ConsigneGameObject.SetActive(true);
            ConsigneGameObject.transform.position = Model.transform.position + ConsignePosition.x * Model.transform.right + ConsignePosition.y * Model.transform.up + ConsignePosition.z * Model.transform.forward;
            ConsigneGameObject.transform.rotation = Camera.main.transform.rotation;
        }

        if(PlaceMenu){
            PlaceMenu = false;
            Menu.SetActive(true);
            Menu.transform.position = Camera.main.transform.position + MenuPosition.y * Camera.main.transform.up + MenuPosition.z * Camera.main.transform.forward;

            Menu.transform.Find("ButtonCollection").transform.localPosition = -MenuPosition.x * Camera.main.transform.right;
            Menu.transform.Find("ButtonCollection").transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward, Vector3.up);

            Menu.transform.Find("SliderCollection").transform.localPosition = MenuPosition.x * Camera.main.transform.right;
            Menu.transform.Find("SliderCollection").transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward, Vector3.up);
        }

        if(DoPlaceHeadZone){
            DoPlaceHeadZone = false;
            PlaceHeadZone();
        }

        // Text
        DebugText.SetText(
            $"Etat : {State}\n" + 
            $"TI : {Technique}\n" + 
            $"Action : {Action}\n" + 
            $"Temps : {Math.Round(TimeExpe,2)}s\n" + 
            $"Temps de selection : {Math.Round(TimeToSelect,2)}s\n" +
            $"Cible  {IndexTarget+1}/{CurrentTargets.Count}\n"
            );

        switch (State){
            case STATE.WAITING:
                TextInfo.SetText($"Attente du début de l'expérience\n{UserID}");
                break;
            case STATE.MQTT:
                
                if(!IsMQTTConnected){
                    TextInfo.SetText($"MQTT connection in progress\n{UserID}");
                    GetMessageMQTT();
                    if(MQTTmsgs.Count > 0){
                        foreach(string msg in MQTTmsgs){
                            if(msg.Contains("World")){
                                IsMQTTConnected = true;
                            }
                        }
                        MQTTmsgs.Clear();
                    }

                    TimeToConnectMQTT += Time.deltaTime;
                    if(TimeToConnectMQTT > 1){
                        this.PublishMQTT("Hello", "test");
                        TimeToConnectMQTT = 0;
                    }
                }else{
                    TextInfo.SetText($"Connected to MQTT\n{UserID}");
                }
                break;

            case STATE.SETUP:
                SetTI();
                TextInfo.SetText($"Technique {Technique}");
                SetupModel();
                SetupTargetsLists();
                ResetTechnique();
                HideTechnique();
                TimeExpe = 0;
                if(Click){
                    Click = false;
                    State = STATE.TRAINING;
                    Action = ACTION.WAITING;
                    ResetTechnique();
                }
                break;

            case STATE.TRAINING:
            case STATE.EXPERIMENT:
                if(GoToNextTarget){
                    GoToNextTarget = false;
                    SendLog();
                    NextTarget();
                    Action = ACTION.WAITING;
                }

                TimeExpe += Time.deltaTime;
                PlaceText();
                switch(Action){
                    case ACTION.MOVEMENT:
                        
                        if(State == STATE.TRAINING){
                            TextInfo.SetText($"Training\nTarget {IndexTarget+1+NbTargetChainingDone}/{CurrentTargets.Count-1}");
                        }else{
                            TextInfo.SetText($"Task\nTarget {IndexTarget+1+NbTargetChainingDone}/{CurrentTargets.Count-1}");
                        }
                        
                        // Le compteur de selection commence au moment où on quitte la consigne
                        if(FeedBackManager.GameObjectHit != null && FeedBackManager.GameObjectHit.Equals(GameObject.Find("Consigne"))){
                            IsRayOnConsigne = true;
                        }else{
                            if(IsRayOnConsigne && NbRayOnConsigne == 0 && Technique != TI.Baseline){
                                TimeToSelect = 0;
                                TimeInMoveState = 0;
                                TimeInFirstMoveState = 0;
                            }
                            if(IsRayOnConsigne){
                                NbRayOnConsigne++;
                            }
                            IsRayOnConsigne = false;
                        }
                        TimeToSelect += Time.deltaTime;
                        
                        // if(TimeDelayFalsePositive > 0){
                        //     TimeDelayFalsePositive -= Time.deltaTime;
                        // }
                        

                        if(NbBadSelection > 0){
                            TimeSinceLastSelection += Time.deltaTime;
                        }

                        
                        // TimeToSelectTargetAfterTIPlacement += Time.deltaTime;

                        TimeLogMsg += Time.deltaTime;
                        if(TimeLogMsg > DelayMsg){
                            TimeLogMsg = 0;
                            // SendLog();
                        }

                        bool isTargetVisible;
                        if (TargetChaining){
                            isTargetVisible = false;

                            foreach(GameObject target in GameObjectsTargets){
                                isTargetVisible = isTargetVisible || CheckTargetVisibility(inCameraDetector.camera, target);
                            }
                        }else{
                            isTargetVisible = CheckTargetVisibility(inCameraDetector.camera, GameObjectTarget);
                        }
                        // Debug.Log($"Cible vue ? {isTargetVisible}");

                        if(!IsTargetSeen && isTargetVisible){
                            IsTargetSeen = true;
                            TimeToSeeTarget = TimeToSelect;
                        }
                        
                        if(IsTechniqueIsInMovement || (Technique.Equals(TI.Baseline) && this.GetComponent<BaselineManager>().mode.Equals(BaselineManager.Mode.HIDE))){
                            TimeInMoveState += Time.deltaTime;
                            

                            if(NbBadSelection > 0){
                                TimeInMoveStateSinceLastSelection += Time.deltaTime;
                            }else{
                                TimeInFirstMoveState += Time.deltaTime;
                            }
                            // TimeToSelectTargetAfterTIPlacement = TimeToSelect - TimeInMoveState;
                        }else{
                            TimeInSelectState += Time.deltaTime;

                            if(NbBadSelection > 0){
                                TimeInSelectStateSinceLastSelection += Time.deltaTime;
                            }else{
                                TimeInFirstSelectState += Time.deltaTime;
                            }
                        }

                        if(Technique == TI.ARMirror){
                            if(ARMirrorGameObject.GetComponent<ARMirrorManager>().mode == ARMirrorManager.Mode.ROTATE || 
                                ARMirrorGameObject.GetComponent<ARMirrorManager>().mode == ARMirrorManager.Mode.ADJUST){
                                arMirrorTimeInRotationState += Time.deltaTime;
                            }
                        }

                        if(Technique == TI.VMirror){
                            if(VMirrorGameObject.GetComponent<vMirrorManager>().mode == vMirrorManager.Mode.ADJUST){
                                vMirrorTimeInAdjustState += Time.deltaTime;
                            }
                        }

                        
                        break;

                    case ACTION.SELECTION:
                        if(IsTargetGoodSelected){
                            if(HeadZone != null && !IsCameraInHeadZone()){
                                TextInfo.SetText($"Go back in front of the model");
                                if((Technique.Equals(TI.Baseline) && this.GetComponent<BaselineManager>().mode.Equals(BaselineManager.Mode.HIDE))){
                                    TimeInMoveState += Time.deltaTime;
                                }else{
                                    TimeInSelectState += Time.deltaTime;
                                    if(NbBadSelection > 0){
                                        TimeInSelectStateSinceLastSelection += Time.deltaTime;
                                    }else{
                                        TimeInFirstSelectState += Time.deltaTime;
                                    }
                                }
                                TimeToSelect += Time.deltaTime;
                                

                                
                                
                                if(!IsSendLogSelectionNeedToBeSend){

                                    if(TargetChaining){

                                        if (NbTargetChainingDone+1 < GameObjectsTargets.Count) {
                                            SetTargetMaterials(GameObjectsTargets[NbTargetChainingDone+1], ObjectToSelectMaterial);
                                        }

                                        if(NbTargetChainingDone+1 >= NbTargetChaining){
                                            HideTechnique();
                                        }
                                    }else{
                                        HideTechnique();
                                    }
                                    UpdateMaterialOfObjectAfterSelection(true);
                                }
                                IsSendLogSelectionNeedToBeSend = true;

                            } else{
                                SendLog();
                                IsTargetGoodSelected = false;

                                if(TargetChaining){
                                    NbTargetChainingDone++;

                                    if (NbTargetChainingDone < GameObjectsTargets.Count) {
                                        SetTargetMaterials(GameObjectsTargets[NbTargetChainingDone], ObjectToSelectMaterial);
                                    }

                                    if(NbTargetChainingDone >= NbTargetChaining){
                                        HideTechnique();
                                    }
                                }else{
                                    HideTechnique();
                                }
                                UpdateMaterialOfObjectAfterSelection(true);
                            
                                if(TargetChaining){
                                    if(NbTargetChainingDone >= NbTargetChaining){
                                        SetTargetMaterials(GameObjectsTargets[NbTargetChainingDone-1], ObjectDefaultMaterial);

                                        NextTarget();
                                    }
                                }else{
                                    NextTarget();
                                }
                                
                                Action = ACTION.WAITING;
                                TargetJustSelected = null;
                                IsSendLogSelectionNeedToBeSend = false;
                            }

                        }else{
                            SendLog();
                            NbBadSelection++;
                            UpdateMaterialOfObjectAfterSelection(false);
                            Action = ACTION.MOVEMENT;
                            TimeSinceLastSelection = 0;
                            TimeInMoveStateSinceLastSelection = 0;
                            TargetJustSelected = null;
                        }
                        
                        break;

                    case ACTION.WAITING:
                        TimeInWait += Time.deltaTime;

                        // Debug.Log($"Waiting");
                        ResetMaterialsOfTargets();
                        if(FeedBackManager.GameObjectHit != null && FeedBackManager.GameObjectHit.Equals(GameObject.Find("Consigne"))) {
                            TextInfo.SetText($"Click to continue\nTarget {IndexTarget+1+(NbTargetChainingDone != NbTargetChaining ? NbTargetChainingDone : 0)}/{CurrentTargets.Count-1}");
                        }else{
                            TextInfo.SetText($"Point to the instruction\nTarget {IndexTarget+1+(NbTargetChainingDone != NbTargetChaining ? NbTargetChainingDone : 0)}/{CurrentTargets.Count-1}");
                        }

                        if(TargetChaining){
                            // Debug.Log($"Target chaining");
                            if(IndexTarget >= CurrentTargets.Count - 1){
                                HideTechnique();
                                
                                if(Click && FeedBackManager.GameObjectHit != null && FeedBackManager.GameObjectHit.Equals(GameObject.Find("Consigne"))){
                                    Click = false;
                                    // On passe à la cible suivante
                                    Action = ACTION.MOVEMENT;
                                    ResetData();
                                    ResetTechnique();
                                    
                                    // TEST
                                    // NextTarget();
                                }
                            }else if(NbTargetChainingDone >= NbTargetChaining){
                                // Debug.Log($"NbTargetChainingDone >= NbTargetChaining {NbTargetChainingDone} {NbTargetChaining}");
                                HideTechnique();
                                // Debug.Log($"Hide Technique Done");
                                // Debug.Log($"{Click} {FeedBackManager.GameObjectHit} {FeedBackManager.GameObjectHit.Equals(GameObject.Find("Consigne"))}");

                                if(Click && FeedBackManager.GameObjectHit != null && FeedBackManager.GameObjectHit.Equals(GameObject.Find("Consigne"))){
                                    Debug.Log($"Click on consigne");
                                    Click = false;
                                    NbTargetChainingDone = 0;
                                    // On passe à la cible suivante
                                    Action = ACTION.MOVEMENT;
                                    ResetData();
                                    ResetTechnique();
                                    
                                    // TEST
                                    // NextTarget(); 
                                }
                            }else if(IndexTarget == 0){
                                // Debug.Log($"Index target {IndexTarget}");
                                if(Click && FeedBackManager.GameObjectHit != null && FeedBackManager.GameObjectHit.Equals(GameObject.Find("Consigne"))){
                                    Debug.Log($"Click on consigne");
                                    Click = false;
                                    NbTargetChainingDone = 0;
                                    // On passe à la cible suivante
                                    Action = ACTION.MOVEMENT;
                                    ResetData();
                                    ResetTechnique();
                                    
                                    // TEST
                                    // NextTarget(); 
                                }
                            }else{
                                // Debug.Log("WAITING GO TO MOVEMENT");
                                Action = ACTION.MOVEMENT;
                                ResetData();
                                ResetTechnique();
                                // NextTarget();
                            }
                        }else{
                            if(Click && FeedBackManager.GameObjectHit != null && FeedBackManager.GameObjectHit.Equals(GameObject.Find("Consigne"))){
                                Click = false;
                                // On passe à la cible suivante
                                Action = ACTION.MOVEMENT;
                                ResetData();
                                ResetTechnique();
                                
                                // TEST
                                // NextTarget();
                            }
                        }
                        break;
                    }

                break;

            case STATE.END:
                TextInfo.SetText("End of experiment");
                ResetTechnique();
                HideTechnique();
                Action = ACTION.END;
                break;
        }
        
    }

    public void CheckSelection(){
        Debug.Log($"Check selection {Action}");
        if(this.Action != ACTION.MOVEMENT){
            return;
        }
        if(Click){
            Debug.Log($"Check Selection {Technique} {IsOrWasInMoveState} ");
            Click = false;
            // if(TimeDelayFalsePositive <= 0){
            if(!IsOrWasInMoveState){
                // Debug.Log("Go check selection");
                switch(Technique){
                    case TI.ARMirror:
                        Debug.Log($"Check Selection {Technique} {ARMirrorGameObject.GetComponent<ARMirrorManager>().mode} {FeedBackManager.GameObjectHit is not null} {FeedBackManager.isImpactMirror} {ARMirrorGameObject.GetComponent<ARMirrorManager>().WasInAdjustMode}");
                        if(ARMirrorGameObject.GetComponent<ARMirrorManager>().mode == ARMirrorManager.Mode.SELECT &&
                            FeedBackManager.GameObjectHit is not null && 
                            FeedBackManager.isImpactMirror && 
                            (FeedBackManager.GameObjectHit.CompareTag("Object") || FeedBackManager.GameObjectHit.CompareTag("Table"))){
                                Action = ACTION.SELECTION;
                                CheckIfItISGoodSelection();
                            break;
                        }
                        break;
                    case TI.VMirror:
                        if(VMirrorGameObject.GetComponent<vMirrorManager>().mode == vMirrorManager.Mode.SELECT &&
                            FeedBackManager.GameObjectHit is not null && 
                            (FeedBackManager.GameObjectHit.CompareTag("Object") || FeedBackManager.GameObjectHit.CompareTag("Table"))){
                                // On fait la tâche et l'utilisateur vient de clicker pour selectionner la cible
                                Action = ACTION.SELECTION;
                                CheckIfItISGoodSelection();
                            break;
                        }
                        break;
                    case TI.ARPortal:
                        if(ARPortalGameObject.GetComponent<arPortalManager>().mode == arPortalManager.Mode.SELECT &&
                            (FeedBackManager.GameObjectHit != null && 
                            FeedBackManager.isImpactARPortal && 
                            (FeedBackManager.GameObjectHit.CompareTag("Object") || FeedBackManager.GameObjectHit.CompareTag("Table")))){
                                // On fait la tâche et l'utilisateur vient de clicker pour selectionner la cible
                                Action = ACTION.SELECTION;
                                CheckIfItISGoodSelection();
                            break;
                        }
                        break;
                    case TI.ClippingPlane:
                        if(ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().mode == ClippingPlaneTechnique.Mode.SELECT &&
                            (FeedBackManager.GameObjectHit != null && 
                            (FeedBackManager.GameObjectHit.CompareTag("Object") || FeedBackManager.GameObjectHit.CompareTag("Table")))){
                                // On fait la tâche et l'utilisateur vient de clicker pour selectionner la cible
                                Action = ACTION.SELECTION;
                                CheckIfItISGoodSelection();
                            break;
                        }
                        break;
                    case TI.AscendingProbe:
                        if(StairProbeGameObject.GetComponent<StairProbe>().mode == StairProbe.Mode.SELECT &&
                            (FeedBackManager.GameObjectHit != null && 
                            (FeedBackManager.GameObjectHit.CompareTag("Object") || FeedBackManager.GameObjectHit.CompareTag("ProbeObject") || FeedBackManager.GameObjectHit.CompareTag("Table")))){
                                // On fait la tâche et l'utilisateur vient de clicker pour selectionner la cible
                                Action = ACTION.SELECTION;
                                CheckIfItISGoodSelection();
                            }
                        break;
                    case TI.BalloonProbe:
                        if(BalloonProbeGameObject.GetComponent<BalloonProbe>().mode == BalloonProbe.Mode.SELECT &&
                            (FeedBackManager.GameObjectHit != null && 
                            (FeedBackManager.GameObjectHit.CompareTag("Object") || FeedBackManager.GameObjectHit.CompareTag("ProbeObject") || FeedBackManager.GameObjectHit.CompareTag("Table")))){
                                // On fait la tâche et l'utilisateur vient de clicker pour selectionner la cible
                                Action = ACTION.SELECTION;
                                CheckIfItISGoodSelection();
                            }
                        break;
                    case TI.ConeProbe:
                        if(ConeProbeGameObject.GetComponent<ConeProbe>().mode == ConeProbe.Mode.SELECT &&
                            (FeedBackManager.GameObjectHit != null && 
                            (FeedBackManager.GameObjectHit.CompareTag("Object") || FeedBackManager.GameObjectHit.CompareTag("ProbeObject") || FeedBackManager.GameObjectHit.CompareTag("Table")))){
                                // On fait la tâche et l'utilisateur vient de clicker pour selectionner la cible
                                Action = ACTION.SELECTION;
                                CheckIfItISGoodSelection();
                            }
                        break;
                    case TI.Baseline:
                        // Debug.Log("Baseline - click");
                        if(FeedBackManager.GameObjectHit != null && (FeedBackManager.GameObjectHit.CompareTag("Object") || FeedBackManager.GameObjectHit.CompareTag("Table"))){
                            // Debug.Log("Baseline - Go to selection");
                            Action = ACTION.SELECTION;
                            CheckIfItISGoodSelection();
                        }
                        break;
                }
            }
            
        }
    }

    private void UpdateMaterialOfObjectAfterSelection(bool isTargetGoodSelected) {
        // ResetMaterialsOfTargets();
        if (TargetChaining) {
            GameObject targetsToUpdate = isTargetGoodSelected ? TargetJustSelected : GameObjectsTargets[NbTargetChainingDone];
            Material materialToApply = isTargetGoodSelected ? ObjectGoodSelectMaterial : ObjectBadSelectMaterial;
            Debug.Log($"Update Material After Selection {targetsToUpdate.name} {materialToApply.name}");
            SetMaterialForTarget(targetsToUpdate, materialToApply);

            if (Technique.Equals(TI.AscendingProbe)) {
                SetMaterialForAscendingProbe(targetsToUpdate, materialToApply);
            }

            if (Technique.Equals(TI.BalloonProbe)) {
                SetMaterialForBalloonProbe(targetsToUpdate, materialToApply);
            }

            if (Technique.Equals(TI.ConeProbe)) {
                SetMaterialForConeProbe(targetsToUpdate, materialToApply);
            }

            if(materialToApply.Equals(ObjectGoodSelectMaterial) && NbTargetChainingDone >= NbTargetChaining){

            }else{
                UpdateFeedBackManagerMaterial(targetsToUpdate, materialToApply);
            }
            
            
        } else {
            Material materialToApply = isTargetGoodSelected ? ObjectGoodSelectMaterial : ObjectBadSelectMaterial;
            SetMaterialForTarget(GameObjectTarget, materialToApply);

            if (Technique.Equals(TI.AscendingProbe)) {
                SetMaterialForAscendingProbe(GameObjectTarget, materialToApply);
            }

            if (Technique.Equals(TI.BalloonProbe)) {
                SetMaterialForBalloonProbe(GameObjectTarget, materialToApply);
            }

            if (Technique.Equals(TI.ConeProbe)) {
                SetMaterialForConeProbe(GameObjectTarget, materialToApply);
            }

            UpdateFeedBackManagerMaterial(GameObjectTarget, materialToApply);
        }
    }

    private List<GameObject> GetRemainingTargets() {
        List<GameObject> remainingTargets = new List<GameObject>();
        foreach (GameObject target in GameObjectsTargets) {
            if (!GameObjectsTargetsDone.Contains(target)) {
                remainingTargets.Add(target);
            }
        }
        return remainingTargets;
    }

    private void ResetMaterialsOfTargets() {
        foreach (GameObject target in CurrentTargets) {
            if(GameObjectsTargets.Contains(target)){
                continue;
            }
            target.GetComponent<Renderer>().material = ObjectDefaultMaterial;
            foreach (Transform obj in target.transform) {
                obj.GetComponent<Renderer>().material = ObjectDefaultMaterial;
                
            }

        }
    }

    private void SetMaterialForTarget(GameObject target, Material material) {
        target.GetComponent<Renderer>().material = material;
        foreach (Transform obj in target.transform) {
            obj.GetComponent<Renderer>().material = material;
        }
    }

    private void SetMaterialForAscendingProbe(GameObject target, Material material) {
        StairProbeGameObject.GetComponent<StairProbe>().GetProbeObjectFromObject(target).GetComponent<Renderer>().material = material;
    }

    private void SetMaterialForBalloonProbe(GameObject target, Material material) {
        BalloonProbeGameObject.GetComponent<BalloonProbe>().GetProbeObjectFromObject(target).GetComponent<Renderer>().material = material;
    }

    private void SetMaterialForConeProbe(GameObject target, Material material) {
        ConeProbeGameObject.GetComponent<ConeProbe>().GetProbeObjectFromObject(target).GetComponent<Renderer>().material = material;
    }

    private void UpdateFeedBackManagerMaterial(GameObject target, Material material) {
        if (FeedBackManager.GameObjectHit != null && FeedBackManager.GameObjectHit.Equals(target)) {
            FeedBackManager.ParkingMaterial = material;
        }
    }


    private void SetupTargetsLists(){
        if(Targets_Far.Count > 0 && Targets_Middle.Count > 0 && Targets_Near.Count > 0)
            return;

        Targets_Near.Clear();
        Targets_Middle.Clear();
        Targets_Far.Clear();

        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            Targets_Near.Add(obj);
            // if(!obj.name.Contains("Target"))
            //     continue;

            // switch(obj.transform.parent.parent.parent.name){
            //     case "Far":
            //         Targets_Far.Add(obj);
            //         break;
            //     case "Middle":
            //         Targets_Middle.Add(obj);
            //         break;
            //     case "Near":
            //         Targets_Near.Add(obj);
            //         break;
            // }
        }
    }

    private void GenerateRandomCurrentTargetList(STATE state, int nbRepetion){
        List<GameObject> listOfTargets = new();
        CurrentTargets.Clear();

        switch(state){
            case STATE.TRAINING:
                listOfTargets = new List<GameObject>();
                listOfTargets.AddRange(Targets_Far);
                listOfTargets.AddRange(Targets_Middle);
                listOfTargets.AddRange(Targets_Near);
                nbRepetion = 1;

                List<GameObject> selectedTargets = new List<GameObject>();
                for(int i=0; i<8; i++){
                    selectedTargets.Add(listOfTargets[i]);
                }

                // // Select two near targets that are next to each other
                // int nearIndex1 = UnityEngine.Random.Range(0, 4) * 2;
                // selectedTargets.Add(Targets_Near[nearIndex1]);
                // selectedTargets.Add(Targets_Near[nearIndex1 + 1]);

                // // Select two far targets that are not next to each other
                // int farIndex1 = UnityEngine.Random.Range(0, 4) * 2;
                // int farIndex2;
                // do{
                //     farIndex2 = UnityEngine.Random.Range(0, 4) * 2;
                // } while (Mathf.Abs(farIndex1 - farIndex2) < 2);
                // selectedTargets.Add(Targets_Far[farIndex1]);
                // selectedTargets.Add(Targets_Far[farIndex2]);

                // // Select one near target and one far target
                // selectedTargets.Add(Targets_Near[UnityEngine.Random.Range(0, 8)]);
                // selectedTargets.Add(Targets_Far[UnityEngine.Random.Range(0, 8)]);

                CurrentTargets = selectedTargets;
                // CurrentTargets.Add(CurrentTargets[CurrentTargets.Count-1]);
                return;
            case STATE.EXPERIMENT:
                listOfTargets = new List<GameObject>();
                listOfTargets.AddRange(Targets_Far);
                listOfTargets.AddRange(Targets_Middle);
                listOfTargets.AddRange(Targets_Near);
                break;
            default:
                return;
        }

        List<GameObject> randomGameObjects = new();
        for(int i = 0; i < nbRepetion; i++){
            randomGameObjects = Shuffle<GameObject>(listOfTargets);

            foreach(GameObject obj in randomGameObjects){
                CurrentTargets.Add(obj);
            }
        }

        // Check link between 2 lists
        for (int k = 1; k < nbRepetion; k++){
            if(CurrentTargets[k*listOfTargets.Count-1] == CurrentTargets[k*listOfTargets.Count]){
                (CurrentTargets[(k*listOfTargets.Count)+1], CurrentTargets[k*listOfTargets.Count]) = (CurrentTargets[k*listOfTargets.Count], CurrentTargets[(k*listOfTargets.Count)+1]);
            }
        }

        CurrentTargets.Add(CurrentTargets[CurrentTargets.Count-1]);
        IsCurrentTargetsListGenerated = true;
    }

    private List<T> Shuffle<T>(List<T> ts){
        List<T> l = ts;

        var count = l.Count;
        var last = count - 1;
        for (var i = 0; i < last; ++i){
            var r = UnityEngine.Random.Range(i, count);
            (l[r], l[i]) = (l[i], l[r]);
        }
        return l;
    }

    private void CheckIfItISGoodSelection(){
        Debug.Log($"CheckIfItISGoodSelection {TargetJustPointedAt}");
        if(TargetJustPointedAt == null){
            
            return;
        }
        if(!TargetChaining){
            if(Technique.Equals(TI.AscendingProbe)){
                IsTargetGoodSelected = StairProbeGameObject.GetComponent<StairProbe>().GetObjectFromProbeObject(TargetJustPointedAt).Equals(GameObjectTarget);
                TargetJustSelected = GameObjectTarget;

            }else if(Technique.Equals(TI.BalloonProbe)){
                IsTargetGoodSelected = BalloonProbeGameObject.GetComponent<BalloonProbe>().GetObjectFromProbeObject(TargetJustPointedAt).Equals(GameObjectTarget);
                TargetJustSelected = GameObjectTarget;

            }else if(Technique.Equals(TI.ConeProbe)){
                IsTargetGoodSelected = ConeProbeGameObject.GetComponent<ConeProbe>().GetObjectFromProbeObject(TargetJustPointedAt).Equals(GameObjectTarget);
                TargetJustSelected = GameObjectTarget;
            
            }else{
                if(TargetJustPointedAt != null){
                    IsTargetGoodSelected = TargetJustPointedAt.Equals(GameObjectTarget);   
                    TargetJustSelected = GameObjectTarget;
                }else{
                    IsTargetGoodSelected = false;
                }
            }
        }else{
            // List<GameObject> targetsToSelect = new List<GameObject>();
            // foreach(GameObject target in GameObjectsTargets){
            //     if(!GameObjectsTargetsDone.Contains(target)){
            //         targetsToSelect.Add(target);
            //     }
            // }

            GameObject targetToSelect = GameObjectsTargets[NbTargetChainingDone];

            if(Technique.Equals(TI.AscendingProbe)){
                var isTargetGoodSelected = false;
                if(StairProbeGameObject.GetComponent<StairProbe>().GetObjectFromProbeObject(TargetJustPointedAt).Equals(targetToSelect)){
                    isTargetGoodSelected = true;
                    GameObjectsTargetsDone.Add(targetToSelect);
                    TargetJustSelected = targetToSelect;
                }

                IsTargetGoodSelected = isTargetGoodSelected;

            }else if(Technique.Equals(TI.BalloonProbe)){
                var isTargetGoodSelected = false;
                if(BalloonProbeGameObject.GetComponent<BalloonProbe>().GetObjectFromProbeObject(TargetJustPointedAt).Equals(targetToSelect)){
                    isTargetGoodSelected = true;
                    GameObjectsTargetsDone.Add(targetToSelect);
                    TargetJustSelected = targetToSelect;
                }

                IsTargetGoodSelected = isTargetGoodSelected;

            }else if(Technique.Equals(TI.ConeProbe)){
                var isTargetGoodSelected = false;
                if(ConeProbeGameObject.GetComponent<ConeProbe>().GetObjectFromProbeObject(TargetJustPointedAt).Equals(targetToSelect)){
                    isTargetGoodSelected = true;
                    GameObjectsTargetsDone.Add(targetToSelect);
                    TargetJustSelected = targetToSelect;
                }

                IsTargetGoodSelected = isTargetGoodSelected;

            }else{
                if(TargetJustPointedAt != null){
                    var isTargetGoodSelected = false;
                    // foreach(GameObject target in targetsToSelect){
                        if(TargetJustPointedAt.Equals(targetToSelect)){
                            isTargetGoodSelected = true;
                            GameObjectsTargetsDone.Add(targetToSelect);
                            TargetJustSelected = targetToSelect;
                            // break;
                        }
                    // }
                    IsTargetGoodSelected = isTargetGoodSelected;

                }else{
                    IsTargetGoodSelected = false;
                }
                
            }
        }


        

        Debug.Log($"IsTargetGoodSelected : {IsTargetGoodSelected}");
        // IsTargetGoodSelected = true;
    }
    private void NextTarget() {
        if (TargetChaining) {
            if (IndexTarget + NbTargetChaining < CurrentTargets.Count - 1) {
                IndexTarget += NbTargetChaining;
                SetTargetMaterials(GameObjectsTargets, ObjectDefaultMaterial);
                SetTargetMaterials(GameObjectsTargetsDone, ObjectDefaultMaterial);

                GameObjectsTargets.Clear();
                for (var i = 0; i < NbTargetChaining; i++) {
                    if (IndexTarget + i < CurrentTargets.Count) {
                        GameObjectsTargets.Add(CurrentTargets[IndexTarget + i]);
                    }
                }

                UpdateDetectorTargets(GameObjectsTargets);
                if (GameObjectsTargets.Count > 0) {
                    SetTargetMaterials(GameObjectsTargets[0], ObjectToSelectMaterial);
                    for (var i = 1; i < GameObjectsTargets.Count; i++) {
                        SetTargetMaterials(GameObjectsTargets[i], NextObjectToSelectMaterial);
                    }
                }

                ResetData();
                
                GameObjectsTargetsDone.Clear();
                // NbTargetChainingDone = 0;
                // UpdateInstruction();
            } else {
                UpdateState();
            }
        } else {
            if (IndexTarget < CurrentTargets.Count - 1) {
                IndexTarget++;
                SetTargetMaterials(GameObjectTarget, ObjectDefaultMaterial);

                GameObjectTarget = CurrentTargets[IndexTarget];
                UpdateDetectorTargets(GameObjectTarget);
                SetTargetMaterials(GameObjectTarget, ObjectToSelectMaterial);

                ResetData();
                // UpdateInstruction();
            } else {
                UpdateState();
            }
        }
    }


    private void SetTargetMaterials(GameObject target, Material material) {
        Debug.Log($"SetTargetMaterials {target.name} en {material.name}");
        target.GetComponent<Renderer>().material = material;
        foreach (Transform obj in target.transform) {
            obj.GetComponent<Renderer>().material = material;
        }
    }

    private void SetTargetMaterials(List<GameObject> targets, Material material) {
        foreach (GameObject target in targets) {
            SetTargetMaterials(target, material);
        }
    }

    private void UpdateDetectorTargets(GameObject target) {
        inCameraDetector.SetTarget(target);
    }

    private void UpdateDetectorTargets(List<GameObject> targets) {
        inCameraDetector.SetTarget(targets);
    }

    private void UpdateState() {
        // GameObjectsTargets.Clear();
        if (State == STATE.TRAINING) {
            State = STATE.EXPERIMENT;
        } else if (State == STATE.EXPERIMENT) {
            State = STATE.END;
        }
    }

    private void PlaceText(){
        if(!TargetChaining || GameObjectsTargets is null || GameObjectsTargets.Count <= 1)
            return;

        // CurrentObject
        if(NbTargetChainingDone < NbTargetChaining){
            GameObject currentTarget = GameObjectsTargets[NbTargetChainingDone];
            if(Technique.Equals(TI.AscendingProbe)){
                currentTarget = StairProbeGameObject.GetComponent<StairProbe>().GetProbeObjectFromObject(currentTarget);
            }
            if(Technique.Equals(TI.BalloonProbe)){
                currentTarget = BalloonProbeGameObject.GetComponent<BalloonProbe>().GetProbeObjectFromObject(currentTarget);
            }

            if(Technique.Equals(TI.ConeProbe)){
                currentTarget = ConeProbeGameObject.GetComponent<ConeProbe>().GetProbeObjectFromObject(currentTarget);
            }

            CurrentObject_Text.transform.position = currentTarget.transform.position;
            CurrentObject_Text.transform.rotation = currentTarget.transform.rotation;
            CurrentObject_Text.transform.localScale = new Vector3(0.025f, 0.025f, 0.025f);
        }
        

        // NextObject


        if(NbTargetChainingDone + 1 < NbTargetChaining){
            GameObject nextTarget = GameObjectsTargets[NbTargetChainingDone+1];
            if(Technique.Equals(TI.AscendingProbe)){
                nextTarget = StairProbeGameObject.GetComponent<StairProbe>().GetProbeObjectFromObject(nextTarget);
            }
            if(Technique.Equals(TI.BalloonProbe)){
                nextTarget = BalloonProbeGameObject.GetComponent<BalloonProbe>().GetProbeObjectFromObject(nextTarget);
            }
            if(Technique.Equals(TI.ConeProbe)){
                nextTarget = ConeProbeGameObject.GetComponent<ConeProbe>().GetProbeObjectFromObject(nextTarget);
            }

            NextObject_Text.transform.position = nextTarget.transform.position;
            NextObject_Text.transform.rotation = nextTarget.transform.rotation;
            NextObject_Text.transform.localScale = new Vector3(0.025f, 0.025f, 0.025f);
        }else{
            NextObject_Text.transform.position = new Vector3(-10, -10, -10);
        }
    }

    private void SetTI(){
        switch(Technique){
            case TI.ARMirror:
                ARMirrorGameObject.SetActive(true);
                VMirrorGameObject.SetActive(false);
                ARPortalGameObject.SetActive(false);
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().SetActive(false);
                StairProbeGameObject.SetActive(false);
                BalloonProbeGameObject.SetActive(false);
                ConeProbeGameObject.SetActive(false);
                this.GetComponent<BaselineManager>().enabled = false;
                inCameraDetector.camera = ARMirrorGameObject.GetComponent<ARMirrorManager>().MirrorCamera;

                // Menu.transform.Find("SliderCollection/Width").gameObject.SetActive(false);
                // Menu.transform.Find("SliderCollection/Depth").gameObject.SetActive(false);
                // Menu.transform.Find("SliderCollection/Height").gameObject.SetActive(false);

                break;
            case TI.VMirror:
                ARMirrorGameObject.SetActive(false);
                VMirrorGameObject.SetActive(true);
                ARPortalGameObject.SetActive(false);
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().SetActive(false);
                StairProbeGameObject.SetActive(false);
                BalloonProbeGameObject.SetActive(false);
                ConeProbeGameObject.SetActive(false);
                this.GetComponent<BaselineManager>().enabled = false;
                inCameraDetector.camera = VMirrorGameObject.GetComponent<vMirrorManager>().MirrorCamera;
                break;
            case TI.ARPortal:
                ARPortalGameObject.SetActive(true);
                VMirrorGameObject.SetActive(false);
                ARMirrorGameObject.SetActive(false);
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().SetActive(false);
                StairProbeGameObject.SetActive(false);
                BalloonProbeGameObject.SetActive(false);
                ConeProbeGameObject.SetActive(false);
                this.GetComponent<BaselineManager>().enabled = false;
                inCameraDetector.camera = ARPortalGameObject.GetComponent<arPortalManager>().ARPortalCamera;
                break;
            case TI.ClippingPlane:
                ARMirrorGameObject.SetActive(false);
                VMirrorGameObject.SetActive(false);
                ARPortalGameObject.SetActive(false);
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().SetActive(true);
                StairProbeGameObject.SetActive(false);
                BalloonProbeGameObject.SetActive(false);
                ConeProbeGameObject.SetActive(false);
                this.GetComponent<BaselineManager>().enabled = false;
                inCameraDetector.camera = Camera.main;

                // Menu.transform.Find("SliderCollection/Width").gameObject.SetActive(true);
                Menu.transform.Find("SliderCollection/Width").gameObject.GetComponent<PinchSlider>().SliderValue = ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().DefaultWidth;
                // Menu.transform.Find("SliderCollection/Depth").gameObject.SetActive(false);
                // Menu.transform.Find("SliderCollection/Height").gameObject.SetActive(false);

                break;
            case TI.AscendingProbe:
                ARMirrorGameObject.SetActive(false);
                VMirrorGameObject.SetActive(false);
                ARPortalGameObject.SetActive(false);
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().SetActive(false);
                StairProbeGameObject.SetActive(true);
                BalloonProbeGameObject.SetActive(false);
                ConeProbeGameObject.SetActive(false);
                this.GetComponent<BaselineManager>().enabled = false;
                inCameraDetector.camera = Camera.main;

                // Menu.transform.Find("SliderCollection/Width").gameObject.SetActive(true);
                Menu.transform.Find("SliderCollection/Width").gameObject.GetComponent<PinchSlider>().SliderValue = StairProbeGameObject.GetComponent<StairProbe>().DefaultWidth;
                // Menu.transform.Find("SliderCollection/Depth").gameObject.SetActive(true);
                Menu.transform.Find("SliderCollection/Depth").gameObject.GetComponent<PinchSlider>().SliderValue = StairProbeGameObject.GetComponent<StairProbe>().DefaultDepth;
                // Menu.transform.Find("SliderCollection/Height").gameObject.SetActive(true);
                Menu.transform.Find("SliderCollection/Height").gameObject.GetComponent<PinchSlider>().SliderValue = StairProbeGameObject.GetComponent<StairProbe>().DefaultMaxHeightOfProbe;

                break;
            case TI.BalloonProbe:
                ARMirrorGameObject.SetActive(false);
                VMirrorGameObject.SetActive(false);
                ARPortalGameObject.SetActive(false);
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().SetActive(false);
                StairProbeGameObject.SetActive(false);
                BalloonProbeGameObject.SetActive(true);
                ConeProbeGameObject.SetActive(false);
                this.GetComponent<BaselineManager>().enabled = false;
                inCameraDetector.camera = Camera.main;

                break;
            case TI.Baseline:
                ARMirrorGameObject.SetActive(false);
                VMirrorGameObject.SetActive(false);
                ARPortalGameObject.SetActive(false);
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().SetActive(false);
                StairProbeGameObject.SetActive(false);
                BalloonProbeGameObject.SetActive(false);
                ConeProbeGameObject.SetActive(false);
                this.GetComponent<BaselineManager>().enabled = true;
                inCameraDetector.camera = Camera.main;
                break;
            case TI.ConeProbe:
                ARMirrorGameObject.SetActive(false);
                VMirrorGameObject.SetActive(false);
                ARPortalGameObject.SetActive(false);
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().SetActive(false);
                StairProbeGameObject.SetActive(false);
                BalloonProbeGameObject.SetActive(false);
                ConeProbeGameObject.SetActive(true);
                this.GetComponent<BaselineManager>().enabled = false;
                inCameraDetector.camera = Camera.main;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private bool CheckTargetVisibility(Camera camera, GameObject target){
        switch(Technique){
            case TI.ARMirror:
                foreach(Transform child in target.transform){
                    if(child.gameObject.layer == LayerMask.NameToLayer("CameraMirror")){
                        return inCameraDetector.CheckTargetVisibility(camera, child.gameObject);
                    }
                }
                break;
            case TI.VMirror:
                foreach(Transform child in target.transform){
                    if(child.gameObject.layer == LayerMask.NameToLayer("CameraMirror")){
                        return inCameraDetector.CheckTargetVisibility(camera, child.gameObject);
                    }
                }
                break;
            case TI.ARPortal:
                foreach(Transform child in target.transform){
                    if(child.gameObject.layer == LayerMask.NameToLayer("CameraMirror")){
                        return inCameraDetector.CheckTargetVisibility(camera, child.gameObject);
                    }
                }
                break;
            case TI.ClippingPlane:
                return inCameraDetector.CheckTargetVisibility(camera, target);
            case TI.AscendingProbe:
                return inCameraDetector.CheckTargetVisibility(camera, StairProbeGameObject.GetComponent<StairProbe>().GetProbeObjectFromObject(target));
            case TI.BalloonProbe:
                return inCameraDetector.CheckTargetVisibility(camera, BalloonProbeGameObject.GetComponent<BalloonProbe>().GetProbeObjectFromObject(target));
            case TI.ConeProbe:
                return inCameraDetector.CheckTargetVisibility(camera, ConeProbeGameObject.GetComponent<ConeProbe>().GetProbeObjectFromObject(target));
            case TI.Baseline:
                return inCameraDetector.CheckTargetVisibility(camera, target);
        }
        return false;
    }

    private void ResetData(){
        TimeToSelect = 0;
        TimeInWait = 0;
        TimeToSeeTarget = 0;
        IsTargetSeen = false;
        TimeInMoveState = 0;
        TimeInFirstMoveState = 0;
        TimeInMoveStateSinceLastSelection = 0;
        TimeInSelectState = 0;
        TimeSinceLastSelection = 0;
        TimeInFirstSelectState = 0;
        TimeInSelectStateSinceLastSelection = 0;

        NbBadSelection = 0;
        // IsTechniqueIsInMovement = true;

        arMirrorTimeInRotationState = 0;
        vMirrorTimeInAdjustState = 0;

        NbRayOnConsigne = 0;
        Click = false;
    }

    private void ResetTechnique(){
        switch(Technique){
            case TI.ARMirror:
                ARMirrorGameObject.GetComponent<ARMirrorManager>().Reset();
                break;
            case TI.VMirror:
                VMirrorGameObject.GetComponent<vMirrorManager>().Reset();
                break;
            case TI.ARPortal:
                ARPortalGameObject.GetComponent<arPortalManager>().Reset();
                break;
            case TI.ClippingPlane:
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().Reset();
                break;
            case TI.AscendingProbe:
                StairProbeGameObject.GetComponent<StairProbe>().Reset();
                break;
            case TI.BalloonProbe:
                BalloonProbeGameObject.GetComponent<BalloonProbe>().Reset();
                break;
            case TI.ConeProbe:
                ConeProbeGameObject.GetComponent<ConeProbe>().Reset();
                break;
            case TI.Baseline:
                GetComponent<BaselineManager>().Reset();
                break;
            default:
                break;
        }
        IsTargetSeen = false;

        //Reset Menu
        Menu.GetComponentInChildren<InteractableToggleCollection>().CurrentIndex = 1;
    }

    private void HideTechnique(){
        // Debug.Log($"Hide Technique {Technique}");
        switch(Technique){
            case TI.ARMirror:
                ARMirrorGameObject.GetComponent<ARMirrorManager>().Hide();
                break;
            case TI.VMirror:
                VMirrorGameObject.GetComponent<vMirrorManager>().Hide();
                break;
            case TI.ARPortal:
                ARPortalGameObject.GetComponent<arPortalManager>().Hide();
                break;
            case TI.ClippingPlane:
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().Hide();
                break;
            case TI.AscendingProbe:
                StairProbeGameObject.GetComponent<StairProbe>().Hide();
                break;
            case TI.BalloonProbe:
                BalloonProbeGameObject.GetComponent<BalloonProbe>().Hide();
                break;
            case TI.ConeProbe:
                ConeProbeGameObject.GetComponent<ConeProbe>().Hide();
                break;
            case TI.Baseline:
                GetComponent<BaselineManager>().Hide();
                break;
            default:
                break;
        }
    }
    private void SendLog(){
        return;
        var OriginOfRay = FeedBackManager.Origin;

        var LinkBetweenTargets = GetLinkBetweenTargets(GameObjectsTargets);

        var IsInMoveState = TimeInMoveState > 0;

        var nbInteraction = 0;

        var arMirrorNbRotation = 0;

        float arPortalHeightFromRay = 0;
        float arPortalDistanceFromImpact = 0;
        float arPortalDistanceFromOrigin = 0;
        float arPortalCameraFoV = 0;
        float arPortalSizeOfPortal = 0;
        float arPortalCameraOffset_X = 0;
        float arPortalCameraOffset_Y = 0;
        float arPortalCameraOffset_Z = 0;
        
        float clippingPlaneWidth = 0;

        float ascendingProbeWidth = 0;
        float ascendingProbeDepth = 0;
        float ascendingProbeHeight = 0;

        float balloonProbeRadius = 0;

        float coneProbeRadius = 0;
        float coneProbeHeight = 0;

        GameObject target;
        target = TargetJustSelected == null ? CurrentTargets[IndexTarget] : TargetJustSelected;

        // int nbBadSelection = 0;
        var distanceToTarget = IsTargetGoodSelected ? 0 : Vector3.Distance(FeedBackManager.Impact, target.transform.position);
        var distanceToTheOccluder = target.name switch
        {
            "Target_3" or "Target_4" or "Target_5" or "Target_6" => 6.0f,
            "Target_1" or "Target_2" or "Target_7" or "Target_8" => 1.0f,
            _ => Mathf.Infinity,
        };

        var targetHeight = target.name switch
        {
            "Target_1" or "Target_3" or "Target_6" or "Target_8" => "Low",
            "Target_2" or "Target_4" or "Target_5" or "Target_7" => "High",
            _ => "None",
        };

        var targetSize = target.name switch
        {
            "Target_1" or "Target_2" or "Target_3" or "Target_4" => "Small",
            "Target_5" or "Target_6" or "Target_7" or "Target_8" => "Large",
            _ => "None",
        };

        switch (Technique){
            case TI.ARMirror:
                nbInteraction = ARMirrorGameObject.GetComponent<ARMirrorManager>().NbInteraction;
                arMirrorNbRotation = ARMirrorGameObject.GetComponent<ARMirrorManager>().NbRotation;
                break;
            case TI.VMirror:
                nbInteraction = VMirrorGameObject.GetComponent<vMirrorManager>().NbInteraction;
                break;
            case TI.ARPortal:
                nbInteraction = ARPortalGameObject.GetComponent<arPortalManager>().NbInteraction;

                arPortalHeightFromRay = ARPortalGameObject.GetComponent<arPortalManager>().HeightFromRay;
                arPortalDistanceFromImpact = ARPortalGameObject.GetComponent<arPortalManager>().DistanceFromImpactPoint;
                arPortalDistanceFromOrigin = ARPortalGameObject.GetComponent<arPortalManager>().DistanceFromOrigin;
                arPortalCameraFoV = ARPortalGameObject.GetComponent<arPortalManager>().FoV;
                arPortalSizeOfPortal = ARPortalGameObject.GetComponent<arPortalManager>().SizeOfPortal;

                arPortalCameraOffset_X = ARPortalGameObject.GetComponent<arPortalManager>().CameraOffset.x;
                arPortalCameraOffset_Y = ARPortalGameObject.GetComponent<arPortalManager>().CameraOffset.y;
                arPortalCameraOffset_Z = ARPortalGameObject.GetComponent<arPortalManager>().CameraOffset.z;
                
                break;
            case TI.ClippingPlane:
                nbInteraction = ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().NbInteraction;
                clippingPlaneWidth = ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().Width;
                break;
            case TI.AscendingProbe:
                nbInteraction = StairProbeGameObject.GetComponent<StairProbe>().NbInteraction;
                ascendingProbeWidth = StairProbeGameObject.GetComponent<StairProbe>().Width;
                ascendingProbeDepth = StairProbeGameObject.GetComponent<StairProbe>().Depth;
                ascendingProbeHeight = StairProbeGameObject.GetComponent<StairProbe>().MaxHeightOfProbe;
                break;
            case TI.BalloonProbe:
                nbInteraction = BalloonProbeGameObject.GetComponent<BalloonProbe>().NbInteraction;
                balloonProbeRadius = BalloonProbeGameObject.GetComponent<BalloonProbe>().Radius;
                break;
            case TI.ConeProbe:
                nbInteraction = ConeProbeGameObject.GetComponent<ConeProbe>().NbInteraction;
                coneProbeRadius = ConeProbeGameObject.GetComponent<ConeProbe>().Radius;
                coneProbeHeight = ConeProbeGameObject.GetComponent<ConeProbe>().Height;
                break;
            case TI.Baseline:
            default:
                break;
        }

        int isNewTIMovement = (nbInteraction > 1) ? 1 : 0;
        int isError = (NbBadSelection > 0) ? 1 : 0;

        string TechniqueName = $"{Technique}";

        switch(Technique){
            case TI.ARMirror:
                TechniqueName = $"vMirrorAR";
                break;
            case TI.VMirror:
                TechniqueName = $"vMirror{VMirrorGameObject.GetComponent<vMirrorManager>().interactionMode}";
                break;
            case TI.ARPortal:
                TechniqueName = $"ARPortal";
                break;
            case TI.ClippingPlane:
                TechniqueName = $"ClippingPlaneAR";
                break;
            case TI.AscendingProbe:
                TechniqueName = $"AscendingProbe";
                break;
            case TI.BalloonProbe:
                TechniqueName = $"BalloonProbeAR";
                break;
            case TI.ConeProbe:
                TechniqueName = $"ConeProbe";
                break;
            case TI.Baseline:
                TechniqueName = $"Baseline";
                break;
            default:
                TechniqueName = $"{Technique}";
                break;
        }

        var block = 0;
        if(State.Equals(STATE.TRAINING)){
            block = 0;
        }else if(State.Equals(STATE.EXPERIMENT)){
            if((IndexTarget + NbTargetChainingDone)<16){
                block = 1;
            }else if((IndexTarget + NbTargetChainingDone)<32){
                block = 2;
            }else if((IndexTarget + NbTargetChainingDone)<48){
                block = 3;
            }
        }
        

        PublishMQTT(
            "" + 
                TimeExpe + ";" +
                Action + ";" +
                State + ";" + 
                target.name + ";" +                                  // Target name
                targetHeight + ";" +
                targetSize + ";" + 
                distanceToTheOccluder + ";" +
                target.transform.parent.parent.name + ";" +          // Left / Middle / Right
                target.transform.parent.parent.parent.name + ";" +   // Near / Middle / Far
                (IndexTarget + NbTargetChainingDone) + ";" +
                block + ";" +
                NbTargetChainingDone + ";" +
                LinkBetweenTargets + ";" +
                TimeToSelect + ";" + 
                TimeInWait + ";" +
                TimeSinceLastSelection + ";" +
                TimeToSeeTarget + ";" +
                IsTargetGoodSelected + ";" +
                NbBadSelection + ";" +
                isError + ";" +
                IsTargetSeen + ";" +
                TimeInMoveState + ";" +
                IsInMoveState + ";" +
                TimeInFirstMoveState + ";" +
                TimeInMoveStateSinceLastSelection + ";" +
                TimeInSelectState + ";" +
                TimeInFirstSelectState + ";" +
                TimeInSelectStateSinceLastSelection + ";" +
                nbInteraction + ";" +
                isNewTIMovement + ";" +
                arMirrorNbRotation + ";" +
                arMirrorTimeInRotationState + ";" +
                vMirrorTimeInAdjustState + ";" +
                arPortalHeightFromRay + ";" +
                arPortalDistanceFromImpact + ";" +
                arPortalDistanceFromOrigin + ";" +
                arPortalCameraFoV + ";" +
                arPortalSizeOfPortal + ";" +
                arPortalCameraOffset_X + ";" +
                arPortalCameraOffset_Y + ";" +
                arPortalCameraOffset_Z + ";" +
                clippingPlaneWidth + ";" +
                ascendingProbeWidth + ";" +
                ascendingProbeDepth + ";" +
                ascendingProbeHeight + ";" +
                balloonProbeRadius + ";" +
                coneProbeRadius + ";" +
                coneProbeHeight + ";" +
                distanceToTarget + ";" +
                DistanceDueToPinch + ";" +
                OriginOfRay.x + ";" + 
                OriginOfRay.y + ";" + 
                OriginOfRay.z + ";" + 
                FeedBackManager.Impact.x + ";" +
                FeedBackManager.Impact.y + ";" +
                FeedBackManager.Impact.z + ";" +
                Model.transform.position.x + ";" +
                Model.transform.position.y + ";" +
                Model.transform.position.z + ";" +
                Camera.main.transform.position.x + ";" +
                Camera.main.transform.position.y + ";" +
                Camera.main.transform.position.z
                ,
            "/" + 
                NAME_EXPE + "/" + 
                UserID + "/" +
                TechniqueName);
        DistanceDueToPinch = 0;
    }
    private void parseMQTTmsg(String msg){
        MQTTmsgs.Add(msg);
        Debug.Log(msg);
    }
    public void PublishMQTT(String msg, String topic){
        GetComponent<mqttController>()._eventSender.topicPublish = topic;
        GetComponent<mqttController>()._eventSender.messagePublish = msg;
        GetComponent<mqttController>()._eventSender.Publish();
    }
    public void GetMessageMQTT(){
        if (mqttReceiver.eventMessages.Count > 0){
            foreach (string msg in mqttReceiver.eventMessages){
                parseMQTTmsg(msg);
            }
            mqttReceiver.eventMessages.Clear();
        }
    }

    public void OnActionStarted(BaseInputEventData eventData){
        if(!SelectionMode.Equals(SELECTION_MODE.PINCH)){
            return;
        }

        switch(Technique){
            case TI.ARMirror:
                ARMirrorGameObject.GetComponent<ARMirrorManager>().OnActionStarted(eventData);
                break;
            case TI.VMirror:
                VMirrorGameObject.GetComponent<vMirrorManager>().OnActionStarted(eventData);
                break;
            case TI.ARPortal:
                ARPortalGameObject.GetComponent<arPortalManager>().OnActionStarted(eventData);
                break;
            case TI.ClippingPlane:
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().OnActionStarted(eventData);
                break;
            case TI.AscendingProbe:
                StairProbeGameObject.GetComponent<StairProbe>().OnActionStarted(eventData);
                break;
            case TI.BalloonProbe:
                BalloonProbeGameObject.GetComponent<BalloonProbe>().OnActionStarted(eventData);
                break;
            case TI.ConeProbe:
                ConeProbeGameObject.GetComponent<ConeProbe>().OnActionStarted(eventData);
                break;
            case TI.Baseline:
                GetComponent<BaselineManager>().OnActionStarted(eventData);
                break;
            default:
                break;
        }

        // Debug.Log("Action Started" + eventData.MixedRealityInputAction.Description);
        if(eventData.MixedRealityInputAction.Description == "Select"){
            if(FeedBackManager.GameObjectHit != null && FeedBackManager.GameObjectHit.layer.Equals(LayerMask.NameToLayer("Interactable"))){
                if(FeedBackManager.GameObjectHit.name.Contains("Slider")){
                    IsInteractWithSlider = true;
                }
                return;
            }
            Debug.Log("Click on " + FeedBackManager.GameObjectHit);
            Click = true;
            PositionOfImpactPointOnPress = FeedBackManager.Impact;
            // if(IsTechniqueIsInMovement){
            //     TimeDelayFalsePositive = FalsePositiveSecurity;
            // }

        }
    }

    public void OnActionEnded(BaseInputEventData eventData){
        if(!SelectionMode.Equals(SELECTION_MODE.PINCH)){
            return;
        }

        switch(Technique){
            case TI.ARMirror:
                ARMirrorGameObject.GetComponent<ARMirrorManager>().OnActionEnded(eventData);
                break;
            case TI.VMirror:
                VMirrorGameObject.GetComponent<vMirrorManager>().OnActionEnded(eventData);
                break;
            case TI.ARPortal:
                ARPortalGameObject.GetComponent<arPortalManager>().OnActionEnded(eventData);
                break;
            case TI.ClippingPlane:
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().OnActionEnded(eventData);
                break;
            case TI.AscendingProbe:
                StairProbeGameObject.GetComponent<StairProbe>().OnActionEnded(eventData);
                break;
            case TI.BalloonProbe:
                BalloonProbeGameObject.GetComponent<BalloonProbe>().OnActionEnded(eventData);
                break;
            case TI.ConeProbe:
                ConeProbeGameObject.GetComponent<ConeProbe>().OnActionEnded(eventData);
                break;
            case TI.Baseline:
                GetComponent<BaselineManager>().OnActionEnded(eventData);
                break;
            default:
                break;
        }

        if(eventData.MixedRealityInputAction.Description == "Select"){
            DistanceDueToPinch = Vector3.Distance(FeedBackManager.Impact, PositionOfImpactPointOnPress);
            Click = false;

            if(IsInteractWithSlider && FeedBackManager.GameObjectHit != null && FeedBackManager.GameObjectHit.layer.Equals(LayerMask.NameToLayer("Interactable"))){
                switch(Technique){
                    case TI.ARMirror:
                        break;
                    case TI.VMirror:
                        break;
                    case TI.ARPortal:
                        break;
                    case TI.ClippingPlane:
                        if(ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().mode == ClippingPlaneTechnique.Mode.ADJUST){
                            ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().SetOnSelectMode();
                        }
                        break;
                    case TI.AscendingProbe:
                        if(StairProbeGameObject.GetComponent<StairProbe>().mode == StairProbe.Mode.ROTATE){
                            StairProbeGameObject.GetComponent<StairProbe>().SetOnSelectMode();
                        }
                        break;
                    case TI.BalloonProbe:
                        if(BalloonProbeGameObject.GetComponent<BalloonProbe>().mode == BalloonProbe.Mode.ROTATE){
                            BalloonProbeGameObject.GetComponent<BalloonProbe>().SetOnSelectMode();
                        }
                        break;
                    case TI.ConeProbe:
                        if(ConeProbeGameObject.GetComponent<ConeProbe>().mode == ConeProbe.Mode.ROTATE){
                            ConeProbeGameObject.GetComponent<ConeProbe>().SetOnSelectMode();
                        }
                        break;
                    case TI.Baseline:
                        break;
                    default:
                        break;
                }
                IsInteractWithSlider = false;
            }

        }
    }

    public void OnButtonAction(JoyConButton button, bool isPressed){
        if(!SelectionMode.Equals(SELECTION_MODE.CONTROLLER)){
            return;
        }

        Debug.Log($"Button {button} ({button.Equals(JoyConButton.Right)}) pressed: {isPressed}");

        


        if(button.Equals(JoyConButton.Right)){

            var nbInteraction = 0;

            switch (Technique){
                case TI.ARMirror:
                    nbInteraction = ARMirrorGameObject.GetComponent<ARMirrorManager>().NbInteraction;
                    break;
                case TI.VMirror:
                    nbInteraction = VMirrorGameObject.GetComponent<vMirrorManager>().NbInteraction;
                    break;
                case TI.ARPortal:
                    nbInteraction = ARPortalGameObject.GetComponent<arPortalManager>().NbInteraction;
                    
                    break;
                case TI.ClippingPlane:
                    nbInteraction = ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().NbInteraction;
                    break;
                case TI.AscendingProbe:
                    nbInteraction = StairProbeGameObject.GetComponent<StairProbe>().NbInteraction;
                    break;
                case TI.BalloonProbe:
                    nbInteraction = BalloonProbeGameObject.GetComponent<BalloonProbe>().NbInteraction;
                    break;
                case TI.ConeProbe:
                    nbInteraction = ConeProbeGameObject.GetComponent<ConeProbe>().NbInteraction;
                    break;
                case TI.Baseline:
                default:
                    break;
            }

            bool isNewMovement = nbInteraction > 1;
            Debug.Log($"IsOrWasInMoveState {CheckIfTechniqueIsInMovement()} {IsOrWasInMoveState} {nbInteraction}");
            if(CheckIfTechniqueIsInMovement() && !Technique.Equals(TI.Baseline)){
                IsOrWasInMoveState = true;
            }
            
        
            switch(Technique){
                case TI.ARMirror:
                    ARMirrorGameObject.GetComponent<ARMirrorManager>().OnButtonAction(button, isPressed);
                    break;
                case TI.VMirror:
                    VMirrorGameObject.GetComponent<vMirrorManager>().OnButtonAction(button, isPressed);
                    break;
                case TI.ARPortal:
                    ARPortalGameObject.GetComponent<arPortalManager>().OnButtonAction(button, isPressed);
                    break;
                case TI.ClippingPlane:
                    ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().OnButtonAction(button, isPressed);
                    break;
                case TI.AscendingProbe:
                    StairProbeGameObject.GetComponent<StairProbe>().OnButtonAction(button, isPressed);
                    break;
                case TI.BalloonProbe:
                    BalloonProbeGameObject.GetComponent<BalloonProbe>().OnButtonAction(button, isPressed);
                    break;
                case TI.ConeProbe:
                    ConeProbeGameObject.GetComponent<ConeProbe>().OnButtonAction(button, isPressed);
                    break;
                case TI.Baseline:
                    GetComponent<BaselineManager>().OnButtonAction(button, isPressed);
                    break;
                default:
                    break;
            }

            if(isPressed){

                // if(FeedBackManager.GameObjectHit != null && FeedBackManager.GameObjectHit.layer.Equals(LayerMask.NameToLayer("Interactable"))){
                //     if(FeedBackManager.GameObjectHit.GetComponent<ButtonConfigHelper>()!= null){
                //         FeedBackManager.GameObjectHit.GetComponent<ButtonConfigHelper>().OnClick.Invoke();
                //     }
                    
                //     return;
                // }
                // Debug.Log("Click on " + FeedBackManager.GameObjectHit);
                // Click = true;
                TargetJustPointedAt = FeedBackManager.GameObjectHit;
                PositionOfImpactPointOnPress = FeedBackManager.Impact;
                // if(IsTechniqueIsInMovement && !Technique.Equals(TI.Baseline)){
                //     TimeDelayFalsePositive = FalsePositiveSecurity;
                // }
            }else{

                DistanceDueToPinch = Vector3.Distance(FeedBackManager.Impact, PositionOfImpactPointOnPress);
                // Click = false;
                Debug.Log("Click on " + TargetJustPointedAt);
                // CheckSelection();
                Click = true;
                CheckSelection();

                if(IsOrWasInMoveState){
                    IsOrWasInMoveState = false;
                }
            }
        }
    }

    // public void OnClickOnButtonMoveEvent(){
    //     switch(Technique){
    //         case TI.ARMirror:
    //             ARMirrorGameObject.GetComponent<ARMirrorManager>().SetOnMoveMode();
    //             break;
    //         case TI.VMirror:
    //             VMirrorGameObject.GetComponent<vMirrorManager>().SetOnMoveMode();
    //             break;
    //         case TI.ARPortal:
    //             ARPortalGameObject.GetComponent<arPortalManager>().SetOnMoveMode();
    //             break;
    //         case TI.ClippingPlane:
    //             ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().SetOnMoveMode();
    //             break;
    //         case TI.AscendingProbe:
    //             StairProbeGameObject.GetComponent<StairProbe>().SetOnMoveMode();
    //             break;
    //         case TI.BalloonProbe:
    //             BalloonProbeGameObject.GetComponent<BalloonProbe>().SetOnMoveMode();
    //             break;
    //         case TI.ConeProbe:
    //             ConeProbeGameObject.GetComponent<ConeProbe>().SetOnMoveMode();
    //             break;
    //         default:
    //             break;
    //     }
    // }

    public void OnClickOnButtonRotateEvent(){
        switch(Technique){
            case TI.ARMirror:
                ARMirrorGameObject.GetComponent<ARMirrorManager>().SetOnRotateMode();
                break;
            case TI.VMirror:
                VMirrorGameObject.GetComponent<vMirrorManager>().SetOnAdjustMode();
                break;
            case TI.ARPortal:
                break;
            case TI.ClippingPlane:
                ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().SetOnAdjustMode();
                break;
            case TI.AscendingProbe:
                StairProbeGameObject.GetComponent<StairProbe>().SetOnRotateMode();
                break;
            case TI.BalloonProbe:
                BalloonProbeGameObject.GetComponent<BalloonProbe>().SetOnRotateMode();
                break;
            case TI.ConeProbe:
                ConeProbeGameObject.GetComponent<ConeProbe>().SetOnRotateMode();
                break;
            default:
                break;
        }
    }

    public void OnSliderUpdated(SliderEventData eventData){
        Debug.Log($"Slider {eventData.Slider.name} updated to {eventData.NewValue}");
        switch(eventData.Slider.name){
            case "Width":
                switch(Technique){
                    case TI.ClippingPlane:
                        ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().Width = eventData.NewValue;
                        break;
                    case TI.AscendingProbe:
                        StairProbeGameObject.GetComponent<StairProbe>().Width = eventData.NewValue;
                        break;
                    default:
                        break;
                }
                break;
            case "Height":
                if(Technique == TI.AscendingProbe){
                    StairProbeGameObject.GetComponent<StairProbe>().MaxHeightOfProbe = eventData.NewValue;
                }
                break;
            case "Depth":
                if(Technique == TI.AscendingProbe){
                    StairProbeGameObject.GetComponent<StairProbe>().Depth = eventData.NewValue;
                }
                break;

            case "AscendingProbeSlider":
                if(Technique == TI.AscendingProbe){
                    StairProbeGameObject.GetComponent<StairProbe>().ChangeRotation(eventData.NewValue);
                }
                break;

            case "ClippingPlaneSlider":
                if(Technique == TI.ClippingPlane){
                    ClippingPlaneGameObject.GetComponent<ClippingPlaneTechnique>().AdjustClippingPlane(eventData.NewValue);
                }
                break;
            default:
                break;
        }
    }

    public bool CheckIfTechniqueIsInMovement(){
        return IsTechniqueIsInMovement;
    }


    public void SetupModel(){
        foreach(GameObject obj in GameObject.FindGameObjectsWithTag("Object")){
            if(obj.GetComponent<Collider>()!= null){
                obj.GetComponent<Collider>().enabled = true;
            }
            foreach(Transform child in obj.transform){
                if(child.gameObject.layer.Equals(LayerMask.NameToLayer("Camera 2"))){
                    child.localScale = new Vector3(child.localScale.x, 0.001f, -child.localScale.z);

                }
            }
        }

        this.Model.GetComponent<ModelDisplayBehavior>().SetModelSolid();
        this.Model.GetComponent<ModelDisplayBehavior>().SetModelNone();
    }

    public void UpdateInstruction(){
        if(GameObjectTarget == null)
            return;

        return;
    }

    public string GetLinkBetweenTargets(List<GameObject> targets){

        if(targets.Count != 2)
            return $"{targets.Count} targets";

        GameObject target1 = targets[0];
        GameObject target2 = targets[1];
        // Obtenir le nom des îlots (Far ou Near)
        string block1 = GetBlock(target1);
        string block2 = GetBlock(target2);
        
        // Obtenir les numéros des cibles
        int targetNum1 = GetTargetNumber(target1);
        int targetNum2 = GetTargetNumber(target2);

        // Vérifier si les deux cibles sont dans le même îlot
        if (block1.Equals(block2)){
            // Vérifier si elles sont côte à côte
            if (AreAdjacent(targetNum1, targetNum2))
                return "Side-by-side";

            // Vérifier si elles sont dans la même ligne
            if (AreOnSameLine(targetNum1, targetNum2))
                return "Same line";

            // Si elles sont dans le même îlot mais pas côte à côte ni dans la même ligne
            return "Same block";
        }else{
            // Si elles sont dans des îlots différents
            return "Differents blocks";
        }
    }

    // Fonction pour obtenir l'îlot d'une cible
    private string GetBlock(GameObject target){
        return target.transform.parent.parent.name;
    }

    // Fonction pour obtenir le numéro de la cible à partir du nom
    private int GetTargetNumber(GameObject target){
        string targetName = target.name;
        return int.Parse(targetName.Split('_')[1]); // Extrait le numéro de "Target_x"
    }

    // Fonction pour vérifier si les cibles sont côte à côte
    private bool AreAdjacent(int targetNum1, int targetNum2){
        // Cibles adjacentes dans la même ligne
        return (Mathf.Abs(targetNum1 - targetNum2) == 1) && (targetNum1 <= 4 && targetNum2 <= 4 || targetNum1 > 4 && targetNum2 > 4);
    }

    // Fonction pour vérifier si les cibles sont dans la même ligne
    private bool AreOnSameLine(int targetNum1, int targetNum2){
        // Ligne 1 : cibles 1 à 4, Ligne 2 : cibles 5 à 8
        return (targetNum1 <= 4 && targetNum2 <= 4) || (targetNum1 > 4 && targetNum2 > 4);
    }

    public void PlaceHeadZone(){
        if(this.HeadZone == null){
            this.HeadZone = GameObject.CreatePrimitive(PrimitiveType.Cube);
            if(this.HeadZone.GetComponent<Renderer>() != null){
                this.HeadZone.GetComponent<Renderer>().enabled = false;
            }
            this.HeadZone.name = "HeadZone";
            this.HeadZone.transform.localScale = new Vector3(0.5f, 1f, 0.5f);
        }
        this.HeadZone.SetLayerRecursively(LayerMask.NameToLayer("HeadZone"));
        // if(this.HeadZone.GetComponent<Collider>()){
        //     this.HeadZone.GetComponent<Collider>().enabled = false;
        // }

        this.HeadZone.transform.position = Camera.main.transform.position;
        this.HeadZone.transform.rotation = Camera.main.transform.rotation;
    }

    public bool IsCameraInHeadZone(){
        if(HeadZone == null){
            return false;
        }


        return HeadZone.GetComponent<Collider>().bounds.Contains(Camera.main.transform.position);
    }
    
}
