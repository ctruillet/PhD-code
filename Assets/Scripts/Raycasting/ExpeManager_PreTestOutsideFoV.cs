using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using System.Linq;

public class ExpeManager_PreTestOutsideFoV : mqttController{
    [Header("PARAMETRES DE L'EXPE")]
    public static String NAME_EXPE = "SelectionHorsFoV";
    public String UserID = "0";

    [Header("Demarrer l'expé")]
    public bool isExpeRunning = false;

    [Header("Démarrer la tâche")]
    public bool StartTask = false;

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

    
    [Header("PARAMETRES DE LA TACHE")]
    [MinAttribute(1)]
    public int NbRepetion = 2;
    [MinAttribute(1)]
    public float distance = 1.0f;
    [MinAttribute(0.01f)]
    public float size = 0.05f;
    public FeedBackManager.Feedback feedback;

    // public State state;

    [Header("PARAMETRES DE FONCTIONNEMENT")]
    public FeedBackManager FeedBackManager;
    // public float[] Sizes = new float[]{0.01f, 0.03f, 0.05f};
        public FeedBackManager.Feedback[] Feedbacks = new FeedBackManager.Feedback[]{
        FeedBackManager.Feedback.Ray, 
        FeedBackManager.Feedback.Object};
    public Material MaterialVisible;
    public Material MaterialNotVisible;
    public Material MaterialNotVisibleRadarView;
    public GameObject Objects;
    public GameObject ObjectToSelect;
    public List<int> ListsOfObjects;
    public int indexObjectsToSelect;
    private bool isRayOnObject = false;
    private int NbInOut = 0;
    public GameObject UserPositionIndicator;
    public GameObject Arrow;
    public TextMeshPro TextIndicator;
    private DateTime TimeToSelecteOneObject;
    private float DistanceToObject;

    public GameObject RadarView;

    public GameObject PlaneErrorOutsideFoV;


    void Start(){
        this.TextIndicator.SetText("Expé en attente d'être lancée");

        // this.state = State.INFORMATION;
    }

    void Update(){
        if(isExpeRunning){
            this.MoveUserPositionIndicator();
            this.TextIndicator.transform.position = this.Objects.transform.position + new Vector3(0.0f, 0.1f, -0.05f);
            this.TextIndicator.transform.rotation = this.Objects.transform.localRotation;
            
            if(isTaskEnding){
                this.TextIndicator.SetText("Fin de la tâche");

                if(!isTaskRunning && StartTask){      // Démarrer la tache
                    TaskSetup();
                    isTaskEnding = false;
                }
            }else if(isTaskRunning){


                // Observer
                FocusObserver();
                ObjetsOutsideFoVObserver();

                if(this.isObjectsOutsideFoV){
                    this.ChangeColorOfSphereIndicator(Color.green);
                }else{
                    this.ChangeColorOfSphereIndicator(Color.red);
                }

                if(click){
                    if(this.isObjectsOutsideFoV){
                        this.TextIndicator.SetText($"Pointage de l'objet {this.ObjectToSelect.name} ({this.indexObjectsToSelect+1}/{this.ListsOfObjects.Count})");
                        SendLog();
                        NextObject();
                        this.startTimer();
                    }
                    click = false;
                }
            }

            if(!isTaskRunning && StartTask){
                // Démarrer la tache
                TaskSetup();
                TaskStart();
                // StartTask = false;
            }
        }
    }

    private void ObjetsOutsideFoVObserver(){
        Vector3 PositionOfArrow = this.Arrow.transform.position;
        Vector3 PositionOfArrowInFoV = Camera.main.WorldToViewportPoint(PositionOfArrow);
        if((PositionOfArrowInFoV.x > 0.25f && PositionOfArrowInFoV.x < 0.75f) && 
           (PositionOfArrowInFoV.y > 0.25f && PositionOfArrowInFoV.y < 0.75f)){
            this.isObjectsOutsideFoV = true;
            PlaneErrorOutsideFoV.SetActive(false);
            return;
        }

        this.isObjectsOutsideFoV = false;
        PlaneErrorOutsideFoV.SetActive(true);
        // foreach(Transform child in this.Objects.GetComponentInChildren<Transform>()){
        //     if(child.name == this.Objects.name)
        //         continue;
        //     if(
        //         child.name == "0" || 
        //         child.name == "1" || 
        //         child.name == "2" ||
        //         child.name == "3" ||
        //         child.name == "4" ||
        //         child.name == "5" ||
        //         child.name == "6" ||
        //         child.name == "7" ||
        //         child.name == "8" ||
        //         child.name == "9" ||
        //         child.name == "10" ||
        //         child.name == "11" ||
        //         child.name == "12"){
                
            
        //         Vector3 positionOfChildInViewPort = Camera.main.WorldToViewportPoint(child.position);
        //         Debug.Log(child.name + " - " + positionOfChildInViewPort);
        //         if((positionOfChildInViewPort.x > 0.0f && positionOfChildInViewPort.x < 1.0f) && 
        //         (positionOfChildInViewPort.y > 0.0f && positionOfChildInViewPort.y < 1.0f)){

        //             this.isObjectsOutsideFoV = false; // A SWITCH POUR L'EXPE
        //             return;
        //         }
        //     }
        // }

        
    }

    private void FocusObserver(){
        if(this.FeedBackManager.GetGameObjetsHit() != null
        && this.FeedBackManager.GetGameObjetsHit().Count > 0){
            foreach(GameObject gameObjecthit in this.FeedBackManager.GetGameObjetsHit()){
                // Debug.Log("Hit " + gameObjecthit.name);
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

    
    private void TaskSetup(){
        Debug.Log("Expe Manager - TaskSetup - " + feedback);

        // Give to FeedbackManager the good properties
        this.FeedBackManager.feedback = feedback;
        // this.FeedBackManager.natureOfObject = FeedBackManager.NatureOfObject.Physical;

        GenerateRandomListOfObjectsToSelect(12, this.NbRepetion);

        this.UserPositionIndicator.transform.parent = this.gameObject.transform;
        this.Arrow.SetActive(true);
        this.Arrow.transform.parent = this.gameObject.transform;

        this.Objects.SetActive(true);

        this.indexObjectsToSelect = 0;
        System.Random rnd = new System.Random();
        int randomIndex = rnd.Next(0, this.ListsOfObjects.Count-1);
        this.ObjectToSelect = GameObject.Find("Objects/" + this.ListsOfObjects[randomIndex]);

        this.OrientObjectPositionIndicator();
        
        this.ColorObjectToSelect(true);

        this.isTaskRunning = true;
        this.TextIndicator.SetText("Identification de la sphere a pointer");
    }

    private void TaskStart(){
        if(!this.isTaskStarted){            
            Debug.Log("Expe Manager - TaskStart - " + feedback);

            
            this.TimeToSelecteOneObject = DateTime.Now;
  
            this.isTaskStarted = true;
        }
    }

    private void TaskFinish(){
        if(this.isTaskStarted){
            // On arrete la tâche
            this.isTaskStarted = false; 
            this.isTaskRunning = false;
            this.isTaskEnding = true;
            this.StartTask = false;

            ColorObjectToSelect(false);

            Debug.Log("Expe Manager - TaskFinish");

            this.TextIndicator.SetText("Fin de la tâche");

            this.indexObjectsToSelect = 0;
            this.UserPositionIndicator.SetActive(false);
            this.UserPositionIndicator.transform.parent = this.gameObject.transform;
            this.Arrow.SetActive(false);
            this.Objects.SetActive(false);
        }
    }

    private void GenerateRandomListOfObjectsToSelect(int n, int nbRepetion){
        Debug.Log($"Génération List Random ({n} - {nbRepetion} répétitions)");
        List<List<int>> randomLists = new List<List<int>>();

        for (int k = 0; k < nbRepetion; k++){
            List<int> myList = new List<int>();
            
            // Ajouter les éléments à la liste de 0 à n
            for (int i = 0; i <= n; i++){
                myList.Add(i);
            }

            // Mélanger les éléments de la liste
            System.Random rnd = new System.Random();
            int listCount = myList.Count;

            for (int i = 0; i < listCount - 1; i++){
                int randomIndex = rnd.Next(i, listCount);
                int temp = myList[i];
                myList[i] = myList[randomIndex];
                myList[randomIndex] = temp;
            }
            Debug.Log("\t Génération de " + myList);

            randomLists.Add(myList);
        }
        

        
        this.ListsOfObjects = randomLists.SelectMany(d => d).ToList();

        // Check link between 2 lists
        for (int k = 0; k < nbRepetion; k++){
            if(this.ListsOfObjects[k*n] == this.ListsOfObjects[(k*n)+1]){
                int tmp = this.ListsOfObjects[(k*n)+1];
                this.ListsOfObjects[(k*n)+1] = this.ListsOfObjects[(k*n)+2];
                this.ListsOfObjects[(k*n)+2] = tmp;
            }
        }
    }

    private void MoveUserPositionIndicator(){
        this.UserPositionIndicator.SetActive(true);
        this.UserPositionIndicator.transform.parent = this.Objects.transform;
        this.UserPositionIndicator.transform.localPosition = new Vector3(0.0f, -1.45f, -1.0f);
        this.UserPositionIndicator.transform.localEulerAngles = new Vector3(0.0f, 90.0f, 0.0f);
    }

    private void OrientObjectPositionIndicator(){
        this.Arrow.transform.parent = this.Objects.transform;
        this.Arrow.transform.localPosition = new Vector3(0.0f, 0.0f, -0.05f);
        this.Arrow.transform.localRotation = new Quaternion(0.0f, 0.0f, 0.0f, 0.0f);

        this.RadarView.transform.parent = this.Objects.transform;
        this.RadarView.transform.localPosition = new Vector3(0.0f, 0.0f, -0.05f);
        this.RadarView.transform.localRotation = new Quaternion(0.0f, 0.0f, 0.0f, 0.0f);

        // Debug.Log("Angle : " +  SpaceGeometry.AngleTwoVector(
        //         this.Objects.transform.right, 
        //         this.ObjectToSelect.transform.position - this.Arrow.transform.position));


        this.Arrow.transform.forward = Vector3.Cross(
                GameObject.Find("Objects/12").transform.position - GameObject.Find("Objects/3").transform.position,
                GameObject.Find("Objects/7").transform.position - GameObject.Find("Objects/3").transform.position).normalized;
        this.Arrow.transform.up = (this.ObjectToSelect.transform.position - this.Arrow.transform.position).normalized;
        
        // this.Arrow.transform.localEulerAngles = new Vector3(
        //     0.0f,
        //     0.0f, 
        //     SpaceGeometry.AngleTwoVector(
        //         this.Objects.transform.right, 
        //         this.ObjectToSelect.transform.position - this.Arrow.transform.position));


    }

    void OnDrawGizmos() {
        if(this.ObjectToSelect != null){
            Gizmos.color = Color.red;
            Gizmos.DrawLine(this.Arrow.transform.position, this.Arrow.transform.position + this.Arrow.transform.right);
            Gizmos.color = Color.green;
            Gizmos.DrawLine(this.Arrow.transform.position, this.Arrow.transform.position + this.Arrow.transform.up);
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(this.Arrow.transform.position, this.Arrow.transform.position + this.Arrow.transform.forward);
        }
    }

    private void ChangeColorOfSphereIndicator(Color c){
        foreach(Transform child in this.Arrow.GetComponentsInChildren<Transform>()){
            if(child.name == this.Arrow.name)
                continue;
            child.GetComponent<Renderer>().material.color = c;            
        }
    }

    private void NextObject(){
        if(this.indexObjectsToSelect >= this.ListsOfObjects.Count){
            return;
        }

        // Si on a pas encore commencé la tâche
        if(!isTaskStarted){
            TaskStart();
        }

        this.ColorObjectToSelect(false);

        this.ObjectToSelect = GameObject.Find("Objects/" + this.ListsOfObjects[this.indexObjectsToSelect]);

        Debug.Log(
            "Task - Object " + 
            this.ObjectToSelect.name + 
            " selected (" + 
            (this.indexObjectsToSelect) + 
            ")");

        
        this.OrientObjectPositionIndicator();
        this.ColorObjectToSelect(true);

        
        
        // Reset des compteurs   
        if(this.indexObjectsToSelect >= this.ListsOfObjects.Count-1){
            this.TaskFinish();
        }else{
            this.indexObjectsToSelect++;
        }

        
        this.NbInOut = 0;

        
    }

    private void ColorObjectToSelect(bool visible){
        if(visible){
            this.ObjectToSelect.transform.localScale = new Vector3(0.053f, 0.053f, 0.053f);
            GameObject.Find("RadarView/" + this.ObjectToSelect.name).GetComponent<Renderer>().material = this.MaterialVisible;
            // this.ObjectToSelect.GetComponent<Renderer>().material = this.MaterialVisible;
        }else{
            this.ObjectToSelect.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);
            GameObject.Find("RadarView/" + this.ObjectToSelect.name).GetComponent<Renderer>().material = this.MaterialNotVisibleRadarView;
            this.ObjectToSelect.GetComponent<Renderer>().material = this.MaterialNotVisible;
        }
    }

    private void startTimer(){
        this.TimeToSelecteOneObject = DateTime.Now;
    }

    // MQTT
    private void SendLog(){

        double DureeToSelectObject = 60 * (DateTime.Now - this.TimeToSelecteOneObject).Minutes + (DateTime.Now - this.TimeToSelecteOneObject).Seconds + (DateTime.Now - this.TimeToSelecteOneObject).Milliseconds/1000.0;

        // Log
        bool isHandInFoV = this.FeedBackManager.HandObserver();
        bool isRayInFoV = this.FeedBackManager.isRayOnFoV();

        DistanceToObject = MathF.Max(0.0f, (SpaceGeometry.CalculateDistanceBetweenRayAndObject(this.ObjectToSelect, this.FeedBackManager.Origin, this.FeedBackManager.Direction) - this.size/2.0f - this.FeedBackManager.RadiusOfRay));
        // Debug.Log("Distance à la cible : " + DistanceToObject);

        this.isRayOnObject = (DistanceToObject <= 0.0f);

        Vector3 HandPosInFov = this.FeedBackManager.HandInFoV();

        Vector3 ImpactPos = this.FeedBackManager.Impact;


        Vector3 TargetPos = this.ObjectToSelect.transform.position;
        Vector3 OriginOfRay = this.FeedBackManager.Origin;

        this.PublishMQTT(
            "" + 
                DureeToSelectObject + ";" +             // Temps entre deux objets (jusqu'au succès)
                (isRayOnObject ? 1 : 0) + ";" +         // Le rayon est-il sur l'objet ?
                DistanceToObject + ";" +                // Distance entre le rayon et la surface de l'objet
                NbInOut + ";" +                         // Nombre d'entrée/sortie du rayon sur l'objet
                (isHandInFoV ? 1 : 0) + ";" +           // La main est-elle dans le FoV ?
                (isRayInFoV ? 1 : 0) + ";" +            // La main est-elle dans le FoV ?
                HandPosInFov.x  + ";" +                 // Position x de la main dans le FoV
                HandPosInFov.y + ";" +                  // Position y de la main dans le FoV
                TargetPos.x + ";" +                     // Position x de la cible 
                TargetPos.y + ";" +                     // Position y de la cible 
                TargetPos.z + ";" +                     // Position z de la cible 
                ImpactPos.x + ";" +                     // Position x de l'impact 
                ImpactPos.y + ";" +                     // Position y de l'impact 
                ImpactPos.z + ";" +                     // Position z de l'impact
                OriginOfRay.x + ";" + 
                OriginOfRay.y + ";" + 
                OriginOfRay.z,
                
            "/" + 
                NAME_EXPE + "/" + 
                UserID + "/" + 
                feedback + "/" +
                this.ObjectToSelect.name + "/" + 
                (this.indexObjectsToSelect<13 ? "Training" : "Task")
            );

        // Debug.Log(
        //     "" + 
        //         DureeToSelectObject + ";" +             // Temps entre deux objets (jusqu'au succès)
        //         (isRayOnObject ? 1 : 0) + ";" +         // Le rayon est-il sur l'objet ?
        //         DistanceToObject + ";" +                // Distance entre le rayon et la surface de l'objet
        //         NbInOut + ";" +                         // Nombre d'entrée/sortie du rayon sur l'objet
        //         (isHandInFoV ? 1 : 0) + ";" +           // La main est-elle dans le FoV ?
        //         HandPosInFov.x  + ";" +                 // Position x de la main dans le FoV
        //         HandPosInFov.y                          // Position y de la main dans le FoV
        //     );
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
