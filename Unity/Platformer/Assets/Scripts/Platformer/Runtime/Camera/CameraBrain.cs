using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(Camera))]
    public class CameraBrain : MonoBehaviour
    {
        [SerializeField]
        private UpdateMode updateMode = UpdateMode.LateUpdate;
        
        private Camera cachedCamera;
        private Transform cachedTransform;

        private readonly List<PlayerCamera2> cameras = new List<PlayerCamera2>();
        private PlayerCamera2 liveCamera;
        private float blendTime;
        private float blendTimer;
        private PlayerCamera2 blendCamera;
        
        private void Awake()
        {
            cachedCamera = GetComponent<Camera>();
            cachedTransform = transform;
        }

        private void Update()
        {
            if (updateMode == UpdateMode.Update)
            {
                UpdateCamera();
            }
        }

        private void FixedUpdate()
        {
            if (updateMode == UpdateMode.FixedUpdate)
            {
                UpdateCamera();
            }
        }

        private void LateUpdate()
        {
            if (updateMode == UpdateMode.LateUpdate)
            {
                UpdateCamera();
            }
        }

        private void UpdateCamera()
        {
            if (liveCamera == null)
            {
                return;
            }
            
            cachedTransform.SetPositionAndRotation(liveCamera.GetPosition(), liveCamera.GetRotation());
        }

        public void PriorityChange(PlayerCamera2 value)
        {
            if (liveCamera != null && value.GetPriority() > liveCamera.GetPriority())
            {
                return;
            }
            
            UpdateMaxPriorityCamera();
        }

        public void RegisterCamera(PlayerCamera2 value)
        {
            var index = FindInsertIndex(value.GetPriority());
            cameras.Insert(index, value);
            UpdateMaxPriorityCamera();
        }

        public void UnregisterCamera(PlayerCamera2 value)
        {
            var index = FindInsertIndex(value.GetPriority());
            while (--index >= 0)
            {
                if (cameras[index] == value)
                {
                    cameras.RemoveAt(index);
                    UpdateMaxPriorityCamera();
                    break;
                }
            }
        }
        
        private int FindInsertIndex(int value)
        {
            var start = 0;
            var end = cameras.Count - 1;
            while (start <= end)
            {
                var mid = (start + end) / 2;
                var current = cameras[mid].GetPriority();
                if (current >= value)
                {
                    start = mid + 1;
                }
                else
                {
                    end = mid - 1;
                }
            }
            
            return start;
        }

        private void UpdateMaxPriorityCamera()
        {
            var playerCamera = FindMaxPriortyCamera();
            SetLiveCamera(playerCamera);
        }

        private PlayerCamera2 FindMaxPriortyCamera()
        {
            if (cameras.Count == 0)
            {
                return null;
            }

            var playerCamera = cameras[0];
            for (var i = 1; i < cameras.Count; i++)
            {
                if (cameras[i].GetPriority() > playerCamera.GetPriority())
                {
                    playerCamera = cameras[i];
                }
            }
            
            return playerCamera;
        }

        public Camera GetCamera()
        {
            return cachedCamera;
        }

        public PlayerCamera2 GetLiveCamera()
        {
            return liveCamera;
        }

        public void SetLiveCamera(PlayerCamera2 value)
        {
            if (liveCamera == value)
            {
                return;
            }

            if (liveCamera != null)
            {
                liveCamera.Unactivate();
            }
            
            liveCamera = value;

            if (liveCamera != null)
            {
                liveCamera.Activate();
            }
        }

        public void BlendTo(PlayerCamera2 value, float time)
        {
            time = Mathf.Max(0.00001f, time);
            blendTime = time;
            blendTimer = time;
            blendCamera = value;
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