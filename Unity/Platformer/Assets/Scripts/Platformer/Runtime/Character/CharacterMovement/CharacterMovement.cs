using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(CapsuleCollider))]
    [RequireComponent(typeof(Rigidbody))]
    public partial class CharacterMovement : PawnMovement
    {
        #region Fields

        [Header("General Settings")]
        [SerializeField]
        protected CharacterRootMotion characterRootMotion;
        
        [SerializeField]
        protected LayerMask characterLayer;

        [SerializeField]
        protected bool canStandingOnCharacter;

        [SerializeField]
        protected LayerMask platformLayer;

        [SerializeField, Min(0)]
        protected float maxAcceleration = 50;

        [SerializeField]
        protected MovementMode defaultMovementMode = MovementMode.Falling;

        [SerializeField]
        protected MovementSpace movementSpace = MovementSpace.Input;

        [SerializeField, Min(0)]
        protected float characterRadius = 0.5f;

        [SerializeField, Min(0)]
        protected float characterHeight = 2f;

        [Header("Gravity Settings")]
        [SerializeField]
        protected bool useGravity = true;

        [SerializeField]
        protected Vector3 gravity = new Vector3(0, -30, 0);

        [Header("Walking Settings")]
        [SerializeField, Min(0)]
        protected float maxWalkSpeed = 5;

        [SerializeField, Range(1, 89)]
        protected float slopLimit = 70;

        [SerializeField, Min(0)]
        protected float groundFriction = 8;

        [SerializeField, Min(0)]
        protected float walkingDeceleration = 40;

        [Header("Jumping/Falling Settings")]
        [SerializeField, Min(0)]
        protected float maxFallSpeed = 100;

        [SerializeField, Min(0)]
        protected float airControl = 0.2f;

        [SerializeField, Min(0)]
        protected float fallingDeceleration = 40;

        [SerializeField, Min(0)]
        protected float fallingLateralFriction = 8;

        [SerializeField, Min(0)]
        protected float fallingFriction;

        [Header("Swimming Settings")]
        [SerializeField, Min(0)]
        protected float maxSwimmingSpeed = 3;

        [SerializeField, Min(0)]
        protected float maxWaterWalkSpeed = 3;

        [SerializeField, Min(0)]
        protected float swimmingDeceleration = 40;

        [SerializeField]
        protected float waterBuoyancy = 1.2f;

        [SerializeField, Range(0, 1)]
        protected float swimmingThreshold = 0.5f;

        [SerializeField]
        protected bool quickSwimmingBalance;

        [Header("Fly Settings")]
        [SerializeField, Min(0)]
        protected float maxFlySpeed = 5;

        [SerializeField, Min(0)]
        protected float flyingDeceleration = 40;

        [SerializeField, Min(0)]
        protected float flyingFriction;

        [Header("Crouch Settings")]
        [SerializeField]
        protected bool canCrouch;

        [SerializeField, Min(0)]
        protected float crouchedHeight = 1.1f;

        [SerializeField, Min(0)]
        protected float maxWalkSpeedCrouched = 4;

        [Header("OnewayPlatform Settings")]
        [SerializeField]
        protected LayerMask onewayPlatformLayer;

        [Header("MovingPlatform Settings")]
        [SerializeField]
        protected bool fastPlatformMove;

        [SerializeField]
        protected bool impartPlatformMovement = true;

        [SerializeField]
        protected bool impartPlatformRotation = true;

        [SerializeField]
        protected bool impartPlatformVelocity = true;

        [Header("Rotation Settings")]
        [SerializeField]
        protected RotationMethod rotationMethod;

        [SerializeField, Min(0)]
        protected float rotateSpeed = 540;

        [Header("Step/Ledge Settings")]
        [SerializeField, Min(0)]
        protected float stepOffset = 0.25f;

        [SerializeField, Min(0)]
        protected float maxLedgeDistance = 0.25f;

        [Header("Physics Interaction Settings")]
        [SerializeField]
        protected bool enablePhysicsInteraction = true;

        [SerializeField, Min(0.01f)]
        protected float mass = 1;

        [SerializeField]
        protected bool applyStandingDownwardForce = true;

        [SerializeField, Min(0)]
        protected float standingDownwardForceScale = 1;

        [SerializeField, Min(0)]
        protected float pushForceScale = 1;

        [Header("Other Settings")]
        [SerializeField]
        protected bool isConstrainedToPlane;

        [SerializeField]
        protected Vector3 constraintPlaneNormal;

        [SerializeField]
        protected bool resolveOverlaps = true;

        [SerializeField, Min(0)]
        protected float maxCustomSpeed = 5;

        [Space(16)]
        [SerializeField]
        public CollidedEvent onCollided = new CollidedEvent();
        
        [SerializeField]
        public FindGroundEvent onFindGround = new FindGroundEvent();
        
        [SerializeField]
        public PlatformChangedEvent onPlatformChanged = new PlatformChangedEvent();
        
        [SerializeField]
        public MovementModeChangedEvent onMovementModeChanged = new MovementModeChangedEvent();
        
        [SerializeField]
        public CrouchStateChangedEvent onCrouchStateChanged = new CrouchStateChangedEvent();

        protected CapsuleCollider capsuleCollider;
        protected Transform cachedTransform;
        protected Rigidbody cachedRigidbody;

        protected MovementMode movementMode;
        protected int customMovementMode;
        protected float slopLimitZ;
        protected Vector3 updatedPosition;
        protected Quaternion updatedRotation;
        protected GroundInfo prevGroundInfo;
        protected GroundInfo groundInfo;
        protected PlatformInfo prevPlatformInfo;
        protected PlatformInfo platformInfo;
        protected WaterInfo waterInfo;
        protected bool isMovementHitGround;
        protected bool isCrouching;
        protected Vector3 characterUp;
        protected Vector3 characterDown;
        protected Vector3 pendingForces;
        protected Vector3 pendingImpulses;
        protected PendingValue<Vector3> pendingVelocity;
        protected PendingValue<Vector3> pendingPosition;
        protected PendingValue<Quaternion> pendingRotation;
        protected PendingValue<Vector3> pendingRequestVelocity;
        protected float forceNoGroundTimer;
        protected float capsuleRadius;
        protected float capsuleHeight;
        protected Vector3 capsuleCenter;
        protected Vector3 capsuleBottom;
        protected Vector3 capsuleTop;
        protected Vector3 capsuleBottomHemi;
        protected Vector3 capsuleTopHemi;
        protected int ignoreColliderCount;
        protected Collider[] ignoreColliders;
        protected static readonly RaycastHit[] raycastHitCache = new RaycastHit[MaxCacheCount];
        protected static readonly Collider[] colliderCache = new Collider[MaxCacheCount];
        protected static int ignoreColliderCacheCount;
        protected static readonly Collider[] ignoreColliderCache = new Collider[MaxCacheCount];
        protected static int collisionResultCount;
        protected static readonly CollisionResult[] collisionResultCache  = new CollisionResult[MaxCacheCount];

        protected const float SkinWidth = 0.005f;
        protected const float ContactOffset = SkinWidth;
        protected const float BackstepDistance = 2 * ContactOffset;
        protected const float ForceNoGroundTime = 0.1f;
        protected const int MaxCollisionsIteration = 5;
        protected const int MaxOverlapsIteration = 3;
        protected const float DetectLedgeOffset = 0.001f;
        protected const float WaterBalanceBuoyancy = 1;
        protected const int MaxCacheCount = 8;

        #endregion

        // #region Events
        //
        // public delegate void OnCollidedDelegate(in CollisionResult result);
        //
        // public event OnCollidedDelegate OnCollided;
        //
        // public delegate void OnFindGroundDelegate(in GroundInfo info);
        //
        // public event OnFindGroundDelegate OnFindGround;
        //
        // public delegate void OnPlatformChangedDelegate(Rigidbody prevPlatform);
        //
        // public event OnPlatformChangedDelegate OnPlatformChanged;
        //
        // public delegate void OnMovementModeChangedDelegate(MovementMode prevMovementMode, int prevCustomMovementMode);
        //
        // public event OnMovementModeChangedDelegate OnMovementModeChanged;
        //
        // public delegate void OnCrouchStateChangedDelegate(bool isCrouching, float height);
        //
        // public event OnCrouchStateChangedDelegate OnCrouchStateChanged;
        //
        // #endregion

        #region Functions

        protected override void Awake()
        {
            base.Awake();
            capsuleCollider = GetComponent<CapsuleCollider>();
            cachedTransform = GetComponent<Transform>();
            cachedRigidbody = GetComponent<Rigidbody>();

            CalcSlopLimitZ();
        }

        private void OnEnable()
        {
            SetupCollider(characterRadius, characterHeight);
            SetupRigidbody();
        }

        protected override void Start()
        {
            SetMovementMode(defaultMovementMode, force: true);
        }

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            CalcSlopLimitZ();
            characterHeight = Mathf.Max(characterHeight, characterRadius * 2);
            crouchedHeight = Mathf.Max(crouchedHeight, characterRadius * 2);
            maxLedgeDistance = Mathf.Clamp(maxLedgeDistance, 0, characterRadius);
            mass = Mathf.Max(mass, 0.01f);
            
            capsuleCollider = GetComponent<CapsuleCollider>();
            SetupCollider(characterRadius, characterHeight);

            cachedRigidbody = GetComponent<Rigidbody>();
            SetupRigidbody();
        }
#endif

        private void SetupCollider(float radius, float height)
        {
            var halfHeight = height * 0.5f;
            capsuleCenter = new Vector3(0, halfHeight, 0);
            capsuleRadius = radius;
            capsuleHeight = height;
            
            capsuleBottom = new Vector3(capsuleCenter.x, capsuleCenter.y - halfHeight, capsuleCenter.z);
            capsuleBottomHemi = new Vector3(capsuleBottom.x, capsuleBottom.y + capsuleRadius, capsuleBottom.z);
            capsuleTop = new Vector3(capsuleCenter.x, capsuleCenter.y + halfHeight, capsuleCenter.z);
            capsuleTopHemi = new Vector3(capsuleTop.x, capsuleTop.y - capsuleRadius, capsuleTop.z);
            
            capsuleCollider.radius = capsuleRadius;
            capsuleCollider.height = capsuleHeight;
            capsuleCollider.center = capsuleCenter;
            capsuleCollider.direction = 1;

#if UNITY_EDITOR
            capsuleCollider.hideFlags |= HideFlags.NotEditable;
#endif
        }
        
        private void SetupRigidbody()
        {
            //cachedRigidbody.mass = mass;
            cachedRigidbody.drag = 0;
            cachedRigidbody.angularDrag = 0;
            cachedRigidbody.useGravity = false;
            cachedRigidbody.isKinematic = true;
            cachedRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            cachedRigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
            
#if UNITY_EDITOR
            cachedRigidbody.hideFlags |= HideFlags.NotEditable;
#endif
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
            //ValidateMovementMode();
            UpdateRotation(deltaTime);
            UpdateVelocity(deltaTime);
            PlatformMovement(deltaTime);
            ResolveOverlaps();
            PerformMovement(deltaTime);
            ProbeGround();
            UpdatePlatform(updatedPosition);
            ResolveDynamicCollisions();
            UpdateTimers(deltaTime);
            SetPositionAndRotationInternal(updatedPosition, updatedRotation);
            ValidateMovementMode();
            InvokeEvents();
            ClearCachedFields();
            //ConsumeInputVector();
        }

        private void UpdateCachedFields()
        {
            prevVelocity = velocity;
            if (pendingPosition.hasValue)
            {
                updatedPosition = pendingPosition.value;
            }
            else
            {
                updatedPosition = cachedTransform.position;
            }

            if (pendingRotation.hasValue)
            {
                updatedRotation = pendingRotation.value;
            }
            else
            {
                updatedRotation = cachedTransform.rotation;
            }
            
            UpdateCharacterDirection();
            ignoreColliderCacheCount = 0;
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

            SetMovementMode(mode, customMovementMode);
        }

        protected virtual void UpdateRotation(float deltaTime)
        {
            var dirty = false;
            var maxRotation = rotateSpeed * deltaTime;
            if (rotationMethod == RotationMethod.OrientToMovement)
            {
                Vector3 direction;
                if (pendingRequestVelocity.hasValue)
                {
                    direction = Vector3.Normalize(pendingRequestVelocity.value);
                }
                else
                {
                    direction = GetInputMovementDirection();
                }
                
                if (Math.IsNotZero(direction))
                {
                    var lookRotation = Quaternion.LookRotation(direction, characterUp);
                    updatedRotation = Quaternion.RotateTowards(updatedRotation, lookRotation, maxRotation);
                    dirty = true;
                }
            }
            else if (rotationMethod == RotationMethod.OrientToController)
            {
                var lookRotation = GetControllerRotation().ProjectTo(characterUp);
                updatedRotation = Quaternion.RotateTowards(updatedRotation, lookRotation, maxRotation);
                dirty = true;
            }
            else if (rotationMethod == RotationMethod.OrientWithRootMotion)
            {
                if (CalcRootMotionRotation(out var rotation) && rotation != Quaternion.identity)
                {
                    updatedRotation *= rotation;
                    dirty = true;
                }
            }

            var gravitySqr = Vector3.SqrMagnitude(gravity);
            if (Math.IsNotZero(gravitySqr))
            {
                var up = -gravity / Mathf.Sqrt(gravitySqr);
                if (Vector3.Dot(characterUp, up) < 1)
                {
                    var lookRotation = Quaternion.FromToRotation(characterUp, up) * updatedRotation;
                    updatedRotation = Quaternion.RotateTowards(updatedRotation, lookRotation, maxRotation);
                    dirty = true;
                }
            }

            if (dirty)
            {
                UpdateCharacterDirection();
            }
        }

        private void UpdateVelocity(float deltaTime)
        {
            if (pendingVelocity.hasValue)
            {
                velocity = pendingVelocity.value;
            }
            else
            {
                velocity += pendingForces * deltaTime;
                velocity += pendingImpulses;
            }
            
            velocity = ConstrainVectorToPlane(velocity);
        }

        private void ResolveOverlaps()
        {
            if (!resolveOverlaps)
            {
                return;
            }
            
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
            if (platformInfo.rigidbody == null)
            {
                platformInfo.velocity = Vector3.zero;
            }
            else
            {
                var platformTransform = platformInfo.rigidbody.transform;
                var position = platformTransform.TransformPoint(platformInfo.localPosition);
                platformInfo.velocity = (position - platformInfo.position) / deltaTime;

                if (impartPlatformRotation)
                {
                    var deltaRotation = Quaternion.Inverse(platformInfo.rotation) * platformTransform.rotation;
                    if (deltaRotation != Quaternion.identity)
                    {
                        var forward = deltaRotation * (updatedRotation * Vector3.forward);
                        forward = Vector3.ProjectOnPlane(forward, characterUp);
                        updatedRotation = Quaternion.LookRotation(forward, characterUp);
                    }
                }
                
                if (impartPlatformMovement)
                {
                    if (fastPlatformMove)
                    {
                        updatedPosition += ConstrainVectorToPlane(platformInfo.velocity * deltaTime);
                    }
                    else
                    {
                        PerformMovement(ref platformInfo.velocity, deltaTime);
                    }
                }
            }

            if (impartPlatformVelocity)
            {
                var impartedPlatformVelocity = Vector3.zero;
                if (prevPlatformInfo.rigidbody != null && platformInfo.rigidbody != prevPlatformInfo.rigidbody)
                {
                    impartedPlatformVelocity -= platformInfo.velocity;
                    impartedPlatformVelocity += prevPlatformInfo.velocity;
                }

                if (prevPlatformInfo.rigidbody == null && platformInfo.rigidbody != null)
                {
                    impartedPlatformVelocity -= platformInfo.velocity;
                }

                velocity += ConstrainVectorToPlane(impartedPlatformVelocity);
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

            var topPosition = updatedPosition + characterUp * capsuleHeight;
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
                var submergence = waterBuoyancy * waterInfo.submergence;
                if (submergence >= WaterBalanceBuoyancy)
                {
                    groundInfo.Clear();
                }

                if (forceNoGroundTimer <= 0 && waterBuoyancy > WaterBalanceBuoyancy && quickSwimmingBalance && submergence <= WaterBalanceBuoyancy && waterBuoyancy * waterInfo.prevSubmergence > WaterBalanceBuoyancy)
                {
                    velocity = Vector3.ProjectOnPlane(velocity, characterUp);
                }
            }
        }

        private void FlyingMovement(float deltaTime)
        {
            var desiredVelocity = GetDesiredVelocity(maxFlySpeed);
            velocity = CalcVelocity(velocity, desiredVelocity, maxFlySpeed, flyingFriction, maxAcceleration, flyingDeceleration, deltaTime, true, pendingRequestVelocity.hasValue, pendingRequestVelocity.value);
            PerformMovement(ref velocity, deltaTime);
        }

        protected virtual void CustomMovement(float deltaTime)
        {
        }

        private void GroundMovement(float friction, float acceleration, float deceleration, float maxSpeed, float deltaTime, bool applyFluid)
        {
            if (CalcRootMotionVelocity(deltaTime, out var desiredVelocity))
            {
                velocity = desiredVelocity;
            }
            else
            {
                desiredVelocity = GetDesiredVelocity(maxSpeed);
                velocity = CalcVelocity(velocity, desiredVelocity, maxSpeed, friction, acceleration, deceleration, deltaTime, applyFluid, pendingRequestVelocity.hasValue, pendingRequestVelocity.value);
            }
            
            velocity = Math.GetTangent(velocity, groundInfo.normal, characterUp) * Vector3.Magnitude(velocity);
            PerformMovement(ref velocity, deltaTime);
        }

        private Vector3 CalcAirLateralVelocity(float friction, float acceleration, float deceleration, float maxSpeed, float deltaTime, bool applyFluid)
        {
            var verticalVelocity = Vector3.Project(velocity, characterUp);
            var planarVelocity = velocity - verticalVelocity;
            var desiredPlanarVelocity = GetDesiredVelocity(maxSpeed);
            if (groundInfo.isOnGround && Vector3.Dot(desiredPlanarVelocity, groundInfo.normal) < 0)
            {
                var verticalDot = Vector3.Dot(verticalVelocity, characterUp);
                if (verticalDot < 0 || Math.IsZero(verticalDot))
                {
                    var normal = Vector3.Normalize(Vector3.ProjectOnPlane(groundInfo.normal, characterUp));
                    desiredPlanarVelocity = Vector3.ProjectOnPlane(desiredPlanarVelocity, normal);
                }
            }

            return CalcVelocity(planarVelocity, desiredPlanarVelocity, maxSpeed, friction, acceleration, deceleration, deltaTime, applyFluid, pendingRequestVelocity.hasValue, pendingRequestVelocity.value);
        }

        private Vector3 CalcAirVerticalVelocity(float friction, float maxSpeed, float gravityMultiplier, float deltaTime, bool applyFluid)
        {
            var verticalVelocity = Vector3.Project(velocity, characterUp);
            return ApplyGravity(verticalVelocity, gravity * gravityMultiplier, maxSpeed, friction, deltaTime, applyFluid);
        }

        protected virtual void PerformMovement(ref Vector3 performVelocity, float deltaTime)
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
                        AddIgnoreColliderCache(hit.collider);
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
                        else// if (Vector3.Dot(characterUp, hit.point - updatedPosition) <= 0)
                        {
                            DetectLedge(hit, updatedPosition, out var outInfo);
                            isStable = outInfo.isStable;
                        }
                        // else
                        // {
                        //     isStable = false;
                        // }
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

            ignoreColliderCacheCount = 0;
            if (iteration == MaxCollisionsIteration)
            {
                Debug.LogWarning("Max Iteration");
                remainingDistance = 0;
            }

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

        private void UpdatePlatform(Vector3 position)
        {
            prevPlatformInfo = platformInfo;
            if (!platformInfo.isSet)
            {
                platformInfo.Clear();
                if (!groundInfo.isStableGround)
                {
                    return;
                }

                platformInfo.rigidbody = groundInfo.collider.attachedRigidbody;
            }

            if (platformInfo.rigidbody == null)
            {
                return;
            }
            
            platformInfo.Update(position);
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

            if (applyStandingDownwardForce && !platformInfo.isSet && platformInfo.rigidbody != null && !platformInfo.rigidbody.isKinematic)
            {
                platformInfo.rigidbody.AddForceAtPosition(mass * standingDownwardForceScale * gravity, groundInfo.point);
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

            var prevGroundY = Vector3.Dot(position, characterUp) - groundDistance;
            var sweepDirection = characterUp;
            var sweepDistance = stepUpHeight;
            var isHit = CollisionSweepTest(stepPosition, rotation, sweepDirection, sweepDistance, out var hit);
            if (isHit)
            {
                if (Math.IsZero(hit.distance))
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
                if (Math.IsZero(hit.distance))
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

                var groundY = Vector3.Dot(hit.point, characterUp);
                if (groundY <= prevGroundY || groundY - prevGroundY > stepOffset)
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

        private static Vector3 CalcVelocity(Vector3 velocity, Vector3 desiredVelocity, float maxSpeed, float friction, float acceleration, float deceleration, float deltaTime, bool applyFluid, bool hasPendingRequestVelocity, Vector3 pendingRequestVelocity)
        {
            if (hasPendingRequestVelocity)
            {
                return Vector3.ClampMagnitude(pendingRequestVelocity, maxSpeed);
            }
            
            var desiredSpeed = Vector3.SqrMagnitude(desiredVelocity);

            Vector3 desiredMoveDirection;
            Vector3 desiredAcceleration;
            if (Math.IsNotZero(desiredSpeed))
            {
                desiredSpeed = Mathf.Sqrt(desiredSpeed);
                desiredMoveDirection = desiredVelocity / desiredSpeed;
                if (maxSpeed > 0)
                {
                    desiredAcceleration = acceleration * Mathf.Clamp01(desiredSpeed / maxSpeed) * desiredMoveDirection;
                }
                else
                {
                    desiredAcceleration = Vector3.zero;
                }
            }
            else
            {
                desiredSpeed = 0;
                desiredMoveDirection = Vector3.zero;
                desiredAcceleration = Vector3.zero;
            }

            var isZeroAcceleration = Math.IsZero(desiredAcceleration);
            var isVelocityOverMax = Vector3.Magnitude(velocity) > desiredSpeed * 1.01f;
            if (isZeroAcceleration || isVelocityOverMax)
            {
                var isZeroFriction = friction == 0;
                var isZeroBraking = deceleration == 0;
                if (!isZeroFriction || !isZeroBraking)
                {
                    var oldVelocity = velocity;
                    var desiredDeceleration = isZeroBraking ? Vector3.zero : -deceleration * Vector3.Normalize(velocity);
                    velocity += (-friction * velocity + desiredDeceleration) * deltaTime;
                    if (Vector3.Dot(oldVelocity, velocity) <= 0)
                    {
                        velocity = Vector3.zero;
                    }

                    var speedSqr = Vector3.SqrMagnitude(velocity);
                    if (speedSqr <= 0.00001f || !isZeroBraking && speedSqr <= 0.01f)
                    {
                        velocity = Vector3.zero;
                    }

                    if (isVelocityOverMax && Vector3.SqrMagnitude(velocity) < desiredSpeed * desiredSpeed && Vector3.Dot(desiredAcceleration, oldVelocity) > 0)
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
                velocity += desiredAcceleration * deltaTime;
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
                var isZeroFriction = Math.IsZero(friction);
                var isZeroBraking = Math.IsZero(gravity);
                if (!isZeroFriction || !isZeroBraking)
                {
                    var oldVelocity = velocity;
                    var deceleration = Vector3.zero;
                    if (!isZeroBraking)
                    {
                        var dot = Vector3.Dot(velocity, gravity);
                        if (Math.IsNotZero(dot))
                        {
                            deceleration = dot > 0 ? -gravity : gravity;
                        }
                    }
                    
                    velocity += (-friction * velocity + deceleration) * deltaTime;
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

        private bool CalcRootMotionVelocity(float deltaTime, out Vector3 value)
        {
            if (characterRootMotion == null || !characterRootMotion.GetUseRootMotion())
            {
                value = Vector3.zero;
                return false;
            }

            if (deltaTime > 0)
            {
                value = characterRootMotion.GetDeltaPosition() / deltaTime;
            }
            else
            {
                value = Vector3.zero;
            }
            
            return true;
        }

        private bool CalcRootMotionRotation(out Quaternion value)
        {
            if (characterRootMotion == null || !characterRootMotion.GetUseRootMotion())
            {
                value = Quaternion.identity;
                return false;
            }
            
            value = characterRootMotion.GetDeltaRotation();
            return true;
        }
        
        public virtual Vector3 GetDesiredVelocity(float maxSpeed = 1)
        {
            var inputVector = GetInputMovementVector();
            var inputVectorMag = Vector3.SqrMagnitude(inputVector);
            if (Math.IsZero(inputVectorMag))
            {
                return Vector3.zero;
            }

            inputVectorMag = Mathf.Sqrt(inputVectorMag);
            return inputVector * (maxSpeed * Mathf.Clamp01(inputVectorMag) / inputVectorMag);
        }

        public virtual Vector3 GetInputMovementDirection()
        {
            var inputVector = GetInputMovementVector();
            return Vector3.Normalize(inputVector);
        }

        private Vector3 GetInputMovementVector()
        {
            var inputVector = pawn.GetPendingMovementInputVector();
            switch (movementSpace)
            {
                case MovementSpace.Input:

                    break;
                case MovementSpace.Controller:
                    inputVector = inputVector.RelativeTo(GetControllerRotation(), characterUp);
                    break;
                default:
                    Debug.LogError($"not implemented MovementSpace {movementSpace}");
                    break;
            }

            return inputVector;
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
            if (!CheckGround())
            {
                outInfo = new GroundInfo();
                return;
            }
            
            var isCollision = CollisionSweep(position, rotation, characterDown, capsuleRadius, out var hit);
            if (!isCollision)
            {
                outInfo = new GroundInfo();
                return;
            }

            GroundTest(ref position, rotation, hit, out outInfo);

            if (outInfo.isStableGround)
            {
                return;
            }

            isCollision = CollisionRaycast(position, characterDown, ContactOffset * 2, out hit);
            if (!isCollision)
            {
                return;
            }
            
            GroundTest(ref position, rotation, hit, out outInfo);
        }

        private void GroundTest(ref Vector3 position, Quaternion rotation, RaycastHit hit, out GroundInfo outInfo)
        {
            outInfo = new GroundInfo();
    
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

        private bool FindClosestHitInfo(RaycastHit[] hits, int num, out RaycastHit hit, bool ignoreZeroDistance = true)
        {
            var find = false;
            hit = new RaycastHit();

            for (var i = 0; i < num; i++)
            {
                var h = hits[i];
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

        private static void AddIgnoreColliderCache(Collider c)
        {
            if (ignoreColliderCacheCount < MaxCacheCount)
            {
                ignoreColliderCache[ignoreColliderCacheCount] = c;
                ignoreColliderCacheCount += 1;
            }
        }

        private static bool CanAddCollisionResult()
        {
            return collisionResultCount < MaxCacheCount;
        }

        public void AddIgnoreCollider(Collider c)
        {
            if (ignoreColliders == null)
            {
                ignoreColliders = new Collider[2];
            }

            for (var i = 0; i < ignoreColliderCount; i++)
            {
                if (ignoreColliders[i] == c)
                {
                    return;
                }
            }

            if (ignoreColliderCount >= ignoreColliders.Length)
            {
                var oldColliders = ignoreColliders;
                ignoreColliders = new Collider[ignoreColliderCount * 2];
                for (var i = 0; i < ignoreColliderCount; i++)
                {
                    ignoreColliders[i] = oldColliders[i];
                }
            }

            ignoreColliders[ignoreColliderCount] = c;
            ignoreColliderCount += 1;
        }

        public void RemoveIgnoreCollider(Collider c)
        {
            if (ignoreColliders == null)
            {
                return;
            }
            
            for (var i = 0; i < ignoreColliderCount; i++)
            {
                if (ignoreColliders[i] == c)
                {
                    if (i < ignoreColliderCount - 1)
                    {
                        ignoreColliders[i] = ignoreColliders[ignoreColliderCount - 1];
                    }

                    ignoreColliderCount -= 1;
                    return;
                }
            }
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
                if (attachedRigidbody == platformInfo.rigidbody)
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

            for (var i = 0; i < ignoreColliderCacheCount; i++)
            {
                if (ignoreColliderCache[i] == c)
                {
                    return false;
                }
            }

            for (var i = 0; i < ignoreColliderCount; i++)
            {
                if (ignoreColliders[i] == c)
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
            if (hit.collider.TryGetComponent(out OnewayPlatformArc onewayPlatformArc) && onewayPlatformArc.enabled)
            {
                arcZ = onewayPlatformArc.GetSurfaceArcZ();
            }

            var direction = Vector3.Normalize(position - hit.point);
            return OnewayPlatformArc.CheckLandingArc(direction, characterUp, arcZ);
        }

        private bool CheckIsCharacter(Component component)
        {
            return characterLayer.Contains(component.gameObject.layer);
        }

        // public void SetPosition(Vector3 position, bool updateGround)
        // {
        //     if (updateGround)
        //     {
        //         prevGroundInfo = groundInfo;
        //         FindGround(ref position, cachedTransform.rotation, out groundInfo);
        //         UpdatePlatform(position);
        //         InvokePlatformChangedEvent();
        //     }
        //
        //     cachedRigidbody.position = position;
        //     cachedTransform.position = position;
        // }
        //
        // public void SetRotation(Quaternion rotation, bool updateGround)
        // {
        //     rotation = rotation.ProjectTo(characterUp);
        //     
        //     cachedTransform.rotation = rotation;
        //     cachedRigidbody.rotation = rotation;
        //     
        //     if (updateGround)
        //     {
        //         prevGroundInfo = groundInfo;
        //         var position = cachedTransform.position;
        //         FindGround(ref position, rotation, out groundInfo);
        //         UpdatePlatform(position);
        //         InvokePlatformChangedEvent();
        //     }
        // }
        //
        // public void SetPositionAndRotation(Vector3 position, Quaternion rotation, bool updateGround)
        // {
        //     rotation = rotation.ProjectTo(characterUp);
        //     
        //     if (updateGround)
        //     {
        //         prevGroundInfo = groundInfo;
        //         FindGround(ref position, rotation, out groundInfo);
        //         UpdatePlatform(position);
        //         InvokePlatformChangedEvent();
        //     }
        //
        //     cachedRigidbody.position = position;
        //     cachedRigidbody.rotation = rotation;
        //     cachedTransform.SetPositionAndRotation(position, rotation);
        // }

        private void SetPositionAndRotationInternal(Vector3 position, Quaternion rotation)
        {
            cachedRigidbody.position = position;
            cachedRigidbody.rotation = rotation;
            cachedTransform.SetPositionAndRotation(position, rotation);
        }

        private void InvokeEvents()
        {
            // if (OnCollided != null)
            // {
            //     for (var i = 0; i < collisionResultCount; i++)
            //     {
            //         OnCollided.Invoke(in collisionResultCache[i]);
            //     }
            // }

            if (onCollided != null)
            {
                for (var i = 0; i < collisionResultCount; i++)
                {
                    onCollided.Invoke(collisionResultCache[i]);
                }
            }

            if (groundInfo.isOnGround)
            {
                //OnFindGround?.Invoke(in groundInfo);
                onFindGround?.Invoke(groundInfo);
            }

            InvokePlatformChangedEvent();
        }

        private void InvokePlatformChangedEvent()
        {
            if (prevPlatformInfo.rigidbody != platformInfo.rigidbody)
            {
                //OnPlatformChanged?.Invoke(prevPlatformInfo.rigidbody);
                onPlatformChanged?.Invoke(prevPlatformInfo.rigidbody);
            }
        }

        public void Crouch()
        {
            if (isCrouching || !CheckCrouch())
            {
                return;
            }

            isCrouching = true;
            SetupCollider(characterRadius, crouchedHeight);
            //OnCrouchStateChanged?.Invoke(true, capsuleHeight);
            onCrouchStateChanged?.Invoke(true, capsuleHeight);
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

        public bool UnCrouch()
        {
            if (!isCrouching || !CheckUnCrouch())
            {
                return false;
            }

            isCrouching = false;
            SetupCollider(characterRadius, characterHeight);
            //OnCrouchStateChanged?.Invoke(false, capsuleHeight);
            onCrouchStateChanged?.Invoke(false, capsuleHeight);
            return true;
        }

        public bool CheckUnCrouch()
        {
            var position = cachedTransform.position;
            var rotation = cachedTransform.rotation;
            var point1 = position + rotation * capsuleBottomHemi;
            var topHemi = new Vector3(capsuleTopHemi.x, capsuleTopHemi.y + (characterHeight - capsuleHeight), capsuleTopHemi.z);
            var point2 = position + rotation * topHemi;
            return OverlapTest(point1, point2, capsuleRadius) == 0;
        }

        public void ForceNoGround(float noGroundTime = ForceNoGroundTime)
        {
            groundInfo.Clear();
            forceNoGroundTimer = noGroundTime;
        }

        protected bool CheckGround()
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

        protected virtual void OnMovementModeChange(MovementMode prevMovementMode, int prevCustomMovementMode)
        {
            if (movementMode == MovementMode.Falling || movementMode == MovementMode.Flying)
            {
                groundInfo.Clear();
            }

            //OnMovementModeChanged?.Invoke(prevMovementMode, prevCustomMovementMode);
            onMovementModeChanged?.Invoke(prevMovementMode, prevCustomMovementMode);
        }

        public override void StopMovement()
        {
            pendingForces = Vector3.zero;
            pendingImpulses = Vector3.zero;
            pendingVelocity.Set(Vector3.zero);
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

        private void ClearCachedFields()
        {
            ClearAccumulatedForces();
            pendingPosition.Clear();
            pendingRotation.Clear();
            pendingRequestVelocity.Clear();
        }

        public void ClearAccumulatedForces()
        {
            pendingForces = Vector3.zero;
            pendingImpulses = Vector3.zero;
            pendingVelocity.Clear();
        }

        private void CalcSlopLimitZ()
        {
            slopLimitZ = Mathf.Cos(slopLimit * Mathf.Deg2Rad);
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
        
        private void OnDisable()
        {
#if UNITY_EDITOR
            if (cachedRigidbody != null)
            {
                cachedRigidbody.hideFlags &= ~HideFlags.NotEditable;
            }

            if (capsuleCollider != null)
            {
                capsuleCollider.hideFlags &= ~HideFlags.NotEditable;
            }
#endif
        }

        #endregion
        
        #region Properties

        public void SetPlatform(Rigidbody value)
        {
            prevPlatformInfo = platformInfo;
            if (value != null)
            {
                platformInfo.rigidbody = value;
                platformInfo.Update(cachedTransform.position);
                platformInfo.isSet = true;
            }
            else
            {
                platformInfo.Clear();
                platformInfo.isSet = false;
            }

            InvokePlatformChangedEvent();
        }

        public Rigidbody GetPlatform()
        {
            return platformInfo.rigidbody;
        }

        public override Vector3 GetPosition()
        {
            return cachedTransform.position;
        }

        public override void SetPosition(Vector3 value)
        {
             //SetPosition(value, false); 
             pendingPosition.Set(value);
        }
        
        public void SetPositionImmediate(Vector3 value)
        {
            //SetPosition(value, false); 
            cachedRigidbody.position = value;
            cachedTransform.position = value;
        }

        public override Quaternion GetRotation()
        {
            return cachedTransform.rotation;
        }

        public override void SetRotation(Quaternion value)
        {
            //SetRotation(value, true);
            pendingRotation.Set(value);
        }
        
        public void SetRotationImmediate(Quaternion value)
        {
            //SetRotation(value, true);
            cachedRigidbody.rotation = value;
            cachedTransform.rotation = value;
        }
        
        public override void SetPositionAndRotation(Vector3 position, Quaternion rotation)
        {
            pendingPosition.Set(position);
            pendingRotation.Set(rotation);
        }

        public void SetPositionAndRotationImmediate(Vector3 position, Quaternion rotation)
        {
            SetPositionAndRotationInternal(position, rotation);
        }
        
        public override Vector3 GetVelocity()
        {
            return velocity;
        }

        public override void SetVelocity(Vector3 value)
        {
            pendingVelocity.Set(value);
        }
        
        public void Launch(Vector3 launchVelocity, bool overrideVerticalVelocity = false, bool overrideLateralVelocity = false, bool forceNoGround = true)
        {
            if (!overrideVerticalVelocity)
            {
                launchVelocity += Vector3.Project(velocity, characterUp);
            }
            
            if (!overrideLateralVelocity)
            {
                launchVelocity += Vector3.ProjectOnPlane(velocity, characterUp);
            }

            velocity = launchVelocity;
            if (forceNoGround)
            {
                ForceNoGround();
            }
        }
        
        public override void RequestMove(Vector3 moveVelocity)
        {
            if (groundInfo.isStableGround)
            {
                moveVelocity = Vector3.ProjectOnPlane(moveVelocity, characterUp);
            }

            pendingRequestVelocity.Set(moveVelocity);
        }

        public bool GetUseRootMotion()
        {
            return characterRootMotion != null && characterRootMotion.GetUseRootMotion();
        }

        public void SetUseRootMotion(bool value)
        {
            if (characterRootMotion != null)
            {
                characterRootMotion.SetUseRootMotion(value);
            }
        }

        public CharacterRootMotion GetCharacterRootMotion()
        {
            return characterRootMotion;
        }

        public void SetCharacterRootMotion(CharacterRootMotion value)
        {
            characterRootMotion = value;
        }

        public LayerMask GetCharacterLayer()
        {
            return characterLayer;
        }
        
        public void SetCharacterLayer(LayerMask value)
        {
            characterLayer = value;
        }

        public bool GetCanStandingOnCharacter()
        {
            return canStandingOnCharacter;
        }
        
        public void SetCanStandingOnCharacter(bool value)
        {
            canStandingOnCharacter = value;
        }

        public LayerMask GetPlatformLayer()
        {
            return platformLayer;
        }
        
        public void SetPlatformLayer(LayerMask value)
        {
            platformLayer = value;
        }

        public float GetMaxAcceleration()
        {
            return maxAcceleration;
        }
        
        public void SetMaxAcceleration(float value)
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

        public MovementMode GetDefaultMovementMode()
        {
            return defaultMovementMode;
        }
        
        public void SetDefaultMovementMode(MovementMode value)
        {
            defaultMovementMode = value;
        }

        public float GetCharacterRadius()
        {
            return characterRadius;
        }

        public float GetCharacterHeight()
        {
            return characterHeight;
        }

        public void SetCharacterRadiusAndHeight(float radius, float height)
        {
            characterRadius = Mathf.Max(radius, 0);
            characterHeight = Mathf.Max(height, radius * 2);
            SetupCollider(characterRadius, characterHeight);
        }

        public void SetCharacterRadius(float radius)
        {
            characterRadius = Mathf.Max(radius, 0);
            characterHeight = Mathf.Max(characterHeight, radius * 2);
            SetupCollider(characterRadius, characterHeight);
        }

        public void SetCharacterHeight(float height)
        {
            characterHeight = Mathf.Max(height, characterRadius * 2);
            SetupCollider(characterRadius, characterHeight);
        }

        public bool GetUseGravity()
        {
            return useGravity;
        }
        
        public void SetUseGravity(bool value)
        {
            useGravity = value;
        }

        public Vector3 GetGravity()
        {
            return gravity;
        }
        
        public void SetGravity(Vector3 value)
        {
            gravity = value;
        }

        public float GetMaxSpeed()
        {
            switch (movementMode)
            {
                case MovementMode.Walking:
                    return isCrouching ? maxWalkSpeedCrouched : maxWalkSpeed;
                case MovementMode.Falling:
                    return maxWalkSpeed;
                case MovementMode.Swimming:
                    return groundInfo.isStableGround ? maxWaterWalkSpeed : maxSwimmingSpeed;
                case MovementMode.Flying:
                    return maxFlySpeed;
                case MovementMode.Custom:
                    return maxCustomSpeed;
            }

            return 0;
        }

        public float GetMaxWalkSpeed()
        {
            return maxWalkSpeed;
        }
        
        public void SetMaxWalkSpeed(float value)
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

        public override float GetLateralSpeed()
        {
            return Vector3.Magnitude(Vector3.ProjectOnPlane(velocity, characterUp));
        }

        public float GetSlopLimit()
        {
            return slopLimit;
        }
        
        public void SetSlopLimit(float value)
        {
            slopLimit = Mathf.Clamp(value, 1, 89);
            CalcSlopLimitZ();
        }

        public float GetGroundFriction()
        {
            return groundFriction;
        }
        
        public void SetGroundFriction(float value)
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

        public float GetWalkingDeceleration()
        {
            return walkingDeceleration;
        }
        
        public void SetWalkingDeceleration(float value)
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

        public float GetMaxFallSpeed()
        {
            return maxFallSpeed;
        }
        
        public void SetMaxFallSpeed(float value)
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

        public float GetAirControl()
        {
            return airControl;
        }
        
        public void SetAirControl(float value)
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

        public float GetFallingDeceleration()
        {
            return fallingDeceleration;
        }
        
        public void SetFallingDeceleration(float value)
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

        public float GetFallingLateralFriction()
        {
            return fallingLateralFriction;
        }
        
        public void SetFallingLateralFriction(float value)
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

        public float GetFallingFriction()
        {
            return fallingFriction;
        }
        
        public void SetFallingFriction(float value)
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

        public float GetMaxSwimmingSpeed()
        {
            return maxSwimmingSpeed;
        }
        
        public void SetMaxSwimmingSpeed(float value)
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

        public float GetMaxWaterWalkSpeed()
        {
            return maxWaterWalkSpeed;
        }
        
        public void SetMaxWaterWalkSpeed(float value)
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

        public float GetSwimmingDeceleration()
        {
            return swimmingDeceleration;
        }

        public void SetSwimmingDeceleration(float value)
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
        
        public float GetWaterBuoyancy()
        {
            return waterBuoyancy;
        }
        
        public void SetWaterBuoyancy(float value)
        {
            waterBuoyancy = value;
        }

        public float GetSwimmingThreshold()
        {
            return swimmingThreshold;
        }
        
        public void SetSwimmingThreshold(float value)
        {
            swimmingThreshold = Mathf.Clamp01(value);
        }
        public bool GetQuickSwimmingBalance()
        {
            return quickSwimmingBalance;
        }
        
        public void SetQuickSwimmingBalance(bool value)
        {
            quickSwimmingBalance = value;
        }

        public float GetMaxFlySpeed()
        {
            return maxFallSpeed;
        }
        
        public void SetMaxFlySpeed(float value)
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

        public float GetFlyingDeceleration()
        {
            return flyingDeceleration;
        }
        
        public void SetFlyingDeceleration(float value)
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

        public float GetFlyingFriction()
        {
            return flyingFriction;
        }
        
        public void SetFlyingFriction(float value)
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

        public bool GetCanCrouch()
        {
            return canCrouch;
        }
        
        public void SetCanCrouch(bool value)
        {
            canCrouch = value;
        }

        public float GetCrouchedHeight()
        {
            return crouchedHeight;
        }
        
        public void SetCrouchedHeight(float value)
        {
            crouchedHeight = Mathf.Clamp(value, capsuleCollider.radius * 2, capsuleCollider.height);
        }

        public float GetMaxWalkSpeedCrouched()
        {
            return maxWalkSpeedCrouched;
        }
        
        public void SetMaxWalkSpeedCrouched(float value)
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

        public LayerMask GetOnewayPlatformLayer()
        {
            return onewayPlatformLayer;
        }
        
        public void SetOnewayPlatformLayer(LayerMask value)
        {
            onewayPlatformLayer = value;
        }

        public bool GetFastPlatformMove()
        {
            return fastPlatformMove;
        }
        
        public void SetFastPlatformMove(bool value)
        {
            fastPlatformMove = value;
        }

        public bool GetImpartPlatformMovement()
        {
            return impartPlatformMovement;
        }
        
        public void SetImpartPlatformMovement(bool value)
        {
            impartPlatformMovement = value;
        }

        public bool GetImpartPlatformRotation()
        {
            return impartPlatformRotation;
        }
        
        public void SetImpartPlatformRotation(bool value)
        {
            impartPlatformRotation = value;
        }

        public bool GetImpartPlatformVelocity()
        {
            return impartPlatformVelocity;
        }
        
        public void SetImpartPlatformVelocity(bool value)
        {
            impartPlatformVelocity = value;
        }

        public RotationMethod GetRotationMethod()
        {
            return rotationMethod;
        }
        
        public void SetRotationMethod(RotationMethod value)
        {
            rotationMethod = value;
        }

        public float GetRotateSpeed()
        {
            return rotateSpeed;
        }
        
        public void SetRotateSpeed(float value)
        {
            rotateSpeed = value;
        }
        
        public float GetStepOffset()
        {
            return stepOffset;
        }
        
        public void SetStepOffset(float value)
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

        public float GetMaxLedgeDistance()
        {
            return maxLedgeDistance;
        }
        
        public void SetMaxLedgeDistance(float value)
        {
            maxLedgeDistance = Mathf.Clamp(value, 0, capsuleCollider.radius);
        }

        public bool GetEnablePhysicsInteraction()
        {
            return enablePhysicsInteraction;
        }
        
        public void SetEnablePhysicsInteraction(bool value)
        {
            enablePhysicsInteraction = value;
        }

        public float GetMass()
        {
            return mass;
        }
        
        public void SetMass(float value)
        {
            mass = Mathf.Max(value, 0.01f);
        }

        public bool GetApplyStandingDownwardForce()
        {
            return applyStandingDownwardForce;
        }
        
        public void SetApplyStandingDownwardForce(bool value)
        {
            applyStandingDownwardForce = value;
        }

        public float GetStandingDownwardForceScale()
        {
            return standingDownwardForceScale;
        }
        
        public void SetStandingDownwardForceScale(float value)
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

        public float GetPushForceScale()
        {
            return pushForceScale;
        }
        
        public void SetPushForceScale(float value)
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

        public bool GetIsConstrainedToPlane()
        {
            return isConstrainedToPlane;
        }
        
        public void SetIsConstrainedToPlane(bool value)
        {
            isConstrainedToPlane = value;
        }

        public Vector3 GetConstraintPlaneNormal()
        {
            return constraintPlaneNormal;
        }
        
        public void SetConstraintPlaneNormal(Vector3 value)
        {
            constraintPlaneNormal = value;
        }

        public float GetMaxCustomSpeed()
        {
            return maxCustomSpeed;
        }
        
        public void SetMaxCustomSpeed(float value)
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

        public bool GetResolveOverlaps()
        {
            return resolveOverlaps;
        }

        public void SetResolveOverlaps(bool value)
        {
            resolveOverlaps = value;
        }

        public RigidbodyInterpolation GetInterpolate()
        {
            return cachedRigidbody.interpolation;
        }

        public void SetInterpolate(RigidbodyInterpolation interpolation)
        {
            cachedRigidbody.interpolation = interpolation;
        }

        public MovementMode GetMovementMode()
        {
            return movementMode;
        }

        public int GetCustomMovementMode()
        {
            return customMovementMode;
        }

        public bool IsMovementMode(MovementMode inMovementMode, int inCustomMovementMode = 0)
        {
            return inMovementMode == movementMode && (inMovementMode != MovementMode.Custom || inCustomMovementMode == customMovementMode);
        }

        public Vector3 GetCharacterUp()
        {
            return characterUp;
        }

        public Vector3 GetCharacterForward()
        {
            return cachedTransform.forward;
        }

        public GroundInfo GetGroundInfo()
        {
            return groundInfo;
        }

        public WaterInfo GetWaterInfo()
        {
            return waterInfo;
        }

        public bool IsCrouching()
        {
            return isCrouching;
        }

        public bool IsOnStableGround()
        {
            return groundInfo.isStableGround;
        }

        public bool IsWalking()
        {
            return movementMode == MovementMode.Walking;
        }

        public bool IsFalling()
        {
            return movementMode == MovementMode.Falling;
        }

        public bool IsFallingUp()
        {
            return movementMode == MovementMode.Falling && Vector3.Dot(velocity, characterUp) > 0;
        }

        public bool IsFallingDown()
        {
            return movementMode == MovementMode.Falling && Vector3.Dot(velocity, characterUp) <= 0;
        }

        public bool IsSwimming()
        {
            return movementMode == MovementMode.Swimming;
        }

        public bool IsFlying()
        {
            return movementMode == MovementMode.Flying;
        }

        #endregion
    }
}

