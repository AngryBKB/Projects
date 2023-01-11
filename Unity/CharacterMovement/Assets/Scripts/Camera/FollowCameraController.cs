using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FollowCameraController : MonoBehaviour
{
    [SerializeField]
    private Transform target;

    [SerializeField, Min(0)]
    private float distanceToTarget = 8;

    [SerializeField, Min(0)]
    private float focusRadius = 1;

    [SerializeField, Range(0, 1)]
    private float focusCentering = 0.75f;

    [SerializeField]
    private float rotationSpeed = 90;

    [SerializeField]
    private float minVerticalAngle = -30;

    [SerializeField]
    private float maxVerticalAngle = 70;

    [SerializeField]
    private bool inverseVertical;

    [SerializeField]
    private LayerMask collisionMask;

    private Transform cachedTransform;
    private Vector3 focusPoint;
    private float currentDistanceToTarget;
    private float followScale = 1;
    private RaycastHit[] raycastHits;
    private Vector3 previousLerpCharacterUp;

    private void Awake()
    {
        cachedTransform = transform;
        previousLerpCharacterUp = Vector3.up;
        raycastHits = new RaycastHit[4];
    }

    private void LateUpdate()
    {
        UpdateRotation();
        UpdateFocusPosition();
        UpdateDistanceToTarget();
        cachedTransform.position = focusPoint - cachedTransform.rotation * Vector3.forward * currentDistanceToTarget;
    }

    private void UpdateFocusPosition()
    {
        var targetPoint = target.position;
        var radius = focusRadius * followScale;
        if (radius > 0)
        {
            var distance = Vector3.Distance(focusPoint, targetPoint);
            if (distance > radius)
            {
                focusPoint = Vector3.Lerp(targetPoint, focusPoint, radius / distance);
            }
            else if (distance > 0.001f)
            {
                var lerp = Mathf.Pow(1 - focusCentering, Time.unscaledDeltaTime);
                focusPoint = Vector3.Lerp(targetPoint, focusPoint, lerp);
            }
        }
        else
        {
            focusPoint = targetPoint;
        }
    }

    private void UpdateRotation()
    {
        var yawInput = Input.GetAxis("Mouse X");
        var pitchInput = -Input.GetAxis("Mouse Y");
        if (inverseVertical)
        {
            pitchInput *= -1;
        }
        
        var targetUp = target.up;
        var upDelta = Quaternion.FromToRotation(previousLerpCharacterUp, targetUp);
        previousLerpCharacterUp = targetUp;
        cachedTransform.rotation = upDelta * cachedTransform.rotation;
        
        const float minInput = 0.001f;
        if (Mathf.Abs(yawInput) > minInput)
        {
            cachedTransform.Rotate(targetUp, yawInput * rotationSpeed * Time.unscaledDeltaTime, Space.World);
        }
        
        if (Mathf.Abs(pitchInput) > minInput)
        {
            var angle = 90 - Vector3.Angle(cachedTransform.forward, targetUp);
            var minPitch = angle + minVerticalAngle;
            var maxPitch = angle + maxVerticalAngle;
            var pitchAngle = Mathf.Clamp(pitchInput * rotationSpeed * Time.unscaledDeltaTime, minPitch, maxPitch);
            cachedTransform.Rotate(Vector3.right, pitchAngle, Space.Self);
        }
    }

    private void UpdateDistanceToTarget()
    {
        var distance = distanceToTarget * followScale;
        var num = Physics.RaycastNonAlloc(focusPoint, cachedTransform.rotation * Vector3.back, raycastHits, distance, collisionMask.value);
        for (var i = 0; i < num; i++)
        {
            var hitDistance = raycastHits[i].distance - 0.15f;
            if (hitDistance < distance)
            {
                distance = hitDistance;
            }
        }

        currentDistanceToTarget = distance;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public Vector3 GetForwardDirection(Vector3 up)
    {
        return Vector3.ProjectOnPlane(cachedTransform.forward, up).normalized;
    }
    
    public Vector3 GetRightDirection(Vector3 up)
    {
        return Vector3.ProjectOnPlane(cachedTransform.right, up).normalized;
    }

    public void SetFollowScale(float scale)
    {
        followScale = scale;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(focusPoint, 0.25f);
    }
#endif
}