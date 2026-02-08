using UnityEngine;

public class SmoothCameraFollow2D : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 0.125f;
    public Vector3 offset;
    public bool followX = true;
    public bool followY = true;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        float newX = followX ? smoothedPosition.x : transform.position.x;
        float newY = followY ? smoothedPosition.y : transform.position.y;

        transform.position = new Vector3(newX, newY, transform.position.z);
    }
}