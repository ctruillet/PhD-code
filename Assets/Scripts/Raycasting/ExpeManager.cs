// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using System;
// using TMPro;
// using System.Linq;
// using Microsoft.MixedReality.Toolkit.Experimental.Utilities;

// public class ExpeManager : mqttController{
//     [Header("PARAMETRES DE L'EXPE")]
//     public static String NAME_EXPE = "PointingObject";
//     public String UserID = "0";

//     [Header("Demarrer l'expé")]
//     public bool isExpeRunning = false;

//     [Header("Démarrer la tâche")]
//     public bool StartTask = false;

//     [Header("Objet pointé ?")]
//     public bool isObjectPointed = false;
//     [Header("[ADMIN] Force next object")]
//     public bool AdminNextObject = false;

//     [Header("Tâche commencée ?")]
//     public bool isTaskStarted = false;

//     [Header("Tâche en cours ?")]
//     public bool isTaskRunning = false;

//     [Header("Tâche termnée ?")]
//     public bool isTaskEnding = false;

    
//     [Header("PARAMETRES DE LA TACHE")]
//     [MinAttribute(1)]
//     public float distance = 1;
//     [MinAttribute(0.01f)]
//     public float size = 0.01f;
//     public FeedBackManager.Feedback feedback;
//     public FeedBackManager.NatureOfObject natureOfObject;

//     [Header("PARAMETRES DES OBJETS")]
//     public Material DefaultMaterialPhysicalSphere;
//     public Material DefaultMaterialVirtualSphere;
//     public Material ObjectFeedbackMaterial;
//     public Material ObjectToSelectMaterial;
//     public Material ObjectWrongSelectedMaterial;
//     public Material ObjectSelectedMaterial;

//     [Header("PARAMETRES DE FONCTIONNEMENT")]
//     public FeedBackManager FeedBackManager;
//     public float[] Distances = new float[]{1.0f, 1.5f, 2.0f};
//     public float[] Sizes = new float[]{0.01f, 0.03f, 0.05f};
//     public FeedBackManager.Feedback[] Feedbacks = new FeedBackManager.Feedback[]{
//         FeedBackManager.Feedback.Ray, 
//         FeedBackManager.Feedback.Object};
//     public FeedBackManager.NatureOfObject[] NatureOfObjects = new FeedBackManager.NatureOfObject[]{
//         FeedBackManager.NatureOfObject.Physical,
//         FeedBackManager.NatureOfObject.Virtual};
//     public GameObject Spheres;
//     public String[] SpheresToPoint = new String[]{"7", "0", "6", "12", "5", "11", "4", "10", "3", "9", "2", "8", "1"};
//     public int indexSphereToPoint = 0;
//     private bool isRayOnObject = false;
//     private int NbInOut = 0;
//     private int NbSelectionError = 0;
//     public GameObject UserPositionIndicator;
//     public TextMeshPro TextIndicator;
//     public Material SelectedObjectMaterial;
//     private DateTime TimeTask;
//     private DateTime TimeToSelecteOneObject;
//     private double DureeToSelecteOneObject;
//     private ArrayList ListOfDistanceRayObject = new ArrayList();


//     void Start(){
//         this.Spheres.GetComponent<circleOfSphere>().defaultMaterialPhysicalSphere = this.DefaultMaterialPhysicalSphere;
//         this.Spheres.GetComponent<circleOfSphere>().defaultMaterialVirtualSphere = this.DefaultMaterialVirtualSphere;
//         this.FeedBackManager.ObjectFeedbackMaterial = this.ObjectFeedbackMaterial;
//         this.FeedBackManager.ObjectSelectedMaterial = this.ObjectSelectedMaterial;
//         this.FeedBackManager.ObjectToSelectMaterial = this.ObjectToSelectMaterial;
//         this.FeedBackManager.ObjectWrongSelectedMaterial = this.ObjectWrongSelectedMaterial;
//         this.TextIndicator.SetText("Expé en attente d'être lancée");
//     }

//     void Update(){
//         if(isExpeRunning){
//             if(isTaskEnding){
//                 this.TextIndicator.SetText("Fin de la tâche");
//                 if(StartTask){
//                     // Démarrer la tache
//                     TaskSetup();
//                     StartTask = false;
//                     isTaskEnding = false;
//                 }

//             }else if(isTaskRunning){
                
//                 // this.Spheres.GetComponent<MatchQR>().enabled = false;
//                 this.TextIndicator.SetText("Objet " + (this.indexSphereToPoint + 1) + "/" + this.SpheresToPoint.Length);
//                 FocusObserver();
                
//                 // Objet pointé ?
//                 if(isObjectPointed){
//                     CheckSelection();
//                     // NextObject();
//                     isObjectPointed = false;
//                 }

//                 if(AdminNextObject){
//                     NextObject();
//                     AdminNextObject = false;
//                 }
//             }else{
//                 this.TextIndicator.SetText("Objets " + this.natureOfObject + " de " + (100*this.size) + "cm à " + this.distance + "m. Feedback " + this.feedback);
//                 // L'expé ne tourne pas, il faut la démarrer
//                 if(StartTask){
//                     // Démarrer la tache
//                     TaskSetup();
//                     StartTask = false;
//                 }
//             }    
//         }


//     }
    

//     private void MoveUserPositionIndicator(){
//         this.UserPositionIndicator.SetActive(true);
//         this.UserPositionIndicator.transform.parent = this.Spheres.transform;
//         this.UserPositionIndicator.transform.localPosition = new Vector3(0.0f, 1.05f, distance);
//         this.UserPositionIndicator.transform.localEulerAngles = new Vector3(0.0f, 90.0f, 0.0f);
//     }
    


//     private void TaskSetup(){
//         Debug.Log("Expe Manager - TaskSetup - " + distance + " " + size + " " + feedback + " " + natureOfObject);

//         // Give to FeedbackManager the good properties
//         this.FeedBackManager.feedback = feedback;
//         // this.FeedBackManager.natureOfObject = natureOfObject;

//         // Generate Spheres
//         // Debug.Log("ListOfSpheres/Spheres " + (this.size*100) + "cm " + (this.natureOfObject==FeedBackManager.NatureOfObject.Physical?"Physical":"Virtual"));
//         this.Spheres = GameObject.Find("ListOfSpheres/Spheres " + (this.size*100) + "cm " + (this.natureOfObject==FeedBackManager.NatureOfObject.Physical?"Physical":"Virtual"));

//         this.Spheres.SetActive(true);

//         this.Spheres.GetComponent<circleOfSphere>().radiusOfSpheres = size;
//         this.Spheres.GetComponent<circleOfSphere>().natureOfObject = natureOfObject;
//         this.Spheres.GetComponent<circleOfSphere>().CreateSpheres();
        

//         this.MoveUserPositionIndicator();

//         GameObject.Find(this.Spheres.name +"/" + this.SpheresToPoint[0]).GetComponent<Renderer>().material = this.ObjectToSelectMaterial;
//         this.isTaskRunning = true;
        
//     }

//     private void FocusObserver(){
//         if(this.FeedBackManager.GetGameObjetsHit() != null
//         && this.FeedBackManager.GetGameObjetsHit().Count > 0){
//             foreach(GameObject gameObjecthit in this.FeedBackManager.GetGameObjetsHit()){
//                 Debug.Log("Hit " + gameObjecthit.name);
//                 if(gameObjecthit.name == this.SpheresToPoint[this.indexSphereToPoint]){
//                     isRayOnObject = true;
//                     return;
//                 }
//             }
//             if(isRayOnObject)
//                 NbInOut++;
//             isRayOnObject = false;
//         }else{
//             if(isRayOnObject)
//                 NbInOut++;
//             isRayOnObject = false;
//         }
//     }
    
//     public bool isObjectSelected(GameObject gameObject){
//         for(int i=0; i<this.indexSphereToPoint; i++){
//             if(this.gameObject.name == this.SpheresToPoint[i])
//                 return true;
//         }
//         return false;
//     }

//     private void CheckSelection(){
//         float distanceRayObject = MathF.Max(0.0f, (this.CalculateDistanceBetweenRayAndObject(GameObject.Find(this.Spheres.name +"/" + this.SpheresToPoint[this.indexSphereToPoint])) - this.size/2.0f - this.FeedBackManager.RadiusOfRay));
//         this.ListOfDistanceRayObject.Add(distanceRayObject);
//         Debug.Log("Distance à la cible : " + distanceRayObject);

//         // L'utilisateur est bien sur l'objet ?
//         if(this.FeedBackManager.GetGameObjetsHit() != null
//         && this.FeedBackManager.GetGameObjetsHit().Count > 0){
//             foreach(GameObject gameObjecthit in this.FeedBackManager.GetGameObjetsHit()){
//                 if(gameObjecthit.name == this.SpheresToPoint[this.indexSphereToPoint]){
//                     if(!isTaskStarted){
//                         TaskStart();
//                     }

//                     if(this.NbSelectionError == 0){
//                         this.DureeToSelecteOneObject = 60 * (DateTime.Now - this.TimeToSelecteOneObject).Minutes + (DateTime.Now - this.TimeToSelecteOneObject).Seconds + (DateTime.Now - this.TimeToSelecteOneObject).Milliseconds/1000.0;
//                     }
//                     // Oui, go next objet
//                     NextObject();
//                     return;
//                 }
//             }
//         }
//         // Non, 
//         if(this.NbSelectionError == 0){
//             GameObject PointedObject = GameObject.Find(this.Spheres.name +"/" + this.SpheresToPoint[this.indexSphereToPoint]);
//             PointedObject.GetComponent<Renderer>().material = this.ObjectWrongSelectedMaterial;
//             //  on stop le timer de selectionSimple
//             this.DureeToSelecteOneObject = 60 * (DateTime.Now - this.TimeToSelecteOneObject).Minutes + (DateTime.Now - this.TimeToSelecteOneObject).Seconds + (DateTime.Now - this.TimeToSelecteOneObject).Milliseconds/1000.0;
//         }
//         this.NbSelectionError ++;
//         //  on fait un feedback d'erreur (sphere en orange)
        
//     }
//     private void NextObject(){
//         if(this.indexSphereToPoint >= this.SpheresToPoint.Length){
//             return;
//         }
//         // Si on a pas encore commencé la tâche
//         if(!isTaskStarted){
//             TaskStart();
//         }
//         Debug.Log("Task - Sphere " + this.SpheresToPoint[this.indexSphereToPoint] + " selected (" + (this.indexSphereToPoint) + ")");
//         GameObject SelectedObject = GameObject.Find(this.Spheres.name +"/" + this.SpheresToPoint[this.indexSphereToPoint]);

//         if(this.indexSphereToPoint > 0)
//             SendLog(SelectedObject);

//         // On colorie l'objet selectionné en vert (ObjectSelectedMaterial)
//         SelectedObject.GetComponent<Renderer>().material = this.ObjectSelectedMaterial;

//         // On efface la sphere précédente (si il y en a)
//         if(this.indexSphereToPoint > 0){
//             GameObject BeforeSelectedObject = GameObject.Find(this.Spheres.name +"/" + this.SpheresToPoint[this.indexSphereToPoint-1]);
//             switch (this.natureOfObject){
//                 case FeedBackManager.NatureOfObject.Physical:
//                     BeforeSelectedObject.GetComponent<Renderer>().material = DefaultMaterialPhysicalSphere;
//                     break;
//                 case FeedBackManager.NatureOfObject.Virtual:
//                     BeforeSelectedObject.GetComponent<Renderer>().material = DefaultMaterialVirtualSphere;
//                     break;
//             }
//         }

//         //  On colorie la sphere suivante en bleu
//         if(this.indexSphereToPoint < this.SpheresToPoint.Length-1){
//             GameObject NextSelectedObject = GameObject.Find(this.Spheres.name +"/" + this.SpheresToPoint[this.indexSphereToPoint+1]);
//             NextSelectedObject.GetComponent<Renderer>().material = this.ObjectToSelectMaterial;
//         }
        
//         // Reset des compteurs   
//         if(this.indexSphereToPoint >= this.SpheresToPoint.Length-1){
//             this.TaskFinish();
//         }else{
//             this.indexSphereToPoint++;
//         }

//         this.TimeToSelecteOneObject = DateTime.Now;
//         this.NbInOut = 0;
//         this.NbSelectionError = 0;
//     }

//     private void TaskStart(){
//         if(!this.isTaskStarted){            
//             Debug.Log("Expe Manager - TaskStart - " + distance + " " + size + " " + feedback + " " + natureOfObject);

            
//             this.TimeTask = DateTime.Now;
//             this.TimeToSelecteOneObject = DateTime.Now;
  
//             this.isTaskStarted = true;
//         }
//     }

//     private void TaskFinish(){
//         if(this.isTaskStarted){
//             // On arrete la tâche
//             this.isTaskStarted = false; 
//             this.isTaskRunning = false;
//             this.isTaskEnding = true;

//             Debug.Log("Expe Manager - TaskFinish - ");

//             this.indexSphereToPoint = 0;
//             this.UserPositionIndicator.SetActive(false);
//             this.UserPositionIndicator.transform.parent = this.gameObject.transform;

//             this.Spheres.GetComponent<circleOfSphere>().DestroySpheres();
//             // this.Spheres.GetComponent<MatchQR>().enabled = true;
//             // this.Spheres.transform.parent = GameObject.Find("ListOfSpheres").transform;

//             // this.isExpeRunning = false;
//         }
//     }


//     private float CalculateDistanceBetweenRayAndObject(GameObject gameObject){
//         Vector3 origin = this.FeedBackManager.Origin;
//         Vector3 direction = this.FeedBackManager.Direction;

//         float distance = Vector3.Magnitude(Vector3.Cross((gameObject.transform.position - origin), direction)) / Vector3.Magnitude(direction);

//         return distance;
//     }

//     // MQTT
//     private void SendLog(GameObject selectedObject){

//         double DureeCumulee = 60 * (DateTime.Now - this.TimeTask).Minutes + (DateTime.Now - this.TimeTask).Seconds + (DateTime.Now - this.TimeTask).Milliseconds/1000.0;
//         double DureeToSelecteOneObjectSucess = 60 * (DateTime.Now - this.TimeToSelecteOneObject).Minutes + (DateTime.Now - this.TimeToSelecteOneObject).Seconds + (DateTime.Now - this.TimeToSelecteOneObject).Milliseconds/1000.0;

//         // Log
//         bool isHandInFoV = this.FeedBackManager.HandObserver();
        
//         float MeanDistanceRayObject = 0;
//         foreach(float distance in this.ListOfDistanceRayObject){
//             MeanDistanceRayObject += distance;
//         }

//         MeanDistanceRayObject /= this.ListOfDistanceRayObject.Count;
//         this.ListOfDistanceRayObject.Clear();

//         Vector3 HandPosInFov = this.FeedBackManager.HandInFoV();

//         this.PublishMQTT(
//             "" + 
//                 DureeToSelecteOneObjectSucess + ";" +   // Temps entre deux objets (jusqu'au succès)
//                 DureeToSelecteOneObject + ";" +         // Temps entre deux objets (jusqu'à la premiere erreur)
//                 DureeCumulee + ";" +                    // Temps cumulé depuis le premier objet
//                 (isRayOnObject ? 1 : 0) + ";" +         // Le rayon est-il sur l'objet ?
//                 MeanDistanceRayObject + ";" +               // Distance entre le rayon et la surface de l'objet
//                 NbInOut + ";" +                         // Nombre d'entrée/sortie du rayon sur l'objet
//                 NbSelectionError + ";" +                // Nombre d'erreur de selection
//                 (isHandInFoV ? 1 : 0) + ";" +           // La main est-elle dans le FoV ?
//                 HandPosInFov.x  + ";" +                 // Position x de la main dans le FoV
//                 HandPosInFov.y,                         // Position y de la main dans le FoV
//             "/" + 
//                 NAME_EXPE + "/" + 
//                 UserID + "/" + 
//                 distance + "/" + 
//                 size + "/" + 
//                 feedback + "/" + 
//                 natureOfObject + "/" + 
//                 this.SpheresToPoint[this.indexSphereToPoint-1] + "/" + 
//                 this.SpheresToPoint[this.indexSphereToPoint]
//             );
//     }

//     private void parseMQTTmsg(String msg){
//         Debug.Log(msg);
//     }
    
//     public void PublishMQTT(String msg, String topic){
//         this.GetComponent<mqttController>()._eventSender.topicPublish = topic;
//         this.GetComponent<mqttController>()._eventSender.messagePublish = msg;
//         this.GetComponent<mqttController>()._eventSender.Publish();
//     }

//     public void GetMessageMQTT(){
//         if (this.GetComponent<mqttReceiver>().eventMessages.Count > 0){
//             foreach (string msg in this.GetComponent<mqttReceiver>().eventMessages){
//                 parseMQTTmsg(msg);
//             }
//             this.GetComponent<mqttReceiver>().eventMessages.Clear();
//         }
//     }

    
// }
