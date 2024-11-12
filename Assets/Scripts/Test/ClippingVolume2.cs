using UnityEngine;

public class ClippingVolume2 : MonoBehaviour
{
    public Vector3 clippingBoxSize = new Vector3(1, 1, 1);

    void Update()
    {
        Vector3 clippingBoxCenter = transform.position;
        Quaternion clippingBoxRotation = transform.rotation;

        // Calculate the transformation matrix from position and rotation
        Matrix4x4 clippingBoxMatrix = Matrix4x4.TRS(clippingBoxCenter, clippingBoxRotation, Vector3.one);

        // Find all objects with the tag "Object"
        GameObject[] objects = GameObject.FindGameObjectsWithTag("Object");

        foreach (GameObject obj in objects)
        {
            MeshRenderer renderer = obj.GetComponent<MeshRenderer>();

            if (renderer != null)
            {
                renderer.material.SetVector("_ClippingBoxCenter", clippingBoxCenter);
                renderer.material.SetVector("_ClippingBoxSize", clippingBoxSize);
                renderer.material.SetVector("_ClippingBoxMatrixRow0", clippingBoxMatrix.GetRow(0));
                renderer.material.SetVector("_ClippingBoxMatrixRow1", clippingBoxMatrix.GetRow(1));
                renderer.material.SetVector("_ClippingBoxMatrixRow2", clippingBoxMatrix.GetRow(2));
                renderer.material.SetVector("_ClippingBoxMatrixRow3", clippingBoxMatrix.GetRow(3));

                Debug.Log($"Updated clipping properties for {obj.name}: Center={clippingBoxCenter}, Size={clippingBoxSize}, Rotation={clippingBoxRotation}");
            }
        }
    }
}
