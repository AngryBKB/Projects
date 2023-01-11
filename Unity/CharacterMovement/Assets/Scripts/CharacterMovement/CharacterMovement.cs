using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[DisallowMultipleComponent]
public class CharacterMovement : PhysicsSimulator
{
    [Header("Character Settings")]
    [SerializeField]
    private LayerMask characterLayer;
    
    [Header("Grounding Settings")]
    [SerializeField]
    private LayerMask platformLayer;
    
    [SerializeField, Min(0)]
    private float castDistance = 0.5f;
    
    [SerializeField, Range(1, 89)]
    private float slopAngle = 70;

    [Header("OnewayPlatform Settings")]
    [SerializeField]
    private LayerMask onewayPlatformLayer;

    [SerializeField]
    private IgnoreCollisionMode onewayPlatformIgnoreCollisionMode;

    [Header("Gravity Settings")]
    [SerializeField]
    private bool useGravity = true;
    
    [SerializeField]
    private Vector3 gravity = new Vector3(0, -30, 0);
    
    [Header("Walking Settings")]
    [SerializeField, Min(0)]
    private float maxWalkSpeed = 5;

    [SerializeField, Min(0)]
    private float acceleration = 50;

    [SerializeField, Min(0)]
    private float deceleration = 40;
    
    [Header("Jumping/Falling Settings")]
    [SerializeField, Min(0)]
    private float jumpVelocity = 10;

    [SerializeField, Min(0)]
    private int jumpCount = 1;

    [SerializeField]
    private bool canJumpOnCrouching = true;

    [SerializeField, Min(0)]
    private float airControl = 0.2f;
    
    [SerializeField, Min(0)]
    private float airDrag;

    [Header("Swimming Settings")]
    [SerializeField]
    private LayerMask waterLayer;

    [SerializeField, Min(0)]
    private float maxSwimmingSpeed = 3;

    [SerializeField, Min(0)]
    private float maxWaterWalkSpeed = 3;
    
    [SerializeField, Min(0)]
    private float waterDrag = 0.1f;

    [SerializeField, Min(0)]
    private float waterJumpInterval;
    
    [SerializeField]
    private float waterBuoyancy = 1.2f;
    
    [SerializeField, Range(0, 1)]
    private float swimmingThreshold = 0.5f;

    [SerializeField]
    private bool quickBalancing;

    [Header("Fly Settings")]
    [SerializeField]
    private float maxFlySpeed = 5;

    [Header("Crouch Settings")]
    [SerializeField]
    private bool canCrouch;

    [SerializeField]
    private float crouchedHeight = 1.1f;

    [SerializeField]
    private float maxWalkSpeedCrouched = 4;

    [Header("Rotation Settings")]
    [SerializeField]
    private RotationMode rotationMode;
    
    [SerializeField, Min(0)]
    private float rotateSpeed = 540;

    [Header("Step/Ledge Settings")]
    [SerializeField, Min(0)]
    private float stepOffset = 0.5f;

    [SerializeField]
    private bool checkHeadCollisionOnStep;
    
    [SerializeField]
    private float maxLedgeStableDistance = 0.25f;

    [Header("Physical interaction Settings")]
    [SerializeField]
    private float mass = 1;

    [SerializeField]
    private bool applyWeigthToGround = true;
    
    [SerializeField]
    private bool canMoveWithDynamicRigidbody = true;
    
    [SerializeField]
    private bool canPushDynamicRigidbody = true;
    
    [SerializeField]
    private LayerMask pushableLayer;

    [Header("Other Settings")]
    [SerializeField]
    private float maxCustomSpeed = 5;
    
    [SerializeField]
    private MovementMode defaultMovementMode = MovementMode.Falling;
    
    private CapsuleCollider capsuleCollider;
    private Rigidbody cachedRigidbody;
    
    private Vector3 velocity;
    private MovementMode movementMode;
    private GroundHitInfo lastGroundHitInfo;
    private GroundHitInfo groundHitInfo;
    private MovementHitInfo movementHitInfo;
    private WaterHitInfo waterHitInfo;
    private bool isCrouching;
    private Vector3 characterUp;
    private Vector3 characterDown;
    private Vector3 movementInput;
    private Quaternion controllerRotation;
    private int leftJumpCount;
    private float forceNoGroundTimer;
    private float waterJumpTimer;
    private float originCapsuleRadius;
    private float originCapsuleHeight;
    private float capsuleRadius;
    private float capsuleHeight;
    private Vector3 capsuleCenter;
    private Vector3 capsuleBottom;
    private Vector3 capsuleTop;
    private Vector3 capsuleBottomHemi;
    private Vector3 capsuleTopHemi;
    private RaycastHit[] raycastHitCache;
    private List<Collider> ignoreCollisionsCache;

    private const float SkinWidth = 0.005f;
    private const float ContactOffset = SkinWidth;
    private const float BackstepDistance = 2 * ContactOffset;
    private const float ForceNoGroundTime = 0.1f;
    private const int MaxCollisionsIteration = 5;
    private const float RationOfMinStepToRadius = 0.5f;
    private const float DetectLedgeOffset = 0.001f;
    private const float DetectLedgeDistance = 0.05f;
    private const float ProbeWaterExtraDistance = 1;
    private const float WaterBalanceBuoyancy = 1;
    private const float MovementHitUnstableLerpFactor = 5;

    private Action<MovementMode, MovementMode> onMovementModeChange;
    public event Action<MovementMode, MovementMode> OnMovementModeChangeEvent
    {
        add
        {
            onMovementModeChange += value;
        }
        remove
        {
            onMovementModeChange -= value;
        }
    }

    private Action<bool, float> onCrouchStateChange;
    public event Action<bool, float> OnCrouchStateChangeEvent
    {
        add
        {
            onCrouchStateChange += value;
        }
        remove
        {
            onCrouchStateChange -= value;
        }
    }

    private void Awake()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
        cachedRigidbody = GetComponent<Rigidbody>();
        cachedRigidbody.useGravity = false;
        cachedRigidbody.freezeRotation = true;
        raycastHitCache = new RaycastHit[8];
        ignoreCollisionsCache = new List<Collider>(8);
        IgnoreOnewayPlatformCollision();
        CalculateCapsuleInfos();
        SaveOriginCapsuleInfos();
        SetMovementMode(defaultMovementMode, true);
    }

    private void CalculateCapsuleInfos()
    {
        capsuleCenter = capsuleCollider.center;
        capsuleRadius = capsuleCollider.radius;
        capsuleHeight = capsuleCollider.height;
        
        var halfHeight = capsuleHeight * 0.5f;
        capsuleBottom = new Vector3(capsuleCenter.x, capsuleCenter.y - halfHeight, capsuleCenter.z);//capsuleCenter + Vector3.down * halfHeight;
        capsuleBottomHemi = new Vector3(capsuleBottom.x, capsuleBottom.y + capsuleRadius, capsuleBottom.z);//capsuleBottom + Vector3.up * capsuleRadius;
        capsuleTop = new Vector3(capsuleCenter.x, capsuleCenter.y + halfHeight, capsuleCenter.z);//capsuleCenter + Vector3.up * halfHeight;
        capsuleTopHemi = new Vector3(capsuleTop.x, capsuleTop.y - capsuleRadius, capsuleTop.z);//capsuleTop + Vector3.down * capsuleRadius;
    }

    private void SaveOriginCapsuleInfos()
    {
        originCapsuleRadius = capsuleRadius;
        originCapsuleHeight = capsuleHeight;
    }

    public override void Simulate()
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
        ProbeWater();
        UpdateVelocity();
        ApplyMovement();
        UpdateRotation();
        UpdateTimers();
        SetVelocity();
        ClearInfo();
    }

    public override void LateSimulate()
    {
        // var position = cachedRigidbody.position;
        // var rotation = cachedRigidbody.rotation;
        // var point0 = position + rotation * capsuleBottomHemi;
        // var point1 = position + rotation * capsuleTopHemi;
        //
        // Collider[] cs = new Collider[4];
        // var num = Physics.OverlapCapsuleNonAlloc(point0, point1, capsuleRadius, cs, platformLayer.value, QueryTriggerInteraction.Ignore);
        // for (var i = 0; i < num; i++)
        // {
        //     var c = cs[i];
        //     if (c.attachedRigidbody != null)
        //     {
        //         //continue;
        //     }
        //
        //     var colliderTransform = c.transform;
        //     Physics.ComputePenetration(capsuleCollider, position, rotation, c, colliderTransform.position, colliderTransform.rotation, out var direction, out var distance);
        //     position += direction * distance;
        // }
        //
        // cachedRigidbody.MovePosition(position);
    }

    private void StorageInfo()
    {
        lastGroundHitInfo = groundHitInfo;
        waterHitInfo.Save();
        groundHitInfo.Clear();
        waterHitInfo.Clear();
        characterUp = cachedRigidbody.rotation * Vector3.up;
        characterDown = -characterUp;
    }

    private void ProbeGround()
    {
        if (!CheckGround())
        {
            return;
        }

        if (movementMode == MovementMode.Falling && !movementHitInfo.isStableGround)
        {
            return;
        }

        if (movementMode == MovementMode.Swimming && !lastGroundHitInfo.isStableGround && !movementHitInfo.isStableGround)
        {
            return;
        }

        var position = cachedRigidbody.position;
        var rotation = cachedRigidbody.rotation;
        var distance = Mathf.Max(castDistance, capsuleRadius);//ContactOffset;
        // if (lastGroundHitInfo.isStableGround || movementHitInfo.isStableGround)
        // {
        //     distance = Mathf.Max(castDistance, capsuleRadius);
        // }
        if (movementHitInfo.isOnStep)
        {
            distance += stepOffset;
        }
        
        if (CollisionsSweep(position, rotation, characterDown, distance, out var hit))
        {
            var validHit = true;
            if (CheckIsOnewayPlatform(hit.collider))
            {
                var bottomCenter = position + rotation * capsuleBottomHemi;
                validHit = CheckIsValidOnewayPlatform(hit, bottomCenter);
            }

            if (validHit)
            {
                groundHitInfo.SetFrom(in hit);
                DetectLedge(in hit, out var info);
                groundHitInfo.SetStepLedgeInfo(in info);
                
                if (groundHitInfo.isStableGround)
                {
                    if (!lastGroundHitInfo.isStableGround && movementMode == MovementMode.Falling)
                    {
                        SetMovementMode(MovementMode.Walking);
                    }

                    if (!groundHitInfo.isStableInLedgeDistance && !movementHitInfo.isOnStep)
                    {
                        //ground snapping
                        var movePosition = position + characterDown * (groundHitInfo.distance - ContactOffset);
                        cachedRigidbody.MovePosition(movePosition);
                    }
                }
            }
        }

        if (!groundHitInfo.isStableGround && lastGroundHitInfo.isStableGround && movementMode == MovementMode.Walking)
        {
            SetMovementMode(MovementMode.Falling);
        }
    }

    private void ProbeWater()
    {
        if (!CheckWater())
        {
            return;
        }

        var topPosition = cachedRigidbody.position + cachedRigidbody.rotation * capsuleTop;
        var num = Physics.RaycastNonAlloc(topPosition, characterDown, raycastHitCache, capsuleHeight + ProbeWaterExtraDistance, waterLayer.value, QueryTriggerInteraction.Collide);
        if (FindClosestHitInfo(raycastHitCache, num, out var hit))
        {
            waterHitInfo.submergence = 1 - hit.distance / capsuleHeight;
        }
        else
        {
            waterHitInfo.submergence = 1;
        }
        
        if (waterHitInfo.submergence <= 0)
        {
            if (groundHitInfo.isStableGround)
            {
                SetMovementMode(MovementMode.Walking);
            }
            else
            {
                var mode = MovementMode.Falling;
                if (waterHitInfo.collider != null)
                {
                    var waterZone = waterHitInfo.collider.GetComponent<WaterZone>();
                    if (waterZone)
                    {
                        mode = waterZone.GetMovementmodeOnLeaveZone();
                    }
                }

                SetMovementMode(mode);
                if (IsFallingUp())
                {
                    SetJumpCount(jumpCount - 1);
                }
            }
        }
        else
        {
            if (waterHitInfo.submergence >= swimmingThreshold)
            {
                ResetJumpCount();
            }

            var submergence = waterBuoyancy * waterHitInfo.submergence;
            if (submergence >= WaterBalanceBuoyancy)
            {
                groundHitInfo.Clear();
            }

            if (forceNoGroundTimer <= 0 && waterBuoyancy > WaterBalanceBuoyancy && quickBalancing && submergence <= WaterBalanceBuoyancy && waterBuoyancy * waterHitInfo.lastSubmergence > WaterBalanceBuoyancy)
            {
                velocity -= Vector3.Project(velocity, characterUp);
            }
        }
    }

    private void DetectLedge(in RaycastHit hitInfo, out StepLedgeHitInfo info)
    {
        info = new StepLedgeHitInfo
        {
            isStable = IsStableGround(hitInfo.normal),
            normal = hitInfo.normal
        };

        if (!info.isStable)
        {
            return;
        }

        var hitDirection = Vector3.ProjectOnPlane(hitInfo.normal, characterUp).normalized;
        if (hitDirection.sqrMagnitude > 0)
        {
            var innerPosition = hitInfo.point + hitDirection * DetectLedgeOffset;
            var outerPosition = hitInfo.point - hitDirection * DetectLedgeOffset;

            var distance = Mathf.Max(DetectLedgeDistance, capsuleRadius);
            var innerRaycast = CollisionRaycast(innerPosition, characterDown, distance, out var innerHit);
            var outerRaycast = CollisionRaycast(outerPosition, characterDown, distance, out var outerHit);
            var innerStable = innerRaycast && IsStableGround(innerHit.normal);
            var outerStable = outerRaycast && IsStableGround(outerHit.normal);

            if (innerStable != outerStable)
            {
                if (outerStable)
                {
                    info.normal = outerHit.normal;
                    info.isOnLedgeEmptySide = true;
                    info.ledgeDistance = Vector3.ProjectOnPlane(hitInfo.point - cachedRigidbody.position, characterUp).magnitude;
                    info.isStableInDistance = info.ledgeDistance <= Mathf.Min(maxLedgeStableDistance, capsuleRadius);
                    info.isStable = info.isStableInDistance;
                }
                else
                {
                    info.normal = innerHit.normal;
                }

                var right = Vector3.Cross(info.normal, hitInfo.normal);
                var forward = Vector3.Cross(right, info.normal);
                info.ledgeDirection = Vector3.ProjectOnPlane(forward, characterUp).normalized;
            }
            else if (!innerStable)
            {
                info.isStable = false;
            }
        }
    }

    private void DetectStep(in RaycastHit hit, ref StepLedgeHitInfo info, Vector3 position, Quaternion rotation, Vector3 direction)
    {
        if (info.isStable || stepOffset <= RationOfMinStepToRadius * capsuleRadius)
        {
            return;
        }

        var hitOffset = Vector3.ProjectOnPlane(hit.point - position, characterUp);
        if (Vector3.Dot(hitOffset, direction) <= 0)
        {
            return;
        }
        
        var bottomDistance = stepOffset + ContactOffset;
        var forwardPosition = position + capsuleTop + direction * (ContactOffset * 2) + hitOffset;
        var forwardDistance = capsuleHeight + ContactOffset * 2;
        var bottomStable = CollisionRaycast(position, characterDown, bottomDistance, out var bottomHit) && IsStableGround(bottomHit.normal);
        var forwardStable = CollisionRaycast(forwardPosition, characterDown, forwardDistance, out var forwardHit) && IsStableGround(forwardHit.normal);
        if (bottomStable && forwardStable)
        {
            var height = Vector3.Dot(forwardHit.point - bottomHit.point, characterUp);
            if (height > 0 && height <= stepOffset)
            {
                var stepHeight = Vector3.Dot(forwardHit.point - position, characterUp);
                if (checkHeadCollisionOnStep)
                {
                    var num = CollisionsSweep(position, rotation, characterUp, stepHeight);
                    for (var i = 0; i < num; i++)
                    {
                        if (!CheckIsOnewayPlatform(raycastHitCache[i].collider))
                        {
                            return;
                        }
                    }
                }

                info.isOnStep = true;
                info.stepHeight = stepHeight;
                info.stepPoint = forwardHit.point;
            }
        }
    }

    private void UpdateVelocity()
    {
        if (groundHitInfo.isStableGround)
        {
            if (!lastGroundHitInfo.isStableGround)
            {
                velocity = Vector3.ProjectOnPlane(velocity, characterUp);
            }

            velocity = MathLibrary.GetTangent(velocity, groundHitInfo.normal, characterUp) * velocity.magnitude;

            var desiredSpeed = movementInput.magnitude * GetMaxSpeed();
            var desiredVelocity = MathLibrary.GetTangent(movementInput, groundHitInfo.normal, characterUp) * desiredSpeed;
            var lerpDelta = (desiredSpeed > 0 ? acceleration : deceleration) * deltaTime;
            if (movementHitInfo.isOnGround && !movementHitInfo.isStableGround)
            {
                lerpDelta *= MovementHitUnstableLerpFactor;
            }
       
            velocity = Vector3.MoveTowards(velocity, desiredVelocity, lerpDelta);
        }
        else
        {
            var enableGravity = CheckEnableGravity();
            var desiredVelocity = movementInput * GetMaxSpeed();
            var lerpDelta = (desiredVelocity.sqrMagnitude > 0 ? acceleration : deceleration) * deltaTime;
            if (movementMode == MovementMode.Falling)
            {
                lerpDelta *= airControl;
            }
            
            if (movementHitInfo.isOnGround && !movementHitInfo.isStableGround && !movementHitInfo.isOnLedgeEmptySide)
            {
                // if (enableGravity)
                // {
                //     ClampMovementUnstableGroundVelocity(ref desiredVelocity);
                // }
                
                lerpDelta *= MovementHitUnstableLerpFactor;
            }
            
            if (enableGravity)
            {
                var planarVelocity = Vector3.ProjectOnPlane(velocity, characterUp);
                var verticalVelocity = velocity - planarVelocity;
                planarVelocity = Vector3.MoveTowards(planarVelocity, desiredVelocity, lerpDelta);

                var ledgeVelocity = Vector3.Project(velocity, movementHitInfo.ledgeDirection);
                velocity = verticalVelocity + planarVelocity + gravity * deltaTime;
                if (movementMode == MovementMode.Swimming)
                {
                    velocity -= gravity * (waterBuoyancy * waterHitInfo.submergence * deltaTime);
                }
                
                if (movementHitInfo.isOnLedgeEmptySide)
                {
                    var nowLedgeVelocity = Vector3.Project(velocity, movementHitInfo.ledgeDirection);
                    if (ledgeVelocity.sqrMagnitude > nowLedgeVelocity.sqrMagnitude)
                    {
                        velocity = velocity - nowLedgeVelocity + ledgeVelocity;
                    }
                }
            }
            else
            {
                velocity = Vector3.MoveTowards(velocity, desiredVelocity, lerpDelta);
            }
        }

        var drag = GetMovementDrag();
        velocity *= 1 / (1 + drag * deltaTime);
    }

    private void ApplyMovement()
    {
        movementHitInfo.Clear();
        ApplyWeight();
        CharacterMove();
        GroundMove();
    }

    private void ApplyWeight()
    {
        if (!applyWeigthToGround || !groundHitInfo.isStableGround)
        {
            return;
        }

        var attachedRigidbody = groundHitInfo.collider.attachedRigidbody;
        if (attachedRigidbody == null || attachedRigidbody.isKinematic)
        {
            return;
        }

        attachedRigidbody.AddForceAtPosition(characterDown * (mass * gravity.magnitude), groundHitInfo.point);
    }

    private void CharacterMove()
    {
        if (velocity.sqrMagnitude <= 0)
        {
            return;
        }

        var originPosition = cachedRigidbody.position;
        var nextPosition = originPosition;
        var rotation = cachedRigidbody.rotation;
        var remainingDistance = (velocity * deltaTime).magnitude;
        var leftDeltaTime = deltaTime;
        const float collisionOffset = ContactOffset * 2;
        var iteration = 0;
        while (iteration < MaxCollisionsIteration)
        {
            var movementDirection = Vector3.Normalize(velocity);
            if (movementDirection.sqrMagnitude == 0)
            {
                break;
            }

            var isHit = CollisionsSweep(nextPosition, rotation, movementDirection, remainingDistance + collisionOffset, out var hit);
            if (isHit)
            {
                var validHit = true;
                var movementPosition = movementDirection * Mathf.Max(0, hit.distance - collisionOffset);
                nextPosition += movementPosition;
                var currentDistance = movementPosition.magnitude;
                remainingDistance -= currentDistance;
                leftDeltaTime -= currentDistance / velocity.magnitude;

                if (CheckIsOnewayPlatform(hit.collider))
                {
                    var bottomCenter = nextPosition + rotation * capsuleBottomHemi;
                    if (!CheckIsValidOnewayPlatform(hit, bottomCenter))
                    {
                        ignoreCollisionsCache.Add(hit.collider);
                        validHit = false;
                    }
                }
                else if (CheckCanPushablePlatform(hit.collider))
                {
                    break;
                }

                if (validHit)
                {
                    movementHitInfo.SetFrom(in hit);
                    DetectLedge(in hit, out var info);
                    DetectStep(in hit, ref info, nextPosition, rotation, movementDirection);
                    movementHitInfo.SetStepLedgeInfo(in info);

                    var obstructionNormal = ProcessObstructionNormal(hit.normal, movementHitInfo.isStableGround);
                    var factor = ProjectionMovementVelocity(obstructionNormal);
                    remainingDistance *= factor;

                    if (info.isOnStep)
                    {
                        //snap to step point
                        nextPosition += characterUp * info.stepHeight;
                        var positionToPointDirection = (info.stepPoint - nextPosition).normalized;
                        nextPosition += positionToPointDirection * (capsuleRadius - maxLedgeStableDistance + collisionOffset);
                        var downOffset = Mathf.Sqrt(capsuleRadius * capsuleRadius - maxLedgeStableDistance * maxLedgeStableDistance);
                        var downDistance = Mathf.Max(0, capsuleRadius - downOffset - ContactOffset);
                        nextPosition += characterDown * downDistance;
                        break;
                    }
                }
            }
            else
            {
                nextPosition += movementDirection * remainingDistance;
                remainingDistance = 0;
                break;
            }

            ++iteration;
        }

        if (iteration == MaxCollisionsIteration)
        {
            Debug.LogWarning("Max Iteration");
        }

        ignoreCollisionsCache.Clear();
        if (movementHitInfo.isOnStep)
        {
            cachedRigidbody.MovePosition(nextPosition);
            velocity *= leftDeltaTime / deltaTime;
        }
        else
        {
            if (remainingDistance > 0)
            {
                nextPosition += Vector3.Normalize(velocity) * remainingDistance;
            }
            
            velocity = (nextPosition - originPosition) / deltaTime;
        }
    }

    private void GroundMove()
    {
        if (!groundHitInfo.isStableGround)
        {
            return;
        }

        var attachedRigidbody = groundHitInfo.collider.attachedRigidbody;
        if (attachedRigidbody == null)
        {
            return;
        }
        
        var mover = attachedRigidbody.GetComponent<PhysicsMover>();
        if (mover == null)
        {
            return;
        }

        var deltaRotation = Quaternion.Euler(mover.angularVelocity * (deltaTime * Mathf.Rad2Deg));
        var forward = Vector3.ProjectOnPlane(deltaRotation * (cachedRigidbody.rotation * Vector3.forward), characterUp).normalized;
        var rotation = Quaternion.LookRotation(forward, characterUp);
        cachedRigidbody.MoveRotation(rotation);

        var pointBeforeRotation = groundHitInfo.point - attachedRigidbody.worldCenterOfMass;
        var pointAfterRotation = deltaRotation * pointBeforeRotation;
        var pointMove = pointAfterRotation - pointBeforeRotation;
        //moverVelocity += pointMove / deltaTime;

        var position = cachedRigidbody.position + mover.velocity * deltaTime + pointMove;
        cachedRigidbody.MovePosition(position);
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

    private float ProjectionMovementVelocity(Vector3 normal)
    {
        var velocityBeforeProjection = velocity;
        if (groundHitInfo.isStableGround && CheckGround())
        {
            if (movementHitInfo.isStableGround)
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
            if (movementHitInfo.isStableGround)
            {
                velocity = Vector3.ProjectOnPlane(velocity, characterUp);
                velocity = MathLibrary.GetTangent(velocity, normal, characterUp) * velocity.magnitude;
            }
            // else if (movementHitInfo.isOnLedgeEmptySide)
            // {
            //     velocity = Vector3.ProjectOnPlane(velocity, normal).normalized * velocity.magnitude;
            // }
            else
            {
                velocity = Vector3.ProjectOnPlane(velocity, normal);
                if (CheckEnableGravity())
                {
                    //scale tangent velocity
                    var tangent = Vector3.Cross(normal, Vector3.Cross(characterUp, normal)).normalized;
                    var gravityVelocityDot = Vector3.Dot(velocity, characterUp);
                    var gravityVelocityBeforeProjectionDot = Vector3.Dot(velocityBeforeProjection, characterUp);
                    if (gravityVelocityDot > gravityVelocityBeforeProjectionDot)
                    {
                        var tangentVelocity = Vector3.Project(velocity, tangent);
                        var leftVelocity = velocity - tangentVelocity;
                        tangentVelocity *= gravityVelocityBeforeProjectionDot / gravityVelocityDot;
                        velocity = tangentVelocity + leftVelocity;
                    }
                }
            } 
        }

        return Mathf.Clamp01(velocity.magnitude / velocityBeforeProjection.magnitude);
    }
    
    private void UpdateRotation()
    {
        var targetRotation = cachedRigidbody.rotation;
        if (rotationMode == RotationMode.OrientToMovement)
        {
            var direction = movementInput;
            if (direction.sqrMagnitude > 0)
            {
                var lookRotation = Quaternion.LookRotation(direction, characterUp);
                targetRotation = Quaternion.Slerp(targetRotation, lookRotation, deltaTime * rotateSpeed * Mathf.Deg2Rad);
            }
        }
        else if (rotationMode == RotationMode.OrientToController)
        {
            var direction = Vector3.ProjectOnPlane(controllerRotation * Vector3.forward, characterUp);
            var lookRotation = Quaternion.LookRotation(direction, characterUp);
            targetRotation = Quaternion.Slerp(targetRotation, lookRotation, deltaTime * rotateSpeed * Mathf.Deg2Rad);
        }

        if (gravity.sqrMagnitude > 0)
        {
            var targetUp = -Vector3.Normalize(gravity);
            targetRotation = Quaternion.FromToRotation(characterUp, targetUp) * targetRotation;
        }
        
        cachedRigidbody.MoveRotation(targetRotation);
    }

    private void UpdateTimers()
    {
        if (forceNoGroundTimer > 0)
        {
            forceNoGroundTimer -= deltaTime;
        }

        if (waterJumpTimer > 0)
        {
            waterJumpTimer -= deltaTime;
        }
    }

    private void SetVelocity()
    {
        cachedRigidbody.velocity = velocity;
    }

    private void ClearInfo()
    {
        //movementInput = Vector3.zero;
    }

    public void Crouch()
    {
        if (isCrouching || !CanCrouch())
        {
            return;
        }

        CrouchInternal();
    }

    private void CrouchInternal()
    {
        SetCapsuleHeightDimensions(crouchedHeight);
        isCrouching = true;
        onCrouchStateChange?.Invoke(true, capsuleHeight);
    }

    public bool CanCrouch()
    {
        if (!canCrouch)
        {
            return false;
        }

        if (movementMode == MovementMode.Flying || movementMode == MovementMode.Falling)
        {
            return false;
        }

        if (movementMode == MovementMode.Swimming && !groundHitInfo.isStableGround)
        {
            return false;
        }
        
        return true;
    }

    public void UnCrouch()
    {
        if (!isCrouching || !CanUnCrouch())
        {
            return;
        }

        UnCrouchInternal();
    }

    private void UnCrouchInternal()
    {
        SetCapsuleHeightDimensions(originCapsuleHeight);
        isCrouching = false;
        onCrouchStateChange?.Invoke(false, capsuleHeight);
    }

    public bool CanUnCrouch()
    {
        var position = cachedRigidbody.position;
        var rotation = cachedRigidbody.rotation;
        var distance = originCapsuleHeight - capsuleHeight + ContactOffset;
        var num = CollisionsSweep(position, rotation, characterUp, distance);
        for (var i = 0; i < num; i++)
        {
            if (!CheckIsOnewayPlatform(raycastHitCache[i].collider))
            {
                return false;
            }
        }
        
        return true;
    }
    
    public void Jump()
    {
        if (isCrouching)
        {
            if (!canJumpOnCrouching)
            {
                return;
            }
            
            if (!CanUnCrouch())
            {
                return;
            }
            
            UnCrouchInternal();
        }
        
        if (movementMode == MovementMode.Walking || movementMode == MovementMode.Falling)
        {
            if (leftJumpCount <= 0)
            {
                return;
            }
        
            --leftJumpCount;
            velocity += jumpVelocity * characterUp - Vector3.Project(velocity, characterUp);
            SetMovementMode(MovementMode.Falling);
        }
        else if (movementMode == MovementMode.Swimming)
        {
            if (waterJumpTimer > 0)
            {
                return;
            }
            
            if (waterHitInfo.submergence < swimmingThreshold)
            {
                if (leftJumpCount <= 0)
                {
                    return;
                }
                
                --leftJumpCount;
            }

            velocity += jumpVelocity * characterUp - Vector3.Project(velocity, characterUp);
            waterJumpTimer = waterJumpInterval;
        }
        
        ForceNoGround();
    }

    public void StopJumping()
    {
        if (movementMode == MovementMode.Falling)
        {
            
        }
    }
    
    public void SetCapsuleDimensions(float radius, float height, bool resaveOriginValue = true)
    {
        capsuleCollider.radius = radius;
        height = Mathf.Max(height, 2 * radius);
        capsuleCollider.height = height;
        capsuleCollider.center = new Vector3(0, height / 2, 0);
        CalculateCapsuleInfos();
        if (resaveOriginValue)
        {
            SaveOriginCapsuleInfos();
        }
    }
    
    public void SetCapsuleHeightDimensions(float height)
    {
        height = Mathf.Max(height, 2 * capsuleRadius);
        capsuleCollider.height = height;
        capsuleCollider.center = new Vector3(0, height / 2, 0);
        CalculateCapsuleInfos();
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
    
    private int CollisionsSweep(Vector3 position, Quaternion rotation, Vector3 direction, float distance)
    {
        var point1 = position + rotation * capsuleBottomHemi - direction * BackstepDistance;
        var point2 = position + rotation * capsuleTopHemi - direction * BackstepDistance;
        var num = Physics.CapsuleCastNonAlloc(point1, point2, capsuleRadius, direction, raycastHitCache, distance + BackstepDistance, platformLayer.value, QueryTriggerInteraction.Ignore);
        for (var i = 0; i < num; i++)
        {
            raycastHitCache[i].distance -= BackstepDistance;
        }
        
        return num;
    }

    private bool CollisionRaycast(Vector3 position, Vector3 direction, float distance, out RaycastHit hit)
    {
        var point = position - direction * BackstepDistance;
        var num = Physics.RaycastNonAlloc(point, direction, raycastHitCache, distance + BackstepDistance, platformLayer.value, QueryTriggerInteraction.Ignore);
        if (!FindClosestHitInfo(raycastHitCache, num, out hit))
        {
            return false;
        }
        
        hit.distance -= BackstepDistance;
        return true;
    }

    private bool IsStableGround(Vector3 groundNormal)
    {
        return Vector3.Angle(groundNormal, characterUp) <= slopAngle;
    }

    private bool CheckIsOnewayPlatform(Component component)
    {
        return onewayPlatformLayer.Contains(component.gameObject.layer);
    }

    private bool CheckIsValidOnewayPlatform(RaycastHit hit, Vector3 position)
    {
        var arc = OnewayPlatformArc.DefaultSurfaceArc;
        var onewayPlatformArc = hit.collider.GetComponent<OnewayPlatformArc>();
        if (onewayPlatformArc != null)
        {
            arc = onewayPlatformArc.GetSurfaceArc();
        }

        var direction = position - hit.point;
        return OnewayPlatformArc.CheckLandingArc(direction, characterUp, arc);
    }

    private void IgnoreOnewayPlatformCollision()
    {
        if (((int)onewayPlatformIgnoreCollisionMode & (int)IgnoreCollisionMode.Layer) == 0)
        {
            return;
        }
        
        var layerBits = new List<int>(2);
        characterLayer.GetBits(ref layerBits);
        var count = layerBits.Count;
        onewayPlatformLayer.GetBits(ref layerBits);

        for (var i = 0; i < count; i++)
        {
            var bit1 = layerBits[i];
            for (var j = count; j < layerBits.Count; j++)
            {
                var bit2 = layerBits[j];
                if (bit1 != bit2)
                {
                    Physics.IgnoreLayerCollision(bit1, bit2, true);
                }
            }
        }
    }

    private void TryIgnoreOnewayPlatformCollision(Collider c)
    {
        if (((int)onewayPlatformIgnoreCollisionMode & (int)IgnoreCollisionMode.Object) > 0 && CheckIsOnewayPlatform(c))
        {
            Physics.IgnoreCollision(c, capsuleCollider);
        }
    }

    private bool CheckIsPushablePlatform(Component component)
    {
        return pushableLayer.Contains(component.gameObject.layer);
    }

    private bool CheckCanPushablePlatform(Collider c)
    {
        if (!canPushDynamicRigidbody || !CheckIsPushablePlatform(c))
        {
            return false;
        }
        
        var attachedRigidbody = c.attachedRigidbody;
        if (attachedRigidbody == null || attachedRigidbody.isKinematic)
        {
            return false;
        }

        if (groundHitInfo.isStableGround)
        {
            var groundAttachedRigidbody = groundHitInfo.collider.attachedRigidbody;
            if (groundAttachedRigidbody != null && groundAttachedRigidbody == attachedRigidbody)
            {
                return false;
            }
        }
        
        return true;
    }    
    
    private bool CheckEnableGravity(bool ignoreZero = true)
    {
        var isEnable = useGravity && (movementMode == MovementMode.Walking || movementMode == MovementMode.Falling || movementMode == MovementMode.Swimming);
        if (isEnable && ignoreZero)
        {
            isEnable &= gravity.sqrMagnitude > 0;
        }
        
        return isEnable;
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

    public float GetMovementDrag()
    {
        switch (movementMode)
        {
            case MovementMode.Walking:
                break;
            case MovementMode.Falling:
                return airDrag;
            case MovementMode.Swimming:
                return waterDrag;
            case MovementMode.Flying:
                break;
            case MovementMode.Custom:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        
        return 0;
    }

    public void ResetJumpCount()
    {
        leftJumpCount = jumpCount;
    }

    public void SetJumpCount(int count = 1)
    {
        leftJumpCount = Mathf.Max(0, count);
    }

    public void UseJumpCount(int count = 1)
    {
        if (count <= 0)
        {
            return;
        }
        
        leftJumpCount = Mathf.Max(leftJumpCount - count, 0);
    }

    public void ForceNoGround(float noGroundTime = ForceNoGroundTime)
    {
        forceNoGroundTimer = noGroundTime;
    }

    public bool CheckGround()
    {
        return forceNoGroundTimer <= 0 && (movementMode == MovementMode.Walking || movementMode == MovementMode.Falling || movementMode == MovementMode.Swimming);
    }

    public bool CheckWater()
    {
        return movementMode == MovementMode.Swimming;
    }

    public Vector3 GetPosition()
    {
        return cachedRigidbody.position;
    }
    
    public void SetGravity(Vector3 newGravity)
    {
        gravity = newGravity;
    }

    public Vector3 GetGravity()
    {
        return gravity;
    }

    public MovementMode GetMovementMode()
    {
        return movementMode;
    }

    public void SetMovementMode(MovementMode newMovementMode, bool force = false)
    {
        if (!force && newMovementMode == movementMode)
        {
            return;
        }

        var oldMovementMode = movementMode;
        movementMode = newMovementMode;
        if (movementMode == MovementMode.Falling || movementMode == MovementMode.Flying)
        {
            groundHitInfo.Clear();
        }
        else if (movementMode == MovementMode.Walking)
        {
            ResetJumpCount();
        }
        else if (movementMode == MovementMode.Swimming)
        {
            
        }
        
        onMovementModeChange?.Invoke(movementMode, oldMovementMode);
    }

    public float GetMaxSpeed()
    {
        switch (movementMode)
        {
            case MovementMode.Walking:
                if (isCrouching)
                {
                    return maxWalkSpeedCrouched;
                }
                
                return maxWalkSpeed;
            case MovementMode.Falling:
                return maxWalkSpeed;
            case MovementMode.Swimming:
                if (groundHitInfo.isStableGround)
                {
                    return maxWaterWalkSpeed;
                }
                
                return maxSwimmingSpeed;
            case MovementMode.Flying:
                return maxFlySpeed;
            case MovementMode.Custom:
                return maxCustomSpeed;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public void SetMaxWalkSpeed(float speed)
    {
        maxWalkSpeed = speed;
    }

    public float GetMaxWalkSpeed()
    {
        return maxWalkSpeed;
    }
    
    public void AddMovementInput(Vector3 input)
    {
        movementInput += input;
    }

    public void SetMovementInput(Vector3 input)
    {
        movementInput = input;
    }

    public void SetControllerRotation(Quaternion quaternion)
    {
        controllerRotation = quaternion;
    }

    public bool IsFallingUp()
    {
        return movementMode == MovementMode.Falling && Vector3.Dot(velocity, characterUp) > 0;
    }
    
    public bool IsFallingDown()
    {
        return movementMode == MovementMode.Falling && Vector3.Dot(velocity, characterUp) <= 0;
    }

    public bool IsCrouching()
    {
        return isCrouching;
    }

    public int GetLeftJumpCount()
    {
        return leftJumpCount;
    }
    
    public GroundHitInfo GetGroundHitInfo()
    {
        return groundHitInfo;
    }

    public WaterHitInfo GetWaterHitInfo()
    {
        return waterHitInfo;
    }
    
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (groundHitInfo.isOnGround)
        {
            Debug.DrawRay(groundHitInfo.point, groundHitInfo.normal, Color.green);
        }

        if (movementMode == MovementMode.Swimming)
        {
            var topPosition = cachedRigidbody.position + cachedRigidbody.rotation * capsuleTop;
            Debug.DrawRay(topPosition, characterDown * capsuleHeight, Color.blue);
        }
    }
#endif
}
