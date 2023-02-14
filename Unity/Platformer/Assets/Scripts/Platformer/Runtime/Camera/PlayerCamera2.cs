using UnityEngine;

namespace Platformer
{
    [DefaultExecutionOrder(99)]
    public class PlayerCamera2 : MonoBehaviour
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
        protected float farClipPlane = 5000;

        [SerializeField]
        protected Rect viewportRect = new Rect(0, 0, 1, 1);

        [SerializeField]
        protected float depth;

        [Header("Follow Settings")]
        [SerializeField]
        protected Vector3 offset;

        public delegate void OnBlendCompleteDelegate();

        public event OnBlendCompleteDelegate onBlendCompleteEvent;

        protected Transform cachedTransform;
        protected CameraBrain cameraBrain;
        protected PlayerController playerController;
        protected Transform follow;

        protected float blendTime;
        protected float blendTimer;
        protected Vector3 blendSource;
        protected Vector3 blendTarget;
        
        protected virtual void Awake()
        {
            cameraBrain = GameMode.Instance.GetCameraBrain();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
            {
                SyncCameraProperty();
            }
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
            cachedTransform = transform;
        }

        protected virtual void Update()
        {
            UpdateBlend();
        }

        protected virtual void UpdateBlend()
        {
            if (blendTimer < blendTime)
            {
                blendTimer += Time.deltaTime;
                if (blendTimer >= blendTime)
                {
                    cachedTransform.position = blendTarget;
                    onBlendCompleteEvent?.Invoke();
                }
                else
                {
                    cachedTransform.position = Vector3.LerpUnclamped(blendSource, blendTarget, blendTimer / blendTime);
                }
            }
        }

        public virtual void Activate()
        {
            SyncCameraProperty();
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

        public virtual void Unactivate()
        {
            
        }

        protected virtual void OnDisable()
        {
            if (cameraBrain != null)
            {
                cameraBrain.UnregisterCamera(this);
            }
        }

        public Vector3 CalcFollowPosition()
        {
            var position = follow.position;
            position += follow.rotation * offset;
            return position;
        }

        public void SetPlayerController(PlayerController inPlayerController)
        {
            playerController = inPlayerController;
        }

        public void SetFollow(Transform target)
        {
            follow = target;
        }

        public void BlendTo(Vector3 target, float time)
        {
            time = Mathf.Max(time, 0.00001f);
            blendTime = time;
            blendTimer = time;
            blendSource = cachedTransform.position;
            blendTarget = target;
        }

        public bool IsBlending()
        {
            return blendTimer < blendTime;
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

        public Vector3 GetPosition()
        {
            return cachedTransform.position;
        }

        public Quaternion GetRotation()
        {
            return cachedTransform.rotation;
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