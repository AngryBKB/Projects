using UnityEngine;

namespace Platformer.Common
{
    [DisallowMultipleComponent]
    public class CharacterControllerBase : MonoBehaviour
    {
        #region Components
        protected Transform transformCache;
        #endregion
        
        #region Parameters
        
        [Header("Default Parameters")] [SerializeField]
        protected CharacterControllerParameters parameters;
        
        #endregion
        
        [Header("Collisions")] public LayerMask platformMask;
        public LayerMask oneWayPlatformMask;
        public LayerMask movingPlatformMask;
        public LayerMask movingOneWayPlatformMask;
        
        public DetachmentMethods detachmentMethod = DetachmentMethods.Object;

        protected CharacterControllerState state = new CharacterControllerState();
        public CharacterControllerState State => state;
        
        protected Vector2 speed;
        public Vector2 Speed => speed;

        public CharacterControllerParameters Parameters => parameters;
        
        protected static float deltaTime => Time.deltaTime;

        protected virtual void Awake()
        {
            transformCache = transform;
            state.Reset();
        }

        protected virtual void Update()
        {
            
        }

        public virtual void SetMovementDirection(Vector2 direction)
        {
            
        }

        public virtual void DisableCollisionsWithOneWayPlatforms(float duration)
        {
            
        }

        public virtual void DisableCollisionsWithMovingPlatforms(float duration)
        {
            
        }
        
        public virtual void AddHorizontalForce(float x)
        {
            speed.x += x;
            ClampSpeed();
        }

        public virtual void SetHorizontalForce(float x)
        {
            speed.x = x;
            ClampSpeed();
        }
        
        public virtual void AddVerticalForce(float y)
        {
            speed.y += y;
            ClampSpeed();
        }
        
        public virtual void SetVerticalForce(float y)
        {
            speed.y = y;
            ClampSpeed();
        }

        protected void ClampSpeed()
        {
            speed.x = Mathf.Clamp(speed.x, -parameters.maxVelocity.x, parameters.maxVelocity.x);
            speed.y = Mathf.Clamp(speed.y, -parameters.maxVelocity.y, parameters.maxVelocity.y);
        }
    }
}