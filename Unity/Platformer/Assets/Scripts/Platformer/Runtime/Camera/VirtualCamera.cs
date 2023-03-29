using UnityEngine;

namespace Platformer
{
    [DisallowMultipleComponent]
    public class VirtualCamera : MonoBehaviour, ICamera
    {
        [Header("Camera Settings")]
        [SerializeField]
        protected int priority;
        
        protected Transform cachedTransform;
        protected CameraBrain cameraBrain;

        protected virtual void Awake()
        {
            cachedTransform = transform;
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
        
        public virtual void OnBlendIn(ICamera outCamera)
        {
            
        }

        public virtual void OnBlendOut(ICamera inCamera)
        {
            
        }
        
        public virtual void OnZoom(float value)
        {
            
        }

        public virtual void AddPitch(float value)
        {
            
        }

        public virtual void AddYaw(float value)
        {
            
        }

        public virtual void AddRoll(float value)
        {
            
        }

        public virtual Vector3 ProcessInputValue(Vector2 inputValue)
        {
            return new Vector3(inputValue.x, 0, inputValue.y);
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

        public virtual int GetPriority()
        {
            return priority;
        }

        public virtual void SetPriority(int value)
        {
            priority = value;
        }

        public virtual Vector3 GetPosition()
        {
            return cachedTransform.position;
        }

        public virtual void SetPosition(Vector3 position)
        {
            cachedTransform.position = position;
        }

        public virtual Quaternion GetRotation()
        {
            return cachedTransform.rotation;
        }
        
        public virtual void SetRotation(Quaternion value)
        {
            cachedTransform.rotation = value;
        }
        
        public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
        {
            cachedTransform.SetPositionAndRotation(position, rotation);
        }
    }
}