using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(Camera))]
    public class CameraBrain : MonoBehaviour
    {
        [SerializeField]
        private UpdateMethod updateMethod = UpdateMethod.LateUpdate;
        
        [SerializeField]
        private CameraBlendSettings defaultCameraBlend;
        
        private readonly List<ICamera> cameras = new List<ICamera>();

        private Camera cachedCamera;
        private Transform cachedTransform;
        private ICamera liveCamera;
        private readonly CameraBlend cameraBlend = new CameraBlend();

        public delegate void OnCameraBlendCompleteDelegate(ICamera from, ICamera to);

        public event OnCameraBlendCompleteDelegate onCameraBlendCompleteEvent;

        private void Awake()
        {
            cachedCamera = GetComponent<Camera>();
            cachedTransform = transform;
        }

        private void Update()
        {
            if (updateMethod == UpdateMethod.Update)
            {
                UpdateCamera();
            }
        }

        private void FixedUpdate()
        {
            if (updateMethod == UpdateMethod.FixedUpdate)
            {
                UpdateCamera();
            }
        }

        private void LateUpdate()
        {
            if (updateMethod == UpdateMethod.LateUpdate)
            {
                UpdateCamera();
            }
        }

        private void UpdateCamera()
        {
            if (!cameraBlend.IsComplete())
            {
                if (cameraBlend.from != null && cameraBlend.from.IsActivate())
                {
                    cameraBlend.from.Unactivate();
                }

                if (cameraBlend.to != null && !cameraBlend.to.IsActivate())
                {
                    cameraBlend.to.Activate();
                }
                
                cameraBlend.Compute(Time.deltaTime);
                cachedTransform.SetPositionAndRotation(cameraBlend.position, cameraBlend.rotation);
                if (cameraBlend.IsComplete())
                {
                    liveCamera = cameraBlend.to;
                    onCameraBlendCompleteEvent?.Invoke(cameraBlend.from, cameraBlend.to);
                }
            }
            else if (liveCamera != null)
            {
                cachedTransform.SetPositionAndRotation(liveCamera.GetPosition(), liveCamera.GetRotation());
            }
        }

        public bool IsBlending()
        {
            return !cameraBlend.IsComplete();
        }

        public void PriorityChange(ICamera value)
        {
            if (liveCamera == null)
            {
                BlendTo(value);
            }
            else
            {
                var target = FindMaxPriortyCamera();
                BlendTo(target);
            }
        }

        public void RegisterCamera(ICamera value)
        {
            cameras.Add(value);
            if (liveCamera == null || value.GetPriority() > liveCamera.GetPriority())
            {
                BlendTo(value);
            }
        }

        public void UnregisterCamera(ICamera value)
        {
            cameras.Remove(value);
            if (liveCamera == value)
            {
                var target = FindMaxPriortyCamera();
                BlendTo(target);
            }
        }

        private ICamera FindMaxPriortyCamera()
        {
            if (cameras.Count == 0)
            {
                return null;
            }

            var target = cameras[0];
            for (var i = 1; i < cameras.Count; i++)
            {
                if (cameras[i].GetPriority() > target.GetPriority())
                {
                    target = cameras[i];
                }
            }
            
            return target;
        }

        public Camera GetCamera()
        {
            return cachedCamera;
        }

        public ICamera GetLiveCamera()
        {
            return liveCamera;
        }
        
        public void BlendTo(ICamera to)
        {
            if (liveCamera == to)
            {
                return;
            }

            var setting = defaultCameraBlend != null ? defaultCameraBlend.FindCameraBlendSetting(liveCamera, to) : CameraBlendSettings.defualtSeeting;
            BlendTo(to, setting);
        }
        
        public void BlendTo(ICamera to, LerpMethod lerpMethod, float duration)
        {
            if (liveCamera == to)
            {
                return;
            }
            
            var setting = new CameraBlendSetting
            {
                lerpMethod = lerpMethod,
                duration = Mathf.Max(duration, 0)
            };

            BlendTo(to, setting);
        }

        private void BlendTo(ICamera to, CameraBlendSetting setting)
        {
            //liveCamera?.Unactivate();
            cameraBlend.from = liveCamera;
            cameraBlend.to = to;
            cameraBlend.blendedTime = 0;
            cameraBlend.setting = setting;
            //to?.Activate();
        }

        public CameraClearFlags GetClearFlags()
        {
            return cachedCamera.clearFlags;
        }
        
        public void SetClearFlags(CameraClearFlags value)
        {
            cachedCamera.clearFlags = value;
        }

        public Color GetBackground()
        {
            return cachedCamera.backgroundColor;
        }

        public void SetBackground(Color value)
        {
            cachedCamera.backgroundColor = value;
        }
        
        public LayerMask GetCullingMask()
        {
            return cachedCamera.cullingMask;
        }

        public void SetCullingMask(LayerMask value)
        {
            cachedCamera.cullingMask = value.value;
        }

        public bool GetIsOrthographic()
        {
            return cachedCamera.orthographic;
        }

        public void SetIsOrthographic(bool value)
        {
            cachedCamera.orthographic = value;
        }

        public float GetOrthographicSize()
        {
            return cachedCamera.orthographicSize;
        }
        
        public void SetOrthographicSize(float value)
        {
            cachedCamera.orthographicSize = value;
        }

        public float GetFieldOfView()
        {
            return cachedCamera.fieldOfView;
        }
        
        public void SetFieldOfView(float value)
        {
            cachedCamera.fieldOfView = value;
        }

        public float GetNearClipPlane()
        {
            return cachedCamera.nearClipPlane;
        }
        
        public void SetNearClipPlane(float value)
        {
            cachedCamera.nearClipPlane = value;
        }

        public float GetFarClipPlane()
        {
            return cachedCamera.farClipPlane;
        }
        
        public void SetFarClipPlane(float value)
        {
            cachedCamera.farClipPlane = value;
        }

        public Rect GetViewportRect()
        {
            return cachedCamera.rect;
        }
        
        public void SetViewportRect(Rect value)
        {
            cachedCamera.rect = value;
        }

        public float GetDepth()
        {
            return cachedCamera.depth;
        }

        public void SetDepth(float value)
        {
            cachedCamera.depth = value;
        }
    }
}