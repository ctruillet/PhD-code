using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class Manager : mqttController{
    // Sphere to point
    public GameObject sphere;
    public GameObject sphere1;
    public GameObject sphere2;
    public GameObject sphere3;
    public GameObject sphere4;
    public GameObject sphere5;
    public GameObject buttonStart;

    public GameObject virtualHand;
    public Vector3 offsetTranslation = new Vector3(0.0f, 0.0f, 0.0f);
    public Quaternion offsetRotation = new Quaternion(0.0f, 0.0f, 0.0f, 0.0f);

    // Origin B of Optitrack
    public Vector3 originOptitrackPosition = new Vector3(0.0f, 0.0f, 0.0f);
    public Quaternion originOptitrackOrientation = new Quaternion(0.0f, 0.0f, 0.0f, 0.0f);

    // Origin B of Hololens
    public Vector3 originHololenskPosition = new Vector3(0.0f, 0.0f, 0.0f);
    public Quaternion originHololensOrientation = new Quaternion(0.0f, 0.0f, 0.0f, 0.0f);

    public TextMeshPro textMesh;

    private bool isStarted = false;

    private DateTime timeStart;
    private double duree = 0;

    private float size;
    private float distance;
    private System.Random r = new System.Random();


    // Start is called before the first frame update
    void Start(){
        this.textMesh.SetText("Click to start");
        this.init();
    }

    // Update is called once per frame
    void Update(){
        if(this.isStarted){
            this.duree = (DateTime.Now - this.timeStart).Seconds + (DateTime.Now - this.timeStart).Milliseconds/1000.0;
            this.textMesh.SetText(this.size + " - " + this.distance + " - " + this.duree + "s");
        }

        this.GetMessageMQTT();
    }

    public void startExpe(){
        Debug.Log("START EXPE");

        this.selectRandomSphere();
        this.startTimer();
        this.isStarted = true;
    }

    private void init(){
        this.sphere1.SetActive(false);
        this.sphere2.SetActive(false);
        this.sphere3.SetActive(false);
        this.sphere4.SetActive(false);
        this.sphere5.SetActive(false);
    }

    private void startTimer(){
        this.timeStart = DateTime.Now;
    }

    public void stopTimer(){
        this.duree = (DateTime.Now - this.timeStart).Seconds + (DateTime.Now - this.timeStart).Milliseconds/1000.0;
        this.sphere.SetActive(false);

        this.PublishMQTT(this.size + ";" + this.distance + ";" + this.duree);
        this.isStarted = false;
        this.buttonStart.GetComponent<StartButton>().displayButton();
    }

    private void selectRandomSphere(){
        int rand = r.Next(1,6);
        Debug.Log("Random " + rand);

        switch(rand){
            case 1:
                this.sphere = this.sphere1;
                this.size = 0.01f;
                break;

            case 2:
                this.sphere = this.sphere2;
                this.size = 0.02f;
                break;

            case 3:
                this.sphere = this.sphere3;
                this.size = 0.03f;
                break;

            case 4:
                this.sphere = this.sphere4;
                this.size = 0.04f;
                break;

            case 5:
                this.sphere = this.sphere5;
                this.size = 0.05f;
                break;
        }

        Debug.Log("Select " + this.sphere.name);

        this.sphere.GetComponent<EltToPoint>().init();
        this.distance = (Camera.main.transform.position - this.sphere.transform.position).magnitude;

        Debug.Log("DISTANCE " + this.distance);

    }

    private void parseMQTTmsg(String msg){
        Debug.Log(DateTimeOffset.Now.ToUnixTimeMilliseconds() + "  " + long.Parse(msg) + "  " + (DateTimeOffset.Now.ToUnixTimeMilliseconds() - long.Parse(msg)));
        String[] parsedMsg = msg.Replace('.',',').Split(';');

        if(parsedMsg.Length == 11){
            if(string.Equals(parsedMsg[0], "Hand")){
                ChangePositionOfVirtualHand(
                    this.offsetTranslation + new Vector3(
                        float.Parse(parsedMsg[1]) - this.originOptitrackPosition.x + this.originHololenskPosition.x + this.offsetTranslation.x,
                        float.Parse(parsedMsg[2]) - this.originOptitrackPosition.y + this.originHololenskPosition.y + this.offsetTranslation.y,
                        float.Parse(parsedMsg[3]) - this.originOptitrackPosition.z + this.originHololenskPosition.z + this.offsetTranslation.z), 
                    new Quaternion(
                        float.Parse(parsedMsg[4]) - this.originOptitrackOrientation.x + this.originHololensOrientation.x + this.offsetRotation.x,
                        float.Parse(parsedMsg[5]) - this.originOptitrackOrientation.y + this.originHololensOrientation.z + this.offsetRotation.y,
                        float.Parse(parsedMsg[6]) - this.originOptitrackOrientation.z + this.originHololensOrientation.z + this.offsetRotation.z,
                        float.Parse(parsedMsg[7]) - this.originOptitrackOrientation.w + this.originHololensOrientation.w + this.offsetRotation.w));

            }else if(string.Equals(parsedMsg[0], "Planche")){
                ChangeOriginOptitrack(new Vector3(
                        float.Parse(parsedMsg[1]),
                        float.Parse(parsedMsg[2]),
                        float.Parse(parsedMsg[3])), 
                    new Quaternion(
                        float.Parse(parsedMsg[4]),
                        float.Parse(parsedMsg[5]),
                        float.Parse(parsedMsg[6]),
                        float.Parse(parsedMsg[7])));
            }
        }
        // Debug.Log(parsedMsg.Length + " - " + parsedMsg.ToString());
    }

    private void ChangePositionOfVirtualHand(Vector3 position, Quaternion orientation){
        this.virtualHand.transform.position = position;
        this.virtualHand.transform.rotation = orientation;
    }

    private void ChangeOriginHololens(Vector3 position, Quaternion orientation){
        this.virtualHand.transform.position = position;
        this.virtualHand.transform.rotation = orientation;
    }

    private void ChangeOriginOptitrack(Vector3 position, Quaternion orientation){
        this.originOptitrackPosition = position;
        this.originOptitrackOrientation = orientation;
    }

    public void PublishMQTT(String msg){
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
