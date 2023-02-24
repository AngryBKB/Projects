using UnityEngine;

namespace Platformer
{
    public class GameCamera : VirtualCamera
    {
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

        public override void Activate()
        {
            base.Activate();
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