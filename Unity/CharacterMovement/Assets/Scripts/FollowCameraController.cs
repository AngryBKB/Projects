using UnityEngine;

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
    private float rotationSpeed = 90f;

    [SerializeField]
    private float minVerticalAngle = -30f;

    [SerializeField]
    private float maxVerticalAngle = 70f;

    [SerializeField]
    private bool inverseVertical;

    [SerializeField]
    private float autoAlignDelay = 5f;

    [SerializeField]
    private Vector2 orbitAngle = new Vector2(25, 0);

    private Transform cacheTransform;
    private Vector3 focusPoint;
    private Vector2 currentOrbitAngle;
    private Quaternion currentOrbitRotation;
    private float lastInputRotationTime;
    private float followScale = 1;

    private void Awake()
    {
        cacheTransform = transform;
        currentOrbitAngle = cacheTransform.eulerAngles;
    }

    private void LateUpdate()
    {
        UpdateTargetRotation();
        UpdateFocusPosition();
        var position = focusPoint - currentOrbitRotation * Vector3.forward * (distanceToTarget * followScale);
        cacheTransform.SetPositionAndRotation(position, currentOrbitRotation);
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

    private void UpdateTargetRotation()
    {
        var input = new Vector2(-Input.GetAxis("Mouse Y"), Input.GetAxis("Mouse X"));
        if (inverseVertical)
        {
            input.x = -input.x;
        }
        
        const float minInput = 0.001f;
        if (Mathf.Abs(input.x) > minInput || Mathf.Abs(input.y) > minInput)
        {
            currentOrbitAngle += input * (rotationSpeed * Time.unscaledDeltaTime);
            lastInputRotationTime = Time.unscaledTime;
            ConstrainOrbitAngle();
            currentOrbitRotation = Quaternion.Euler(currentOrbitAngle);
        }
        else if (lastInputRotationTime <= 0 || Time.unscaledTime - lastInputRotationTime > autoAlignDelay)
        {
            //var qua1 = Quaternion.Euler(currentOrbitAngle);
            //var qua2 = Quaternion.Euler(orbitAngle);
            //var qua = Quaternion.Slerp(qua1, qua2, Time.unscaledDeltaTime);
            currentOrbitAngle = Vector2.Lerp(currentOrbitAngle, orbitAngle, Time.unscaledDeltaTime);
            ConstrainOrbitAngle();
            currentOrbitRotation = Quaternion.Euler(currentOrbitAngle);
        }
    }

    private void ConstrainOrbitAngle()
    {
        currentOrbitAngle.x = Mathf.Clamp(currentOrbitAngle.x, minVerticalAngle, maxVerticalAngle);
        if (currentOrbitAngle.y < 0)
        {
            currentOrbitAngle.y += 360;
        }
        else if (currentOrbitAngle.y > 360)
        {
            currentOrbitAngle.y -= 360;
        }
    }

    public Quaternion GetOrbitLateralRotation()
    {
        return Quaternion.Euler(new Vector3(0, currentOrbitAngle.y, 0));
    }

    public void SetFollowScale(float scale)
    {
        followScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(focusPoint, 0.25f);
    }
}