using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Examples
{
    [RequireComponent(typeof(Camera))]
    public class CameraCaptureHandler : MonoBehaviour
    {
        private Camera cachedCamera;
        private readonly List<CaptureOperation> captures = new List<CaptureOperation>();

        private void OnEnable()
        {
            if (cachedCamera == null)
            {
                cachedCamera = GetComponent<Camera>();
            }

            CameraRenderPassRegistry.Register(cachedCamera, this);
            if (captures.Count == 0)
            {
                enabled = false;
            }
        }

        private void OnDisable()
        {
            CameraRenderPassRegistry.Unregister(cachedCamera, this);
        }

        internal bool HasActiveCaptures => captures.Count > 0;

        internal void ExecuteCaptures(CommandBuffer cmd, in RenderTextureDescriptor desc, RTHandle src)
        {
            var count = captures.Count;
            for (var i = count - 1; i >= 0; i--)
            {
                var capture = captures[i];
                var method = capture.method;
                if (method == SampleMethod.None)
                {
                    captures.RemoveAt(i);
                    continue;
                }

                if (!capture.CanCapture())
                {
                    continue;
                }

                capture.OnCaptured(cmd, src);
                if (method == SampleMethod.ScreenShot)
                {
                    captures.RemoveAt(i);
                }
            }

            if (captures.Count == 0)
            {
                enabled = false;
            }
        }
        
        public void Capture(CaptureOperation capture)
        {
            captures.Add(capture);
            enabled = true;
        }
    }
}