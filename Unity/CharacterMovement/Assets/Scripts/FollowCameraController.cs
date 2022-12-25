using UnityEngine;

public class FollowCameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float distanceToTarget = 8;
    [SerializeField] private float followSpeed = 3;

    private void Awake()
    {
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