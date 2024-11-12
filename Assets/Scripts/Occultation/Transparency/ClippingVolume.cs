using UnityEngine;

[ExecuteAlways]
public class ClippingVolume : MonoBehaviour {
    //material we pass the values to
    public Material mat;


    //execute every frame
    void Update () {
        Renderer renderer = this.GetComponent<Renderer>();

        if (renderer == null){
            return;
        }

        // Obtenir le bounding box de l'objet
        Bounds bounds = renderer.bounds;

        Vector3 minBounds = bounds.min;
        Vector3 maxBounds = bounds.max;

        mat.SetVector("_MinBounds", minBounds);
        mat.SetVector("_MaxBounds", maxBounds);
    }

}