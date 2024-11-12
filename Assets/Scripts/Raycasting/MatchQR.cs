using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QRTracking;

public class MatchQR : MonoBehaviour{
    // Start is called before the first frame update
    public QRCodesVisualizer qRCodesVisualizer;
    public GameObject qrCode = null; 
    public string qRCodeData;

    private bool isQRCodeFound = false;

    public float offSetTranslationX = 0.0f;
    public float offSetTranslationY = 0.0f;
    public float offSetTranslationZ = 0.0f;
    public float offsetRotationX = 0.0f;
    public float offsetRotationY = 0.0f;
    public float offsetRotationZ = 0.0f;
    
    // public float offsetQuaternionX = 0.0f;
    // public float offsetQuaternionY = 0.0f;
    // public float offsetQuaternionZ = 0.0f;
    // public float offsetQuaternionW = 0.0f;
    void Start(){
        
    }

    void Update(){
        findQRCode();
        moveObjectToQRCode();
    }

    private void findQRCode(){
        if(this.qRCodesVisualizer == null || this.qRCodesVisualizer.qrCodesObjectsList == null || this.qRCodesVisualizer.qrCodesObjectsList.Count == 0)
            return;

        foreach (var obj in this.qRCodesVisualizer.qrCodesObjectsList){
            if(this.qRCodeData == obj.Value.transform.Find("QRInfo").gameObject.transform.Find("QRText").gameObject.GetComponent<TextMesh>().text) {
                this.qrCode = obj.Value;
                return;
            }
        }
    }

    private void moveObjectToQRCode(){
        if (!(this.qrCode == null)){
            // Debug.Log("MatchQR: Rotate QRCode " + this.qRCodeData);
            this.transform.parent = this.qrCode.transform;
            this.gameObject.transform.SetLocalPositionAndRotation(
                new Vector3(offSetTranslationX, offSetTranslationY, offSetTranslationZ), 
                Quaternion.Euler(offsetRotationX, offsetRotationY, offsetRotationZ)
                // new Quaternion(offsetQuaternionX, offsetQuaternionY, offsetQuaternionZ, offsetQuaternionW)
                );
        }
    }
}
