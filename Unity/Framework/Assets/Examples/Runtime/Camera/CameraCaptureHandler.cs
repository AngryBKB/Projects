using System.Collections.Generic;
using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(Camera))]
    public class CameraCaptureHandler : MonoBehaviour
    {
        private readonly List<CaptureOperation> captures = new List<CaptureOperation>();

        private void OnEnable()
        {
            if (captures.Count == 0)
            {
                enabled = false;
            }
        }

        private void OnRenderImage(RenderTexture src, RenderTexture dest)
        {
            var count = captures.Count;
            for(var i = count - 1; i >= 0; i--)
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

                capture.OnCaptured(src);
                if (method == SampleMethod.ScreenShot)
                {
                    captures.RemoveAt(i);
                }
            }
            
            Graphics.Blit(src, dest);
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