using System;
using UnityEngine;
using UnityEngine.Events;

namespace Platformer
{
    public partial class CharacterMovement
    {
        [Serializable]
        public class CollidedEvent : UnityEvent<CollisionResult>
        {
            
        }
        
        [Serializable]
        public class FindGroundEvent : UnityEvent<GroundInfo>
        {
            
        }

        [Serializable]
        public class PlatformChangedEvent : UnityEvent<Rigidbody>
        {
            
        }

        [Serializable]
        public class MovementModeChangedEvent : UnityEvent<MovementMode, int>
        {
            
        }

        [Serializable]
        public class CrouchStateChangedEvent : UnityEvent<bool, float>
        {
            
        }
    }
    
    public partial class GameMode
    {
        [Serializable]
        public class PauseEvent : UnityEvent<bool>
        {
            
        }
    }
}