using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class SetupModelForARPortal : MonoBehaviour{
    void Start(){
        SetupModel();
    }

    void Update(){
        // Vide pour l'instant
    }

    private void SetupModel(){
        foreach (Transform child in transform.GetComponentsInChildren<Transform>(true)){
            if (child.gameObject.name == "Table"){
                continue; // On ignore l'objet "Table"
            }

            // On change la couche de l'objet original
            child.gameObject.layer = LayerMask.NameToLayer("Objects");

            // Création d'un nouvel objet pour le miroir AR
            GameObject arPortalObject = new GameObject(child.gameObject.name + "_Mirror");
            arPortalObject.layer = LayerMask.NameToLayer("CameraMirror");
            arPortalObject.transform.SetParent(child.transform, false); // false pour conserver la position locale
            arPortalObject.transform.localPosition = Vector3.zero;

            // Ajout des composants nécessaires
            MeshCollider meshCollider = child.GetComponent<MeshCollider>();
            if (meshCollider != null){
                MeshCollider mirrorCollider = arPortalObject.AddComponent<MeshCollider>();
                mirrorCollider.sharedMesh = meshCollider.sharedMesh;
            }

            MeshRenderer meshRenderer = child.GetComponent<MeshRenderer>();
            if (meshRenderer != null){
                MeshRenderer mirrorRenderer = arPortalObject.AddComponent<MeshRenderer>();
                mirrorRenderer.sharedMaterial = meshRenderer.sharedMaterial;
            }

            MeshFilter meshFilter = child.GetComponent<MeshFilter>();
            if (meshFilter != null){
                MeshFilter mirrorMeshFilter = arPortalObject.AddComponent<MeshFilter>();
                mirrorMeshFilter.sharedMesh = meshFilter.sharedMesh;
            }
        }
    }
}
