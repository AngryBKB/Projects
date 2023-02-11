using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(CapsuleCollider))]
    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public class CharacterMovement : PawnMovement
    {
        [Header("General Settings")]
        [SerializeField]
        private LayerMask characterLayer;

        [SerializeField]
        private bool canStandingOnCharacter;

        [SerializeField]
        private LayerMask platformLayer;

        [SerializeField, Min(0)]
        private float maxAcceleration = 50;

        [SerializeField]
        private MovementMode defaultMovementMode = MovementMode.Falling;

        [Header("Gravity Settings")]
        [SerializeField]
        private bool useGravity = true;

        [SerializeField]
        private Vector3 gravity = new Vector3(0, -30, 0);

        [Header("Walking Settings")]
        [SerializeField, Min(0)]
        private float maxWalkSpeed = 5;

        [SerializeField, Range(1, 89)]
        private float slopLimit = 70;

        [SerializeField, Min(0)]
        private float groundFriction = 8;

        [SerializeField, Min(0)]
        private float walkingDeceleration = 40;

        [Header("Jumping/Falling Settings")]
        [SerializeField, Min(0)]
        private float jumpVelocity = 10;

        [SerializeField, Min(0)]
        private float maxFallSpeed = 100;

        [SerializeField, Min(0)]
        private int maxJumpCount = 1;

        [SerializeField, Min(0)]
        private float airControl = 0.2f;

        [SerializeField, Min(0)]
        private float fallingDeceleration = 40;

        [SerializeField, Min(0)]
        private float fallingLateralFriction = 8;

        [SerializeField, Min(0)]
        private float fallingFriction;

        [SerializeField]
        private bool canJumpOnCrouching = true;

        [Header("Swimming Settings")]
        [SerializeField, Min(0)]
        private float maxSwimmingSpeed = 3;

        [SerializeField, Min(0)]
        private float maxWaterWalkSpeed = 3;

        [SerializeField, Min(0)]
        private float swimmingDeceleration = 40;

        [SerializeField]
        private float waterBuoyancy = 1.2f;

        [SerializeField, Range(0, 1)]
        private float swimmingThreshold = 0.5f;

        [SerializeField]
        private bool quickBalancing;

        [Header("Fly Settings")]
        [SerializeField, Min(0)]
        private float maxFlySpeed = 5;

        [SerializeField, Min(0)]
        private float flyingDeceleration = 40;

        [SerializeField, Min(0)]
        private float flyingFriction;

        [Header("Crouch Settings")]
        [SerializeField]
        private bool canCrouch;

        [SerializeField, Min(0)]
        private float crouchedHeight = 1.1f;

        [SerializeField, Min(0)]
        private float maxWalkSpeedCrouched = 4;

        [Header("OnewayPlatform Settings")]
        [SerializeField]
        private LayerMask onewayPlatformLayer;

        [SerializeField]
        private IgnoreCollisionMode onewayPlatformIgnoreCollisionMode;

        [Header("MovingPlatform Settings")]
        [SerializeField]
        private bool fastPlatformMove;

        [SerializeField]
        private bool impartPlatformMovement = true;

        [SerializeField]
        private bool impartPlatformRotation = true;

        [SerializeField]
        private bool impartPlatformVelocity = true;

        [Header("Rotation Settings")]
        [SerializeField]
        private RotationMode rotationMode;

        [SerializeField, Min(0)]
        private float rotateSpeed = 540;

        [Header("Step/Ledge Settings")]
        [SerializeField, Min(0)]
        private float stepOffset = 0.25f;

        [SerializeField, Min(0)]
        private float maxLedgeDistance = 0.25f;

        [Header("Physics Interaction Settings")]
        [SerializeField]
        private bool enablePhysicsInteraction = true;

        [SerializeField, Min(0.01f)]
        private float mass = 1;

        [SerializeField]
        private bool applyStandingDownwardForce = true;

        [SerializeField, Min(0)]
        private float standingDownwardForceScale = 1;

        [SerializeField, Min(0)]
        private float pushForceScale = 1;

        [Header("Other Settings")]
        [SerializeField]
        private bool isConstrainedToPlane;

        [SerializeField]
        private Vector3 constraintPlaneNormal;

        [SerializeField, Min(0)]
        private float maxCustomSpeed = 5;

        private CapsuleCollider capsuleCollider;
        private Transform cachedTransform;
        private Rigidbody cachedRigidbody;

        private MovementMode movementMode;
        private int customMovementMode;
        private float slopLimitZ;
        private Vector3 updatedPosition;
        private Quaternion updatedRotation;
        private GroundInfo prevGroundInfo;
        private GroundInfo groundInfo;
        private WaterInfo waterInfo;
        private bool isMovementHitGround;
        private bool isCrouching;
        private Vector3 characterUp;
        private Vector3 characterDown;
        private Vector3 pendingForces;
        private Vector3 pendingImpulses;
        private bool hasPendingVelocity;
        private Vector3 pendingVelocity;
        private int leftJumpCount;
        private float forceNoGroundTimer;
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
        private Collider[] colliderCache;
        private int ignoreColliderCount;
        private Collider[] ignoreColliderCache;
        private int collisionResultCount;
        private CollisionResult[] collisionResultCache;

        public const float SkinWidth = 0.005f;
        private const float ContactOffset = SkinWidth;
        private const float BackstepDistance = 2 * ContactOffset;
        private const float ForceNoGroundTime = 0.1f;
        private const int MaxCollisionsIteration = 5;
        private const int MaxOverlapsIteration = 3;
        private const float DetectLedgeOffset = 0.001f;
        private const float WaterBalanceBuoyancy = 1;
        private const int MaxCacheCount = 8;

        public delegate void OnMovementModeChangedDelegate(MovementMode prevMovementMode, int prevCustomMovementMode);

        public event OnMovementModeChangedDelegate OnMovementModeChangedEvent;

        public delegate void OnCrouchStateChangedDelegate(bool isCrouching, float height);

        public event OnCrouchStateChangedDelegate OnCrouchStateChangedEvent;

        public override Vector3 Position
        {
            get { return cachedTransform.position; }
            set { SetPosition(value, false); }
        }

        public override Vector3 Velocity
        {
            get { return velocity; }
            set
            {
                pendingVelocity = value;
                hasPendingVelocity = true;
            }
        }

        public LayerMask CharacterLayer
        {
            get { return characterLayer; }
            set { characterLayer = value; }
        }

        public bool CanStandingOnCharacter
        {
            get { return canStandingOnCharacter; }
            set { canStandingOnCharacter = value; }
        }

        public LayerMask PlatformLayer
        {
            get { return platformLayer; }
            set { platformLayer = value; }
        }

        public float MaxAcceleration
        {
            get { return maxAcceleration; }
            set
            {
                if (value > 0)
                {
                    maxAcceleration = value;
                }
                else
                {
                    maxAcceleration = 0;
                }
            }
        }

        public MovementMode DefaultMovementMode
        {
            get { return defaultMovementMode; }
            set { defaultMovementMode = value; }
        }

        public bool UseGravity
        {
            get { return useGravity; }
            set { useGravity = value; }
        }

        public Vector3 Gravity
        {
            get { return gravity; }
            set { gravity = value; }
        }

        public float MaxWalkSpeed
        {
            get { return maxWalkSpeed; }
            set
            {
                if (value > 0)
                {
                    maxWalkSpeed = value;
                }
                else
                {
                    maxWalkSpeed = 0;
                }
            }
        }

        private float SlopLimit
        {
            get { return slopLimit; }
            set
            {
                slopLimit = Mathf.Clamp(value, 1, 89);
                slopLimitZ = Mathf.Cos(slopLimit * Mathf.Deg2Rad);
            }
        }

        public float GroundFriction
        {
            get { return groundFriction; }
            set
            {
                if (value > 0)
                {
                    groundFriction = value;
                }
                else
                {
                    groundFriction = 0;
                }
            }
        }

        public float WalkingDeceleration
        {
            get { return walkingDeceleration; }
            set
            {
                if (value > 0)
                {
                    walkingDeceleration = value;
                }
                else
                {
                    walkingDeceleration = 0;
                }
            }
        }

        public float JumpVelocity
        {
            get { return jumpVelocity; }
            set
            {
                if (value > 0)
                {
                    jumpVelocity = value;
                }
                else
                {
                    jumpVelocity = 0;
                }
            }
        }

        public float MaxFallSpeed
        {
            get { return maxFallSpeed; }
            set
            {
                if (value > 0)
                {
                    maxFallSpeed = value;
                }
                else
                {
                    maxFallSpeed = 0;
                }
            }
        }

        public int MaxJumpCount
        {
            get { return maxJumpCount; }
            set
            {
                if (value > 0)
                {
                    maxJumpCount = value;
                }
                else
                {
                    maxJumpCount = 0;
                }
            }
        }

        public float AirControl
        {
            get { return airControl; }
            set
            {
                if (value > 0)
                {
                    airControl = value;
                }
                else
                {
                    airControl = 0;
                }
            }
        }

        public float FallingDeceleration
        {
            get { return fallingDeceleration; }
            set
            {
                if (value > 0)
                {
                    fallingDeceleration = value;
                }
                else
                {
                    fallingDeceleration = 0;
                }
            }
        }

        public float FallingLateralFriction
        {
            get { return fallingLateralFriction; }
            set
            {
                if (value > 0)
                {
                    fallingLateralFriction = value;
                }
                else
                {
                    fallingLateralFriction = 0;
                }
            }
        }

        public float FallingFriction
        {
            get { return fallingFriction; }
            set
            {
                if (value > 0)
                {
                    fallingFriction = value;
                }
                else
                {
                    fallingFriction = 0;
                }
            }
        }

        public bool CanJumpOnCrouching
        {
            get { return canJumpOnCrouching; }
            set { canJumpOnCrouching = value; }
        }

        public float MaxSwimmingSpeed
        {
            get { return maxSwimmingSpeed; }
            set
            {
                if (value > 0)
                {
                    maxSwimmingSpeed = value;
                }
                else
                {
                    maxSwimmingSpeed = 0;
                }
            }
        }

        public float MaxWaterWalkSpeed
        {
            get { return maxWaterWalkSpeed; }
            set
            {
                if (value > 0)
                {
                    maxWaterWalkSpeed = value;
                }
                else
                {
                    maxWaterWalkSpeed = 0;
                }
            }
        }

        public float SwimmingDeceleration
        {
            get { return swimmingDeceleration; }
            set
            {
                if (value > 0)
                {
                    swimmingDeceleration = value;
                }
                else
                {
                    swimmingDeceleration = 0;
                }
            }
        }

        public float WaterBuoyancy
        {
            get { return waterBuoyancy; }
            set { waterBuoyancy = value; }
        }

        public float SwimmingThreshold
        {
            get { return swimmingThreshold; }
            set { swimmingThreshold = Mathf.Clamp01(value); }
        }

        public bool QuickBalancing
        {
            get { return quickBalancing; }
            set { quickBalancing = value; }
        }

        public float MaxFlySpeed
        {
            get { return maxFallSpeed; }
            set
            {
                if (value > 0)
                {
                    maxFlySpeed = value;
                }
                else
                {
                    maxFlySpeed = 0;
                }
            }
        }

        public float FlyingDeceleration
        {
            get { return flyingDeceleration; }
            set
            {
                if (value > 0)
                {
                    flyingDeceleration = value;
                }
                else
                {
                    flyingDeceleration = 0;
                }
            }
        }

        public float FlyingFriction
        {
            get { return flyingFriction; }
            set
            {
                if (value > 0)
                {
                    flyingFriction = value;
                }
                else
                {
                    flyingFriction = 0;
                }
            }
        }

        public bool CanCrouch
        {
            get { return canCrouch; }
            set { canCrouch = value; }
        }

        public float CrouchedHeight
        {
            get { return crouchedHeight; }
            set
            {
                if (value > 0)
                {
                    crouchedHeight = value;
                }
                else
                {
                    crouchedHeight = 0;
                }
            }
        }

        public float MaxWalkSpeedCrouched
        {
            get { return maxWalkSpeedCrouched; }
            set
            {
                if (value > 0)
                {
                    maxWalkSpeedCrouched = value;
                }
                else
                {
                    maxWalkSpeedCrouched = 0;
                }
            }
        }

        public LayerMask OnewayPlatformLayer
        {
            get { return onewayPlatformLayer; }
            set { onewayPlatformLayer = value; }
        }

        public IgnoreCollisionMode OnewayPlatformIgnoreCollisionMode
        {
            get { return onewayPlatformIgnoreCollisionMode; }
            set { onewayPlatformIgnoreCollisionMode = value; }
        }

        public bool FastPlatformMove
        {
            get { return fastPlatformMove; }
            set { fastPlatformMove = value; }
        }

        public bool ImpartPlatformMovement
        {
            get { return impartPlatformMovement; }
            set { impartPlatformMovement = value; }
        }

        public bool ImpartPlatformRotation
        {
            get { return impartPlatformRotation; }
            set { impartPlatformRotation = value; }
        }

        public bool ImpartPlatformVelocity
        {
            get { return impartPlatformVelocity; }
            set { impartPlatformVelocity = value; }
        }

        public RotationMode RotationMode
        {
            get { return rotationMode; }
            set { rotationMode = value; }
        }

        public float RotateSpeed
        {
            get { return rotateSpeed; }
            set { rotateSpeed = value; }
        }

        public float StepOffset
        {
            get { return stepOffset; }
            set
            {
                if (value > 0)
                {
                    stepOffset = value;
                }
                else
                {
                    stepOffset = 0;
                }
            }
        }

        public float MaxLedgeDistance
        {
            get { return maxLedgeDistance; }
            set
            {
                if (value > 0)
                {
                    maxLedgeDistance = value;
                }
                else
                {
                    maxLedgeDistance = 0;
                }
            }
        }

        public bool EnablePhysicsInteraction
        {
            get { return enablePhysicsInteraction; }
            set { enablePhysicsInteraction = value; }
        }

        public float Mass
        {
            get { return mass; }
            set
            {
                if (value > 0.01f)
                {
                    mass = value;
                }
                else
                {
                    mass = 0.01f;
                }
            }
        }

        public bool ApplyStandingDownwardForce
        {
            get { return applyStandingDownwardForce; }
            set { applyStandingDownwardForce = value; }
        }

        public float StandingDownwardForceScale
        {
            get { return standingDownwardForceScale; }
            set
            {
                if (value > 0)
                {
                    standingDownwardForceScale = value;
                }
                else
                {
                    standingDownwardForceScale = 0;
                }
            }
        }

        private float PushForceScale
        {
            get { return pushForceScale; }
            set
            {
                if (value > 0)
                {
                    pushForceScale = value;
                }
                else
                {
                    pushForceScale = 0;
                }
            }
        }

        public bool IsConstrainedToPlane
        {
            get { return isConstrainedToPlane; }
            set { isConstrainedToPlane = value; }
        }

        public Vector3 ConstraintPlaneNormal
        {
            get { return constraintPlaneNormal; }
            set { constraintPlaneNormal = value; }
        }

        public float MaxCustomSpeed
        {
            get { return maxCustomSpeed; }
            set
            {
                if (value > 0)
                {
                    maxCustomSpeed = value;
                }
                else
                {
                    maxCustomSpeed = 0;
                }
            }
        }
        
        public MovementMode MovementMode
        {
            get
            {
                return movementMode;
            }
        }

        public int LeftJumpCount
        {
            get { return leftJumpCount; }
        }

        public bool IsCrouching
        {
            get
            {
                return isCrouching;
            }
        }
    
        public bool IsOnStableGround
        {
            get
            {
                return groundInfo.isStableGround;
            }
        }
    
        public bool IsWalking
        {
            get
            {
                return movementMode == MovementMode.Walking;
            }
        }
    
        public bool IsFalling
        {
            get
            {
                return movementMode == MovementMode.Falling;
            }
        }
    
        public bool IsFallingUp
        {
            get
            {
                return movementMode == MovementMode.Falling && Vector3.Dot(velocity, characterUp) > 0;
            }
        }
        
        public bool IsFallingDown
        {
            get
            {
                return movementMode == MovementMode.Falling && Vector3.Dot(velocity, characterUp) <= 0;
            }
        }

        public bool IsSwimming
        {
            get
            {
                return movementMode == MovementMode.Swimming;
            }
        }
    
        public bool IsFlying
        {
            get
            {
                return movementMode == MovementMode.Flying;
            }
        }

        public GroundInfo GroundInfo
        {
            get
            {
                return groundInfo;
            }
        }
    
        public WaterInfo WaterInfo
        {
            get
            {
                return waterInfo;
            }
        }
    
        protected override void Awake()
        {
            base.Awake();
            capsuleCollider = GetComponent<CapsuleCollider>();
            cachedTransform = GetComponent<Transform>();
            cachedRigidbody = GetComponent<Rigidbody>();
            raycastHitCache = new RaycastHit[MaxCacheCount];
            colliderCache = new Collider[MaxCacheCount];
            ignoreColliderCache = new Collider[MaxCacheCount];
            collisionResultCache = new CollisionResult[MaxCacheCount];
            slopLimitZ = Mathf.Cos(slopLimit * Mathf.Deg2Rad);
            InitialRigidbody();
            IgnoreOnewayPlatformCollision();
            CalculateCapsuleInfos();
            SaveOriginCapsuleInfos();
        }
    
        private void Start()
        {
            SetMovementMode(defaultMovementMode, force: true);
        }
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            capsuleCollider = GetComponent<CapsuleCollider>();
            slopLimitZ = Mathf.Cos(slopLimit * Mathf.Deg2Rad);
            crouchedHeight = Mathf.Clamp(crouchedHeight, capsuleCollider.radius * 2, capsuleCollider.height);
            maxLedgeDistance = Mathf.Clamp(maxLedgeDistance, 0, capsuleCollider.radius);
        }
#endif
    
        private void InitialRigidbody()
        {
            cachedRigidbody.mass = mass;
            cachedRigidbody.drag = 0;
            cachedRigidbody.angularDrag = 0;
            cachedRigidbody.useGravity = false;
            cachedRigidbody.isKinematic = true;
        }
    
        private void CalculateCapsuleInfos()
        {
            capsuleCenter = capsuleCollider.center;
            capsuleRadius = capsuleCollider.radius;
            capsuleHeight = capsuleCollider.height;
            
            var halfHeight = capsuleHeight * 0.5f;
            capsuleBottom = new Vector3(capsuleCenter.x, capsuleCenter.y - halfHeight, capsuleCenter.z);
            capsuleBottomHemi = new Vector3(capsuleBottom.x, capsuleBottom.y + capsuleRadius, capsuleBottom.z);
            capsuleTop = new Vector3(capsuleCenter.x, capsuleCenter.y + halfHeight, capsuleCenter.z);
            capsuleTopHemi = new Vector3(capsuleTop.x, capsuleTop.y - capsuleRadius, capsuleTop.z);
        }
    
        private void SaveOriginCapsuleInfos()
        {
            originCapsuleRadius = capsuleRadius;
            originCapsuleHeight = capsuleHeight;
        }
    
        public override void Move(float deltaTime)
        {
    #if UNITY_EDITOR
            var lossyScale = transform.lossyScale;
            if (!Mathf.Approximately(lossyScale.x, 1) || !Mathf.Approximately(lossyScale.y, 1) || !Mathf.Approximately(lossyScale.z, 1))
            {
                Debug.LogError("Character's lossy scale is not (1,1,1). This is not allowed. Make sure the character's transform and all of its parents have a (1,1,1) scale.", gameObject);
            }
    #endif
            
            UpdateCachedFields();
            ValidateMovementMode();
            UpdateRotation(deltaTime);
            UpdateVelocity(deltaTime);
            PlatformMovement(deltaTime);
            ResolveOverlaps();
            PerformMovement(deltaTime);
            ProbeGround();
            UpdatePlatform();
            ResolveDynamicCollisions();
            UpdateTimers(deltaTime);
            SetPositionAndRotation(updatedPosition, updatedRotation);
            //ConsumeInputVector();
        }
    
        private void UpdateCachedFields()
        {
            updatedPosition = cachedTransform.position;
            updatedRotation = cachedTransform.rotation;
            UpdateCharacterDirection();
            collisionResultCount = 0;
            isMovementHitGround = false;
        }
    
        private void UpdateCharacterDirection()
        {
            characterUp = updatedRotation * Vector3.up;
            characterDown = -characterUp;
        }
    
        private void ValidateMovementMode()
        {
            var mode = movementMode;
            if (mode == MovementMode.Swimming && !IsInWater())
            {
                mode = MovementMode.Falling;
            }
    
            if (mode != MovementMode.Swimming && IsInWater())
            {
                mode = MovementMode.Swimming;
            }
    
            if (mode == MovementMode.Walking && !groundInfo.isStableGround)
            {
                mode = MovementMode.Falling;
            }
    
            if (mode == MovementMode.Falling && groundInfo.isStableGround)
            {
                mode = MovementMode.Walking;
            }
    
            SetMovementMode(mode);
        }
        
        private void UpdateRotation(float deltaTime)
        {
            var dirty = false;
            if (rotationMode == RotationMode.OrientToMovement)
            {
                var direction = Vector3.ProjectOnPlane(GetPendingInputVector(), characterUp);
                if (Math.IsNotZero(direction))
                {
                    var lookRotation = Quaternion.LookRotation(direction, characterUp);
                    updatedRotation = Quaternion.Slerp(updatedRotation, lookRotation, deltaTime * rotateSpeed * Mathf.Deg2Rad);
                    dirty = true;
                }
            }
            else if (rotationMode == RotationMode.OrientToController)
            {
                var direction = Vector3.ProjectOnPlane(GetControllerRotation() * Vector3.forward, characterUp);
                var lookRotation = Quaternion.LookRotation(direction, characterUp);
                updatedRotation = Quaternion.Slerp(updatedRotation, lookRotation, deltaTime * rotateSpeed * Mathf.Deg2Rad);
                dirty = true;
            }
    
            if (Math.IsNotZero(gravity))
            {
                updatedRotation = Quaternion.FromToRotation(characterUp, -gravity) * updatedRotation;
                dirty = true;
            }

            if (dirty)
            {
                UpdateCharacterDirection();
            }
        }
    
        private void UpdateVelocity(float deltaTime)
        {
            if (hasPendingVelocity)
            {
                velocity = pendingVelocity;
            }
            else
            {
                velocity += pendingForces * deltaTime;
                velocity += pendingImpulses;
            }
   
            ClearAccumulatedForces();
            velocity = ConstrainVectorToPlane(velocity);
        }
    
        private void ResolveOverlaps()
        {
            var iteration = 0;
            while (iteration < MaxOverlapsIteration)
            {
                var num = OverlapTest(updatedPosition, updatedRotation);
                if (num == 0)
                {
                    break;
                }
    
                for (var i = 0; i < num; i++)
                {
                    var overlapCollider = colliderCache[i];
                    if (!enablePhysicsInteraction)
                    {
                        var attachedRigidbody = overlapCollider.attachedRigidbody;
                        if (attachedRigidbody != null && !attachedRigidbody.isKinematic)
                        {
                            continue;
                        }
                    }
                    
                    var overlapTransform = overlapCollider.transform;
                    if (Physics.ComputePenetration(capsuleCollider, updatedPosition, updatedRotation, overlapCollider, overlapTransform.position, overlapTransform.rotation, out var direction, out var distance))
                    {
                        direction = ConstrainDirectionToPlane(direction);
                        var isStable = IsStableGround(direction);
                        var impactNormal = ComputeObstructionNormal(direction, isStable);
                        updatedPosition += impactNormal * (distance + ContactOffset);
                        
                        if (CanAddCollisionResult())
                        {
                            var point = ComputeOverlapHitPoint(updatedPosition, updatedRotation, direction);
                            var collisionResult = new CollisionResult
                            {
                                collider = overlapCollider,
                                normal = direction,
                                point = point,
                                isStable = isStable,
                                velocity = velocity,
                                otherVelocity = GetRigidbodyVelocity(overlapCollider.attachedRigidbody, point)
                            };
    
                            AddCollisionResult(in collisionResult);
                        }
                        
                        break;
                    }
                }
    
                iteration += 1;
            }
        }
    
        private void PlatformMovement(float deltaTime)
        {
            if (groundInfo.platform == null)
            {
                groundInfo.velocity = Vector3.zero;
            }
            else
            {
                var platformTransform = groundInfo.platform.transform;
                var position = platformTransform.TransformPoint(groundInfo.localPosition);
                groundInfo.velocity = (position - groundInfo.point) / deltaTime;
    
                if (impartPlatformRotation)
                {
                    var deltaRotation = Quaternion.Inverse(groundInfo.rotation) * platformTransform.rotation;
                    if (deltaRotation != Quaternion.identity)
                    {
                        var forward = deltaRotation * (updatedRotation * Vector3.forward);
                        forward = Vector3.ProjectOnPlane(forward, characterUp);
                        updatedRotation = Quaternion.LookRotation(forward, characterUp);
                    }
                }
            }
    
            if (impartPlatformMovement)
            {
                if (Math.IsNotZero(groundInfo.velocity))
                {
                    if (fastPlatformMove)
                    {
                        updatedPosition += ConstrainVectorToPlane(groundInfo.velocity * deltaTime);
                    }
                    else
                    {
                        PerformMovement(ref groundInfo.velocity, deltaTime);
                    }
                }
            }
    
            if (impartPlatformVelocity)
            {
                var impartedPlatformVelocity = Vector3.zero;
                if (prevGroundInfo.platform != null && groundInfo.platform != prevGroundInfo.platform)
                {
                    impartedPlatformVelocity -= groundInfo.velocity;
                    impartedPlatformVelocity += prevGroundInfo.velocity;
                }
    
                if (prevGroundInfo.platform == null && groundInfo.platform)
                {
                    impartedPlatformVelocity -= groundInfo.velocity;
                }

                if (Math.IsNotZero(impartedPlatformVelocity))
                {
                    velocity += ConstrainVectorToPlane(impartedPlatformVelocity);
                }
            }
        }
    
        private void PerformMovement(float deltaTime)
        {
            switch (movementMode)
            {
                case MovementMode.Walking:
                    WalkingMovement(deltaTime);
                    break;
                case MovementMode.Falling:
                    FallingMovement(deltaTime);
                    break;
                case MovementMode.Swimming:
                    SwimmingMovement(deltaTime);
                    break;
                case MovementMode.Flying:
                    FlyingMovement(deltaTime);
                    break;
                case MovementMode.Custom:
                    CustomMovement(deltaTime);
                    break;
                default:
                    Debug.LogError($"not implemented MovementMode {movementMode}");
                    break;
            }
        }
    
        private void WalkingMovement(float deltaTime)
        {
            var maxSpeed = isCrouching ? maxWalkSpeedCrouched : maxWalkSpeed;
            GroundMovement(groundFriction, maxAcceleration, walkingDeceleration, maxSpeed, deltaTime, false);
        }
    
        private void FallingMovement(float deltaTime)
        {
            // var verticalVelocity = Vector3.Project(velocity, characterUp);
            // var lateralVelocity = velocity - verticalVelocity;
            // var desiredLateralVelocity = GetPendingInputVector(characterUp, maxWalkSpeed);
            // if (groundInfo.isOnGround)
            // {
            //     var verticalDot = Vector3.Dot(verticalVelocity, characterUp);
            //     if ((verticalDot < 0 || Math.IsZero(verticalDot)) && Vector3.Dot(desiredLateralVelocity, groundInfo.normal) < 0)
            //     {
            //         var normal = Vector3.Normalize(Vector3.ProjectOnPlane(groundInfo.normal, characterUp));
            //         desiredLateralVelocity = Vector3.ProjectOnPlane(desiredLateralVelocity, normal);
            //     }
            // }
            //
            // lateralVelocity = CalcVelocity(lateralVelocity, desiredLateralVelocity, maxWalkSpeed, fallingLateralFriction, maxAcceleration * airControl, fallingDeceleration, deltaTime, false);
            // verticalVelocity = ApplyGravity(verticalVelocity, CheckEnableGravity() ? gravity : Vector3.zero, maxFallSpeed, fallingFriction, deltaTime, true);
            //
            // velocity = verticalVelocity + lateralVelocity;
            // PerformMovement(ref velocity, deltaTime);

            var lateralVelocity = CalcAirLateralVelocity(fallingLateralFriction, maxAcceleration * airControl, fallingDeceleration, maxWalkSpeed, deltaTime, false);
            var verticalVelocity = CalcAirVerticalVelocity(fallingFriction, maxFallSpeed, CheckEnableGravity() ? 1 : 0, deltaTime, true);
            velocity = lateralVelocity + verticalVelocity;
            PerformMovement(ref velocity, deltaTime);
        }
    
        private void SwimmingMovement(float deltaTime)
        {
            ProbeWater();
            var friction = GetPhysicsVolume().GetFriction();
            if (groundInfo.isStableGround)
            {
                GroundMovement(friction, maxAcceleration, swimmingDeceleration, maxWaterWalkSpeed, deltaTime, true);
            }
            else
            {
                // var verticalVelocity = Vector3.Project(velocity, characterUp);
                // var lateralVelocity = velocity - verticalVelocity;
                // var desiredLateralVelocity = GetPendingInputVector(characterUp, maxSwimmingSpeed);
                // if (groundInfo.isOnGround)
                // {
                //     var verticalDot = Vector3.Dot(verticalVelocity, characterUp);
                //     if ((verticalDot < 0 || Math.IsZero(verticalDot)) && Vector3.Dot(desiredLateralVelocity, groundInfo.normal) < 0)
                //     {
                //         var normal = Vector3.Normalize(Vector3.ProjectOnPlane(groundInfo.normal, characterUp));
                //         desiredLateralVelocity = Vector3.ProjectOnPlane(desiredLateralVelocity, normal);
                //     }
                // }
                //
                // lateralVelocity = CalcVelocity(lateralVelocity, desiredLateralVelocity, maxSwimmingSpeed, friction, maxAcceleration, swimmingDeceleration, deltaTime, true);
                //
                // var gravityMultiplier = -waterBuoyancy * waterInfo.submergence;
                // if (CheckEnableGravity())
                // {
                //     gravityMultiplier += 1;
                // }
                //
                // verticalVelocity = ApplyGravity(verticalVelocity, gravity * gravityMultiplier, GetPhysicsVolume().GetMaxFallSpeed(), friction, deltaTime, true);
                // velocity = verticalVelocity + lateralVelocity;
                // PerformMovement(ref velocity, deltaTime);
                
                var lateralVelocity = CalcAirLateralVelocity(friction, maxAcceleration, maxSwimmingSpeed, maxSwimmingSpeed, deltaTime, true);
                
                var gravityMultiplier = -waterBuoyancy * waterInfo.submergence;
                if (CheckEnableGravity())
                {
                    gravityMultiplier += 1;
                }
                
                var verticalVelocity = CalcAirVerticalVelocity(friction, GetPhysicsVolume().GetMaxFallSpeed(), gravityMultiplier, deltaTime, true);
                velocity = lateralVelocity + verticalVelocity;
                PerformMovement(ref velocity, deltaTime);
            }
        }
    
        private float ImmersionDepth()
        {
            if (!IsInWater())
            {
                return 0;
            }
    
            var topPosition = cachedTransform.position + characterUp * capsuleHeight;
            if (waterInfo.collider.Raycast(new Ray(topPosition, characterDown), out var hit, capsuleHeight))
            {
                return 1 - hit.distance / capsuleHeight;
            }
    
            return 1;
        }
        
        private void ProbeWater()
        {
            waterInfo.prevSubmergence = waterInfo.submergence;
            waterInfo.submergence = ImmersionDepth();
            if (waterInfo.submergence > 0)
            {
                if (waterInfo.submergence >= swimmingThreshold)
                {
                    ResetJumpCount();
                }
    
                var submergence = waterBuoyancy * waterInfo.submergence;
                if (submergence >= WaterBalanceBuoyancy)
                {
                    groundInfo.Clear();
                }
    
                if (forceNoGroundTimer <= 0 && waterBuoyancy > WaterBalanceBuoyancy && quickBalancing && submergence <= WaterBalanceBuoyancy && waterBuoyancy * waterInfo.prevSubmergence > WaterBalanceBuoyancy)
                {
                    velocity = Vector3.ProjectOnPlane(velocity, characterUp);
                }
            }
            // else
            // {
            //     if (groundInfo.isStableGround)
            //     {
            //         SetMovementMode(MovementMode.Walking);
            //     }
            //     else
            //     {
            //         SetMovementMode(MovementMode.Falling);
            //         if (IsFallingUp())
            //         {
            //             SetJumpCount(jumpCount - 1);
            //         }
            //     }
            // }
        }
    
        private void FlyingMovement(float deltaTime)
        {
            var desiredVelocity = GetPendingInputVector(maxFlySpeed);
            velocity = CalcVelocity(velocity, desiredVelocity, maxFlySpeed, flyingFriction, maxAcceleration, flyingDeceleration, deltaTime, true);
            PerformMovement(ref velocity, deltaTime);
        }
    
        private void CustomMovement(float deltaTime)
        {
            
        }
    
        private void GroundMovement(float friction, float acceleration, float deceleration, float maxSpeed, float deltaTime, bool applyFluid)
        {
            var desiredVelocity = GetPendingInputVector(characterUp, maxSpeed);
            velocity = CalcVelocity(velocity, desiredVelocity, maxSpeed, friction, acceleration, deceleration, deltaTime, applyFluid);
            velocity = Math.GetTangent(velocity, groundInfo.normal, characterUp) * Vector3.Magnitude(velocity);
            PerformMovement(ref velocity, deltaTime);
        }

        private void AirMovement(float friction, float lateralFriction, float acceleration, float deceleration, float maxSpeed, float gravityMultiplier, float deltaTime, bool applyFluid)
        {
            var verticalVelocity = Vector3.Project(velocity, characterUp);
            var planarVelocity = velocity - verticalVelocity;
            var desiredPlanarVelocity = GetPendingInputVector(characterUp, maxSpeed);
            if (groundInfo.isOnGround)
            {
                var verticalDot = Vector3.Dot(verticalVelocity, characterUp);
                if ((verticalDot < 0 || Math.IsZero(verticalDot)) && Vector3.Dot(desiredPlanarVelocity, groundInfo.normal) < 0)
                {
                    var normal = Vector3.Normalize(Vector3.ProjectOnPlane(groundInfo.normal, characterUp));
                    desiredPlanarVelocity = Vector3.ProjectOnPlane(desiredPlanarVelocity, normal);
                }
            }
            
            planarVelocity = CalcVelocity(planarVelocity, desiredPlanarVelocity, maxSpeed, lateralFriction, acceleration, deceleration, deltaTime, applyFluid);
            verticalVelocity = ApplyGravity(verticalVelocity, gravity * gravityMultiplier, maxFallSpeed, friction, deltaTime, true);

            velocity = verticalVelocity + planarVelocity;
            PerformMovement(ref velocity, deltaTime);
        }

        private Vector3 CalcAirLateralVelocity(float friction, float acceleration, float deceleration, float maxSpeed, float deltaTime, bool applyFluid)
        {
            var verticalVelocity = Vector3.Project(velocity, characterUp);
            var planarVelocity = velocity - verticalVelocity;
            var desiredPlanarVelocity = GetPendingInputVector(characterUp, maxSpeed);
            if (groundInfo.isOnGround && Vector3.Dot(desiredPlanarVelocity, groundInfo.normal) < 0)
            {
                var verticalDot = Vector3.Dot(verticalVelocity, characterUp);
                if (verticalDot < 0 || Math.IsZero(verticalDot))
                {
                    var normal = Vector3.Normalize(Vector3.ProjectOnPlane(groundInfo.normal, characterUp));
                    desiredPlanarVelocity = Vector3.ProjectOnPlane(desiredPlanarVelocity, normal);
                }
            }
            
            return CalcVelocity(planarVelocity, desiredPlanarVelocity, maxSpeed, friction, acceleration, deceleration, deltaTime, applyFluid);
        }

        private Vector3 CalcAirVerticalVelocity(float friction, float maxSpeed, float gravityMultiplier, float deltaTime, bool applyFluid)
        {
            var verticalVelocity = Vector3.Project(velocity, characterUp);
            return ApplyGravity(verticalVelocity, gravity * gravityMultiplier, maxSpeed, friction, deltaTime, applyFluid);
        }
    
        private void PerformMovement(ref Vector3 performVelocity, float deltaTime)
        {
            if (Math.IsZero(performVelocity))
            {
                return;
            }

            performVelocity = ConstrainVectorToPlane(performVelocity);
            
            var slideIteration = 0;
            var prevNormal = Vector3.zero;
            var inputVelocity = performVelocity;
            for (var i = 0; i < collisionResultCount; i++)
            {
                var collisionResult = collisionResultCache[i];
                if (Vector3.Dot(collisionResult.normal, performVelocity) < 0)
                {
                    var isStable = IsStableGround(collisionResult.normal);
                    performVelocity = SlideAlongSurface(ref slideIteration, inputVelocity, performVelocity, collisionResult.normal, isStable, ref prevNormal);
                }
            }
    
            var remainingDistance = Vector3.Magnitude(performVelocity) * deltaTime;
            const float collisionOffset = ContactOffset * 2;
            var iteration = 0;
            while (iteration < MaxCollisionsIteration && remainingDistance > 0)
            {
                var distanceSqr = Vector3.SqrMagnitude(performVelocity);
                if (Math.IsZero(distanceSqr))
                {
                    break;
                }
    
                var direction = performVelocity / Mathf.Sqrt(distanceSqr);
                var isHit = CollisionSweep(updatedPosition, updatedRotation, direction, remainingDistance, out var hit);
                if (!isHit)
                {
                    break;
                }
    
                var validHit = true;
                var movementDistance = Mathf.Max(0, hit.distance - collisionOffset);
                if (movementDistance > 0)
                {
                    var movementPosition = direction * movementDistance;
                    updatedPosition += movementPosition;
                    remainingDistance -= movementDistance;
                }
    
                if (CheckIsOnewayPlatform(hit.collider))
                {
                    var bottomCenter = updatedPosition + updatedRotation * capsuleBottomHemi;
                    if (!CheckIsValidOnewayPlatform(hit, bottomCenter))
                    {
                        AddIgnoreCollider(hit.collider);
                        validHit = false;
                    }
                }
    
                if (validHit)
                {
                    bool isStable;
                    if (Vector3.Dot(hit.normal, characterUp) > 0)
                    {
                        isMovementHitGround = true;
                        if (!canStandingOnCharacter && CheckIsCharacter(hit.collider))
                        {
                            isStable = false;
                        }
                        else
                        {
                            DetectLedge(hit, updatedPosition, out var outInfo);
                            isStable = outInfo.isStable;
                        }
                    }
                    else
                    {
                        isStable = false;
                    }
                    
                    if (!isStable && groundInfo.isStableGround)
                    {
                        if (CheckStepUp() && StepUp(updatedPosition, updatedRotation, remainingDistance * direction, out var stepPosition))
                        {
                            isMovementHitGround = true;
                            updatedPosition = stepPosition;
                            remainingDistance = 0;
                            break;
                        }
                    }
    
                    var velocityBeforeCompute = performVelocity;
                    performVelocity = SlideAlongSurface(ref slideIteration, inputVelocity, performVelocity, hit.normal, isStable, ref prevNormal);
                    remainingDistance *= Vector3.Magnitude(performVelocity) / Vector3.Magnitude(velocityBeforeCompute);
    
                    if (CanAddCollisionResult())
                    {
                        var collisionResult = new CollisionResult
                        {
                            collider = hit.collider,
                            normal = hit.normal,
                            point = hit.point,
                            isStable = isStable,
                            velocity = velocityBeforeCompute,
                            otherVelocity = GetRigidbodyVelocity(hit.collider.attachedRigidbody, hit.point)
                        };
                        
                        AddCollisionResult(collisionResult);
                    }
                }
    
                ++iteration;
            }
    
            if (iteration == MaxCollisionsIteration)
            {
                Debug.LogWarning("Max Iteration");
                remainingDistance = 0;
            }
    
            ignoreColliderCount = 0;
            if (remainingDistance > 0)
            {
                updatedPosition += Vector3.Normalize(performVelocity) * remainingDistance;
            }
        }
    
        private void ProbeGround()
        {
            prevGroundInfo = groundInfo;
            if (!groundInfo.isStableGround && !isMovementHitGround)
            {
                groundInfo.Clear();
                return;
            }
    
            FindGround(ref updatedPosition, updatedRotation, out groundInfo);
            if (groundInfo.isStableGround)
            {
                velocity = Vector3.Normalize(Vector3.ProjectOnPlane(velocity, characterUp)) * Vector3.Magnitude(velocity);
            }
        }
    
        private void UpdatePlatform()
        {
            if (!groundInfo.isStableGround)
            {
                return;
            }
            
            groundInfo.platform = groundInfo.collider.attachedRigidbody;
            if (groundInfo.platform == null)
            {
                return;
            }
            
            var platformTransform = groundInfo.platform.transform;
            groundInfo.localPosition = platformTransform.InverseTransformPoint(groundInfo.point);
            groundInfo.rotation = platformTransform.rotation;
        }
    
        private void ResolveDynamicCollisions()
        {
            if (!enablePhysicsInteraction)
            {
                return;
            }
    
            for (var i = 0; i < collisionResultCount; i++)
            {
                var collisionResult = collisionResultCache[i];
                if (collisionResult.isStable)
                {
                    continue;
                }
    
                var otherRigidbody = collisionResult.collider.attachedRigidbody;
                if (otherRigidbody == null)
                {
                    continue;
                }
    
                ComputeDynamicCollisionResponse(in collisionResult, out var thisImpulse, out var otherImpulse);
                
                AddForce(thisImpulse, ForceMode.VelocityChange);
                if (otherRigidbody.TryGetComponent(out CharacterMovement otherMovement))
                {
                    otherMovement.AddForce(otherImpulse * pushForceScale, ForceMode.VelocityChange);
                }
                else if (!otherRigidbody.isKinematic)
                {
                    otherRigidbody.AddForceAtPosition(otherImpulse * pushForceScale, collisionResult.point, ForceMode.VelocityChange);
                }
            }
    
            if (applyStandingDownwardForce && groundInfo.platform != null && !groundInfo.platform.isKinematic)
            {
                groundInfo.platform.AddForceAtPosition(mass * standingDownwardForceScale * gravity, groundInfo.point);
            }
        }
    
        private void UpdateTimers(float deltaTime)
        {
            if (forceNoGroundTimer > 0)
            {
                forceNoGroundTimer -= deltaTime;
            }
        }
    
        private void ComputeDynamicCollisionResponse(in CollisionResult collisionResult, out Vector3 thisImpulse, out Vector3 otherImpulse)
        {
            thisImpulse = Vector3.zero;
            otherImpulse = Vector3.zero;
            
            var massRatio = 0f;
            var otherRigidbody = collisionResult.collider.attachedRigidbody;
            if (!otherRigidbody.isKinematic)
            {
                var totalMass = mass + otherRigidbody.mass;
                if (totalMass > 0)
                {
                    massRatio = mass / totalMass;
                }
            }
            else if (otherRigidbody.TryGetComponent(out CharacterMovement movement))
            {
                var totalMass = mass + movement.mass;
                if (totalMass > 0)
                {
                    massRatio = mass / totalMass;
                }
            }
    
            var velocityDotNormal = Vector3.Dot(collisionResult.velocity, collisionResult.normal);
            var otherVelocityDotNormal = Vector3.Dot(collisionResult.otherVelocity, collisionResult.normal);
            if (velocityDotNormal < 0)
            {
                thisImpulse += velocityDotNormal * collisionResult.normal;
            }
    
            if (otherVelocityDotNormal > velocityDotNormal)
            {
                var relVel = (otherVelocityDotNormal - velocityDotNormal) * collisionResult.normal;
                thisImpulse += relVel * (1 - massRatio);
                otherImpulse -= relVel * massRatio;
            }
        }
    
        private void DetectLedge(in RaycastHit hitInfo, Vector3 position, out LedgeInfo outInfo)
        {
            outInfo = new LedgeInfo
            {
                isStable = IsStableGround(hitInfo.normal),
                normal = hitInfo.normal
            };
    
            if (Vector3.Dot(hitInfo.normal, characterUp) <= 0)
            {
                return;
            }
    
            var hitDirection = Vector3.Normalize(Vector3.ProjectOnPlane(hitInfo.normal, characterUp));
            if (Math.IsNotZero(hitDirection))
            {
                var innerPosition = hitInfo.point + hitDirection * DetectLedgeOffset;
                var outerPosition = hitInfo.point - hitDirection * DetectLedgeOffset;
                var distance = Mathf.Max(capsuleRadius, stepOffset);
                var innerStable = CollisionRaycast(innerPosition, characterDown, distance, out var innerHit) && IsStableGround(innerHit.normal);
                var outerStable = CollisionRaycast(outerPosition, characterDown, distance, out var outerHit) && IsStableGround(outerHit.normal);
                if (innerStable != outerStable)
                {
                    if (outerStable)
                    {
                        outInfo.normal = outerHit.normal;
                        outInfo.ledgeDistance = Vector3.Magnitude(Vector3.ProjectOnPlane(hitInfo.point - position, characterUp));
                        outInfo.isInLedge = outInfo.ledgeDistance <= Mathf.Min(maxLedgeDistance, capsuleRadius);
                        outInfo.isStable |= outInfo.isInLedge;
                    }
                    else
                    {
                        outInfo.normal = innerHit.normal;
                    }
    
                    var right = Vector3.Cross(outInfo.normal, hitInfo.normal);
                    var forward = Vector3.Cross(right, outInfo.normal);
                    outInfo.ledgeDirection = Vector3.Normalize(Vector3.ProjectOnPlane(forward, characterUp));
                }
                else if (innerStable)
                {
                    outInfo.isStable = true;
                }
                else
                {
                    outInfo.isStable = false;
                }
            }
        }
    
        private bool CheckStepUp()
        {
            return !isCrouching;
        }
    
        private bool StepUp(Vector3 position, Quaternion rotation, Vector3 displacement, out Vector3 stepPosition)
        {
            stepPosition = position;
            var groundDistance = groundInfo.distance;
            var stepUpHeight = stepOffset - groundDistance;
            if (stepUpHeight <= 0)
            {
                return false;
            }
    
            var groundY = Vector3.Dot(position, characterUp) - groundDistance;
            var sweepDirection = characterUp;
            var sweepDistance = stepUpHeight;
            var isHit = CollisionSweepTest(stepPosition, rotation, sweepDirection, sweepDistance, out var hit);
            if (isHit)
            {
                if (hit.distance == 0)
                {
                    return false;
                }
                
                stepPosition += sweepDirection * hit.distance;
            }
            else
            {
                stepPosition += sweepDirection * sweepDistance;
            }
    
            var displacement2D = Vector3.ProjectOnPlane(displacement, characterUp);
            sweepDirection = Vector3.Normalize(displacement2D);
            sweepDistance = Vector3.Magnitude(displacement) + ContactOffset * 2;
            isHit = CollisionSweepTest(stepPosition, rotation, sweepDirection, sweepDistance, out hit);
            
            if (isHit)
            {
                if (hit.distance == 0)
                {
                    return false;
                }
                
                stepPosition += sweepDirection * hit.distance;
            }
            else
            {
                stepPosition += sweepDirection * sweepDistance;
            }
    
            sweepDirection = characterDown;
            sweepDistance = stepOffset + ContactOffset;
            isHit = CollisionSweepTest(stepPosition, rotation, sweepDirection, sweepDistance, out hit);
            if (isHit)
            {
                if (hit.distance <= ContactOffset)
                {
                    return false;
                }
                
                if (Vector3.Dot(hit.point, characterUp) - groundY > stepOffset)
                {
                    return false;
                }
                
                stepPosition += sweepDirection * (hit.distance - ContactOffset);
            }
            else
            {
                return false;   
            }
    
            DetectLedge(hit, stepPosition, out var ledge);
            if (!ledge.isStable)
            {
                return false;
            }
            
            if (OverlapTest(stepPosition, rotation) > 0)
            {
                return false;
            }
            
            return true;
        }
    
        private static Vector3 CalcVelocity(Vector3 velocity, Vector3 desiredVelocity, float maxSpeed, float friction, float acceleration, float deceleration, float deltaTime, bool applyFluid)
        {
            var desiredSpeed = Vector3.SqrMagnitude(desiredVelocity);
            
            Vector3 desiredMoveDirection;
            Vector3 requestedAcceleration;
            if (Math.IsNotZero(desiredSpeed))
            {
                desiredSpeed = Mathf.Sqrt(desiredSpeed);
                desiredMoveDirection = desiredVelocity / desiredSpeed;
                if (maxSpeed > 0)
                {
                    requestedAcceleration = acceleration * Mathf.Clamp01(desiredSpeed / maxSpeed) * desiredMoveDirection;
                }
                else
                {
                    requestedAcceleration = Vector3.zero;
                }
            }
            else
            {
                desiredSpeed = 0;
                desiredMoveDirection = Vector3.zero;
                requestedAcceleration = Vector3.zero;
            }
    
            var isZeroAcceleration = Math.IsZero(requestedAcceleration);
            var isVelocityOverMax = Vector3.Magnitude(velocity) > desiredSpeed * 1.01f;
            if (isZeroAcceleration || isVelocityOverMax)
            {
                var isZeroFriction = friction == 0;
                var isZeroBraking = deceleration == 0;
                if (!isZeroFriction || !isZeroBraking)
                {
                    var oldVelocity = velocity;
                    var requestedDeceleration = isZeroBraking ? Vector3.zero : -deceleration * Vector3.Normalize(velocity);
                    velocity += (-friction * velocity + requestedDeceleration) * deltaTime;
                    if (Vector3.Dot(oldVelocity, velocity) <= 0)
                    {
                        velocity = Vector3.zero;
                    }
    
                    var speedSqr = Vector3.SqrMagnitude(velocity);
                    if (speedSqr <= 0.00001f || !isZeroBraking && speedSqr <= 0.01f)
                    {
                        velocity = Vector3.zero;
                    }
                    
                    if (isVelocityOverMax && Vector3.SqrMagnitude(velocity) < desiredSpeed * desiredSpeed && Vector3.Dot(requestedAcceleration, oldVelocity) > 0)
                    {
                        velocity = Vector3.Normalize(oldVelocity) * desiredSpeed;
                    }   
                }
            }
            else
            {
                velocity += (desiredMoveDirection * Vector3.Magnitude(velocity) - velocity) * Mathf.Min(friction * deltaTime, 1);
            }
    
            if (applyFluid)
            {
                velocity *= 1 - Mathf.Min(friction * deltaTime, 1);
            }
    
            if (!isZeroAcceleration)
            {
                var newMaxSpeed = Mathf.Max(Vector3.Magnitude(velocity), desiredSpeed);
                velocity += requestedAcceleration * deltaTime;
                velocity = Vector3.ClampMagnitude(velocity, newMaxSpeed);
            }
    
            return velocity;
        }

        private static Vector3 ApplyGravity(Vector3 velocity, Vector3 gravity, float maxSpeed, float friction, float deltaTime, bool applyFluid)
        {
            var speed = Vector3.Magnitude(velocity);
            var acceleration = maxSpeed > 0 ? gravity : Vector3.zero;
            
            var isZeroAcceleration = Math.IsZero(acceleration);
            var isVelocityOverMax = speed > maxSpeed * 1.01f;
            var isDeceleration = isZeroAcceleration || isVelocityOverMax;
            if (isDeceleration)
            {
                var isZeroFriction = friction == 0;
                var isZeroBraking = Math.IsZero(gravity);
                if (!isZeroFriction || !isZeroBraking)
                {
                    var oldVelocity = velocity;
                    velocity -= (friction * velocity + gravity) * deltaTime;
                    if (Vector3.Dot(oldVelocity, velocity) <= 0)
                    {
                        velocity = Vector3.zero;
                    }

                    var speedSqr = Vector3.SqrMagnitude(velocity);
                    if (speedSqr <= 0.00001f || !isZeroBraking && speedSqr <= 0.01f)
                    {
                        velocity = Vector3.zero;
                    }

                    if (isVelocityOverMax && Vector3.SqrMagnitude(velocity) < maxSpeed * maxSpeed)
                    {
                        velocity = Vector3.Normalize(oldVelocity) * maxSpeed;
                    }
                }
            }

            if (applyFluid)
            {
                velocity *= 1 - Mathf.Min(friction * deltaTime, 1);
            }

            if (!isDeceleration)
            {
                var newMaxSpeed = Mathf.Max(speed, maxSpeed);
                velocity += acceleration * deltaTime;
                velocity = Vector3.ClampMagnitude(velocity, newMaxSpeed);
            }

            return velocity;
        }
        
        private Vector3 SlideAlongSurface(ref int iteration, Vector3 inputSlide, Vector3 slide, Vector3 normal, bool stable, ref Vector3 prevNormal)
        {
            normal = ComputeObstructionNormal(normal, stable);
            if (stable && CheckGround())
            {
                slide = ComputeSlideVector(slide, normal, true);
            }
            else if (iteration == 0)
            {
                slide = ComputeSlideVector(slide, normal, stable);
                iteration += 1;
            }    
            else if (iteration == 1 && normal != prevNormal)
            {
                var crease = Vector3.Cross(prevNormal, normal);
                if (Vector3.Dot(prevNormal, normal) < 0)
                {
                    slide = Vector3.ProjectOnPlane(slide, crease);
                    iteration += 1;
                }
                else
                {
                    inputSlide = Vector3.ProjectOnPlane(inputSlide, crease);
                    var computeSlide = ComputeSlideVector(slide, normal, stable);
                    var computeSlideCrease = Vector3.ProjectOnPlane(computeSlide, crease);
                    if (Vector3.Dot(inputSlide, computeSlideCrease) <= 0)
                    {
                        slide = Vector3.ProjectOnPlane(slide, crease);
                        slide = ConstrainVectorToPlane(slide);
                        iteration += 1;
                    }
                    else
                    {
                        slide = computeSlide;
                    }
                }
            }
            else
            {
                slide = Vector3.zero;
            }
    
            prevNormal = normal;
            return slide;
        }
        
        private Vector3 ComputeObstructionNormal(Vector3 normal, bool stable)
        {
            if (groundInfo.isStableGround && CheckGround() && !stable)
            {
                var obstructionNormal = Vector3.Normalize(Vector3.Cross(Vector3.Cross(groundInfo.normal, normal), characterUp));
                if (Math.IsZero(obstructionNormal))
                {
                    obstructionNormal = normal;
                }
    
                return obstructionNormal;
            }
    
            return normal;
        }
    
        private Vector3 ComputeSlideVector(Vector3 slide, Vector3 normal, bool stable)
        {
            if (groundInfo.isStableGround)
            {
                if (stable)
                {
                    slide = Math.GetTangent(slide, normal, characterUp) * Vector3.Magnitude(slide);
                }
                else
                {
                    var hitRight = Vector3.Cross(normal, groundInfo.normal);
                    var hitUp = Vector3.Cross(hitRight, normal);
                    slide = Math.GetTangent(slide, hitUp, characterUp) * Vector3.Magnitude(slide);
                    slide = Vector3.ProjectOnPlane(slide, normal);
                }
            }
            else
            {
                if (stable)
                {
                    slide = Vector3.ProjectOnPlane(slide, characterUp);
                    slide = Math.GetTangent(slide, normal, characterUp) * Vector3.Magnitude(slide);
                }
                else
                {
                    var result = Vector3.ProjectOnPlane(slide, normal);
                    if (movementMode == MovementMode.Falling)
                    {
                        result = HandleSlopeBoosting(result, slide, normal);
                    }
    
                    slide = result;
                } 
            }

            return ConstrainVectorToPlane(slide);
        }
    
        private Vector3 HandleSlopeBoosting(Vector3 slideResult, Vector3 displacement, Vector3 normal)
        {
            var yResult = Vector3.Dot(slideResult, characterUp);
            if (yResult > 0)
            {
                var yLimit = Vector3.Dot(displacement, characterUp);
                if (yResult > yLimit)
                {
                    var tangent = Vector3.Normalize(Vector3.Cross(normal, Vector3.Cross(characterUp, normal)));
                    var yTangent = Vector3.Project(slideResult, tangent);
                    var left = slideResult - yTangent;
                    if (yLimit > 0)
                    {
                        yTangent *= yLimit / yResult;
                        slideResult = yTangent + left;
                    }
                    else
                    {
                        slideResult = left;
                    }
                }
            }

            return slideResult;
        }
    
        private static Vector3 GetRigidbodyVelocity(Rigidbody rigidbody, Vector3 point)
        {
            if (rigidbody == null)
            {
                return Vector3.zero;
            }
    
            return rigidbody.TryGetComponent(out CharacterMovement movement) ? movement.velocity : rigidbody.GetPointVelocity(point);
        }
    
        private Vector3 ComputeOverlapHitPoint(Vector3 position, Quaternion rotation, Vector3 direction)
        {
            Vector3 center;
            var dot = Vector3.Dot(direction, characterUp);
            if (dot > 0)
            {
                center = capsuleBottomHemi;
            }
            else if (dot < 0)
            {
                center = capsuleTopHemi;
            }
            else
            {
                center = capsuleCenter;
            }
            
            return position + rotation * center - direction * capsuleRadius;
        }
        
        private bool CheckEnableGravity(bool ignoreZero = true)
        {
            var isEnable = useGravity && (movementMode == MovementMode.Walking || movementMode == MovementMode.Falling || movementMode == MovementMode.Swimming);
            if (isEnable && ignoreZero)
            {
                isEnable &= Math.IsNotZero(gravity);
            }
            
            return isEnable;
        }
    
        private bool IsStableGround(Vector3 normal)
        {
            return Vector3.Dot(normal, characterUp) >= slopLimitZ;
        }
        
        private void FindGround(ref Vector3 position, Quaternion rotation, out GroundInfo outInfo)
        {
            outInfo = new GroundInfo();
            if (!CheckGround())
            {
                return;
            }
    
            var isCollision = CollisionSweep(position, rotation, characterDown, capsuleRadius, out var hit);
            if (!isCollision)
            {
                return;
            }
            
            var validHit = true;
            if (!canStandingOnCharacter && CheckIsCharacter(hit.collider))
            {
                validHit = false;
            }
            else if (CheckIsOnewayPlatform(hit.collider))
            {
                var bottomCenter = position + rotation * capsuleBottomHemi;
                validHit = CheckIsValidOnewayPlatform(hit, bottomCenter);
            }
    
            if (validHit)
            {
                outInfo.SetFrom(hit);
                DetectLedge(hit, position, out var ledgeInfo);
                outInfo.SetLedgeInfo(ledgeInfo);
                if (outInfo.isStableGround && !outInfo.isInLedge)
                {
                    var snapDistance = hit.distance - ContactOffset;
                    position += characterDown * snapDistance;
                    outInfo.distance -= snapDistance;
                }
            }
        }
    
        private int OverlapTest(Vector3 position, Quaternion rotation)
        {
            var point1 = position + rotation * capsuleBottomHemi;
            var point2 = position + rotation * capsuleTopHemi;
            return OverlapTest(point1, point2, capsuleRadius);
        }
    
        private int OverlapTest(Vector3 point1, Vector3 point2, float radius)
        {
            var hitNum = Physics.OverlapCapsuleNonAlloc(point1, point2, radius, colliderCache, platformLayer.value, QueryTriggerInteraction.Ignore);
            var num = hitNum;
            for (var i = hitNum - 1; i >= 0; i--)
            {
                if (CheckIsOnewayPlatform(colliderCache[i]) || !CheckIsValidCollision(colliderCache[i]))
                {
                    num -= 1;
                    if (i < num)
                    {
                        colliderCache[i] = colliderCache[num];
                    }
                }
            }
            
            return num;
        }
    
        private bool CollisionSweep(Vector3 position, Quaternion rotation, Vector3 direction, float distance, out RaycastHit hit)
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
        
        private bool CollisionSweepTest(Vector3 position, Quaternion rotation, Vector3 direction, float distance, out RaycastHit hit)
        {
            var point1 = position + rotation * capsuleBottomHemi;
            var point2 = position + rotation * capsuleTopHemi;
            var num = Physics.CapsuleCastNonAlloc(point1, point2, capsuleRadius, direction, raycastHitCache, distance, platformLayer.value, QueryTriggerInteraction.Ignore);
            if (!FindClosestHitInfo(raycastHitCache, num, out hit, false))
            {
                return false;
            }
            
            return true;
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
        
        private bool MovementSweep(Vector3 position, Quaternion rotation, Vector3 direction, float distance, out RaycastHit hit)
        {
            var point1 = position + rotation * capsuleBottomHemi;
            var point2 = position + rotation * capsuleTopHemi;
            var num = Physics.CapsuleCastNonAlloc(point1, point2, capsuleRadius, direction, raycastHitCache, distance, platformLayer.value, QueryTriggerInteraction.Ignore);
    
            var find = false;
            hit = new RaycastHit();
            for (var i = 0; i < num; i++)
            {
                var h = raycastHitCache[i];
                TryIgnoreOnewayPlatformCollision(h.collider);
                if (!CheckIsValidCollision(h.collider))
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
    
        private bool FindClosestHitInfo(RaycastHit[] hits, int num, out RaycastHit hit, bool ignoreZeroDistance = true)
        {
            var find = false;
            hit = new RaycastHit();
            
            for (var i = 0; i < num; i++)
            {
                var h = hits[i];
                TryIgnoreOnewayPlatformCollision(h.collider);
                if (ignoreZeroDistance && h.distance == 0 || !CheckIsValidCollision(h.collider))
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
    
        private void AddIgnoreCollider(Collider c)
        {
            if (ignoreColliderCount < MaxCacheCount)
            {
                ignoreColliderCache[ignoreColliderCount] = c;
                ignoreColliderCount += 1;
            }
        }
        
        private bool CanAddCollisionResult()
        {
            return collisionResultCount < MaxCacheCount;
        }
    
        private void AddCollisionResult(in CollisionResult collisionResult)
        {
            // if (collisionResultCount >= MaxCacheCount)
            // {
            //     return;
            // }
    
            var attachedRigidbody = collisionResult.collider.attachedRigidbody;
            if (attachedRigidbody != null)
            {
                if (attachedRigidbody == groundInfo.platform)
                {
                    return;
                }
                
                for (var i = 0; i < collisionResultCount; i++)
                {
                    var collision = collisionResultCache[i];
                    if (collision.collider.attachedRigidbody == attachedRigidbody)
                    {
                        return;
                    }
                }
            }
    
            collisionResultCache[collisionResultCount] = collisionResult;
            collisionResultCount += 1;
        }
    
        private bool CheckIsValidCollision(Collider c)
        {
            if (c == capsuleCollider)
            {
                return false;
            }
    
            for (var i = 0; i < ignoreColliderCount; i++)
            {
                if (ignoreColliderCache[i] == c)
                {
                    return false;
                }
            }
            
            return true;
        }
    
        private bool CheckIsOnewayPlatform(Component component)
        {
            return onewayPlatformLayer.Contains(component.gameObject.layer);
        }
    
        private bool CheckIsValidOnewayPlatform(RaycastHit hit, Vector3 position)
        {
            if (hit.distance <= 0)
            {
                return false;
            }
            
            var arcZ = OnewayPlatformArc.DefaultSurfaceArcHalfZ;
            if (hit.collider.TryGetComponent(out OnewayPlatformArc onewayPlatformArc))
            {
                arcZ = onewayPlatformArc.GetSurfaceArcZ();
            }
    
            var direction = Vector3.Normalize(position - hit.point);
            return OnewayPlatformArc.CheckLandingArc(direction, characterUp, arcZ);
        }
    
        private void IgnoreOnewayPlatformCollision()
        {
            if (((int)onewayPlatformIgnoreCollisionMode & (int)IgnoreCollisionMode.Layer) == 0)
            {
                return;
            }
            
            var characterLayerBits = characterLayer.GetBits();
            var onewayPlatformLayerBits = onewayPlatformLayer.GetBits();
    
            for (var i = 0; i < characterLayerBits.Length; i++)
            {
                var bit1 = characterLayerBits[i];
                for (var j = 0; j < onewayPlatformLayerBits.Length; j++)
                {
                    var bit2 = onewayPlatformLayerBits[j];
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

        private bool CheckIsCharacter(Component component)
        {
            return characterLayer.Contains(component.gameObject.layer);
        }
        
        public void SetPosition(Vector3 position, bool updateGround)
        {
            if (updateGround)
            {
                FindGround(ref position, cachedTransform.rotation, out groundInfo);
                UpdatePlatform();
            }
            
            cachedRigidbody.position = position;
            cachedTransform.position = position;
        }
    
        public void SetPositionAndRotation(Vector3 position, Quaternion rotation, bool updateGround = false)
        {
            if (updateGround)
            {
                FindGround(ref position, rotation, out groundInfo);
                UpdatePlatform();
            }
            
            cachedRigidbody.position = position;
            cachedRigidbody.rotation = rotation;
            cachedTransform.SetPositionAndRotation(position, rotation);
        }
    
        public void Crouch()
        {
            if (isCrouching || !CheckCrouch())
            {
                return;
            }
    
            CrouchInternal();
        }
    
        private void CrouchInternal()
        {
            SetCapsuleHeightDimensions(crouchedHeight);
            isCrouching = true;
            OnCrouchStateChangedEvent?.Invoke(true, capsuleHeight);
        }
    
        public bool CheckCrouch()
        {
            if (!canCrouch)
            {
                return false;
            }
    
            if (movementMode == MovementMode.Flying || movementMode == MovementMode.Falling)
            {
                return false;
            }
    
            if (movementMode == MovementMode.Swimming && !groundInfo.isStableGround)
            {
                return false;
            }
            
            return true;
        }
    
        public void UnCrouch()
        {
            if (!isCrouching || !CheckUnCrouch())
            {
                return;
            }
    
            UnCrouchInternal();
        }
    
        private void UnCrouchInternal()
        {
            SetCapsuleHeightDimensions(originCapsuleHeight);
            isCrouching = false;
            OnCrouchStateChangedEvent?.Invoke(false, capsuleHeight);
        }
    
        public bool CheckUnCrouch()
        {
            var position = cachedTransform.position;
            var rotation = cachedTransform.rotation;
            var point1 = position + rotation * capsuleBottomHemi;
            var topHemi = new Vector3(capsuleTopHemi.x, capsuleTopHemi.y + (originCapsuleHeight - capsuleHeight), capsuleTopHemi.z);
            var point2 = position + rotation * topHemi;
            return OverlapTest(point1, point2, capsuleRadius) == 0;
        }
        
        public bool Jump()
        {
            if (isCrouching)
            {
                if (!canJumpOnCrouching || !CheckUnCrouch())
                {
                    return false;
                }
    
                UnCrouchInternal();
            }
            
            if (movementMode == MovementMode.Walking || movementMode == MovementMode.Falling)
            {
                if (leftJumpCount <= 0)
                {
                    return false;
                }
            
                --leftJumpCount;
                velocity += jumpVelocity * characterUp - Vector3.Project(velocity, characterUp);
                SetMovementMode(MovementMode.Falling);
            }
            else if (movementMode == MovementMode.Swimming)
            {
                if (waterInfo.submergence < swimmingThreshold)
                {
                    if (leftJumpCount <= 0)
                    {
                        return false;
                    }
                    
                    --leftJumpCount;
                }
    
                velocity += jumpVelocity * characterUp - Vector3.Project(velocity, characterUp);
            }
            
            ForceNoGround();
            return true;
        }
    
        public bool CanJump()
        {
            if (isCrouching && (!canJumpOnCrouching || !CheckUnCrouch()))
            {
                return false;
            }
    
            return movementMode == MovementMode.Walking || movementMode == MovementMode.Falling;
        }
    
        public void SetCapsuleDimensions(float radius, float height, bool saveOriginValue = true)
        {
            capsuleCollider.radius = radius;
            height = Mathf.Max(height, 2 * radius);
            capsuleCollider.height = height;
            capsuleCollider.center = new Vector3(0, height / 2, 0);
            CalculateCapsuleInfos();
            if (saveOriginValue)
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
    
        public void ResetJumpCount()
        {
            leftJumpCount = maxJumpCount;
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
            groundInfo.Clear();
            forceNoGroundTimer = noGroundTime;
        }
    
        public bool CheckGround()
        {
            return forceNoGroundTimer <= 0 && (movementMode == MovementMode.Walking || movementMode == MovementMode.Falling || movementMode == MovementMode.Swimming);
        }
    
        protected override void OnPhysicsVolumeChanged(PhysicsVolume prevPhysicsVolume)
        {
            var physicsVolume = GetPhysicsVolume();
            if (physicsVolume != null)
            {
                if (physicsVolume.GetWaterVolume())
                {
                    waterInfo.collider = physicsVolume.GetCollider();
                    SetMovementMode(MovementMode.Swimming);
                }
            }
            else if (prevPhysicsVolume != null && prevPhysicsVolume.GetWaterVolume())
            {
                waterInfo.Clear();
                SetMovementMode(MovementMode.Falling);
            }
        }
    
        public void SetMovementMode(MovementMode newMovementMode, int newCustomMovementMode = 0, bool force = false)
        {
            if (!force && newMovementMode == movementMode && (newMovementMode != MovementMode.Custom || newCustomMovementMode == customMovementMode))
            {
                return;
            }
    
            var prevMovementMode = movementMode;
            var prevCustomMovementMode = customMovementMode;
            movementMode = newMovementMode;
            customMovementMode = newCustomMovementMode;
    
            OnMovementModeChange(prevMovementMode, prevCustomMovementMode);
        }
    
        private void OnMovementModeChange(MovementMode prevMovementMode, int prevCustomMovementMode)
        {
            if (movementMode == MovementMode.Falling || movementMode == MovementMode.Flying)
            {
                groundInfo.Clear();
            }
            else if (movementMode == MovementMode.Walking)
            {
                ResetJumpCount();
            }
            else if (movementMode == MovementMode.Swimming)
            {
                
            }
            
            OnMovementModeChangedEvent?.Invoke(prevMovementMode, prevCustomMovementMode);
        }

        public void StopMovement()
        {
            ClearAccumulatedForces();
            Velocity = Vector3.zero;
        }
        
        public void AddForce(Vector3 force, ForceMode forceMode = ForceMode.Force)
        {
            switch (forceMode)
            {
                case ForceMode.Force:
                    pendingForces += force / mass;
                    break;
                case ForceMode.Acceleration:
                    pendingForces += force;
                    break;
                case ForceMode.Impulse:
                    pendingImpulses += force / mass;
                    break;
                case ForceMode.VelocityChange:
                    pendingImpulses += force;
                    break;
            }
        }
    
        public void ClearAccumulatedForces()
        {
            pendingForces = Vector3.zero;
            pendingImpulses = Vector3.zero;
            //pendingVelocity = Vector3.zero;
            hasPendingVelocity = false;
        }

        public RigidbodyInterpolation GetInterpolate()
        {
            return cachedRigidbody.interpolation;
        }
    
        public void SetInterpolate(RigidbodyInterpolation interpolation)
        {
            if (cachedRigidbody.interpolation != interpolation)
            {
                cachedRigidbody.interpolation = interpolation;
            }
        }

        public void SetConstraintPlaneNormal(Vector3 planeNormal)
        {
            isConstrainedToPlane = true;
            constraintPlaneNormal = planeNormal;
        }
        
        public Vector3 GetConstraintPlaneNormal()
        {
            if (isConstrainedToPlane)
            {
                return constraintPlaneNormal;
            }
            
            return Vector3.zero;
        }

        private Vector3 ConstrainDirectionToPlane(Vector3 direction)
        {
            return Vector3.Normalize(ConstrainVectorToPlane(direction));
        }
        
        private Vector3 ConstrainVectorToPlane(Vector3 vector)
        {
            return isConstrainedToPlane ? Vector3.ProjectOnPlane(vector, constraintPlaneNormal) : vector;
        }
        
#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying)
            {
                return;
            }
    
            if (groundInfo.isOnGround)
            {
                var color = groundInfo.isStableGround ? Color.green : Color.red;
                Debug.DrawRay(groundInfo.point, groundInfo.normal, color);
            }
    
            if (movementMode == MovementMode.Swimming)
            {
                var topPosition = cachedTransform.position + characterUp * capsuleHeight;
                Debug.DrawRay(topPosition, characterDown * capsuleHeight, Color.blue);
    
            }
        }
#endif
    }
}

