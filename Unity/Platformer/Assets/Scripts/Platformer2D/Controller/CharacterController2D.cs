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

        [Header("Raycasting")] public int horizontalRaysNumber = 4;
        public float horizontalRaysOffset = 0.03f;
        public int verticalRaysNumber = 4;
        public float verticalRaysOffset = 0.03f;

        [Header("Debug")] public bool drawDebugHorizontalRays;
        public bool drawDebugVerticalRays;
        public bool drawDebugBoxColliderBounds;

        #endregion

        public CharacterController2DState state { get; } = new CharacterController2DState();
        public CharacterController2DParameters getParameters => parameters;

        private Vector2 newPosition;
        private BoxColliderBounds boxColliderBounds;
        private Vector2 speed;

        private RaycastHit2D[] verticalRaycastHits;

        [Space]
        [ReadOnly]
        public GameObject StandingOn;
        public Collider2D StandingOnCollider { get; protected set; }

        private float deltaTime => Time.deltaTime;
        protected const float SmallValue = 0.0001f;

        // Start is called before the first frame update
        private void Awake()
        {
            state.Reset();
            transformCache = transform;
            boxCollider = GetComponent<BoxCollider2D>();

            boxColliderBounds.Init(boxCollider);
            verticalRaycastHits = new RaycastHit2D[verticalRaysNumber];
        }

        // Update is called once per frame
        private void Update()
        {
            Frame();
        }

        private void Frame()
        {
            FrameStart();

            ApplyGravity();
            CalcRayParameters();

            newPosition = speed * deltaTime;
            RaycastBelow();
            MoveTransform();

            FrameEnd();
        }

        private void FrameStart()
        {
            state.wasGroundedLastFrame = state.isGrounded;
            state.Reset();
            StandingOn = null;
            StandingOnCollider = null;
        }

        private void CalcRayParameters()
        {
            boxColliderBounds.TransformBounds(transformCache);
            if (drawDebugBoxColliderBounds)
            {
                boxColliderBounds.DrawDebug();
            }
        }

        private void FrameEnd()
        {
            Physics2D.SyncTransforms();
        }

        private void RaycastBelow()
        {
            if (verticalRaycastHits.Length != verticalRaysNumber)
            {
                verticalRaycastHits = new RaycastHit2D[verticalRaysNumber];
            }

            var horizontalOffset = (Vector2)transformCache.right * newPosition.x;
            var rayVerticalStart = (boxColliderBounds.bottomLeftCorner + boxColliderBounds.topLeftCorner) / 2 + horizontalOffset;
            var rayVerticalEnd = (boxColliderBounds.bottomRightCorner + boxColliderBounds.topRightCorner) / 2 + horizontalOffset;
            var rayLength = boxColliderBounds.height / 2 + verticalRaysOffset;
            if (newPosition.y < 0)
            {
                rayLength += Mathf.Abs(newPosition.y);
            }

            var smallestDistance = float.MaxValue;
            var smallestDistanceIndex = -1;
            for (var i = 0; i < verticalRaysNumber; i++)
            {
                var rayVerticalPoint = Vector2.Lerp(rayVerticalStart, rayVerticalEnd, (float)i / (verticalRaysNumber - 1));
                verticalRaycastHits[i] = Physics2DHelper.Raycast(rayVerticalPoint, Vector2.down, rayLength, platformMask, drawDebugVerticalRays);
                if (verticalRaycastHits[i])
                {
                    var distance = verticalRaycastHits[i].distance;
                    if (distance < smallestDistance)
                    {
                        smallestDistance = distance;
                        smallestDistanceIndex = i;
                    }
                }
            }

            if (smallestDistanceIndex >= 0)
            {
                state.isCollidingBelow = true;
                StandingOnCollider = verticalRaycastHits[smallestDistanceIndex].collider;
                StandingOn = verticalRaycastHits[smallestDistanceIndex].collider.gameObject;
                if (newPosition.y < 0)
                {
                    var distance = verticalRaycastHits[smallestDistanceIndex].distance;
                    newPosition.y = -distance + boxColliderBounds.height / 2 + verticalRaysOffset;
                }
            }
            else
            {
                state.isFalling = true;
            }
        }

        private void MoveTransform()
        {
            if (float.IsNaN(newPosition.x) || float.IsNaN(newPosition.y))
            {
                return;
            }

            if (Mathf.Abs(newPosition.y) < SmallValue)
            {
                newPosition.y = 0;
            }

            if (Mathf.Abs(newPosition.x) < SmallValue)
            {
                newPosition.x = 0;
            }

            if (deltaTime > 0)
            {
                speed = newPosition / deltaTime;
            }

            transform.Translate(newPosition, Space.Self);
        }

        private void ApplyGravity()
        {
            speed.y += parameters.gravity * deltaTime;
        }
        
        public virtual void AddVerticalForce(float y)
        {
            speed.y += y;
            ClampSpeed();
        }
        
        protected virtual void ClampSpeed()
        {
            speed.x = Mathf.Clamp(speed.x,-parameters.maxVelocity.x,parameters.maxVelocity.x);
            speed.y = Mathf.Clamp(speed.y,-parameters.maxVelocity.y,parameters.maxVelocity.y);
        }
    }
}