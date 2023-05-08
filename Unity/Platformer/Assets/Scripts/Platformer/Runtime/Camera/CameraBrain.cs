using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(Camera))]
    [DisallowMultipleComponent]
    public class CameraBrain : MonoBehaviour
    {
        [SerializeField]
        private UpdateMethod updateMethod = UpdateMethod.LateUpdate;
        
        [SerializeField]
        private CameraBlendSettings defaultCameraBlend;
        
        private readonly List<ICamera> cameras = new List<ICamera>();
        
        private Transform cachedTransform;
        private Camera cachedCamera;
        private readonly CameraBlend cameraBlend = new CameraBlend();

        public delegate void OnCameraBlendDelegate(ICamera outCamera, ICamera inCamera);

        public event OnCameraBlendDelegate onCameraBlendStartEvent;

        public event OnCameraBlendDelegate onCameraBlendCompleteEvent;

        protected virtual void Awake()
        {
            cachedTransform = transform;
            cachedCamera = GetComponent<Camera>();
        }

        private void Update()
        {
            if (updateMethod == UpdateMethod.Update)
            {
                OnUpdate(Time.deltaTime);
            }
        }

        private void FixedUpdate()
        {
            if (updateMethod == UpdateMethod.FixedUpdate)
            {
                OnUpdate(Time.deltaTime);
            }
        }

        private void LateUpdate()
        {
            if (updateMethod == UpdateMethod.LateUpdate)
            {
                OnUpdate(Time.deltaTime);
            }
        }

        public void CustomUpdate(float deltaTime)
        {
            if (updateMethod == UpdateMethod.Custom)
            {
                OnUpdate(deltaTime);
            }
        }

        protected virtual void OnUpdate(float deltaTime)
        {
            if (Time.timeScale == 0)
            {
                return;
            }
            
            var activeCamera = FindMaxPriorityCamera();
            var outCamera = cameraBlend.cameraB;
            if (activeCamera != outCamera)
            {
                var definition = FindCameraBlendDefinition(outCamera, activeCamera);
                cameraBlend.duration = definition.GetDuration();
                cameraBlend.curve = definition.GetCurve();

                if (cameraBlend.IsComplete())
                {
                    cameraBlend.blendedTime = 0;
                    cameraBlend.cameraA = outCamera;
                }
                else if (activeCamera == cameraBlend.cameraA && outCamera == cameraBlend.cameraB)
                {
                    cameraBlend.blendedTime = cameraBlend.duration - cameraBlend.blendedTime;
                    cameraBlend.cameraA = outCamera;
                }
                else
                {
                    cameraBlend.cameraA = new BlendSourceCamera(new CameraBlend(cameraBlend));
                    cameraBlend.blendedTime = 0;
                }
                
                cameraBlend.cameraB = activeCamera;
                onCameraBlendStartEvent?.Invoke(outCamera, activeCamera);
                outCamera?.OnBlendOut(activeCamera);
                activeCamera?.OnBlendIn(outCamera);

                if (cameraBlend.IsComplete())
                {
                    OnCameraBlendComplete();
                }
            }

            var isComplete = cameraBlend.IsComplete();
            cameraBlend.blendedTime += deltaTime;
            cameraBlend.Update(deltaTime);
            if (!isComplete && cameraBlend.IsComplete())
            {
                OnCameraBlendComplete();
            }
            
            cachedTransform.SetPositionAndRotation(cameraBlend.position, cameraBlend.rotation);
        }

        public CameraBlendDefinition FindCameraBlendDefinition(ICamera outCamera, ICamera inCamera)
        {
            if (defaultCameraBlend != null)
            {
                return defaultCameraBlend.FindCameraBlendDefinition(outCamera, inCamera);
            }
            
            return CameraBlendSettings.defaultDefinition;
        }
        
        public bool IsBlending()
        {
            return !cameraBlend.IsComplete();
        }

        public void Register(ICamera value)
        {
            cameras.Add(value);
        }

        public void Unregister(ICamera value)
        {
            cameras.Remove(value);
        }

        private ICamera FindMaxPriorityCamera()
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
        
        private void OnCameraBlendComplete()
        {
            onCameraBlendCompleteEvent?.Invoke(cameraBlend.cameraA, cameraBlend.cameraB);
            cameraBlend.cameraA = null;
            cameraBlend.curve = null;
        }
        
        public Camera GetCamera()
        {
            return cachedCamera;
        }

        public bool IsActivate(ICamera value)
        {
            return cameraBlend.IsActivate(value);
        }

        public bool IsLiveCamera(ICamera value)
        {
            return value != null && cameraBlend.cameraB == value;
        }

        public ICamera GetLiveCamera()
        {
            return cameraBlend.cameraB;
        }

        public UpdateMethod GetUpdateMethod()
        {
            return updateMethod;
        }

        public void SetUpdateMethod(UpdateMethod value)
        {
            updateMethod = value;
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