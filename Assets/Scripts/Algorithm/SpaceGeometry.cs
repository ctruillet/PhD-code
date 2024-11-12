using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SpaceGeometry{

    public static float CalculateDistanceBetweenRayAndObject(GameObject gameObject, Vector3 RayOrigin, Vector3 RayDirection){
        float distance = Vector3.Magnitude(
            Vector3.Cross(
                (gameObject.transform.position - RayOrigin), 
                RayDirection)
                ) / Vector3.Magnitude(RayDirection);

        return distance;
    }

    public static Vector3 IntersectionPlaneRay(Vector3 PlaneNormal, Vector3 PointOfPlane, Vector3 RayOrigin, Vector3 RayDirection){
        Vector3 intersection = Vector3.positiveInfinity;

        // PLANE
        Vector4 plane = new Vector4(PlaneNormal.x, PlaneNormal.y, PlaneNormal.z, 0.0f);
        plane.w = - (PointOfPlane.x * plane.x + PointOfPlane.y * plane.y + PointOfPlane.z * plane.z);

        plane = plane.normalized;

        // INTERSECTION
        float t = - (
            plane.x * RayOrigin.x + 
            plane.y * RayOrigin.y + 
            plane.z * RayOrigin.z + 
            plane.w
            ) / (
                plane.x * RayDirection.x + 
                plane.y * RayDirection.y + 
                plane.z * RayDirection.z); 

        intersection = RayOrigin + t * RayDirection;

        return intersection;

    }

    public static float AngleTwoVector(Vector3 u, Vector3 v){
        float angle = 0.0f;

        angle = Vector3.Angle(u, v);

        return angle;
    }

    public static Vector3 ProjectedPointOnRay(Vector3 direction, Vector3 PointOfRay, Vector3 PointToProject){
        Vector3 projectedPoint = Vector3.positiveInfinity;

        projectedPoint = PointOfRay + Vector3.Project(PointToProject - PointOfRay, direction.normalized);

        return projectedPoint;

    }

}
