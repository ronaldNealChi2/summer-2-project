using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Assign your player here
    public Vector3 offset = new Vector3(0, 5, -10); // Above and behind
    public float followSpeed = 5f;

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.forward * 5f); // Look slightly ahead of the player
    }
}