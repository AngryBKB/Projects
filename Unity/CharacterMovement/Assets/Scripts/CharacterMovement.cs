using System.Collections.Generic;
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

    [SerializeField, Min(0)]
    private float castDistance = 0.5f;

    [SerializeField]
    private bool useGravity = true;
    
    [SerializeField]
    private float gravity = -30;
    
    [SerializeField, Min(0)]
    private float maxWalkSpeed = 5;

    [SerializeField, Min(0)] 
    private float rotateSpeed = 540;
    
    [SerializeField, Min(0)]
    private float jumpVelocity = 10;

    [SerializeField, Min(0)]
    private float acceleration = 50;

    [SerializeField, Min(0)]
    private float deceleration = 40;

    [SerializeField, Min(0)]
    private float slopAngle = 60;

    [SerializeField]
    private MovementMode defaultMovementMode = MovementMode.Falling;
    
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
    private const int MaxCollisionsIteration = 3;

    private Vector3 characterUp;
    private List<Collider> ignoreCollisionsCache;

    private void Awake()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
        cacheRigidbody = GetComponent<Rigidbody>();
        raycastHitCache = new RaycastHit[8];
        ignoreCollisionsCache = new List<Collider>(8);
        SetMovementMode(defaultMovementMode);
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
#if UNITY_EDITOR
        var lossyScale = transform.lossyScale;
        if (!Mathf.Approximately(lossyScale.x, 1) || !Mathf.Approximately(lossyScale.y, 1) || !Mathf.Approximately(lossyScale.z, 1))
        {
            Debug.LogError("Character's lossy scale is not (1,1,1). This is not allowed. Make sure the character's transform and all of its parents have a (1,1,1) scale.", gameObject);
        }
#endif
        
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

        var position = cacheRigidbody.position;
        var rotation = cacheRigidbody.rotation;
        var direction = -characterUp;
        var distance = ContactOffset;
        if (lastGroundHitInfo.isStableGround || movementHitInfo.isStableGround)
        {
            distance = Mathf.Max(castDistance, capsuleRadius);
        }
        
        if (GroundSweep(position, rotation, direction, distance, out var hit))
        {
            var validHit = true;
            if (IsOnewayPlatform(hit.collider))
            {
                var bottomCenter = position + rotation * capsuleBottomHemi;
                validHit = CheckOnOnewayPlatformLanding(hit, bottomCenter);
            }

            if (validHit)
            {
                groundHitInfo.SetFrom(hit);
                groundHitInfo.isStableGround = IsStableGround(hit.normal);
                if (!lastGroundHitInfo.isStableGround)
                {
                    SetMovementMode(MovementMode.Walking);
                }

                //ground snapping
                var movePosition = cacheRigidbody.position + direction * (hit.distance - ContactOffset);
                cacheRigidbody.MovePosition(movePosition);
            }
        }

        if (!groundHitInfo.isStableGround)
        {
            if (lastGroundHitInfo.isStableGround)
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
        if (groundHitInfo.isStableGround)
        {
            if (!lastGroundHitInfo.isStableGround)
            {
                velocity = Vector3.ProjectOnPlane(velocity, characterUp);
            }

            velocity = MathLibrary.GetTangent(velocity, groundHitInfo.normal, characterUp) * velocity.magnitude;

            movementInput.y = 0;
            var desiredSpeed = Mathf.Clamp01(movementInput.magnitude) * maxWalkSpeed;
            var desiredVelocity = MathLibrary.GetTangent(movementInput, groundHitInfo.normal, characterUp) * desiredSpeed;
            var lerpDelta = (desiredVelocity.sqrMagnitude > 0 ? acceleration : deceleration) * deltaTime;
            LerpVelocityToDesired(in desiredVelocity, lerpDelta);
        }
        else
        {
            var enableGravity = CheckEnableGravity();
            var desiredVelocity = Vector3.ClampMagnitude(movementInput, 1) * maxWalkSpeed;
            if (enableGravity && movementHitInfo.isOnGround && !movementHitInfo.isStableGround)
            {
                ProcessMovementUnstableGroundVelocity(ref desiredVelocity);
            }

            var lerpDelta = (desiredVelocity.sqrMagnitude > 0 ? acceleration : deceleration) * deltaTime; 
            LerpVelocityToDesiredSingle(ref velocity.x, desiredVelocity.x, lerpDelta);
            LerpVelocityToDesiredSingle(ref velocity.z, desiredVelocity.z, lerpDelta);
            
            if (enableGravity)
            {
                velocity.y += gravity * deltaTime;
            }
            else
            {
                LerpVelocityToDesiredSingle(ref velocity.y, desiredVelocity.y, lerpDelta);
            }
        }
    }

    private void ProcessMovementUnstableGroundVelocity(ref Vector3 desiredVelocity)
    {
        var hitRight = Vector3.Cross(characterUp, movementHitInfo.normal);
        var obstructionNormal = Vector3.Cross(hitRight, characterUp);
        var targetVelocity = Vector3.Project(desiredVelocity, obstructionNormal) * 1.01f + Vector3.Project(velocity, characterUp);
        if (Vector3.Dot(targetVelocity, movementHitInfo.normal) < 0)
        {
            targetVelocity = Vector3.ProjectOnPlane(targetVelocity, movementHitInfo.normal);
            targetVelocity = Vector3.ProjectOnPlane(targetVelocity, characterUp);
            desiredVelocity = targetVelocity + Vector3.Project(desiredVelocity, hitRight);
        }
    }

    private void LerpVelocityToDesired(in Vector3 desiredVelocity, float delta)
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
        movementHitInfo.Clear();
        CharacterMove(deltaTime);
    }

    private void CharacterMove(float deltaTime)
    {
        if (velocity.sqrMagnitude <= 0)
        {
            return;
        }

        var originPosition = cacheRigidbody.position;
        var targetPosition = originPosition;
        var rotation = cacheRigidbody.rotation;
        var movementPosition = velocity * deltaTime;
        var movementDistance = movementPosition.magnitude;
        const float collisionOffset = ContactOffset * 2;
        var iteration = 0;
        while (iteration < MaxCollisionsIteration)
        {
            var movementDirection = Vector3.Normalize(velocity);
            if (movementDirection.sqrMagnitude <= 0)
            {
                break;
            }
            
            var isHit = CollisionsSweep(targetPosition, rotation, movementDirection, movementDistance + collisionOffset, out var hit);
            if (isHit)
            {
                var validHit = true;
                var tempMovementPosition = movementDirection * Mathf.Max(0, hit.distance - collisionOffset);
                var nextPosition = targetPosition + tempMovementPosition;
                if (IsOnewayPlatform(hit.collider))
                {
                    var bottomCenter = nextPosition + rotation * capsuleBottomHemi;
                    if (!CheckOnOnewayPlatformLanding(hit, bottomCenter))
                    {
                        ignoreCollisionsCache.Add(hit.collider);
                        targetPosition += tempMovementPosition;
                        movementPosition -= tempMovementPosition;
                        movementDistance -= tempMovementPosition.magnitude;
                        validHit = false;
                    }
                }

                if (validHit)
                {
                    targetPosition = nextPosition;
                    movementDistance -= tempMovementPosition.magnitude;
                    var stableHit = IsStableGround(hit.normal);
                    movementHitInfo.SetFrom(hit);
                    movementHitInfo.isStableGround = stableHit;
                    var obstructionNormal = ProcessObstructionNormal(hit.normal, stableHit);
                    ProjectionMoveVelocity(obstructionNormal, stableHit);

                    movementPosition = Vector3.ClampMagnitude(velocity * deltaTime, movementDistance);
                }
            }
            else
            {
                targetPosition += movementPosition;
                break;
            }
            
            ++iteration;
        }

        ignoreCollisionsCache.Clear();
        velocity = (targetPosition - originPosition) / deltaTime;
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
        if (groundHitInfo.isStableGround && CheckGround() && !stable)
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
        if (groundHitInfo.isStableGround && CheckGround())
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
        var direction = Vector3.ProjectOnPlane(movementInput, characterUp);
        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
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
        //velocity = Vector3.ClampMagnitude(velocity, maxWalkSpeed);
        velocity.x = Mathf.Clamp(velocity.x, -maxWalkSpeed, maxWalkSpeed);
        velocity.z = Mathf.Clamp(velocity.z, -maxWalkSpeed, maxWalkSpeed);
        cacheRigidbody.velocity = velocity;
        Debug.LogError(velocity.x + "   " + velocity.z);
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
            if (h.distance <= 0 || !CheckValidCollision(h.collider))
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

    private bool CheckValidCollision(Collider c)
    {
        return c != capsuleCollider && !ignoreCollisionsCache.Contains(c);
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

    public void AddMovementInput(Vector3 input)
    {
        movementInput += input;
    }

    public void SetMovementInput(Vector3 input)
    {
        movementInput = input;
    }
    
    public GroundHitInfo GetGroundHitInfo()
    {
        return groundHitInfo;
    }
}
