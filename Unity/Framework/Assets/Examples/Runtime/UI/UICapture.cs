using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    [RequireComponent(typeof(RawImage))]
    public class UICapture : CameraCapture
    {
        [SerializeField]
        private UICaptureMethod uiCaptureMethod = UICaptureMethod.Full;
        
        protected RawImage rawImage;
        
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

        protected override void OnCaptured(RenderTexture texture)
        {
            rawImage.texture = texture;
        }

        private void ResetMaterialKeyword()
        {
            if (!enabled || rawImage == null)
            {
                return;
            }
            
            var mat = rawImage.material;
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
    }

    public enum UICaptureMethod
    {
        Full,
        Rect,
    }
}