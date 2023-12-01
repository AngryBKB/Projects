using System;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class CaptureOperation : Operation
    {
        public readonly CameraType type;
        public SampleMethod method { get; private set; }
        public RenderTexture texture { get; private set; }
        public float customRate = 10;

        private Material material;
        private float lastCaptureTime;
        public event Action onBeforeRender;

        public CaptureOperation(CameraType type, SampleMethod method, int width, int height, Material material)
        {
            this.type = type;
            this.method = method;
            this.material = material;
            SetWidthAndHeight(width, height);
        }

        public bool CanCapture()
        {
            switch (method)
            {
                case SampleMethod.None:
                    return false;
                case SampleMethod.ScreenShot:
                    return true;
                case SampleMethod.PerFrame:
                    return true;
                case SampleMethod.Custom:
                    return CanCustomCapture();
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected virtual bool CanCustomCapture()
        {
            if (customRate <= 0)
            {
                return false;
            }
            
            var sampleTime = 1 / customRate;
            var time = Time.time - lastCaptureTime;
            if (time >= sampleTime)
            {
                return true;
            }
            
            return false;
        }

        public virtual void OnCaptured(RenderTexture src)
        {
            onBeforeRender?.Invoke();
            if (material == null)
            {
                Graphics.Blit(src, texture);
            }
            else
            {
                Graphics.Blit(src, texture, material);
            }

            lastCaptureTime = Time.time;
            CaptureComplete();
        }

        private void CaptureComplete()
        {
            isDone = true;
            InvokeComplete();
        }

        public void SetWidthAndHeight(int width, int height)
        {
            if (texture != null)
            {
                if (texture.width == width && texture.height == height)
                {
                    return;
                }
                
                RenderTexture.ReleaseTemporary(texture);
            }
            
            texture = RenderTexture.GetTemporary(width, height, 0);
            texture.filterMode = FilterMode.Bilinear;
        }

        public void SetMaterial(Material mat)
        {
            material = mat;
        }
        
        public override void Dispose()
        {
            method = SampleMethod.None;
            material = null;
            if (texture != null)
            {
                RenderTexture.ReleaseTemporary(texture);
                texture = null;
            }

            base.Dispose();
        }
    }

    public enum SampleMethod
    {
        None,
        ScreenShot,
        PerFrame,
        Custom,
    }
}