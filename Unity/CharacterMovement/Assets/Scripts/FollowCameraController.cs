using UnityEngine;

public class FollowCameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField, Min(0)] private float distanceToTarget = 8;
    [SerializeField, Min(0)] private float followSpeed = 3;

    private Camera currentCamera;

    private void Awake()
    {
        currentCamera = GetComponent<Camera>();
        transform.position = GetRelativePosition();
    }

    private void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, GetRelativePosition(), followSpeed * Time.deltaTime);
    }

    private Vector3 GetRelativePosition()
    {
        return target.position - transform.forward * distanceToTarget;
    }
}