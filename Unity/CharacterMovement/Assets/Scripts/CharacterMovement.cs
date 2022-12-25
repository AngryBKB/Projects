using UnityEngine;

[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[DisallowMultipleComponent]
public class CharacterMovement : PhysicsSimulator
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
    private float maxWalkSpeed = 5;

    [SerializeField] 
    private float rotateSpeed = 540;
    
    [SerializeField]
    [Min(0)]
    private float jumpVelocity = 10;

    [SerializeField]
    private float acceleration = 50;

    [SerializeField]
    private float deceleration = 40;

    [SerializeField]
    private float slopAngle = 60;

    private Transform cacheTransform;
    private CapsuleCollider capsuleCollider;
    private Rigidbody cacheRigidbody;
    private MovementMode movementMode;
    private GroundHitInfo lastGroundHitInfo;
    private GroundHitInfo groundHitInfo;
    private MovementHitInfo movementHitInfo;
    private RaycastHit[] raycastHitCache;
    private Vector3 velocity;

    private Vector3 movementInput;
    private float forceNoGroundTimer;

    private float capsuleRadius;
    private float capsuleHeight;
    private Vector3 capsuleCenter;
    private Vector3 capsuleBottom;
    private Vector3 capsuleTop;
    private Vector3 capsuleBottomHemi;
    private Vector3 capsuleTopHemi;
    
    private const float SkinWidth = 0.005f;
    private const float ContactOffset = SkinWidth;
    private const float BackstepDistance = 2 * ContactOffset;
    private const float ForceNoGroundTime = 0.1f;

    private Vector3 characterUp;

    [SerializeField]
    private bool openInput;

    [SerializeField] private Vector3 inputV;
    
    private void Awake()
    {
        cacheTransform = transform;
        capsuleCollider = GetComponent<CapsuleCollider>();
        cacheRigidbody = GetComponent<Rigidbody>();
        raycastHitCache = new RaycastHit[8];
        SetMovementMode(MovementMode.Falling);
        UpdateCapsuleInfo();
    }

    private void UpdateCapsuleInfo()
    {
        capsuleCenter = capsuleCollider.center;
        capsuleRadius = capsuleCollider.radius;
        capsuleHeight = capsuleCollider.height;
        
        var halfHeight = capsuleHeight * 0.5f;
        capsuleBottom = capsuleCenter + Vector3.down * halfHeight;
        capsuleTop = capsuleCenter + Vector3.up * halfHeight;
        
        capsuleBottomHemi = capsuleBottom + Vector3.up * capsuleRadius;
        capsuleTopHemi = capsuleTop + Vector3.down * capsuleRadius;
    }

    public override void Simulate(float deltaTime)
    {
        StorageInfo();
        ProbeGround();
        UpdateVelocity(deltaTime);
        ApplyMovement(deltaTime);
        UpdateRotation(deltaTime);
        UpdateTimers(deltaTime);
        SetVelocity();
        ClearInfo();
    }

    private void StorageInfo()
    {
        lastGroundHitInfo = groundHitInfo;
        characterUp = cacheRigidbody.rotation * Vector3.up;
    }

    private void ProbeGround()
    {
        if (!CheckGround())
        {
            return;
        }
        
        var direction = cacheRigidbody.rotation * Vector3.down;
        var distance = ContactOffset;
        if (lastGroundHitInfo.isOnStableGround || movementHitInfo.isOnStableGround)
        {
            distance = Mathf.Max(castDistance, capsuleRadius);
        }
        
        if (GroundSweep(cacheRigidbody.position, cacheRigidbody.rotation, direction, distance, out var hit))
        {
            groundHitInfo.SetFrom(hit);
            groundHitInfo.isOnStableGround = IsStableGround(hit.normal);
            if (!lastGroundHitInfo.isOnStableGround)
            {
                SetMovementMode(MovementMode.Walking);
            }

            var movePosition = cacheRigidbody.position + direction * (hit.distance - ContactOffset);
            cacheRigidbody.MovePosition(movePosition);
        }
        else
        {
            if (lastGroundHitInfo.isOnStableGround)
            {
                SetMovementMode(MovementMode.Falling);
            }
        }
    }

    private bool GroundSweep(Vector3 position, Quaternion rotation, Vector3 direction, float distance, out RaycastHit hit)
    {
        var point1 = position + rotation * capsuleBottomHemi - direction * BackstepDistance;
        var point2 = position + rotation * capsuleTopHemi - direction * BackstepDistance;
        var num = Physics.CapsuleCastNonAlloc(point1, point2, capsuleRadius, direction, raycastHitCache, distance + BackstepDistance, platformLayer.value, QueryTriggerInteraction.Ignore);
        if (!FindClosestHitInfo(raycastHitCache, num, out hit))
        {
            return false;
        }

        hit.distance -= BackstepDistance;
        return true;
    }

    private void UpdateVelocity(float deltaTime)
    {
        if (openInput)
        {
            movementInput = inputV;
        }

        if (groundHitInfo.isOnStableGround)
        {
            if (!lastGroundHitInfo.isOnStableGround)
            {
                velocity = Vector3.ProjectOnPlane(velocity, characterUp);
            }

            velocity = MathLibrary.GetTangent(velocity, groundHitInfo.normal, characterUp) * velocity.magnitude;

            var desiredSpeed = Mathf.Clamp01(movementInput.magnitude) * maxWalkSpeed;
            var desiredVelocity = MathLibrary.GetTangent(movementInput, groundHitInfo.normal, characterUp) * desiredSpeed;
            var lerpDelta = (desiredVelocity.sqrMagnitude > 0 ? acceleration : deceleration) * (deltaTime + movementHitInfo.hitTime);
            LerpVelocityToDesired(desiredVelocity, lerpDelta);
        }
        else
        {
            var desiredVelocity = Mathf.Clamp01(movementInput.magnitude) * maxWalkSpeed * movementInput.normalized;
            if (movementHitInfo.isOnGround && !movementHitInfo.isOnStableGround)
            {
                desiredVelocity = Vector3.ProjectOnPlane(desiredVelocity, movementHitInfo.normal);
                desiredVelocity = Vector3.ProjectOnPlane(desiredVelocity, characterUp);
            }

            var lerpDelta = (desiredVelocity.sqrMagnitude > 0 ? acceleration : deceleration) * (deltaTime + movementHitInfo.hitTime);
            LerpVelocityToDesiredSingle(ref velocity.x, desiredVelocity.x, lerpDelta);
            LerpVelocityToDesiredSingle(ref velocity.z, desiredVelocity.z, lerpDelta);
            
            if (CheckEnableGravity())
            {
                velocity += gravity * deltaTime;
            }
            else
            {
                LerpVelocityToDesiredSingle(ref velocity.y, desiredVelocity.y, lerpDelta);
            }
        }
    }

    private void LerpVelocityToDesired(Vector3 desiredVelocity, float delta)
    {
        LerpVelocityToDesiredSingle(ref velocity.x, desiredVelocity.x, delta);
        LerpVelocityToDesiredSingle(ref velocity.y, desiredVelocity.y, delta);
        LerpVelocityToDesiredSingle(ref velocity.z, desiredVelocity.z, delta);
    }

    private static void LerpVelocityToDesiredSingle(ref float current, float target, float delta)
    {
        current = Mathf.MoveTowards(current, target, delta);
    }

    private void ApplyMovement(float deltaTime)
    {
        CharacterMove(deltaTime);
    }

    private void CharacterMove(float deltaTime)
    {
        if (velocity.sqrMagnitude <= 0)
        {
            return;
        }

        var movementDirection = Vector3.Normalize(velocity);
        var movementPosition = velocity * deltaTime;
        var movementDistance = movementPosition.magnitude;
        const float collisionOffset = ContactOffset * 2;
        var bHit = CollisionsSweep(cacheRigidbody.position, cacheRigidbody.rotation, movementDirection, movementDistance + collisionOffset, out var hit);
        var validHit = bHit;
        if (bHit)
        {
            movementPosition = movementDirection * Mathf.Max(0, hit.distance - collisionOffset);
            if (IsOnewayPlatform(hit.collider))
            {
                var nextPosition = cacheRigidbody.position + movementPosition;
                var bottomCenter = nextPosition + cacheRigidbody.rotation * capsuleBottomHemi;
                if (!CheckOnOnewayPlatformLanding(hit, bottomCenter))
                {
                    validHit = false;
                }
            }

            if (validHit)
            {
                var movePosition = cacheRigidbody.position + movementPosition;
                cacheRigidbody.MovePosition(movePosition);
                var stableHit = IsStableGround(hit.normal);
                movementHitInfo.isOnStableGround = stableHit;
                if (movementHitInfo.collider == hit.collider)
                {
                    movementHitInfo.hitTime += deltaTime;
                }
                
                movementHitInfo.SetFrom(hit);
                var obstructionNormal = ProcessObstructionNormal(hit.normal, stableHit);
                ProjectionMoveVelocity(obstructionNormal, stableHit);
            }
        }

        if (!validHit)
        {
            movementHitInfo.Clear();
        }
    }

    private bool CollisionsSweep(Vector3 position, Quaternion rotation, Vector3 direction, float distance, out RaycastHit hit)
    {
        var point1 = position + rotation * capsuleBottomHemi - direction * BackstepDistance;
        var point2 = position + rotation * capsuleTopHemi - direction * BackstepDistance;
        var num = Physics.CapsuleCastNonAlloc(point1, point2, capsuleRadius, direction, raycastHitCache, distance + BackstepDistance, platformLayer.value, QueryTriggerInteraction.Ignore);
        if (!FindClosestHitInfo(raycastHitCache, num, out hit))
        {
            return false;
        }

        hit.distance -= BackstepDistance;
        return true;
    }

    private Vector3 ProcessObstructionNormal(Vector3 normal, bool stable)
    {
        if (groundHitInfo.isOnStableGround && CheckGround() && !stable)
        {
            var obstructionNormal = Vector3.Cross(Vector3.Cross(groundHitInfo.normal, normal), characterUp).normalized;
            if (Mathf.Approximately(obstructionNormal.sqrMagnitude, 0))
            {
                obstructionNormal = normal;
            }

            return obstructionNormal;
        }

        return normal;
    }

    private void ProjectionMoveVelocity(Vector3 normal, bool stable)
    {
        if (groundHitInfo.isOnStableGround && CheckGround())
        {
            if (stable)
            {
                velocity = MathLibrary.GetTangent(velocity, normal, characterUp) * velocity.magnitude;
            }
            else
            {
                var hitRight = Vector3.Cross(normal, groundHitInfo.normal);
                var hitUp = Vector3.Cross(hitRight, normal);
                velocity = MathLibrary.GetTangent(velocity, hitUp, characterUp) * velocity.magnitude;
                velocity = Vector3.ProjectOnPlane(velocity, normal);
            }
        }
        else
        {
            if (stable)
            {
                velocity = Vector3.ProjectOnPlane(velocity, characterUp);
                velocity = MathLibrary.GetTangent(velocity, normal, characterUp) * velocity.magnitude;
            }
            else
            {
                velocity = Vector3.ProjectOnPlane(velocity, normal);
            } 
        }
    }

    private void UpdateRotation(float deltaTime)
    {
        var direction = Vector3.ProjectOnPlane(velocity, characterUp);
        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = Vector3.ProjectOnPlane(movementInput, Vector3.up);
            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }
        }
        
        var targetQuaternion = Quaternion.LookRotation(direction, characterUp);
        var quaternion = Quaternion.Slerp(cacheRigidbody.rotation, targetQuaternion, deltaTime * rotateSpeed * Mathf.Deg2Rad);
        cacheRigidbody.MoveRotation(quaternion);
    }

    private void UpdateTimers(float deltaTime)
    {
        if (forceNoGroundTimer > 0)
        {
            forceNoGroundTimer -= deltaTime;
        }
    }

    private void SetVelocity()
    {
        cacheRigidbody.velocity = velocity;
    }

    private void ClearInfo()
    {
        movementInput = Vector3.zero;
    }

    private bool IsStableGround(Vector3 groundNormal)
    {
        return Vector3.Angle(groundNormal, characterUp) <= slopAngle;
    }

    private bool IsOnewayPlatform(Component c)
    {
        return onewayPlatformLayer.Contains(c.gameObject.layer);
    }

    private void TryIgnoreOnewayPlatformCollision(Collider c)
    {
        if (IsOnewayPlatform(c))
        {
            Physics.IgnoreCollision(c, capsuleCollider);
        }
    }

    private bool CheckOnOnewayPlatformLanding(RaycastHit hit, Vector3 position)
    {
        var arc = OnewayPlatform.DefaultSurfaceArc;
        var onewayPlatform = hit.collider.GetComponent<OnewayPlatform>();
        if (onewayPlatform != null)
        {
            arc = onewayPlatform.GetSurfaceArc();
        }

        var direction = position - hit.point;
        return OnewayPlatform.CheckLandingArc(direction, characterUp, arc);
    }

    private bool CheckEnableGravity()
    {
        return useGravity && (movementMode == MovementMode.Walking || movementMode == MovementMode.Falling);
    }

    private bool FindClosestHitInfo(RaycastHit[] hits, int num, out RaycastHit hit)
    {
        var find = false;
        hit = new RaycastHit();
        
        for (var i = 0; i < num; i++)
        {
            var h = hits[i];
            TryIgnoreOnewayPlatformCollision(h.collider);
            if (h.distance <= 0 || h.collider == capsuleCollider)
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
        ForceNoGround();
    }

    public void ForceNoGround(float noGroundTime = ForceNoGroundTime)
    {
        forceNoGroundTimer = noGroundTime;
    }

    public bool CheckGround()
    {
        return forceNoGroundTimer <= 0;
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
        movementInput += input;
    }
    
    public GroundHitInfo GetGroundHitInfo()
    {
        return groundHitInfo;
    }
}
