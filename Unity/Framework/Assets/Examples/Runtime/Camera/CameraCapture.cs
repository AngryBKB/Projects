using System;
using Framework.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Examples
{
    public class CameraCapture : MonoBehaviour
    {
        [SerializeField]
        protected Capture capture = new Capture()
        {
            sampleMethod = SampleMethod.ScreenShot,
            cameraType = CameraType.Scene,
            sample = 1,
            left = 0,
            right = 1,
            top = 1,
            down = 0,
        };

        private CaptureOperation captureOperation;
        private static readonly int rectId = Shader.PropertyToID("_Rect");

        public event Action<RTHandle> onCapturedEvent;

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            capture.OnValidate();
            if (captureOperation != null)
            {
                var width = (int)(Screen.width * capture.sample);
                var height = (int)(Screen.height * capture.sample);
                captureOperation.SetWidthAndHeight(width, height);
            }
        }
#endif

        protected virtual void OnEnable()
        {
            CreateOperation();
        }

        private void CreateOperation()
        {
            DisposeOperation();
            var width = Mathf.Max(1, (int)(Screen.width * capture.sample));
            var height = Mathf.Max(1, (int)(Screen.height * capture.sample));
            captureOperation = new CaptureOperation(capture.cameraType, capture.sampleMethod, width, height, null);
            captureOperation.customRate = capture.customRate;
            captureOperation.onBeforeRender += OnBeforeRender;
            captureOperation.onComplete += OnCaptured;

            if (!CameraManager.hasInstance || !CameraManager.Instance.Capture(captureOperation))
            {
                Debug.LogWarning($"[CameraCapture] capture target not found: {capture.cameraType}", this);
            }
        }

        private void OnBeforeRender()
        {
            var mat = capture.GetRenderMaterial();
            if (mat != null)
            {
                mat.SetVector(rectId, new Vector4(capture.left, capture.right, capture.top, capture.down));
            }

            captureOperation.SetMaterial(mat);
        }

        private void OnCaptured(Operation operation)
        {
            if (this == null)
            {
                return;
            }

            OnCaptured(captureOperation.rtHandle);
            onCapturedEvent?.Invoke(captureOperation.rtHandle);
        }

        protected virtual void OnCaptured(RTHandle texture)
        {
            
        }

        private void DisposeOperation()
        {
            if (captureOperation != null)
            {
                captureOperation.onComplete -= OnCaptured;
                captureOperation.onBeforeRender -= OnBeforeRender;
                captureOperation.Dispose();
                captureOperation = null;
            }
        }
        
        protected virtual void OnDisable()
        {
            DisposeOperation();
        }

        public void Recapture()
        {
            CreateOperation();
        }
        
        public void SetSample(float value)
        {
            value = Mathf.Clamp(value, 0.01f, 2);
            if (!Mathf.Approximately(value, capture.sample))
            {
                capture.sample = value;
                if (captureOperation != null)
                {
                    var width = Mathf.Max(1, (int)(Screen.width * capture.sample));
                    var height = Mathf.Max(1, (int)(Screen.height * capture.sample));
                    captureOperation.SetWidthAndHeight(width, height);
                }
            }
        }

        public void SetLeft(int value)
        {
            capture.left = Mathf.Clamp01(value);
        }
        
        public void SetRight(int value)
        {
            capture.right = Mathf.Clamp01(value);
        }
        
        public void SetTop(int value)
        {
            capture.top = Mathf.Clamp01(value);
        }
        
        public void SetDown(int value)
        {
            capture.down = Mathf.Clamp01(value);
        }

        [Serializable]
        public struct Capture
        {
            [SerializeField]
            public SampleMethod sampleMethod;

            [SerializeField, Min(0)]
            public float customRate;

            [SerializeField]
            public CameraType cameraType;

            [SerializeField, Range(0.01f, 2)]
            public float sample;

            [SerializeField, Range(0, 1)]
            public float left;

            [SerializeField, Range(0, 1)]
            public float right;

            [SerializeField, Range(0, 1)]
            public float top;

            [SerializeField, Range(0, 1)]
            public float down;

            [SerializeField]
            public Shader shader;

            private Material material;

#if UNITY_EDITOR
            public void OnValidate()
            {
                if (left > right)
                {
                    left = right;
                }

                if (down > top)
                {
                    down = top;
                }
            }
#endif

            public Material GetRenderMaterial()
            {
                if (shader != null)
                {
#if UNITY_EDITOR
                    if (Assets.current.GetLoaderType() == AssetLoaderType.AssetBundle)
                    {
                        shader = Shader.Find(shader.name);
                    }
#endif
                    if (material == null || material.shader != shader)
                    {
                        material = new Material(shader);
                    }
                }
                else
                {
                    material = null;
                }

                return material;
            }
        }
    }
}
