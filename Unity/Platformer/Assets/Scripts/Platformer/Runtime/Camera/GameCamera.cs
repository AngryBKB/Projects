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

        [SerializeField, Min(0)]
        protected float orthographicSize = 5;

        [SerializeField, Range(0.00001f, 179)]
        protected float fieldOfView = 60;

        [SerializeField, Min(0)]
        protected float nearClipPlane = 0.3f;

        [SerializeField]
        protected float farClipPlane = 1000;

        [SerializeField]
        protected Rect viewportRect = new Rect(0, 0, 1, 1);

        [SerializeField]
        protected float depth = -1;

        public void SyncCameraProperty(CameraBrain cameraBrain)
        {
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
        
        public override void OnBlendIn(CameraBrain cameraBrain, ICamera outCamera)
        {
            base.OnBlendIn(cameraBrain, outCamera);
            SyncCameraProperty(cameraBrain);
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

            orthographicSize = Mathf.Max(value, 0);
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

            fieldOfView = Mathf.Clamp(value, 0.00001f, 179f);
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

            nearClipPlane = Mathf.Max(value, 0);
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
        }
    }
}