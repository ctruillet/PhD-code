using System.Collections.Generic;
using UnityEngine;

public class InCameraDetector : MonoBehaviour{
    public new Camera camera;
    public List<GameObject> Targets = new List<GameObject>();

    public LayerMask layerMask;

    void Start(){
        layerMask = ~(1 << LayerMask.NameToLayer("Mirror"));  
    }


    void Update(){
        if(camera == null){
            camera = Camera.main;
        }
        layerMask = camera.cullingMask;
    }


    public void SetTarget(GameObject target){
        // Debug.Log($"Set target {target.name}");
        this.Targets.Clear();
        this.Targets.Add(target);
    }

    public void SetTarget(List<GameObject> targets){
        // Debug.Log($"Set target {target.name}");
        this.Targets.Clear();

        foreach(GameObject t in targets){
            this.Targets.Add(t);
        }
    }

    // public void OnDrawGizmosSelected(){
    //     if (target != null){
    //         Renderer renderer = target.GetComponent<Renderer>();

    //         if (renderer == null || !renderer.isVisible){
    //             return;
    //         }

    //         // Obtenir le bounding box de l'objet
    //         Bounds bounds = renderer.bounds;
    //         List<Vector3> points = GetPoints(bounds);

    //         foreach (Vector3 point in points){
    //             Vector3 viewportPos = camera.WorldToViewportPoint(point);

    //             if (viewportPos.x >= 0 && viewportPos.x <= 1 &&
    //                 viewportPos.y >= 0 && viewportPos.y <= 1 &&
    //                 viewportPos.z >= 0){
    //                 Vector3 direction = point - camera.transform.position;
    //                 Ray ray = new Ray(camera.transform.position, direction);
    //                 RaycastHit hit;

    //                 if (Physics.Raycast(ray, out hit, 3.0f, layerMask:layerMask)){
    //                     if (hit.transform.gameObject == target){
    //                         Gizmos.color = Color.green;
    //                     }else{
    //                         Gizmos.color = Color.red;
    //                     }
    //                 }else{
    //                     Gizmos.color = Color.magenta;
    //                 }
    //             }else{
    //                 Gizmos.color = Color.gray;
    //             }

    //             Gizmos.DrawLine(point, camera.transform.position);
    //         }
    //     }
    // }


    public bool CheckTargetVisibility(Camera camera, GameObject target){
        // Debug.Log($"Check visibility {target.name} by {camera.name}");
        Renderer renderer = target.GetComponent<Renderer>();

        if (renderer == null || !renderer.isVisible){
            return false;
        }

        // Obtenir le bounding box de l'objet
        Bounds bounds = renderer.bounds;
        List<Vector3> points = GetPoints(bounds);

        foreach (Vector3 point in points){
            Vector3 viewportPos = camera.WorldToViewportPoint(point);

            if (viewportPos.x >= 0 && viewportPos.x <= 1 &&
                viewportPos.y >= 0 && viewportPos.y <= 1 &&
                viewportPos.z >= 0){
                Vector3 direction = point - camera.transform.position;
                Ray ray = new Ray(camera.transform.position, direction);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit, 3.0f, layerMask:layerMask)){
                    if (hit.transform.gameObject == target){
                        return true; // Au moins un point de l'objet est visible et non occulté
                    }
                }

            }
        }

        return false;
    }

    private List<Vector3> GetPoints(Bounds bounds){
        Vector3 min = bounds.min;
        Vector3 max = bounds.max;

        // Sommets du bounding box
        Vector3[] corners = new Vector3[8];
        corners[0] = min;
        corners[1] = max;
        corners[2] = new Vector3(min.x, min.y, max.z);
        corners[3] = new Vector3(min.x, max.y, min.z);
        corners[4] = new Vector3(max.x, min.y, min.z);
        corners[5] = new Vector3(max.x, max.y, min.z);
        corners[6] = new Vector3(max.x, min.y, max.z);
        corners[7] = new Vector3(min.x, max.y, max.z);

        // Centres des bords
        Vector3[] edges = new Vector3[12];
        edges[0] = (corners[0] + corners[2]) / 2;
        edges[1] = (corners[0] + corners[3]) / 2;
        edges[2] = (corners[0] + corners[4]) / 2;
        edges[3] = (corners[1] + corners[5]) / 2;
        edges[4] = (corners[1] + corners[6]) / 2;
        edges[5] = (corners[1] + corners[7]) / 2;
        edges[6] = (corners[2] + corners[6]) / 2;
        edges[7] = (corners[2] + corners[7]) / 2;
        edges[8] = (corners[3] + corners[5]) / 2;
        edges[9] = (corners[3] + corners[7]) / 2;
        edges[10] = (corners[4] + corners[5]) / 2;
        edges[11] = (corners[4] + corners[6]) / 2;

        // Centres des faces
        Vector3[] faces = new Vector3[6];
        faces[0] = (corners[0] + corners[2] + corners[3] + corners[7]) / 4; // Face X min
        faces[1] = (corners[0] + corners[2] + corners[4] + corners[6]) / 4; // Face Y min
        faces[2] = (corners[0] + corners[3] + corners[4] + corners[5]) / 4; // Face Z min
        faces[3] = (corners[1] + corners[4] + corners[5] + corners[6]) / 4; // Face X max
        faces[4] = (corners[1] + corners[3] + corners[5] + corners[7]) / 4; // Face Y max
        faces[5] = (corners[1] + corners[2] + corners[6] + corners[7]) / 4; // Face Z max

        // Combiner tous les points
        List<Vector3> allPoints = new List<Vector3>();
        allPoints.AddRange(corners);
        allPoints.AddRange(edges);
        allPoints.AddRange(faces);

        return allPoints;
    }
}
