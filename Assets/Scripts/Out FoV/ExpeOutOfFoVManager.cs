using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using System.Linq;

public class ExpeOutOfFoVManager : mqttController{
    [Header("PARAMETRES DE L'EXPE")]
    public static String NAME_EXPE = "SelectionHorsFoV";
    public String UserID = "0";

    [Header("Placer la zone de visualisation")]
    public bool placeInformationArea = false;
    [Header("Placer la zone de pause")]
    public bool placeRestArea = false;

    [Header("Placer la position des yeux")]
    public bool placeEyesPosition = false;

    [Header("Demarrer l'expé")]
    public bool isExpeRunning = false;

    [Header("Démarrer la tâche")]
    private bool StartTask = false;

    [Header("Objet pointé ?")]
    public bool click = false;

    [Header("Tâche commencée ?")]
    public bool isTaskStarted = false;

    [Header("Tâche en cours ?")]
    public bool isTaskRunning = false;

    [Header("Tâche terminée ?")]
    public bool isTaskEnding = false;

    [Header("Objets en dehors du FoV ?")]
    public bool isObjectsOutsideFoV = false;

    [Header("Retour")]
    public RetourType retourType = RetourType.Retroviseur;
    public enum RetourType { Retroviseur, Transparence};
    public RetourDisplayMode retourDisplayMode = RetourDisplayMode.Permanent;
    public enum RetourDisplayMode { Permanent, OnDemand, Auto};
    private bool isDisplayRetour = false;

    
    [Header("FACTEURS")]
    // public ExpeMode expeMode = ExpeMode.Indirect;
    public CameraManager.CameraOrigin cameraOrigin = CameraManager.CameraOrigin.Head;
    // public CameraManager.CameraDestination cameraDestination = CameraManager.CameraDestination.Overview;
    public OrientationOfMockup orientationOfMockup = OrientationOfMockup.Horizontal;
    public enum RayType { Arm, EyesToFinger};
    public RayType rayType = RayType.Arm;

    public enum OrientationOfMockup{Horizontal, Vertical};


    [Header("PARAMETRES DE LA TÂCHE")]
    public State state = State.Waiting;
    [MinAttribute(1)]
    public int NbRepetion = 2;
    public FeedBackManager.Feedback feedback;

    public Vector3 RestArea = Vector3.zero;
    public Vector3 EyesPosition = Vector3.zero;

    public int DwellTime = 300;



    [Header("PARAMETRES DE FONCTIONNEMENT")]
    public FeedBackManager FeedBackManager;
    public FeedBackManager.Feedback[] Feedbacks = new FeedBackManager.Feedback[]{
        FeedBackManager.Feedback.Ray, 
        FeedBackManager.Feedback.Object};

    public List<GameObject> ListOfMockUps;

    public List<GameObject> ListsOfObjects;
    public GameObject ObjectToSelect;
    public int indexObjectsToSelect;


    public ClickState clickState = ClickState.Pause;
    public enum ClickState {SelectObject, Pause};

    public Material MaterialVisibleRadarView;
    public Material MaterialNotVisibleRadarView;
    public Material MaterialDefault;
    public Material MaterialObjectSelectedRadarView;
    public Material MaterialObjectBadSelectedRadarView;

    public TextMeshPro RadarViewText;
    public TextMeshPro InformationText;

    private bool isRayOnObject = false;
    private bool isHandInRestArea = false;
    private int NbInOut = 0;
    private int NbBadSelection = 0;
    private int NbOutFoV = 0;
    private float MaxAmplitude = 0;

    public Camera MainCamera;
    public GameObject Camera2;
    public GameObject Camera2Retroviseur;
    public RenderTexture Camera2RetroviseurTexture;
    public GameObject Camera2Transparence;
    public RenderTexture Camera2TransparenceTexture;
    public GameObject InformationPanel;
    public GameObject Cadre;

    private DateTime TimeToSelecteOneObject;
    private double DureeToClickOnGoodObject;

    private DateTime DwellTimeBaseline;
    private bool isClickBaseline = false;
    private bool isDwellTimeBaselineLauched = false;

    private double TimeOfLastFirstApparitionOfObject;
    private bool isObjectToSelectInCamera2FoV = false;
    private bool isOneOfObjectsToSelectInCamera2FoV = false;
    public GameObject PlaneErrorOutsideFoV;

    public enum State {Waiting, Training, BigObjects_Near, BigObjects_Far, SmallObjects_Near, SmallObjects_Far}
    // public enum ExpeMode {Direct, Indirect};


    void Start(){
    }
    void Update(){
        if(placeInformationArea){
            PlaceInformationArea();
            placeInformationArea = false;
        }

        if(placeRestArea){
            SetRestArea();
            placeRestArea = false;
        }

        if(placeEyesPosition){
            SetEyesPosition();
            placeEyesPosition = false;
        }

        switch(this.retourType){
            case RetourType.Retroviseur:
                this.Camera2 = this.Camera2Retroviseur;
                this.Camera2Transparence.SetActive(false);
                if(this.GetComponent<CameraManager>().ActiveCamera != null)
                    this.GetComponent<CameraManager>().ActiveCamera.GetComponent<Camera>().targetTexture = Camera2RetroviseurTexture;
                break;
            case RetourType.Transparence:
                this.Camera2 = this.Camera2Transparence;
                this.Camera2Retroviseur.SetActive(false);
                if(this.GetComponent<CameraManager>().ActiveCamera != null)
                    this.GetComponent<CameraManager>().ActiveCamera.GetComponent<Camera>().targetTexture = Camera2TransparenceTexture;
                break;
        }

        if(isExpeRunning){   
            HandInRestAreaObserser();
            if(!StartTask && isHandInRestArea){
                RadarViewText.SetText("");
            }

            if(isTaskEnding){
                if(!isTaskRunning && StartTask){
                    TaskSetup();
                    isTaskEnding = false;
                }
            }else if(isTaskRunning){
                // Observer
                FocusObserver();
                ObjetsOutsideFoVObserver();
                HeadObserver();

                ManageObjectInFeedback();
                ManageOneOfObjectsInFeedback();
                ManageInformationText();
                ManageRetour();

                if(clickState == ClickState.SelectObject){
                    ManageCarreRougeBaseline();
                }
                    

                if(clickState == ClickState.Pause){
                    if(isHandInRestArea) {
                        UnColorAllObjectsToSelectOnRadarView();
                        RadarViewText.SetText("Click to continue to the next object");
                    }else{
                        RadarViewText.SetText("Put your hand in the pause zone");
                    }
                }

                if(this.cameraOrigin == CameraManager.CameraOrigin.Baseline &&
                    clickState == ClickState.SelectObject &&
                    isClickBaseline){
                        ManageDwellTimeBaseline();
                        WaitDwellTimeBaseline();
                }

                if(click || this.GetComponent<MouseManager>().isLeftClick){
                    // Debug.Log($"\t CLICK - {clickState}");
                    if(clickState == ClickState.Pause){
                        if(isHandInRestArea && this.isObjectsOutsideFoV){
                            this.SubTaskNextObject();
                            clickState = ClickState.SelectObject;
                            RadarViewText.SetText("");
                            
                        }
                            
                    }else if(clickState == ClickState.SelectObject){
                        if( this.isObjectsOutsideFoV || 
                            cameraOrigin == CameraManager.CameraOrigin.Baseline){
                                this.CheckSelection();
                            }
                            
                        RadarViewText.SetText("");
                        
                            
                    }

                    click = false;
                    this.GetComponent<MouseManager>().isLeftClick = false;
                }
            }

            if(!isTaskRunning && (StartTask || ((click || this.GetComponent<MouseManager>().isLeftClick)& !StartTask))){
                // Démarrer la tache
                if(!isHandInRestArea){
                    RadarViewText.SetText("Put your hand in the pause zone");
                    this.StartTask = false;
                }else{
                    StartTask = true;
                    TaskSetup();
                    TaskStart();
                }
                click = false;
                this.GetComponent<MouseManager>().isLeftClick = false;
            }
        }
    }

    private void ManageInformationText(){
        String state = "";
        int indexOfObject = 0;
        
        switch(this.state){
            case State.Waiting:
                if(isTaskEnding){
                    InformationText.SetText($"En attente");
                }else{
                    InformationText.SetText($"Fin de tâche");
                }
                
                break;

            case State.Training:
                state = "Training";
                indexOfObject = indexObjectsToSelect;
                InformationText.SetText($"{state} - {indexOfObject+1} / {12}");
                break;

            case State.BigObjects_Near:
                state = "Selection";
                indexOfObject = indexObjectsToSelect;
                InformationText.SetText($"{state} - {indexOfObject+1} / {40}");
                break;

            case State.BigObjects_Far:
                state = "Selection";
                indexOfObject = 10 + indexObjectsToSelect;
                InformationText.SetText($"{state} - {indexOfObject+1} / {40}");
                break;

            case State.SmallObjects_Near:
                state = "Selection";
                indexOfObject = 20 + indexObjectsToSelect;
                InformationText.SetText($"{state} - {indexOfObject+1} / {40}");
                break;

            case State.SmallObjects_Far:
                state = "Selection";
                indexOfObject = 30 + indexObjectsToSelect;
                InformationText.SetText($"{state} - {indexOfObject+1} / {40}");
                break;
        }
        
    }
    private void ManageDwellTimeBaseline(){
        if(!isClickBaseline)
            return;

        if(isObjectsOutsideFoV){
            if(!isDwellTimeBaselineLauched){
                this.DwellTimeBaseline = DateTime.Now;
                this.isDwellTimeBaselineLauched = true;
            }
            
        }else{
            this.DwellTimeBaseline = DateTime.Now;
            this.isDwellTimeBaselineLauched = false;
        }
    }
    private void WaitDwellTimeBaseline(){
        if(!isClickBaseline)
            return;

        if((DateTime.Now - this.DwellTimeBaseline).TotalMilliseconds > DwellTime){
            

            this.SendLog();

            // RàZ des compteurs
            this.NbBadSelection = 0;
            this.NbInOut = 0;
            this.NbOutFoV = 0;
            this.MaxAmplitude = 0;
            UnColorAllObjectsToSelectOnRadarView();
            DisplayObjectSelectedOnRadarView();
            clickState = ClickState.Pause;

            isClickBaseline = false;
            isDwellTimeBaselineLauched = false;

        }else{
            RadarViewText.SetText("Validation en cours");
        }
    }
    private void ManageObjectInFeedback(){
        if(this.GetComponent<CameraManager>().ActiveCamera == null)
            return;
        Vector3 PositionOfObjectInCamera2FoV = this.GetComponent<CameraManager>().ActiveCamera.GetComponent<Camera>().WorldToViewportPoint(this.ObjectToSelect.gameObject.transform.position);

        if( PositionOfObjectInCamera2FoV.x > 0.0f && PositionOfObjectInCamera2FoV.x < 1.0f && 
            PositionOfObjectInCamera2FoV.y > 0.0f && PositionOfObjectInCamera2FoV.y < 1.0f){

            if(!isObjectToSelectInCamera2FoV){
                this.TimeOfLastFirstApparitionOfObject = 60 * (DateTime.Now - this.TimeToSelecteOneObject).Minutes + (DateTime.Now - this.TimeToSelecteOneObject).Seconds + (DateTime.Now - this.TimeToSelecteOneObject).Milliseconds/1000.0;
            }

            isObjectToSelectInCamera2FoV = true;

        }else{
            isObjectToSelectInCamera2FoV = false;
        }
    }

    private void ManageOneOfObjectsInFeedback(){
        if(this.GetComponent<CameraManager>().ActiveCamera == null)
            return;
        
        
        List<GameObject> listOfObjects;
        listOfObjects = GameObject.FindGameObjectsWithTag("BigObject_Near").ToList<GameObject>();
        listOfObjects.AddRange(GameObject.FindGameObjectsWithTag("BigObject_Far").ToList<GameObject>()); 
        listOfObjects.AddRange(GameObject.FindGameObjectsWithTag("SmallObject_Near").ToList<GameObject>()); 
        listOfObjects.AddRange(GameObject.FindGameObjectsWithTag("SmallObject_Far").ToList<GameObject>());

        foreach(GameObject obj in listOfObjects){
            Vector3 PositionOfObjectInCamera2FoV = this.GetComponent<CameraManager>().ActiveCamera.GetComponent<Camera>().WorldToViewportPoint(obj.gameObject.transform.position);
            if( PositionOfObjectInCamera2FoV.x > 0.0f && PositionOfObjectInCamera2FoV.x < 1.0f && 
                PositionOfObjectInCamera2FoV.y > 0.0f && PositionOfObjectInCamera2FoV.y < 1.0f){

                isOneOfObjectsToSelectInCamera2FoV = true;
                return;
            }
        }
        isOneOfObjectsToSelectInCamera2FoV = false;
    }
    private void ObjetsOutsideFoVObserver(){
        // DEBUG
        this.isObjectsOutsideFoV = true;
        // if(this.cameraOrigin == CameraManager.CameraOrigin.Baseline){
        //     this.isObjectsOutsideFoV = true;
        //     return;
        // }
            

        Vector3 centerOfInformationPanel = this.InformationPanel.transform.position;

        Vector3 TopRightPoint = centerOfInformationPanel + 
                                1.5f * InformationPanel.transform.Find("Panel").transform.localScale.y/2f * InformationPanel.transform.up + 
                                0.9f * InformationPanel.transform.Find("Panel").transform.localScale.x/2f * InformationPanel.transform.right;

        Vector3 TopLeftPoint =  centerOfInformationPanel + 
                                1.5f * InformationPanel.transform.Find("Panel").transform.localScale.y/2f * InformationPanel.transform.up - 
                                0.9f * InformationPanel.transform.Find("Panel").transform.localScale.x/2f * InformationPanel.transform.right;

        Vector3 BottomRightPoint = centerOfInformationPanel - 
                                0.7f * InformationPanel.transform.Find("Panel").transform.localScale.y/2f * InformationPanel.transform.up + 
                                0.9f * InformationPanel.transform.Find("Panel").transform.localScale.x/2f * InformationPanel.transform.right;
        
        Vector3 BottomLeftPoint = centerOfInformationPanel - 
                                0.7f * InformationPanel.transform.Find("Panel").transform.localScale.y/2f * InformationPanel.transform.up - 
                                0.9f * InformationPanel.transform.Find("Panel").transform.localScale.x/2f * InformationPanel.transform.right;
        
        Vector3[] points = {TopRightPoint, TopLeftPoint, BottomRightPoint, BottomLeftPoint};

        foreach(Vector3 p in points){
            Vector3 PointInFoV = MainCamera.WorldToViewportPoint(p);
            if(PointInFoV.x > 0.0f && PointInFoV.x < 1.0f && 
                PointInFoV.y > 0.0f && PointInFoV.y < 1.0f){

            }else{
                if(this.isObjectsOutsideFoV)
                    NbOutFoV++;
                this.isObjectsOutsideFoV = false;

                if(this.cameraOrigin != CameraManager.CameraOrigin.Baseline){
                    PlaneErrorOutsideFoV.SetActive(true);
                    Camera2.SetActive(false);
                }
                return;
            }
        }
        this.isObjectsOutsideFoV = true;
        
        PlaneErrorOutsideFoV.SetActive(false);

        // if(this.cameraOrigin != CameraManager.CameraOrigin.Baseline)
        //     Camera2.SetActive(true);
        
        return;
    }
    private void ManageRetour(){
        switch(this.retourDisplayMode){
            case RetourDisplayMode.Permanent:
                if(this.cameraOrigin != CameraManager.CameraOrigin.Baseline &&
                    this.isObjectsOutsideFoV){
                    Camera2.SetActive(true);
                }
                
                break;

            case RetourDisplayMode.OnDemand:
                if(this.cameraOrigin != CameraManager.CameraOrigin.Baseline &&
                    this.isObjectsOutsideFoV){
                        Camera2.SetActive(isDisplayRetour);
                        if(this.GetComponent<MouseManager>().isRightClick){
                            isDisplayRetour = !isDisplayRetour;
                            // Camera2.SetActive(isDisplayRetour);
                            this.GetComponent<MouseManager>().isRightClick = false;
                        }

                    }

                break;

            case RetourDisplayMode.Auto:
                if(this.cameraOrigin != CameraManager.CameraOrigin.Baseline &&
                    this.isObjectsOutsideFoV){
                        if(this.isOneOfObjectsToSelectInCamera2FoV){
                           Camera2.SetActive(true);
                        }else{
                           Camera2.SetActive(false);
                        }
                    }
                break;
        }
    }
    private void PlaceInformationArea(){
        this.InformationPanel.transform.position = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0, 0.95f)) + 0.08f * Camera.main.transform.up;
        this.InformationPanel.transform.rotation = MainCamera.gameObject.transform.rotation;
        this.InformationPanel.SetActive(true);
        this.gameObject.GetComponent<ShowFoVToUser>().showFoVToUser = false;
    }
    private void FocusObserver(){
        if(this.FeedBackManager.GetGameObjetsHit() != null
        && this.FeedBackManager.GetGameObjetsHit().Count > 0){
            foreach(GameObject gameObjecthit in this.FeedBackManager.GetGameObjetsHit()){
                if(gameObjecthit.name == this.ObjectToSelect.name){
                    isRayOnObject = true;
                    return;
                }
            }
            if(isRayOnObject)
                NbInOut++;
            isRayOnObject = false;
        }else{
            if(isRayOnObject)
                NbInOut++;
            isRayOnObject = false;
        }
    }
    private void HeadObserver(){
        Vector3 HeadPanel = (this.InformationPanel.transform.position - this.MainCamera.gameObject.transform.position).normalized;
        Vector3 HeadRay = (this.MainCamera.gameObject.transform.forward).normalized;

        float angle = Vector3.Angle(HeadPanel, HeadRay);

        if(Math.Abs(angle) > this.MaxAmplitude)
            this.MaxAmplitude = Math.Abs(angle);
    }
    private void HandInRestAreaObserser(){
        if(Vector3.Distance(this.RestArea, this.FeedBackManager.HandOptitrack.transform.position) < 0.30f){
            this.isHandInRestArea = true;
            
        }else{
            this.isHandInRestArea = false;
        }

        if(this.cameraOrigin == CameraManager.CameraOrigin.Baseline)
            this.isHandInRestArea = true;
    }
    private void TaskSetup(){
        Debug.Log($"Expe Manager - TaskSetup - {this.cameraOrigin}");
        this.gameObject.GetComponent<CameraManager>().DisableAllCameras();

        if(this.cameraOrigin == CameraManager.CameraOrigin.Baseline){
            Camera2.SetActive(false);
        }else{
            Camera2.SetActive(true);
            this.gameObject.GetComponent<CameraManager>().EnableCamera(this.cameraOrigin);
        }

        switch(rayType){
            case RayType.Arm:
                break;

            case RayType.EyesToFinger:
                this.GetComponent<FeedBackManager>().useEyes = true;
                break;
        }

        this.state = State.Training;
        // DEBUG
        // this.state = State.SmallObjects_Far;
            
        if(this.orientationOfMockup == OrientationOfMockup.Horizontal){
            this.InformationPanel.transform.Find("RadarView").transform.Find("Horizontal MockUp").gameObject.SetActive(true);
            this.InformationPanel.transform.Find("RadarView").transform.Find("Vertical MockUp").gameObject.SetActive(false);
                
            if(this.cameraOrigin == CameraManager.CameraOrigin.Baseline){
                this.FeedBackManager.originOfRay = FeedBackManager.OriginOfRay.Hand;

                foreach(GameObject mockup in this.GetComponent<MockUpManager>().MockUps){
                    if( mockup.name.Equals("Horizontal MockUp") || 
                        mockup.name.Equals("Vertical MockUp") ||
                        mockup.name.Equals("Vertical MockUp HL")){
                        mockup.SetActive(false);
                    }
                    if(mockup.name.Equals("Horizontal MockUp HL")){
                        mockup.SetActive(true);
                    }
                }
                
            }else{
                this.FeedBackManager.originOfRay = FeedBackManager.OriginOfRay.HandOptitrack;
                foreach(GameObject mockup in this.GetComponent<MockUpManager>().MockUps){
                    if( mockup.name.Equals("Horizontal MockUp HL") || 
                        mockup.name.Equals("Vertical MockUp") ||
                        mockup.name.Equals("Vertical MockUp HL")){
                        mockup.SetActive(false);
                    }
                    if(mockup.name.Equals("Horizontal MockUp")){
                        mockup.SetActive(true);
                    }
                }
            }

        }else{
            this.InformationPanel.transform.Find("RadarView").transform.Find("Vertical MockUp").gameObject.SetActive(true);
            this.InformationPanel.transform.Find("RadarView").transform.Find("Horizontal MockUp").gameObject.SetActive(false);

            if(this.cameraOrigin == CameraManager.CameraOrigin.Baseline){
                this.FeedBackManager.originOfRay = FeedBackManager.OriginOfRay.Hand;

                foreach(GameObject mockup in this.GetComponent<MockUpManager>().MockUps){
                    if( mockup.name.Equals("Horizontal MockUp") || 
                        mockup.name.Equals("Vertical MockUp") ||
                        mockup.name.Equals("Horizontal MockUp HL")){
                        mockup.SetActive(false);
                    }
                    if(mockup.name.Equals("Vertical MockUp HL")){
                        mockup.SetActive(true);
                    }
                }
            }else{
                this.FeedBackManager.originOfRay = FeedBackManager.OriginOfRay.HandOptitrack;
                foreach(GameObject mockup in this.GetComponent<MockUpManager>().MockUps){
                    if( mockup.name.Equals("Horizontal MockUp HL") || 
                        mockup.name.Equals("Horizontal MockUp") ||
                        mockup.name.Equals("Vertical MockUp HL")){
                        mockup.SetActive(false);
                    }
                    if(mockup.name.Equals("Vertical MockUp")){
                        mockup.SetActive(true);
                    }
                }
            }
        }
        

        this.SubTaskSetup();
    }
    private void SubTaskSetup(){
        Debug.Log($"Setup de la tâche");
        this.GenerateRandomListOfObjectsToSelect(this.state, this.NbRepetion);
        this.indexObjectsToSelect = 0;
        this.ObjectToSelect = this.ListsOfObjects[0];
        DisplayObjectToSelectOnRadarView();
        this.clickState = ClickState.SelectObject;

        
    }
    private void SetRestArea(){
        this.RestArea = this.FeedBackManager.HandOptitrack.transform.position;
    }
    private void SetEyesPosition(){
        this.EyesPosition = this.FeedBackManager.HandOptitrack.transform.position;
        this.GetComponent<FeedBackManager>().EyesPosition = EyesPosition;
    }
    private void ManageCarreRougeBaseline(){
        // Lors du retour de l'utilisateur au centre, après le bon click, affichage du carre rouge si il regarde hors FoV
        if(cameraOrigin != CameraManager.CameraOrigin.Baseline)
            return;
        
        if(isClickBaseline){
            if(isObjectsOutsideFoV){
                this.GetComponent<ShowFoVToUser>().showFoVToUser = false;
            }else{
                this.GetComponent<ShowFoVToUser>().showFoVToUser = true;
            }
        }
    }
    private void CheckSelection(){
        bool isObjectToSelectSelected = false;

        foreach(GameObject obj in this.FeedBackManager.GetGameObjetsHit()){
            if(obj.name.Equals(ObjectToSelect.name)){
                isObjectToSelectSelected = true;
                break;
            }
        }

        // DEBUG
        // isObjectToSelectSelected = true;

        if(!isObjectToSelectSelected){
            NbBadSelection++;
            DisplayObjectBadSelectedOnRadarView();
            return;
        }

        if(cameraOrigin != CameraManager.CameraOrigin.Baseline){
            // Log
            this.SendLog();

            // RàZ des compteurs
            this.NbBadSelection = 0;
            this.NbInOut = 0;
            this.NbOutFoV = 0;
            this.MaxAmplitude = 0;
            this.isDisplayRetour = false;
            UnColorAllObjectsToSelectOnRadarView();
            DisplayObjectSelectedOnRadarView();
            clickState = ClickState.Pause;
        }else{
            DureeToClickOnGoodObject = 60 * (DateTime.Now - this.TimeToSelecteOneObject).Minutes + (DateTime.Now - this.TimeToSelecteOneObject).Seconds + (DateTime.Now - this.TimeToSelecteOneObject).Milliseconds/1000.0;
            isClickBaseline = true;
            DisplayObjectSelectedOnRadarView();
        }

        
    }
    private void SubTaskNextObject(){        
        // Object suivant
        if(this.indexObjectsToSelect >= this.ListsOfObjects.Count() - 1){
            this.SubTaskFinish();
        }else{
            this.indexObjectsToSelect++;
            this.ObjectToSelect = this.ListsOfObjects[this.indexObjectsToSelect];
            this.startTimer();
            DisplayObjectToSelectOnRadarView();
        }
    }
    private void SubTaskFinish(){
        switch(this.state){
            case State.Waiting:
                this.state = State.Training;
                this.SubTaskSetup();
                break;

            case State.Training:
                this.state = State.BigObjects_Near;
                this.SubTaskSetup();
                break;

            case State.BigObjects_Near:
                this.state = State.BigObjects_Far;
                this.SubTaskSetup();
                break;

            case State.BigObjects_Far:
                this.state = State.SmallObjects_Near;
                this.SubTaskSetup();
                break;

            case State.SmallObjects_Near:
                this.state = State.SmallObjects_Far;
                this.SubTaskSetup();
                break;

            case State.SmallObjects_Far:
                this.state = State.Waiting;
                this.TaskFinish();
                break;
        }
    }
    private void TaskStart(){
        if(!isHandInRestArea){
            StartTask = false;
            RadarViewText.SetText("Mettre la main en zone de pause");
            return;
        }
        if(!this.isTaskStarted){            
            Debug.Log("Expe Manager - TaskStart - " + feedback);

            
            this.TimeToSelecteOneObject = DateTime.Now;
  
            this.isTaskStarted = true;
            this.isTaskRunning = true;
        }
    }
    private void TaskFinish(){
        if(this.isTaskStarted){
            // On arrete la tâche
            this.isTaskStarted = false; 
            this.isTaskRunning = false;
            this.isTaskEnding = true;
            this.StartTask = false;

            Debug.Log("Expe Manager - TaskFinish");

            this.indexObjectsToSelect = 0;
        }
    }
    private void GenerateRandomListOfObjectsToSelect(State state, int nbRepetion){
        List<GameObject> listOfObjects;
        this.ListsOfObjects.Clear();

        switch(state){
            case State.Training:
                listOfObjects = GameObject.FindGameObjectsWithTag("BigObject_Near").ToList<GameObject>();
                listOfObjects.AddRange(GameObject.FindGameObjectsWithTag("BigObject_Far").ToList<GameObject>()); 
                listOfObjects.AddRange(GameObject.FindGameObjectsWithTag("SmallObject_Near").ToList<GameObject>()); 
                listOfObjects.AddRange(GameObject.FindGameObjectsWithTag("SmallObject_Far").ToList<GameObject>());
                nbRepetion = 1;

                int nbBigObject_Near = 0;
                int nbBigObject_Far = 0;
                int nbSmallObject_Near = 0;
                int nbSmallObject_Far = 0;

                List<GameObject> randomGameObjectsTraining = new List<GameObject>();
                randomGameObjectsTraining = Shuffle<GameObject>(listOfObjects);

                foreach(GameObject obj in randomGameObjectsTraining){
                    if(nbBigObject_Near >= 3 &&
                        nbBigObject_Far >= 3 &&
                        nbSmallObject_Near >= 3 &&
                        nbSmallObject_Far >= 3 )
                        return;
                    
                    switch(obj.tag){
                        case "BigObject_Near":
                            if(nbBigObject_Near >= 3)
                                break;
                            this.ListsOfObjects.Add(obj);
                            nbBigObject_Near++;
                            break;

                        case "BigObject_Far":
                            if(nbBigObject_Far >= 3)
                                break;
                            this.ListsOfObjects.Add(obj);
                            nbBigObject_Far++;
                            break;

                        case "SmallObject_Near":
                            if(nbSmallObject_Near >= 3)
                                break;
                            this.ListsOfObjects.Add(obj);
                            nbSmallObject_Near++;
                            break;

                        case "SmallObject_Far":
                            if(nbSmallObject_Far >= 3)
                                break;
                            this.ListsOfObjects.Add(obj);
                            nbSmallObject_Far++;
                            break;
                    }
                }
                return;

                // break;

            case State.BigObjects_Near:
                listOfObjects = GameObject.FindGameObjectsWithTag("BigObject_Near").ToList<GameObject>();
                break;

            case State.BigObjects_Far:
                listOfObjects = GameObject.FindGameObjectsWithTag("BigObject_Far").ToList<GameObject>();
                break;

            case State.SmallObjects_Near:
                listOfObjects = GameObject.FindGameObjectsWithTag("SmallObject_Near").ToList<GameObject>();
                break;

            case State.SmallObjects_Far:
                listOfObjects = GameObject.FindGameObjectsWithTag("SmallObject_Far").ToList<GameObject>();
                break;

            default:
                listOfObjects = null;
                return;
        }
        if(listOfObjects.Count()<=0)
            return;

        List<GameObject> randomGameObjects = new List<GameObject>();
        for(int i = 0; i < nbRepetion; i++){
            randomGameObjects = Shuffle<GameObject>(listOfObjects);

            foreach(GameObject obj in randomGameObjects){
                this.ListsOfObjects.Add(obj);
            }
        }

        // Check link between 2 lists
        for (int k = 1; k < nbRepetion; k++){
            if(this.ListsOfObjects[k*listOfObjects.Count()-1] == this.ListsOfObjects[(k*listOfObjects.Count())]){
                GameObject tmp = this.ListsOfObjects[k*listOfObjects.Count()];
                this.ListsOfObjects[(k*listOfObjects.Count())] = this.ListsOfObjects[(k*listOfObjects.Count())+1];
                this.ListsOfObjects[(k*listOfObjects.Count())+1] = tmp;
            }
        }
    }
    public List<T> Shuffle<T>(List<T> ts){
        List<T> l = ts;

        var count = l.Count;
        var last = count - 1;
        for (var i = 0; i < last; ++i){
            var r = UnityEngine.Random.Range(i, count);
            (l[r], l[i]) = (l[i], l[r]);
        }
        return l;
    }
    public void ManageCadre(Transform obj, bool visibility, Material material){
        this.Cadre.SetActive(visibility);

        this.Cadre.transform.parent = obj;
        this.Cadre.transform.position = obj.position;
        this.Cadre.transform.localScale = new Vector3(1, 1, 1) / (10 * obj.localScale.x);
        this.Cadre.transform.rotation = this.InformationPanel.transform.rotation;

        foreach(Transform t in this.Cadre.GetComponentsInChildren<Transform>()){
            if(t.TryGetComponent<Renderer>(out Renderer r))
                r.sharedMaterial = material;
        }
    }
    private void DisplayObjectToSelectOnRadarView(){
        Debug.Log($"Affichage de l'objet à selectionner ({this.ObjectToSelect.name})");
        foreach(Transform obj in this.InformationPanel.GetComponentsInChildren<Transform>()){
            if(!obj.CompareTag("Object"))
                continue;
            if(obj.name.Equals(this.ObjectToSelect.name)){
                if(obj.TryGetComponent<Renderer>(out Renderer r)){
                    r.sharedMaterial = this.MaterialVisibleRadarView;
                    this.ObjectToSelect.GetComponent<Renderer>().sharedMaterial = this.MaterialVisibleRadarView;
                    // Debug.Log($"Material of {this.ObjectToSelect} : {this.ObjectToSelect.GetComponent<Renderer>().material}");

                    ManageCadre(obj, true, this.MaterialVisibleRadarView);
                }
            }else{
                if(obj.TryGetComponent<Renderer>(out Renderer r)){
                    r.sharedMaterial = this.MaterialNotVisibleRadarView;
                    // this.ObjectToSelect.GetComponent<Renderer>().sharedMaterial = this.MaterialDefault;
                }
            }
        }

        if(cameraOrigin == CameraManager.CameraOrigin.Baseline){
            DisplayObjectToSelectOnBaselineMockup();
        }
    }
    private void DisplayObjectSelectedOnRadarView(){
        Debug.Log($"Bonne selection ({this.ObjectToSelect.name})");
        foreach(Transform obj in this.InformationPanel.GetComponentsInChildren<Transform>()){
            if(!obj.CompareTag("Object"))
                continue;
            if(obj.name.Equals(this.ObjectToSelect.name)){
                if(obj.TryGetComponent<Renderer>(out Renderer r)){
                    r.sharedMaterial = this.MaterialObjectSelectedRadarView; 
                    this.ObjectToSelect.GetComponent<Renderer>().sharedMaterial = this.MaterialObjectSelectedRadarView; 

                    ManageCadre(obj, true, this.MaterialObjectSelectedRadarView);
                }
            }else{
                if(obj.TryGetComponent<Renderer>(out Renderer r)){
                    r.sharedMaterial = this.MaterialNotVisibleRadarView;
                    // this.ObjectToSelect.GetComponent<Renderer>().sharedMaterial = this.MaterialDefault;
                }
            }
        }

        if(cameraOrigin == CameraManager.CameraOrigin.Baseline){
            DisplayObjectSelectedOnBaselineMockup();
        }
    }
    private void DisplayObjectBadSelectedOnRadarView(){
        Debug.Log($"Mauvaise selection ({this.ObjectToSelect.name})");
        foreach(Transform obj in this.InformationPanel.GetComponentsInChildren<Transform>()){
            if(!obj.CompareTag("Object"))
                continue;
            if(obj.name.Equals(this.ObjectToSelect.name)){
                if(obj.TryGetComponent<Renderer>(out Renderer r)){
                    r.sharedMaterial = this.MaterialObjectBadSelectedRadarView; 
                    this.ObjectToSelect.GetComponent<Renderer>().sharedMaterial = this.MaterialObjectBadSelectedRadarView;

                    ManageCadre(obj, true, this.MaterialObjectBadSelectedRadarView); 
                }
            }else{
                if(obj.TryGetComponent<Renderer>(out Renderer r)){
                    r.sharedMaterial = this.MaterialNotVisibleRadarView;
                    // this.ObjectToSelect.GetComponent<Renderer>().material = this.MaterialDefault;
                }
            }
        }

        if(cameraOrigin == CameraManager.CameraOrigin.Baseline){
            DisplayObjectBadSelectedOnBaselineMockup();
        }
    }
    private void UnColorAllObjectsToSelectOnRadarView(){
        foreach(Transform obj in this.InformationPanel.GetComponentsInChildren<Transform>()){
            if(!obj.CompareTag("Object"))
                continue;
            obj.GetComponent<Renderer>().sharedMaterial = this.MaterialNotVisibleRadarView;
        }
        this.ObjectToSelect.GetComponent<Renderer>().sharedMaterial = this.MaterialDefault;
        ManageCadre(this.transform, false, this.MaterialObjectBadSelectedRadarView); 

        if(cameraOrigin == CameraManager.CameraOrigin.Baseline){
            UnColorAllObjectsToSelectOnBaselineMockup();
        }
    } 
    private void DisplayObjectToSelectOnBaselineMockup(){
        GameObject mockUp = GameObject.Find($"{orientationOfMockup} MockUp HL");

        Debug.Log($"Affichage de l'objet à selectionner ({this.ObjectToSelect.name}) sur la maquette {mockUp.name}");

        foreach(Transform obj in mockUp.GetComponentsInChildren<Transform>()){
            if(!obj.CompareTag("Object"))
                continue;
            if(obj.name.Equals(this.ObjectToSelect.name)){
                obj.GetComponent<Renderer>().sharedMaterial = this.MaterialVisibleRadarView;
            }
        }
    }
    private void DisplayObjectSelectedOnBaselineMockup(){
        GameObject mockUp = GameObject.Find($"{orientationOfMockup} MockUp HL");

        foreach(Transform obj in mockUp.GetComponentsInChildren<Transform>()){
            if(!obj.CompareTag("Object"))
                continue;
            if(obj.name.Equals(this.ObjectToSelect.name)){
                obj.GetComponent<Renderer>().sharedMaterial = this.MaterialObjectSelectedRadarView;
            }
        }
    }
    private void DisplayObjectBadSelectedOnBaselineMockup(){
        GameObject mockUp = GameObject.Find($"{orientationOfMockup} MockUp HL");

        foreach(Transform obj in mockUp.GetComponentsInChildren<Transform>()){
            if(!obj.CompareTag("Object"))
                continue;
            if(obj.name.Equals(this.ObjectToSelect.name)){
                obj.GetComponent<Renderer>().sharedMaterial = this.MaterialObjectBadSelectedRadarView;
            }
        }
    }
    private void UnColorAllObjectsToSelectOnBaselineMockup(){
        GameObject mockUp = GameObject.Find($"{orientationOfMockup} MockUp HL");

        foreach(Transform obj in mockUp.GetComponentsInChildren<Transform>()){
            if(!obj.CompareTag("Object"))
                continue;
            if(obj.TryGetComponent<Renderer>(out Renderer r)){
                r.sharedMaterial = this.MaterialNotVisibleRadarView;
            }
        }
    }

    void OnDrawGizmos() {
        Vector3 centerOfInformationPanel = this.InformationPanel.transform.position;

        Vector3 TopRightPoint = centerOfInformationPanel + 
                                1.5f * InformationPanel.transform.Find("Panel").transform.localScale.y/2f * InformationPanel.transform.up + 
                                0.9f * InformationPanel.transform.Find("Panel").transform.localScale.x/2f * InformationPanel.transform.right;

        Vector3 TopLeftPoint =  centerOfInformationPanel + 
                                1.5f * InformationPanel.transform.Find("Panel").transform.localScale.y/2f * InformationPanel.transform.up - 
                                0.9f * InformationPanel.transform.Find("Panel").transform.localScale.x/2f * InformationPanel.transform.right;

        Vector3 BottomRightPoint = centerOfInformationPanel - 
                                0.7f * InformationPanel.transform.Find("Panel").transform.localScale.y/2f * InformationPanel.transform.up + 
                                0.9f * InformationPanel.transform.Find("Panel").transform.localScale.x/2f * InformationPanel.transform.right;
        
        Vector3 BottomLeftPoint = centerOfInformationPanel - 
                                0.7f * InformationPanel.transform.Find("Panel").transform.localScale.y/2f * InformationPanel.transform.up - 
                                0.9f * InformationPanel.transform.Find("Panel").transform.localScale.x/2f * InformationPanel.transform.right;
       
        Vector3[] points = {TopRightPoint, TopLeftPoint, BottomRightPoint, BottomLeftPoint};

        Gizmos.color = Color.red;
        foreach(Vector3 p in points){
            Gizmos.DrawSphere(p, 0.01f);
        }

    }
    private void startTimer(){
        this.TimeToSelecteOneObject = DateTime.Now;
    }
    
    // MQTT
    private void SendLog(){
        double DureeToSelectObject = 60 * (DateTime.Now - this.TimeToSelecteOneObject).Minutes + (DateTime.Now - this.TimeToSelecteOneObject).Seconds + (DateTime.Now - this.TimeToSelecteOneObject).Milliseconds/1000.0;
        DureeToClickOnGoodObject = (cameraOrigin == CameraManager.CameraOrigin.Baseline ? DureeToClickOnGoodObject : DureeToSelectObject);
        // Log
        int sucess = NbBadSelection == 0 ? 1 : 0;
        int outFoV = NbOutFoV == 0 ? 0 : 1;
        string distance = ObjectToSelect.name.Replace(' ','_').Contains("_n") ? "Near" : "Far";
        string taille = ObjectToSelect.name.Replace(' ', '_') switch {
            "W_1_n" or "W_3_n" or "W_5_n" or "E_4_n" or "E_2_n" or "W_2_f" or "W_4_f" or "E_5_f" or "E_3_f" or "E_1_f" or "NE_1_n" or "SE_1_n" or "S_1_n" or "SW_1_n" or "NW_1_n" or "NE_2_f" or "SE_2_f" or "S_2_f" or "NW_2_f" or "SW_2_f" => "Big",
            _ => "Small",
        };
        string verticalPosition = "";
        string horizontalPosition = "";

        switch(orientationOfMockup){
            case OrientationOfMockup.Horizontal:
                verticalPosition = "Front";

                horizontalPosition = ObjectToSelect.name.Replace(' ', '_') switch {
                    "W_1_n" or "W_2_n" or "W_3_n" or "W_4_n" or "W_1_f" or "W_2_f" or "W_3_f" or "W_4_f" => "Left",
                    "E_1_n" or "E_2_n" or "E_3_n" or "E_4_n" or "E_1_f" or "E_2_f" or "E_3_f" or "E_4_f" => "Right",
                    _ => "Center",
                };
                break;
            case OrientationOfMockup.Vertical:
                switch(ObjectToSelect.name.Replace(' ', '_')){
                    case "NW_1_n":
                    case "NW_2_n":
                    case "NW_1_f":
                    case "NW_2_f":
                        verticalPosition = "Front";
                        horizontalPosition = "Left";
                        break;
                    case "NE_1_n":
                    case "NE_2_n":
                    case "NE_1_f":
                    case "NE_2_f":
                        verticalPosition = "Front";
                        horizontalPosition = "Right";
                        break;
                    case "SE_1_n":
                    case "SE_2_n":
                    case "SE_1_f":
                    case "SE_2_f":
                        verticalPosition = "Back";
                        horizontalPosition = "Right";
                        break;
                    case "SW_1_n":
                    case "SW_2_n":
                    case "SW_1_f":
                    case "SW_2_f":
                        verticalPosition = "Back";
                        horizontalPosition = "Left";
                        break;
                    default:
                        verticalPosition = "Back";
                        horizontalPosition = "Center";
                        break;
                }
                break;
        }

        if(cameraOrigin == CameraManager.CameraOrigin.Baseline){
            DureeToSelectObject -= DwellTime/1000.0f;
        }

        string NameTI = "";
        switch(this.cameraOrigin){
            case CameraManager.CameraOrigin.Baseline:
                NameTI = "Baseline";
                break;
            case CameraManager.CameraOrigin.Head:
                switch(this.rayType){
                    case RayType.Arm:
                        NameTI = "Head_Arm";
                        break;
                    case RayType.EyesToFinger:
                        NameTI = "Head_EyesToFinger";
                        break;
                }
                break;
            default:
                NameTI = this.cameraOrigin.ToString();
                break;
        }

        Vector3 HeadToFinger = Vector3.zero;
        switch(this.cameraOrigin){
            case CameraManager.CameraOrigin.Baseline:
                HeadToFinger = this.FeedBackManager.Origin - this.MainCamera.transform.position;
                break;
            case CameraManager.CameraOrigin.Head:
                HeadToFinger = this.FeedBackManager.HandOptitrack.transform.position - this.GetComponent<CameraManager>().ActiveCamera.transform.position;
                break;
        }

        

        // Debug.Log($"LOG {this.ObjectToSelect.name}");

        this.PublishMQTT(
            "" + 
                DureeToSelectObject + ";" +             // Temps entre deux objets (jusqu'au succès)
                DureeToClickOnGoodObject + ";" + 
                NbInOut + ";" +                         // Nombre d'entrée/sortie du rayon sur l'objet
                NbBadSelection + ";" + 
                NbOutFoV + ";" + 
                MaxAmplitude + ";" + 
                sucess + ";" +
                outFoV + ";" +
                (this.cameraOrigin == CameraManager.CameraOrigin.Baseline ? 0.0f :this.TimeOfLastFirstApparitionOfObject) + ";" + 
                HeadToFinger.x + ";" +
                HeadToFinger.y + ";" +
                HeadToFinger.z
                
            ,"/" + 
                NAME_EXPE + "/" + 
                UserID + "/" + 
                cameraOrigin + "/" +
                NameTI + "/" +
                orientationOfMockup + "/" +
                rayType + "/" + 
                retourDisplayMode + "/" + 
                retourType + "/" + 
                taille + "/" +
                distance + "/" +
                verticalPosition + "/" +
                horizontalPosition + "/" +
                this.ObjectToSelect.name.Replace(' ','_') + "/" + 
                (this.state == State.Training ? "Training" : "Task")
            );
    }
    private void parseMQTTmsg(String msg){
        Debug.Log(msg);
    }
    public void PublishMQTT(String msg, String topic){
        this.GetComponent<mqttController>()._eventSender.topicPublish = topic;
        this.GetComponent<mqttController>()._eventSender.messagePublish = msg;
        this.GetComponent<mqttController>()._eventSender.Publish();
    }
    public void GetMessageMQTT(){
        if (this.GetComponent<mqttReceiver>().eventMessages.Count > 0){
            foreach (string msg in this.GetComponent<mqttReceiver>().eventMessages){
                parseMQTTmsg(msg);
            }
            this.GetComponent<mqttReceiver>().eventMessages.Clear();
        }
    }
}
