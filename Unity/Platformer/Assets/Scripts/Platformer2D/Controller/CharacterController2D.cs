using Platformer.Common;
using UnityEngine;

namespace Platformer2D
{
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

        [Header("Raycasting")] [Range(1, 10)] public int horizontalRaysNumber = 4;
        [Range(0, 10)] public float horizontalRaysOffset = 0.03f;
        [Range(0, 10)] public float horizontalRaysHeightTolerance = 0.05f;
        [Range(0.001f, 1f)] public float horizontalMovementTolerance = 0.01f;
        [Range(1, 10)] public int verticalRaysNumber = 4;
        [Range(0, 10)] public float verticalRaysOffset = 0.03f;

        [Header("Debug")] public bool drawDebugHorizontalRays;
        public bool drawDebugVerticalRays;
        public bool drawDebugGroundedRays;
        public bool drawDebugBoxColliderBounds;
        
        #endregion

        public CharacterController2DState state { get; } = new CharacterController2DState();
        public CharacterController2DParameters getParameters => parameters;

        private Vector2 newPosition;
        private BoxColliderBounds boxColliderBounds;
        private Vector2 speed;
        private Vector2 externalForce;
        public Vector2 Speed => speed;

        private RaycastHit2D[] horizontalRaycastHits;
        private RaycastHit2D[] verticalRaycastHits;

        private Direction2 movementDirection;
        public Direction2 MovementDirection => movementDirection;
        private Direction2 lastMovementDirection;

        [Space] [ReadOnly] public Collider2D standingOn;
        [ReadOnly] public Collider2D sideOn;

        private float deltaTime => Time.deltaTime;

        // Start is called before the first frame update
        private void Awake()
        {
            state.Reset();
            transformCache = transform;
            boxCollider = GetComponent<BoxCollider2D>();

            boxColliderBounds.Init(boxCollider, transformCache);
            verticalRaycastHits = new RaycastHit2D[verticalRaysNumber];
            horizontalRaycastHits = new RaycastHit2D[horizontalRaysNumber];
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
            state.Reset();
            standingOn = null;
            sideOn = null;
        }        
        
        private void ApplyGravity()
        {
            speed.y += parameters.gravity * deltaTime;
            newPosition = speed * deltaTime;
        }

        private void CalcRayParameters()
        {
            boxColliderBounds.TransformBounds();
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

            lastMovementDirection = movementDirection;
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
            var horizontalOffset = horizontalRaysOffset * -dir * cacheRight;
            var rayStart = boxColliderBounds.bottomCenter + verticalOffset + horizontalOffset;
            var rayEnd = boxColliderBounds.topCenter - verticalOffset + horizontalOffset;
            
            var rayLength = boxColliderBounds.width / 2 + horizontalRaysOffset * 2 + horizontalMovementTolerance;
            if (direction == movementDirection)
            {
                rayLength += Mathf.Abs(newPosition.x);
            }
            
            var rayDirection = cacheRight * dir;
            for (var i = 0; i < horizontalRaysNumber; i++)
            {
                var rayPoint = Vector2.Lerp(rayStart, rayEnd, (float)i / (horizontalRaysNumber - 1));
                var raycastHit = Physics2DHelper.Raycast(rayPoint, rayDirection, rayLength, platformMask, drawDebugHorizontalRays);
                horizontalRaycastHits[i] = raycastHit;
                if (horizontalRaycastHits[i])
                {
                    var hitAngle = Mathf.Abs(Vector2.Angle(raycastHit.normal, cacheUp));
                    if (direction == movementDirection)
                    {
                        state.lateralSlopeAngle = hitAngle;
                    }

                    if (hitAngle >= parameters.slopLimit)
                    {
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
                            newPosition.x = dir * (raycastHit.distance - boxColliderBounds.width / 2 - horizontalRaysOffset - horizontalMovementTolerance);
                        }

                        break;  
                    }
                }
            }
        }
        
        private void RaycastBelow()
        {
            if (!state.wasGroundedLastFrame && speed.y > 0)
            {
                return;
            }
            
            if (verticalRaycastHits.Length != verticalRaysNumber)
            {
                verticalRaycastHits = new RaycastHit2D[verticalRaysNumber];
            }

            var cacheUp = (Vector2)transformCache.up;
            var verticalOffset = cacheUp * verticalRaysOffset;
            var horizontalOffset = (Vector2)transformCache.right * newPosition.x;
            var rayStart = boxColliderBounds.leftCenter + verticalOffset + horizontalOffset;
            var rayEnd = boxColliderBounds.rightCenter + verticalOffset + horizontalOffset;
            var rayLength = boxColliderBounds.height / 2 + verticalRaysOffset * 2;
            if (newPosition.y < 0)
            {
                rayLength -= newPosition.y;
            }

            var smallestDistance = float.MaxValue;
            var smallestDistanceIndex = -1;
            var rayDirection = -cacheUp;
            for (var i = 0; i < verticalRaysNumber; i++)
            {
                var rayPoint = Vector2.Lerp(rayStart, rayEnd, (float)i / (verticalRaysNumber - 1));
                var raycast = Physics2DHelper.Raycast(rayPoint, rayDirection, rayLength, platformMask, drawDebugVerticalRays);
                verticalRaycastHits[i] = raycast;
                if (raycast)
                {
                    var distance = raycast.distance;
                    if (distance < smallestDistance)
                    {
                        smallestDistance = distance;
                        smallestDistanceIndex = i;
                    }
                }
            }

            if (smallestDistanceIndex >= 0)
            {
                //if ((!state.wasGroundedLastFrame && speed.y > 0) == false)
                //{
                    if (speed.y <= 0 || externalForce.y <= 0)
                    {
                        state.isCollidingBelow = true;
                        standingOn = verticalRaycastHits[smallestDistanceIndex].collider;
                        var distance = verticalRaycastHits[smallestDistanceIndex].distance;
                        newPosition.y = -distance + boxColliderBounds.height / 2 + verticalRaysOffset;
                    } 
                //}
            }
        }

        private void RaycastAbove()
        {
            if (verticalRaycastHits.Length != verticalRaysNumber)
            {
                verticalRaycastHits = new RaycastHit2D[verticalRaysNumber];
            }

            var cacheUp = (Vector2)transformCache.up;
            var verticalOffset = -cacheUp * verticalRaysOffset;
            var horizontalOffset = (Vector2)transformCache.right * newPosition.x;
            var rayStart = boxColliderBounds.leftCenter - verticalOffset + horizontalOffset;
            var rayEnd = boxColliderBounds.rightCenter - verticalOffset + horizontalOffset;
            var rayLength = boxColliderBounds.height / 2 + verticalRaysOffset * 2;
            if (newPosition.y > 0)
            {
                rayLength += newPosition.y;
            }

            for (var i = 0; i < verticalRaysNumber; i++)
            {
                var rayPoint = Vector2.Lerp(rayStart, rayEnd, (float)i / (verticalRaysNumber - 1));
                var raycast = Physics2DHelper.Raycast(rayPoint, cacheUp, rayLength, platformMask, drawDebugVerticalRays);
                verticalRaycastHits[i] = raycast;
                if (raycast)
                {
                    state.isCollidingAbove = true;
                    if (newPosition.y > parameters.minMoveDistance)
                    {
                        newPosition.y = raycast.distance - boxColliderBounds.height / 2 - verticalRaysOffset;
                    }

                    if (speed.y > 0)
                    {
                        speed.y = 0;
                    }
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
            var rayStart = movementDirection == Direction2.Left ? boxColliderBounds.leftBottomCorner : boxColliderBounds.rightBottomCorner;
            rayStart += cacheUp * verticalRaysOffset + (Vector2)transformCache.right * newPosition.x;
            var raycastHit = Physics2DHelper.Raycast(rayStart, -cacheUp, parameters.raycastGroundedLength, platformMask, drawDebugGroundedRays, true);
            if (raycastHit)
            {
                state.groundDistance = raycastHit.distance;
                if (state.isCollidingBelow)
                {
                    var hitAngle = Mathf.Abs(Vector2.Angle(raycastHit.normal, cacheUp));
                    state.belowSlopeAngle = hitAngle;

                    //slop limit
                    // if (Mathf.Abs(newPosition.x) > parameters.minMoveDistance)
                    // {
                    //     var movementAngle = Vector2.Angle(raycastHit.normal, (int)movementDirection * transformCache.right);
                    //     if (hitAngle >= parameters.slopLimit )
                    //     {
                    //         if (movementAngle > 90)
                    //         {
                    //             newPosition.x = 0;
                    //         }
                    //     }
                    //     else
                    //     {
                    //         var rag = Mathf.Deg2Rad * hitAngle;
                    //         if (movementAngle > 90)
                    //         {
                    //             var m1 = newPosition.magnitude;
                    //             var x = newPosition.x;
                    //             newPosition.x = Mathf.Cos(rag) * x;
                    //             newPosition.y += Mathf.Sin(rag) * x;
                    //             var m2 = newPosition.magnitude;
                    //         }
                    //         else if (movementAngle < 90)
                    //         {
                    //             var x = newPosition.x;
                    //             newPosition.x = Mathf.Cos(rag) * x;
                    //             newPosition.y += Mathf.Sin(rag) * x;
                    //         }
                    //     }
                    // }
                }
            }
        }

        private void MoveTransform()
        {
            if (float.IsNaN(newPosition.x) || float.IsNaN(newPosition.y))
            {
                return;
            }

            if (Mathf.Abs(newPosition.y) < parameters.minMoveDistance)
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
            }

            transform.Translate(newPosition, Space.Self);
        }

        private void FrameEnd()
        {
            externalForce.x = 0;
            externalForce.y = 0;
            state.isFalling = newPosition.y < -parameters.minMoveDistance && !state.isCollidingBelow;
            Physics2D.SyncTransforms();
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