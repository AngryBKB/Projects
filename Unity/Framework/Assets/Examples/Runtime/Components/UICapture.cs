using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Examples
{
    [RequireComponent(typeof(RawImage))]
    public class UICapture : CameraCapture
    {
        [SerializeField]
        private UICaptureMethod uiCaptureMethod = UICaptureMethod.Full;
        
        protected RawImage rawImage;
        private Material materialInstance;
        
        public UICapture()
        {
            capture = new Capture()
            {
                sampleMethod = SampleMethod.ScreenShot,
                cameraType = CameraType.UI,
                sample = 0.25f,
                left = 0,
                right = 1,
                top = 1,
                down = 0,
            };
        }
        
        protected virtual void Awake()
        {
            rawImage = GetComponent<RawImage>();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            ResetMaterialKeyword();
        }
#endif

        protected override void OnEnable()
        {
            base.OnEnable();
            ResetMaterialKeyword();
        }

        protected override void OnCaptured(RTHandle texture)
        {
            rawImage.texture = texture.rt;
        }

        private void ResetMaterialKeyword()
        {
            if (!enabled || rawImage == null)
            {
                return;
            }
            
            var mat = GetMaterialInstance();
            if (mat == null)
            {
                return;
            }
            
            if (uiCaptureMethod == UICaptureMethod.Full)
            {
                mat.DisableKeyword("UNITY_UI_CAPTURE_RECT");
            }
            else if (uiCaptureMethod == UICaptureMethod.Rect)
            {
                mat.EnableKeyword("UNITY_UI_CAPTURE_RECT");
            }
        }

        private Material GetMaterialInstance()
        {
            if (rawImage == null)
            {
                return null;
            }

            var source = rawImage.material;
            if (source == null)
            {
                return null;
            }

            // 编辑器下保持原来的预览行为，运行时再复制实例，
            // 避免把运行时创建的材质序列化进预制体，也避免改到共享材质。
            if (!Application.isPlaying)
            {
                return source;
            }

            if (materialInstance == null || rawImage.material != materialInstance)
            {
                if (materialInstance != null)
                {
                    Destroy(materialInstance);
                }

                materialInstance = new Material(source)
                {
                    name = source.name + " (UICapture)",
                };
                rawImage.material = materialInstance;
            }

            return materialInstance;
        }

        public void SetUICaptureMethod(UICaptureMethod method)
        {
            if (method == uiCaptureMethod)
            {
                return;
            }

            uiCaptureMethod = method;
            ResetMaterialKeyword();
        }

        protected override void OnDisable()
        {
            rawImage.texture = null;
            base.OnDisable();
        }

        private void OnDestroy()
        {
            if (materialInstance != null)
            {
                Destroy(materialInstance);
                materialInstance = null;
            }
        }
    }

    public enum UICaptureMethod
    {
        Full,
        Rect,
    }
}
