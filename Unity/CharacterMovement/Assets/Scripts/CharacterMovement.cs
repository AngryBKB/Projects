using UnityEngine;

[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[DisallowMultipleComponent]
public class CharacterMovement : MonoBehaviour
{
    [SerializeField]
    private LayerMask platformLayer;

    [SerializeField]
    private LayerMask onewayPlatformLayer;

    [SerializeField]
    [Min(0)]
    private float castDistance = 0.5f;

    [SerializeField]
    private bool useGravity = true;
    
    [SerializeField]
    private Vector3 gravity = new Vector3(0, -30, 0);

    [SerializeField]
    [Min(0)]
    private float jumpVelocity = 10;

    [SerializeField]
    private float maxWalkSpeed = 5;

    [SerializeField]
    private float acceleration = 20;

    [SerializeField]
    private float deceleration = 20;

    private CapsuleCollider capsuleCollider;
    private Rigidbody rgdbody;
    private MovementMode movementMode;
    private GroudHitInfo lastGroundHitInfo;
    private GroudHitInfo groundHitInfo;
    private RaycastHit[] raycastHitCache;
    private Vector3 velocity;

    private Vector3 movementInput;
    
    private const float SkinWidth = 0.005f;
    private const float ContactOffset = SkinWidth;
    private const float BackstepDistance = 2 * ContactOffset;
    private const float MinCastDistance = 0.01f;
    
    private void Awake()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
        rgdbody = GetComponent<Rigidbody>();
        raycastHitCache = new RaycastHit[4];
        SetMovementMode(MovementMode.Falling);
    }

    private void FixedUpdate()
    {
        ResetInfo();
        RaycastAll();
        
        ApplyMovement();
        
        if (!lastGroundHitInfo.isOnGround && groundHitInfo.isOnGround)
        {
            SetMovementMode(MovementMode.Walking);
        }
    }

    private void ResetInfo()
    {
        lastGroundHitInfo = groundHitInfo;
        groundHitInfo.Clear();
    }

    private void RaycastAll()
    {
        if (lastGroundHitInfo.isOnGround)
        {
            CastGround();
        }
        else
        {
            FindGround();
        }
        
        CastBody();
    }

    private void CastGround()
    {
        var direction = -transform.up;
        
        var origin = GetBottom(-direction * BackstepDistance);
        var distance = Mathf.Max(MinCastDistance, castDistance) + ContactOffset + BackstepDistance;
        
        var num = Physics.SphereCastNonAlloc(origin, capsuleCollider.radius - ContactOffset, direction, raycastHitCache, distance, platformLayer.value);
        if (!FindCloestHitInfo(raycastHitCache, num, out var hit))
        {
            return;
        }
        
        if (IsOnewayPlatform(hit.transform.gameObject.layer) && !CheckOnOnewayPlatformLanding(hit, direction))
        {
            return;
        }
        
        hit.distance -= ContactOffset * 2 + BackstepDistance;
        groundHitInfo.SetFrom(hit);
        rgdbody.position += Vector3.up * distance;
    }

    private void FindGround()
    {
        if (velocity.y > 0)
        {
            return;
        }
        
        var direction = -transform.up;
        var radius = capsuleCollider.radius;
        var origin = GetBottom(-direction * BackstepDistance);
        var moveDistance = Mathf.Abs(velocity.y * Time.deltaTime);
        var distance = Mathf.Max(MinCastDistance, castDistance) + ContactOffset + moveDistance + BackstepDistance;
        
        var num = Physics.SphereCastNonAlloc(origin, radius, direction, raycastHitCache, distance, platformLayer.value);
        if (!FindCloestHitInfo(raycastHitCache, num, out var hit))
        {
            return;
        }

        hit.distance -= ContactOffset * 2 + BackstepDistance;
        if (hit.distance <= moveDistance)
        {
            groundHitInfo.SetFrom(hit);
            rgdbody.position += Vector3.up * distance;
        }
    }

    private void CastBody()
    {
        var direction = velocity.normalized;
        var radius = capsuleCollider.radius;
        var height = Mathf.Max(0, capsuleCollider.height * 0.5f - radius);
        var bottom = transform.TransformPoint(capsuleCollider.center - Vector3.up * height);
        var top = transform.TransformPoint(capsuleCollider.center + Vector3.up * height);

        var distance = Vector3.Magnitude(velocity * Time.deltaTime);
        distance = Mathf.Max(MinCastDistance, distance) + 0.01f;
        
        radius -= 0.01f;
        var num = Physics.CapsuleCastNonAlloc(bottom, top, radius, direction, raycastHitCache, distance, platformLayer.value);
        if (num == 0)
        {
            return;
        }

        for (var i = 0; i < num; i++)
        {
            var hit = raycastHitCache[i];
            if (IsOnewayPlatform(hit.collider.gameObject.layer))
            {
                Physics.IgnoreCollision(capsuleCollider, hit.collider);
                // if (hit.point == Vector3.zero && hit.distance == 0)
                // {
                //     continue;
                // }
                //
                // if (!CheckOnOnewayPlatformLanding(hit, direction))
                // {
                //     continue;
                // }
                //
                // hit.distance -= 0.01f;
                // if (groundHitInfo.distance == 0 || hit.distance < groundHitInfo.distance)
                // {
                //     groundHitInfo.SetFrom(hit);
                // }
            }
        }
    }

    private bool IsOnewayPlatform(int layer)
    {
        return onewayPlatformLayer.Contains(layer);
    }

    private void TryIgnoreOnewayPlatformCollision(Collider c)
    {
        if (IsOnewayPlatform(c.gameObject.layer))
        {
            Physics.IgnoreCollision(c, capsuleCollider);
        }
    }

    private static bool CheckOnOnewayPlatformLanding(RaycastHit hit, Vector3 direction)
    {
        var arc = OnewayPlatform.DefaultSurfaceArc;
        var onewayPlatform = hit.collider.GetComponent<OnewayPlatform>();
        if (onewayPlatform != null)
        {
            arc = onewayPlatform.GetSurfaceArc();
        }

        return OnewayPlatform.CheckLandingArc(direction, hit.normal, arc);
    }

    private void ApplyMovement()
    {
        var desiredVelocity = movementInput.normalized * maxWalkSpeed;
        if (groundHitInfo.isOnGround)
        {
            ApplyGroundMovement(desiredVelocity);
            SnapToGround();
        }
        else
        {
            ApplyAirMovement(desiredVelocity);
        }

        rgdbody.velocity = velocity;
    }

    private void ApplyGroundMovement(Vector3 desiredVelocity)
    {
        if (!lastGroundHitInfo.isOnGround)
        {
            velocity = Vector3.ProjectOnPlane(velocity, transform.up);
        }
        
        var acc = deceleration;
        if (desiredVelocity != Vector3.zero)
        {
            var direction = MathLibrary.GetTangent(desiredVelocity.normalized, groundHitInfo.normal, transform.up);
            desiredVelocity = direction * desiredVelocity.magnitude;
            acc = acceleration;
        }

        velocity = Vector3.MoveTowards(velocity, desiredVelocity, acc * Time.deltaTime);
    }

    private void ApplyAirMovement(Vector3 desiredVelocity)
    {
        var dt = Time.deltaTime;
        var velocityDelta = acceleration * dt;
        if (desiredVelocity == Vector3.zero)
        {
            velocityDelta = deceleration * dt;
        }

        desiredVelocity.y = velocity.y;
        velocity = Vector3.MoveTowards(velocity, desiredVelocity, velocityDelta);
        if (CheckEnableGravity())
        {
            velocity += gravity * dt;
        }
    }

    private bool CheckEnableGravity()
    {
        return useGravity && (movementMode == MovementMode.Walking || movementMode == MovementMode.Falling);
    }

    private void SnapToGround()
    {
        // if (groundHitInfo.distance < 0.001f)
        // {
        //     return;
        // }
        
        // var distance = Mathf.Max(0, groundHitInfo.distance - 0.01f);
        // var snapVelocity = -transform.up * (distance / Time.deltaTime);
        // velocity = (velocity + snapVelocity).normalized * velocity.magnitude;
    }

    private Vector3 GetBottom(Vector3 offset)
    {
         var height = Mathf.Max(0, capsuleCollider.height * 0.5f - capsuleCollider.radius);
         return transform.TransformPoint(capsuleCollider.center - Vector3.up * height) + offset;
    }

    private bool FindCloestHitInfo(RaycastHit[] hits, int num, out RaycastHit hit)
    {
        var find = false;
        hit = new RaycastHit();
        
        for (var i = 0; i < num; i++)
        {
            var h = hits[i];
            TryIgnoreOnewayPlatformCollision(h.collider);
            if (h.distance == 0 || h.collider == capsuleCollider)
            {
                continue;
            }
            
            if (!find || h.distance < hit.distance)
            {
                hit = h;
                find = true;
            }
        }

        return find;
    }

    public void DoJump()
    {
        SetMovementMode(MovementMode.Falling);
        velocity.y = jumpVelocity;
    }

    public MovementMode GetMovementMode()
    {
        return movementMode;
    }

    private void SetMovementMode(MovementMode newMovementMode)
    {
        if (newMovementMode == movementMode)
        {
            return;
        }

        movementMode = newMovementMode;
        if (movementMode == MovementMode.Falling)
        {
            groundHitInfo.Clear();
        }
        
        OnMovementModeChange();
    }

    private void OnMovementModeChange()
    {
        
    }

    public void AddMovement(Vector3 input)
    {
        movementInput = input;
    }
    
    public GroudHitInfo GetGroundHitInfo()
    {
        return groundHitInfo;
    }
}
