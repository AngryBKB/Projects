using System.Collections;
using Platformer.Common;
using UnityEngine;

namespace Platformer2D
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public class CharacterController2D : MonoBehaviour
    {
        #region Components

        private Transform transformCache;
        private BoxCollider2D boxCollider;

        #endregion

        #region Parameters

        [Header("Default Parameters")] [SerializeField]
        private CharacterController2DParameters parameters;

        [Header("Collisions")] public LayerMask platformMask;
        public LayerMask oneWayPlatformMask;
        public LayerMask movingPlatformMask;
        public LayerMask movingOneWayPlatformMask;
        private LayerMask platformWithoutOneWay;
        
        public DetachmentMethods detachmentMethod = DetachmentMethods.Object;

        [Header("Raycasting")] [Range(1, 10)] public int horizontalRaysNumber = 4;
        [Range(0, 10)] public float horizontalRaysOffset = 0.03f;
        [Range(0, 10)] public float horizontalRaysHeightTolerance = 0.05f;
        //[Range(0.0001f, 1f)] public float horizontalMovementTolerance = 0.0001f;
        [Range(1, 10)] public int verticalRaysNumber = 4;
        [Range(0, 10)] public float verticalRaysOffset = 0.03f;
        [Range(1, 10)] public float onMovingPlatformRaycastLengthMultiplier = 2f;

        [Header("Debug")] public bool drawDebugHorizontalRays;
        public bool drawDebugVerticalRays;
        public bool drawDebugGroundedRays;
        public bool drawDebugBoxColliderBounds;
        
        #endregion

        public CharacterController2DState state { get; } = new CharacterController2DState();
        public CharacterController2DParameters Parameters => parameters;

        private Vector2 newPosition;
        private Vector2 extraPosition;
        private BoxColliderBounds boxColliderBounds;
        private Vector2 speed;
        private Vector2 externalForce;
        private bool gravityActive;
        public Vector2 Speed => speed;

        private RaycastHit2D[] horizontalRaycastHits;
        private RaycastHit2D[] verticalRaycastHits;

        private Direction2 movementDirection;
        public Direction2 MovementDirection => movementDirection;
        private Direction2 lastMovementDirection;

        [Space] [ReadOnly] [SerializeField] private Collider2D standingOn;
        [ReadOnly] [SerializeField] private Collider2D standingOnLastFrame;
        [ReadOnly] [SerializeField] private Collider2D sideOn;
        [ReadOnly] [SerializeField] private PathMovement pathMovement;
        [ReadOnly] [SerializeField] private Collider2D ignoreCollider;
        [ReadOnly] [SerializeField] private LayerMask ignoreLayerMask;

        private static float deltaTime => Time.deltaTime;

        // Start is called before the first frame update
        private void Awake()
        {
            state.Reset();
            transformCache = transform;
            boxCollider = GetComponent<BoxCollider2D>();

            boxColliderBounds.Init(boxCollider, transformCache);
            verticalRaycastHits = new RaycastHit2D[verticalRaysNumber];
            horizontalRaycastHits = new RaycastHit2D[horizontalRaysNumber];
            platformWithoutOneWay = platformMask.value & ~oneWayPlatformMask.value & ~movingOneWayPlatformMask.value;
            GravityActive(true);
        }

        // Update is called once per frame
        private void Update()
        {
            if (Time.timeScale != 0)
            {
                Frame();
            }
        }

        private void Frame()
        {
            FrameStart();

            ApplyGravity();
            HandleMovingPlatforms();
            CalcRayParameters();
            DetermineMovementDirection();
            RaycastHorizontal(Direction2.Left);
            RaycastHorizontal(Direction2.Right);
            RaycastBelow();
            RaycastAbove();
            RaycastGrounded();
            MoveTransform();

            FrameEnd();
        }

        private void FrameStart()
        {
            state.wasGroundedLastFrame = state.isGrounded;
            state.wasOnMovingPlatformLastFrame = state.isOnMovingPlatform;
            state.Reset();
            standingOnLastFrame = standingOn;
            standingOn = null;
            sideOn = null;
        }        
        
        private void ApplyGravity()
        {
            if (gravityActive)
            {
                speed.y += parameters.gravity * deltaTime;
            }
            
            newPosition = speed * deltaTime;
            extraPosition.x = 0;
            extraPosition.y = 0;
        }

        private void CalcRayParameters()
        {
            boxColliderBounds.TransformBounds();
            if (extraPosition != Vector2.zero)
            {
                boxColliderBounds.AddOffset(extraPosition);
            }
            
            if (drawDebugBoxColliderBounds)
            {
                boxColliderBounds.DrawDebug();
            }
        }

        private void DetermineMovementDirection()
        {
            movementDirection = lastMovementDirection;
            if (speed.x < -parameters.minMoveDistance)
            {
                movementDirection = Direction2.Left;
            }
            else if (speed.x > parameters.minMoveDistance)
            {
                movementDirection = Direction2.Right;
            }
            else if (externalForce.x < -parameters.minMoveDistance)
            {
                movementDirection = Direction2.Left;
            }
            else if (externalForce.x > parameters.minMoveDistance)
            {
                movementDirection = Direction2.Right;
            }

            if (state.wasOnMovingPlatformLastFrame && pathMovement)
            {
                var movingPlatformSpeed = Mathf.Abs(pathMovement.Speed.x);
                if (movingPlatformSpeed > parameters.minMoveDistance && movingPlatformSpeed > Mathf.Abs(speed.x))
                {
                    movementDirection = (Direction2)Mathf.Sign(pathMovement.Speed.x);
                }
            }

            lastMovementDirection = movementDirection;
        }

        private void HandleMovingPlatforms()
        {
            if (state.wasOnMovingPlatformLastFrame && pathMovement)
            {
                //transformCache.Translate(transformCache.rotation * pathMovement.Speed * deltaTime, Space.Self);
                extraPosition += (Vector2)pathMovement.Speed * deltaTime;
                newPosition.y = pathMovement.Speed.y * deltaTime;
            }
        }

        private void RaycastHorizontal(Direction2 direction)
        {
            if (horizontalRaycastHits.Length != horizontalRaysNumber)
            {
                horizontalRaycastHits = new RaycastHit2D[horizontalRaysNumber];
            }

            var dir = (int)direction;
            var cacheRight = (Vector2)transformCache.right;
            var cacheUp = (Vector2)transformCache.up;
            var verticalOffset = cacheUp * horizontalRaysHeightTolerance;
            //var horizontalOffset = Vector2.zero;//horizontalRaysOffset * -dir * cacheRight;
            var rayStart = boxColliderBounds.bottomCenter + verticalOffset;// + horizontalOffset;
            var rayEnd = boxColliderBounds.topCenter - verticalOffset;// + horizontalOffset;
            var selfLength = boxColliderBounds.width / 2 + horizontalRaysOffset;
            var rayLength = selfLength;
            if (direction == movementDirection)
            {
                rayLength += Mathf.Abs(newPosition.x);
                if (state.wasOnMovingPlatformLastFrame)
                {
                    rayLength += Mathf.Abs(extraPosition.x);
                }
            }

            var layerMask = platformMask.value;
            if (ignoreLayerMask.value != 0)
            {
                layerMask &= ~ignoreLayerMask.value;
            }
            
            var smallestDistance = float.MaxValue;
            var smallestDistanceIndex = -1;
            var rayDirection = cacheRight * dir;
            for (var i = 0; i < horizontalRaysNumber; i++)
            {
                var rayPoint = Vector2.Lerp(rayStart, rayEnd, (float)i / (horizontalRaysNumber - 1));
                var raycastHit = Physics2DHelper.Raycast(rayPoint, rayDirection, rayLength, layerMask, drawDebugHorizontalRays);
                if (raycastHit)
                {
                    if (raycastHit.collider == ignoreCollider)
                    {
                        continue;
                    }
                    
                    horizontalRaycastHits[i] = raycastHit;
                    var hitAngle = Mathf.Abs(Vector2.Angle(raycastHit.normal, cacheUp));
                    // if (direction == movementDirection)
                    // {
                    //     state.lateralSlopeAngle = hitAngle;
                    // }
                    
                    if (hitAngle > 90 && IsOneWayPlatforms(raycastHit.collider))
                    {
                        continue;
                    }

                    if (hitAngle >= 80 && smallestDistance > raycastHit.distance)
                    {
                        smallestDistance = raycastHit.distance;
                        smallestDistanceIndex = i;
                    }
                }
            }

            if (smallestDistanceIndex >= 0)
            {
                var raycastHit = horizontalRaycastHits[smallestDistanceIndex];
                if (direction == Direction2.Left)
                {
                    state.isCollidingLeft = true;
                }
                else
                {
                    state.isCollidingRight = true;
                }

                if (direction == movementDirection)
                {
                    sideOn = raycastHit.collider;
                    newPosition.x = dir * (raycastHit.distance - selfLength);
                    if (Mathf.Abs(extraPosition.x) > 0 && (int)Mathf.Sign(extraPosition.x) == dir)
                    {
                        extraPosition.x = 0;
                    }
                }
            }
        }
        
        private void RaycastBelow()
        {
            // if (!state.wasGroundedLastFrame && speed.y > 0)
            // {
            //     return;
            // }
            
            if (verticalRaycastHits.Length != verticalRaysNumber)
            {
                verticalRaycastHits = new RaycastHit2D[verticalRaysNumber];
            }

            var cacheUp = (Vector2)transformCache.up;
            var verticalOffset = cacheUp * verticalRaysOffset;
            var horizontalOffset = (Vector2)transformCache.right * (newPosition.x + extraPosition.x);
            var rayStart = boxColliderBounds.leftCenter + verticalOffset + horizontalOffset;
            var rayEnd = boxColliderBounds.rightCenter + verticalOffset + horizontalOffset;
            var selfHeight = boxColliderBounds.height / 2 + verticalRaysOffset;
            var rayLength = selfHeight + verticalRaysOffset;
            
            if (state.wasOnMovingPlatformLastFrame)
            {
                rayLength *= onMovingPlatformRaycastLengthMultiplier;
            }
            
            if (newPosition.y < 0)
            {
                rayLength -= newPosition.y;
            }

            var smallestDistance = float.MaxValue;
            var smallestDistanceIndex = -1;
            var rayDirection = -cacheUp;
            var layerMask = GetLayerMaskWithoutIgnore(platformMask.value);
            for (var i = 0; i < verticalRaysNumber; i++)
            {
                var rayPoint = Vector2.Lerp(rayStart, rayEnd, (float)i / (verticalRaysNumber - 1));
                var raycastHit = Physics2DHelper.Raycast(rayPoint, rayDirection, rayLength, layerMask, drawDebugVerticalRays);
                if (raycastHit)
                {
                    if (raycastHit.collider == ignoreCollider)
                    {
                        continue;
                    }
                    
                    verticalRaycastHits[i] = raycastHit;
                    var distance = raycastHit.distance;
                    if (distance < smallestDistance)
                    {
                        smallestDistance = distance;
                        smallestDistanceIndex = i;
                    }
                }
            }

            if (smallestDistanceIndex >= 0)
            {
                var raycastHit = verticalRaycastHits[smallestDistanceIndex];
                var distance = raycastHit.distance;
                if (!state.wasGroundedLastFrame && speed.y > 0)
                {
                    if (distance < selfHeight && !IsOneWayPlatforms(raycastHit.collider))
                    {
                        //newPosition.y = -distance + selfHeight;
                        var y = -distance + selfHeight;
                        if (y > newPosition.y)
                        {
                            //transformCache.Translate(transformCache.rotation * new Vector3(0, y, 0));
                            extraPosition.y += y;
                            newPosition.y = 0;
                        }
                    }
                }
                else if (speed.y <= 0 || externalForce.y <= 0)
                {
                    state.isCollidingBelow = true;
                    state.isOnOneWayPlatform = IsOneWayPlatforms(raycastHit.collider);
                    standingOn = raycastHit.collider;
                    newPosition.y = -distance + selfHeight;

                    if (IsMovingPlatforms(raycastHit.collider))
                    {
                        var pm = raycastHit.collider.GetComponent<PathMovement>();
                        if (pm != null)
                        {
                            state.isOnMovingPlatform = true;
                            OnAttachMovingPlatforms(pm);
                        }
                        else
                        {
                            Debug.LogError($"can't find PathMovement component: {raycastHit.collider.gameObject.name}");
                        }
                    }
                }
            }
            
            if (!state.isCollidingBelow)
            {
                DetachMovingPlatforms();
            }
        }

        private void RaycastAbove()
        {
            if (verticalRaycastHits.Length != verticalRaysNumber)
            {
                verticalRaycastHits = new RaycastHit2D[verticalRaysNumber];
            }

            var cacheUp = (Vector2)transformCache.up;
            //var verticalOffset = Vector2.zero;//-cacheUp * verticalRaysOffset;
            var horizontalOffset = (Vector2)transformCache.right * (newPosition.x + extraPosition.x);
            var rayStart = boxColliderBounds.leftCenter /*- verticalOffset*/ + horizontalOffset;
            var rayEnd = boxColliderBounds.rightCenter /*- verticalOffset*/ + horizontalOffset;
            var selfLength = boxColliderBounds.height / 2 + verticalRaysOffset;
            var rayLength = selfLength; //+ (state.isGrounded ? verticalRaysOffset : newPosition.y);
            if (state.isGrounded)
            {
                rayLength += verticalRaysOffset;
            }
            else
            {
                if (newPosition.y > 0)
                {
                    rayLength += newPosition.y;
                }

                if (extraPosition.y > 0)
                {
                    rayLength += extraPosition.y;
                }
            }

            var layerMask = GetLayerMaskWithoutIgnore(platformWithoutOneWay.value);
            for (var i = 0; i < verticalRaysNumber; i++)
            {
                var rayPoint = Vector2.Lerp(rayStart, rayEnd, (float)i / (verticalRaysNumber - 1));
                var raycastHit = Physics2DHelper.Raycast(rayPoint, cacheUp, rayLength, layerMask, drawDebugVerticalRays);
                if (raycastHit)
                {
                    if (raycastHit.collider == ignoreCollider)
                    {
                        continue;
                    }
                    
                    verticalRaycastHits[i] = raycastHit;
                    var y = raycastHit.distance - selfLength;
                    if (y < 0)
                    {
                        if (y < newPosition.y)
                        {
                            //transformCache.Translate(transformCache.rotation * new Vector3(0, y, 0));
                            extraPosition.y += y;
                            if (newPosition.y > 0)
                            {
                                newPosition.y = 0;
                            }
                        }
                    }
                    else if (newPosition.y > 0)
                    {
                        newPosition.y = y;
                    }
                    
                    state.isCollidingAbove = true;
                    break;
                }
            }
        }

        private void RaycastGrounded()
        {
            if (parameters.raycastGroundedLength <= 0)
            {
                return;
            }

            var cacheUp = (Vector2)transformCache.up;
            var rayStart = movementDirection == Direction2.Left ? boxColliderBounds.leftCenter : boxColliderBounds.rightCenter;
            rayStart += (Vector2)transformCache.right * (newPosition.x + extraPosition.x);
            var raycastHit = Physics2DHelper.Raycast(rayStart, -cacheUp, parameters.raycastGroundedLength, GetLayerMaskWithoutIgnore(platformMask.value), drawDebugGroundedRays, true);
            if (raycastHit)
            {
                if (raycastHit.collider == ignoreCollider)
                {
                    return;
                }
                
                state.groundDistance = raycastHit.distance;
                if (state.isCollidingBelow && standingOn == raycastHit.collider)
                {
                    var hitAngle = Mathf.Abs(Vector2.Angle(raycastHit.normal, cacheUp));
                    state.belowSlopeAngle = hitAngle;

                    if (hitAngle > 0)
                    {
                        //slop limit
                        // var tempPosition = speed * deltaTime;
                        // if (Mathf.Abs(tempPosition.x) > parameters.minMoveDistance)
                        // {
                        //     var movementAngle = Vector2.Angle(raycastHit.normal, (int)movementDirection * transformCache.right);
                        //     if (hitAngle >= parameters.slopLimit )
                        //     {
                        //         if (movementAngle > 90)
                        //         {
                        //             newPosition.x = 0;
                        //             newPosition.y = 0;
                        //         }
                        //     }
                        //     else
                        //     {
                        //         var rag = Mathf.Deg2Rad * hitAngle;
                        //         var x = tempPosition.x;
                        //         if (movementAngle > 90)
                        //         {
                        //             tempPosition.x = Mathf.Cos(rag) * x;
                        //             tempPosition.y = Mathf.Sin(rag) * x;
                        //         }
                        //         else if (movementAngle < 90)
                        //         {
                        //             tempPosition.x = Mathf.Cos(rag) * x;
                        //             tempPosition.y = -Mathf.Sin(rag) * x;
                        //         }
                        //
                        //         newPosition = tempPosition;
                        //     }
                        // }

                        speed.x *= parameters.slopeAngleSpeedFactor.Evaluate(Mathf.Abs(hitAngle) * Mathf.Sign(speed.y));
                    }
                }
            }
        }

        private void MoveTransform()
        {
            if (float.IsNaN(newPosition.x) || float.IsNaN(newPosition.y))
            {
                return;
            }

            //if (Mathf.Abs(newPosition.y) < parameters.minMoveDistance)
            if (newPosition.y > 0 && newPosition.y < parameters.minMoveDistance)
            {
                newPosition.y = 0;
            }

            if (Mathf.Abs(newPosition.x) < parameters.minMoveDistance)
            {
                newPosition.x = 0;
            }

            if (deltaTime > 0)
            {
                speed = newPosition / deltaTime;
                ClampSpeed();
            }
            
            transformCache.Translate(newPosition + extraPosition, Space.Self);
        }

        private void FrameEnd()
        {
            externalForce.x = 0;
            externalForce.y = 0;
            state.isFalling = newPosition.y < -parameters.minMoveDistance && !state.isCollidingBelow;
        }

        private int GetLayerMaskWithoutIgnore(int layerMask)
        {
            if (ignoreLayerMask.value > 0)
            {
                layerMask &= ~ignoreLayerMask.value;
            }
            
            return layerMask;
        }
        
        public void DisableCollisionsWithOneWayPlatforms(float duration)
        {
            StartCoroutine(DisableCollisionsWithOneWayPlatformsCo(duration));
        }

        private IEnumerator DisableCollisionsWithOneWayPlatformsCo(float duration)
        {
            if (standingOn == null)
            {
                yield break;
            }
            
            if (detachmentMethod == DetachmentMethods.Layer)
            {
                AddIgnoreLayerMask(standingOn.gameObject.layer);
                yield return new WaitForSeconds(duration);
                ClearIgnoreLayerMask();
            }
            else
            {
                SetIgnoreCollider(standingOn);
                yield return new WaitForSeconds(duration);
                SetIgnoreCollider(null);
            }
        }

        public void DisableCollisionsWithMovingPlatforms(float duration)
        {
            if (pathMovement)
            {
                StartCoroutine(DisableCollisionsWithMovingPlatformsCo(duration));
            }
        }

        private IEnumerator DisableCollisionsWithMovingPlatformsCo(float duration)
        {
            if (standingOn == null)
            {
                yield break;
            }
            
            if (detachmentMethod == DetachmentMethods.Layer)
            {
                AddIgnoreLayerMask(standingOn.gameObject.layer);
                yield return new WaitForSeconds(duration);
                ClearIgnoreLayerMask();
            }
            else
            {
                SetIgnoreCollider(standingOn);
                yield return new WaitForSeconds(duration);
                SetIgnoreCollider(null);
            }
        }

        private void SetIgnoreCollider(Collider2D c)
        {
            ignoreCollider = c;
        }

        private void AddIgnoreLayerMask(int layer)
        {
            ignoreLayerMask.value |= 1 << layer;
        }

        private void RemoveIgnoreLayerMask(int layer)
        {
            ignoreLayerMask.value &= ~ (1 << layer);
        }

        private void ClearIgnoreLayerMask()
        {
            ignoreLayerMask.value = 0;
        }

        private void OnAttachMovingPlatforms(PathMovement pm)
        {
            if (pathMovement != pm)
            {
                GravityActive(false);
                pathMovement = pm;
            }
        }

        public void DetachMovingPlatforms()
        {
            if (pathMovement == null)
            {
                return;
            }
            
            pathMovement = null;
            GravityActive(true);
        }

        public void GravityActive(bool active)
        {
            gravityActive = active;
        }

        private bool IsOneWayPlatforms(Component c)
        {
            var layer = c.gameObject.layer;
            return oneWayPlatformMask.Contains(layer) || movingOneWayPlatformMask.Contains(layer);
        }

        private bool IsMovingPlatforms(Component c)
        {
            var layer = c.gameObject.layer;
            return movingPlatformMask.Contains(layer) || movingOneWayPlatformMask.Contains(layer);
        }

        public void SetMovementDirection(Direction2 direction)
        {
            movementDirection = direction;
            lastMovementDirection = MovementDirection;
        }

        public void AddHorizontalForce(float x)
        {
            speed.x += x;
            externalForce.x += x;
            ClampSpeed();
            ClampExternalForce();
        }

        public void SetHorizontalForce(float x)
        {
            speed.x = x;
            externalForce.x = x;
            ClampSpeed();
            ClampExternalForce();
        }
        
        public void AddVerticalForce(float y)
        {
            speed.y += y;
            externalForce.y += y;
            ClampSpeed();
            ClampExternalForce();
        }
        
        public void SetVerticalForce(float y)
        {
            speed.y = y;
            externalForce.y = y;
            ClampSpeed();
            ClampExternalForce();
        }

        private void ClampSpeed()
        {
            speed.x = Mathf.Clamp(speed.x,-parameters.maxVelocity.x,parameters.maxVelocity.x);
            speed.y = Mathf.Clamp(speed.y,-parameters.maxVelocity.y,parameters.maxVelocity.y);
        }

        private void ClampExternalForce()
        {
            externalForce.x = Mathf.Clamp(externalForce.x,-parameters.maxVelocity.x,parameters.maxVelocity.x);
            externalForce.y = Mathf.Clamp(externalForce.y,-parameters.maxVelocity.y,parameters.maxVelocity.y);
        }
    }
}