using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ModelDisplayBehavior : MonoBehaviour{
    public enum DisplayMode {SOLID, TRANSPARENT, NONE};
    public float alpha = 0.3f;
    public DisplayMode displayMode = DisplayMode.SOLID;
    private DisplayMode _displayMode = DisplayMode.SOLID;
    void Start(){
        
    }

    void Update(){
        if(displayMode != _displayMode){
            switch(displayMode){
                case DisplayMode.SOLID:
                    SetModelSolid();
                    break;
                case DisplayMode.TRANSPARENT:
                    SetModelTransparent();
                    break;
                case DisplayMode.NONE:
                    SetModelNone();
                    break;
            }
            _displayMode = displayMode;
        }
    }

    public void SetModelSolid(){
        foreach(Transform child in gameObject.GetComponentsInChildren(typeof(Transform), true).Cast<Transform>()){
            if(child.name == "Table"){
                if(child.GetComponent<Renderer>() != null){
                    child.GetComponent<Renderer>().enabled = true;
                    Material m = child.GetComponent<Renderer>().material;
                    m.SetOverrideTag("RenderType", "");
                    m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.One);
                    m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.Zero);
                    m.SetInt("_ZWrite", 1);
                    m.DisableKeyword("_ALPHATEST_ON");
                    m.DisableKeyword("_ALPHABLEND_ON");
                    m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                    m.renderQueue = -1;
                    m.color = new Color(m.color.r, m.color.g, m.color.b, 1);
                    child.GetComponent<Renderer>().material = new Material(m);
                }
                
            }

            if(!child.CompareTag("Object"))
                continue;

            if(child.GetComponent<Renderer>() != null){
                if(child.GetComponent<Renderer>() != null){
                    child.GetComponent<Renderer>().enabled = true;
                    Material m = child.GetComponent<Renderer>().material;
                    m.SetOverrideTag("RenderType", "");
                    m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.One);
                    m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.Zero);
                    m.SetInt("_ZWrite", 1);
                    m.DisableKeyword("_ALPHATEST_ON");
                    m.DisableKeyword("_ALPHABLEND_ON");
                    m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                    m.renderQueue = -1;
                    m.color = new Color(m.color.r, m.color.g, m.color.b, 1);
                    child.GetComponent<Renderer>().material = new Material(m);
                }
            }
        }
    }

    public void SetModelTransparent(){
        foreach(Transform child in this.gameObject.GetComponentsInChildren(typeof(Transform), true)){
            if(child.name == "Table"){
                if(child.GetComponent<Renderer>() != null){
                    child.GetComponent<Renderer>().enabled = true;

                    Material m = child.GetComponent<Renderer>().material;
                    m.SetOverrideTag("RenderType", "Transparent");
                    m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
                    m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    m.SetInt("_ZWrite", 0);
                    m.DisableKeyword("_ALPHATEST_ON");
                    m.EnableKeyword("_ALPHABLEND_ON");
                    m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                    m.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent;
                    m.color = new Color(m.color.r, m.color.g, m.color.b, alpha);
                    child.GetComponent<Renderer>().material = m;
                }
            }

            if(!child.CompareTag("Object"))
                continue;

            if(child.GetComponent<Renderer>() != null){
                child.GetComponent<Renderer>().enabled = true;

                Material m = child.GetComponent<Renderer>().material;
                m.SetOverrideTag("RenderType", "Transparent");
                m.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
                m.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.SetInt("_ZWrite", 0);
                m.DisableKeyword("_ALPHATEST_ON");
                m.EnableKeyword("_ALPHABLEND_ON");
                m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                m.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent;
                m.color = new Color(m.color.r, m.color.g, m.color.b, alpha);
                child.GetComponent<Renderer>().material = m;
            }
        }
    }

    public void SetModelNone(){
        foreach(Transform child in this.gameObject.GetComponentsInChildren(typeof(Transform), true)){
            if(child.name == "Table"){
                if(child.GetComponent<Renderer>() != null)
                    child.GetComponent<Renderer>().enabled = false;
            }
            if(!child.CompareTag("Object"))
                continue;

            if(child.GetComponent<Renderer>() != null){
                if(child.GetComponent<Renderer>() != null)
                    child.GetComponent<Renderer>().enabled = false;
            }
        }
    }    
}
