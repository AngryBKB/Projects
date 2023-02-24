using UnityEngine;

namespace Platformer
{
    public class VirtualCamera : GameBehaviour, ICamera
    {
        [Header("Camera Settings")]
        [SerializeField]
        protected int priority;
        
        protected Transform cachedTransform;
        protected CameraBrain cameraBrain;
        protected bool isActivate;

        protected virtual void Awake()
        {
            cachedTransform = transform;
            cameraBrain = GameMode.Get().GetCameraBrain();
        }
        
        protected virtual void OnEnable()
        {
            if (cameraBrain != null)
            {
                cameraBrain.RegisterCamera(this);
            }
        }
        
        protected virtual void Start()
        {
            
        }
        
        protected virtual void OnDisable()
        {
            if (cameraBrain != null)
            {
                cameraBrain.UnregisterCamera(this);
            }
        }
        
        public bool ScreenPointToWorld(Vector3 screenPoint, RaycastHit[] hits, LayerMask layerMask, out Vector3 point, float maxDistance = 1000)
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

        public bool IsBlending()
        {
            return cameraBrain.IsBlending();
        }
        
        public virtual string GetName()
        {
            return name;
        }

        public virtual bool IsActivate()
        {
            return isActivate;
        }

        public virtual void OnUpdate(float deltaTime)
        {
            
        }
        
        public virtual void BlendTo(ICamera to)
        {
            cameraBrain.BlendTo(to);
        }
        
        public virtual void BlendTo(ICamera from, ICamera to)
        {
            cameraBrain.BlendTo(from, to);
        }
        
        public virtual void BlendTo(ICamera to, LerpMethod lerpMethod, float duration)
        {
            cameraBrain.BlendTo(to, lerpMethod, duration);
        }
        
        public virtual void BlendTo(ICamera from, ICamera to, LerpMethod lerpMethod, float duration)
        {
            cameraBrain.BlendTo(from, to, lerpMethod, duration);
        }

        public virtual int GetPriority()
        {
            return priority;
        }

        public virtual void SetPriority(int value)
        {
            if (priority == value)
            {
                return;
            }
            
            priority = value;
            cameraBrain.PriorityChange(this);
        }

        public virtual void Activate()
        {
            isActivate = true;
        }

        public virtual void Unactivate()
        {
            isActivate = false;
        }

        public virtual Vector3 GetPosition()
        {
            return cachedTransform.position;
        }
        
        public void SetPosition(Vector3 value)
        {
            cachedTransform.position = value;
        }

        public virtual Quaternion GetRotation()
        {
            return cachedTransform.rotation;
        }
        
        public void SetRotation(Quaternion value)
        {
            cachedTransform.rotation = value;
        }
        
        public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
        {
            cachedTransform.SetPositionAndRotation(position, rotation);
        }
        
        public virtual void OnBlendFrom(ICamera form)
        {
            
        }

        public virtual void OnBlendTo(ICamera to)
        {
            
        }

        public virtual Vector3 ProcessInputValue(Vector2 inputValue)
        {
            return new Vector3(inputValue.x, 0, inputValue.y);
        }
    }
}