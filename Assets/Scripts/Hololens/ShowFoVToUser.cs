using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowFoVToUser : MonoBehaviour{
    public GameObject FrameTop;
    public GameObject FrameBottom;
    public GameObject FrameLeft;
    public GameObject FrameRight;

    public float distance = 0.33f;
    public float width = 1.15f;
    public float height = 0.94f;
    public float centerX = 0.5f;
    public float centerY = 0.32f;
    public bool showFoVToUser = false;

    void Start(){
    }


    void Update(){
        if(showFoVToUser){
            ShowFOV();
        }else{
            UnshowFoV();
        }
    }

    private void ShowFOV(){
        Vector3 CameraPosition = this.transform.position;

        this.FrameTop.GetComponent<Renderer>().enabled = true;
        this.FrameBottom.GetComponent<Renderer>().enabled = true;
        this.FrameLeft.GetComponent<Renderer>().enabled = true;
        this.FrameRight.GetComponent<Renderer>().enabled = true;

        Vector3 UpRight = Camera.main.ViewportToWorldPoint(
            new Vector3(centerX - width/2.0f, centerY + height/2.0f, distance));

        Vector3 UpLeft = Camera.main.ViewportToWorldPoint(
            new Vector3(centerX + width/2.0f, centerY + height/2.0f, distance));

        Vector3 BottomRight = Camera.main.ViewportToWorldPoint(
            new Vector3(centerX - width/2.0f, centerY - height/2.0f, distance));

        Vector3 BottomLeft = Camera.main.ViewportToWorldPoint(
            new Vector3(centerX + width/2.0f, centerY - height/2.0f, distance));

        this.FrameTop.transform.position = (UpRight + UpLeft)/2;
        this.FrameTop.transform.localScale = new Vector3((UpRight - UpLeft).magnitude + 0.1f, 0.01f, 0.01f);

        this.FrameBottom.transform.position = (BottomRight + BottomLeft)/2;
        this.FrameBottom.transform.localScale = new Vector3((BottomRight - BottomLeft).magnitude + 0.1f, 0.01f, 0.01f);

        this.FrameLeft.transform.position = (UpLeft + BottomLeft)/2;
        this.FrameLeft.transform.localScale = new Vector3(0.01f, (UpLeft - BottomLeft).magnitude + 0.1f, 0.01f);

        this.FrameRight.transform.position = (UpRight + BottomRight)/2;
        this.FrameRight.transform.localScale = new Vector3(0.01f, (UpRight - BottomRight).magnitude + 0.1f, 0.01f);


    }

    private void UnshowFoV(){
        this.FrameTop.GetComponent<Renderer>().enabled = false;
        this.FrameBottom.GetComponent<Renderer>().enabled = false;
        this.FrameLeft.GetComponent<Renderer>().enabled = false;
        this.FrameRight.GetComponent<Renderer>().enabled = false;

    }
}
