using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;   
    public Vector3 offset = new Vector3(0, 8, -8);
    public float lerp = 5f;

    void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, lerp * Time.deltaTime);
        transform.LookAt(target.position); // ¨nµÛª±®a
    }
}