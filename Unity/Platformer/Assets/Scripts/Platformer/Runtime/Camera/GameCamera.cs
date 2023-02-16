using UnityEngine;

namespace Platformer
{
    [DefaultExecutionOrder(99)]
    public class GameCamera : MonoBehaviour, ICamera
    {
        [Header("Camera Settings")]
        [SerializeField]
        protected int priority;

        [SerializeField]
        protected CameraClearFlags clearFlags = CameraClearFlags.Skybox;

        [SerializeField]
        protected Color background = new Color(0.192f, 0.302f, 0.475f, 0);

        [SerializeField]
        protected LayerMask cullingMask = -1;

        [SerializeField]
        protected bool isOrthographic;

        [SerializeField]
        protected float orthographicSize = 5;

        [SerializeField]
        [Range(0.00001f, 179)]
        protected float fieldOfView = 60;

        [SerializeField]
        protected float nearClipPlane = 0.3f;

        [SerializeField]
        protected float farClipPlane = 1000;

        [SerializeField]
        protected Rect viewportRect = new Rect(0, 0, 1, 1);

        [SerializeField]
        protected float depth;
        
        protected Transform cachedTransform;
        protected CameraBrain cameraBrain;
        protected bool isActivate;

        protected virtual void Awake()
        {
            cachedTransform = transform;
            cameraBrain = GameMode.Get().GetCameraBrain();
        }
        
        protected virtual void Start()
        {
            
        }
        
        protected virtual void OnEnable()
        {
            if (cameraBrain != null)
            {
                cameraBrain.RegisterCamera(this);
            }
        }

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            if (Application.isPlaying)
            {
                SyncCameraProperty();
                if (cameraBrain != null)
                {
                    cameraBrain.PriorityChange(this);
                }
            }
        }
#endif
        
        protected virtual void Update()
        {
            
        }
        
        public virtual void Activate()
        {
            isActivate = true;
            SyncCameraProperty();
        }

        public virtual void Unactivate()
        {
            isActivate = false;
        }
        
        public void BlendTo(ICamera to)
        {
            cameraBrain.BlendTo(to);
        }
        
        public void BlendTo(ICamera to, LerpMethod lerpMethod, float duration)
        {
            cameraBrain.BlendTo(to, lerpMethod, duration);
        }

        public void SyncCameraProperty()
        {
            if (cameraBrain == null)
            {
                return;
            }
            
            cameraBrain.SetClearFlags(clearFlags);
            cameraBrain.SetBackground(background);
            cameraBrain.SetCullingMask(cullingMask);
            cameraBrain.SetIsOrthographic(isOrthographic);
            cameraBrain.SetOrthographicSize(orthographicSize);
            cameraBrain.SetFieldOfView(fieldOfView);
            cameraBrain.SetNearClipPlane(nearClipPlane);
            cameraBrain.SetFarClipPlane(farClipPlane);
            cameraBrain.SetViewportRect(viewportRect);
            cameraBrain.SetDepth(depth);
        }
        
        protected virtual void OnDisable()
        {
            if (cameraBrain != null)
            {
                cameraBrain.UnregisterCamera(this);
            }
        }

        public virtual Vector3 ProcessInputValue(Vector2 inputValue)
        {
            return new Vector3(inputValue.x, 0, inputValue.y);
        }

        public bool IsBlending()
        {
            return cameraBrain.IsBlending();
        }
        
        public bool IsActivate()
        {
            return isActivate;
        }
        
        public virtual PlayerController GetPlayerController()
        {
            return null;
        }
        
        public virtual void SetPlayerController(PlayerController value)
        {
            
        }

        public Vector3 GetPosition()
        {
            return cachedTransform.position;
        }

        public void SetPosition(Vector3 value)
        {
            cachedTransform.position = value;
        }

        public Quaternion GetRotation()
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

        public string GetName()
        {
            return name;
        }
        
        public int GetPriority()
        {
            return priority;
        }

        public void SetPriority(int value)
        {
            if (priority == value)
            {
                return;
            }
            
            priority = value;
            cameraBrain.PriorityChange(this);
        }

        public CameraClearFlags GetClearFlags()
        {
            return clearFlags;
        }
        
        public void SetClearFlags(CameraClearFlags value)
        {
            if (clearFlags == value)
            {
                return;
            }
            
            clearFlags = value;
            cameraBrain.SetClearFlags(value);
        }

        public Color GetBackground()
        {
            return background;
        }

        public void SetBackground(Color value)
        {
            if (background == value)
            {
                return;
            }

            background = value;
            cameraBrain.SetBackground(value);
        }

        public LayerMask GetCullingMask()
        {
            return cullingMask;
        }

        public void SetCullingMask(LayerMask value)
        {
            if (cullingMask == value)
            {
                return;
            }

            cullingMask = value;
            cameraBrain.SetCullingMask(value);
        }

        public bool GetIsOrthographic()
        {
            return isOrthographic;
        }

        public void SetIsOrthographic(bool value)
        {
            if (isOrthographic == value)
            {
                return;
            }

            isOrthographic = value;
            cameraBrain.SetIsOrthographic(value);
        }

        public float GetOrthographicSize()
        {
            return orthographicSize;
        }
        
        public void SetOrthographicSize(float value)
        {
            if (Mathf.Approximately(orthographicSize, value))
            {
                return;
            }

            orthographicSize = value;
            cameraBrain.SetOrthographicSize(value);
        }

        public float GetFieldOfView()
        {
            return fieldOfView;
        }
        
        public void SetFieldOfView(float value)
        {
            if (Mathf.Approximately(fieldOfView, value))
            {
                return;
            }

            fieldOfView = value;
            cameraBrain.SetFieldOfView(value);
        }

        public float GetNearClipPlane()
        {
            return nearClipPlane;
        }
        
        public void SetNearClipPlane(float value)
        {
            if (Mathf.Approximately(nearClipPlane, value))
            {
                return;
            }

            nearClipPlane = value;
            cameraBrain.SetNearClipPlane(value);
        }

        public float GetFarClipPlane()
        {
            return farClipPlane;
        }
        
        public void SetFarClipPlane(float value)
        {
            if (Mathf.Approximately(farClipPlane, value))
            {
                return;
            }

            farClipPlane = value;
            cameraBrain.SetFarClipPlane(value);
        }

        public Rect GetViewportRect()
        {
            return viewportRect;
        }
        
        public void SetViewportRect(Rect value)
        {
            if (viewportRect == value)
            {
                return;
            }

            viewportRect = value;
            cameraBrain.SetViewportRect(value);
        }

        public float GetDepth()
        {
            return depth;
        }

        public void SetDepth(float value)
        {
            if (Mathf.Approximately(depth ,value))
            {
                return;
            }

            depth = value;
            cameraBrain.SetDepth(value);
        }
    }
}