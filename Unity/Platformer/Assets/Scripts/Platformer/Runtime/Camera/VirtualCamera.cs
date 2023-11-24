using UnityEngine;

namespace Platformer
{
    public class VirtualCamera : CameraBase, ICamera
    {
        [Header("Camera Settings")]
        [SerializeField]
        protected int priority;

        [SerializeField]
        protected int applyPlayer = int.MaxValue;

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            
        }
#endif

        protected virtual void OnEnable()
        {
            Cameras.Register(this);
        }
        
        protected virtual void Start()
        {
            
        }
        
        protected virtual void OnDisable()
        {
            Cameras.Unregister(this);
        }

        public virtual string GetName()
        {
            return name;
        }

        public bool CanApply(CameraBrain cameraBrain)
        {
            var playerController = (PlayerController)cameraBrain.GetOwner();
            return (applyPlayer & (int)playerController.GetPlayerID()) != 0;
        }

        public virtual void OnUpdate(float deltaTime)
        {
            
        }

        public override int GetPriority()
        {
            return priority;
        }

        public override void SetPriority(int value)
        {
            priority = value;
        }

        public virtual void OnBlendIn(CameraBrain cameraBrain, ICamera outCamera)
        {
            
        }

        public virtual void OnBlendOut(CameraBrain cameraBrain, ICamera inCamera)
        {
            
        }
    }
}