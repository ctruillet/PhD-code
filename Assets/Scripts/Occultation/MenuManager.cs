using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.MixedReality.Toolkit.Utilities;
using QRTracking;
using UnityEngine;

public class MenuManager : MonoBehaviour{
    public ExpeManagerOccultation expeManagerOccultation;
    private GameObject WaitingButton;
    private GameObject MQTTButton;
    private GameObject SetupButton;
    private GameObject TrainingButton;

    private GameObject ArMirrorButton;
    private GameObject ClippingPlaneButton;
    private GameObject AscendingProbeButton;

    private GameObject QRButton;
    private GameObject MatchQRButton;

    void Start(){
        expeManagerOccultation = this.transform.parent.GetComponent<ExpeManagerOccultation>();
        WaitingButton = this.transform.Find("Waiting").gameObject;
        MQTTButton = this.transform.Find("MQTT").gameObject;
        SetupButton = this.transform.Find("Setup").gameObject;
        TrainingButton = this.transform.Find("Training").gameObject;

        ArMirrorButton = this.transform.Find("arMirror").gameObject;
        ClippingPlaneButton = this.transform.Find("ClippingPlane").gameObject;
        AscendingProbeButton = this.transform.Find("AscendingProbe").gameObject;

        QRButton = this.transform.Find("QRCode").gameObject;
        MatchQRButton = this.transform.Find("MatchQR").gameObject;


        WaitingButton.SetActive(true);
        MQTTButton.SetActive(true);
        SetupButton.SetActive(false);
        TrainingButton.SetActive(false);

        ArMirrorButton.SetActive(true);
        ClippingPlaneButton.SetActive(true);
        AscendingProbeButton.SetActive(true);

        QRButton.SetActive(true);
        MatchQRButton.SetActive(false);

        
    }

    void Update(){
        if(expeManagerOccultation.State == ExpeManagerOccultation.STATE.END){
            WaitingButton.SetActive(true);
            MQTTButton.SetActive(true);
            SetupButton.SetActive(true);
            TrainingButton.SetActive(true);
        }
    }

    public void OnClickWaiting(){
        expeManagerOccultation.State = ExpeManagerOccultation.STATE.WAITING;
        WaitingButton.SetActive(false);
        MQTTButton.SetActive(true);
        SetupButton.SetActive(true);
        TrainingButton.SetActive(true);
    }

    public void OnClickMQTT(){
        expeManagerOccultation.State = ExpeManagerOccultation.STATE.MQTT;
        WaitingButton.SetActive(false);
        MQTTButton.SetActive(true);
        SetupButton.SetActive(true);
        TrainingButton.SetActive(true);
    }

    public void OnClickSetup(){
        expeManagerOccultation.State = ExpeManagerOccultation.STATE.SETUP;
        WaitingButton.SetActive(false);
        MQTTButton.SetActive(true);
        SetupButton.SetActive(true);
        TrainingButton.SetActive(true);
    }

    public void OnClickTraining(){
        expeManagerOccultation.State = ExpeManagerOccultation.STATE.TRAINING;
        WaitingButton.SetActive(false);
        MQTTButton.SetActive(true);
        SetupButton.SetActive(true);
        TrainingButton.SetActive(true);

        QRButton.SetActive(false);
        MatchQRButton.SetActive(false);

    }

    public void OnClickArMirror(){
        expeManagerOccultation.Technique = ExpeManagerOccultation.TI.ARMirror;
    }

    public void OnClickClippingPlane(){
        expeManagerOccultation.Technique = ExpeManagerOccultation.TI.ClippingPlane;
    }

    public void OnClickAscendingProbe(){
        expeManagerOccultation.Technique = ExpeManagerOccultation.TI.AscendingProbe;
    }

    public void OnClickQRCode(){
        GameObject QRCode = this.transform.parent.Find("QRCode").gameObject;
        if(QRCode.activeSelf){
            QRCode.SetActive(false);
            MatchQRButton.SetActive(false);
        }else{
            QRCode.SetActive(true);
            MatchQRButton.SetActive(true);
        }
        
    }

    public void OnClickMatchQR(){
        GameObject QRCode = this.transform.parent.Find("QRCode").gameObject;
        InitializePositionOfPhysicalsObjects matchQR = QRCode.GetComponent<InitializePositionOfPhysicalsObjects>();

        matchQR.createMatchQRGameObject = true;
        matchQR.calculPlane = true;
        matchQR.hideQRCode = true;

    }
}
