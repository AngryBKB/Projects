using UnityEngine;

namespace Platformer
{
    public class VirtualCamera : CameraBase, ICamera
    {
        [Header("Camera Settings")]
        [SerializeField]
        protected int priority;
        
        protected CameraBrain cameraBrain;

        protected override void Awake()
        {
            base.Awake();
            cameraBrain = GameMode.Get().GetCameraBrain();
        }
        
#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            
        }
#endif
        
        protected virtual void OnEnable()
        {
            if (cameraBrain != null)
            {
                cameraBrain.Register(this);
            }
        }
        
        protected virtual void Start()
        {
            
        }
        
        protected virtual void OnDisable()
        {
            if (cameraBrain != null)
            {
                cameraBrain.Unregister(this);
            }
        }
        
        public override bool ScreenPointToWorld(Vector3 screenPoint, RaycastHit[] hits, LayerMask layerMask, out Vector3 point, float maxDistance = 1000)
        {
            var ray = cameraBrain.GetCamera().ScreenPointToRay(screenPoint);
            var num = Physics.RaycastNonAlloc(ray, hits, maxDistance, layerMask.value);
            if (num > 0)
            {
                var hit = new RaycastHit();
                for (var i = 0; i < num; i++)
                {
                    if (hits[i].distance == 0)
                    {
                        continue;
                    }
                
                    if (hit.distance == 0 || hits[i].distance < hit.distance)
                    {
                        hit = hits[i];
                    }
                }
    
                point = hit.point;
                return true;
            }
            
            point = Vector3.zero;
            return false;
        }

        public virtual void OnBlendIn(ICamera outCamera)
        {
            
        }

        public virtual void OnBlendOut(ICamera inCamera)
        {
            
        }

        public virtual string GetName()
        {
            return name;
        }

        public virtual bool IsActivate()
        {
            return cameraBrain.IsActivate(this);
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
    }
}