using System;
using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Examples
{
    public class CaptureOperation : Operation
    {
        public readonly CameraType type;
        public SampleMethod method { get; private set; }
        public RTHandle rtHandle;
        public float customRate = 10;

        private RenderTextureDescriptor renderTextureDescriptor;
        private Material material;
        private float lastCaptureTime;
        public event Action onBeforeRender;

        public CaptureOperation(CameraType type, SampleMethod method, int width, int height, Material material)
        {
            this.type = type;
            this.method = method;
            this.material = material;
            renderTextureDescriptor = new RenderTextureDescriptor(width, height, RenderTextureFormat.ARGB32, 0, 0);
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

        public virtual void OnCaptured(CommandBuffer cmd, RTHandle src)
        {
            onBeforeRender?.Invoke();

            RenderingUtils.ReAllocateIfNeeded(ref rtHandle, renderTextureDescriptor, FilterMode.Bilinear, TextureWrapMode.Clamp, name: nameof(CaptureOperation));
            if (material == null)
            {
                Blitter.BlitCameraTexture(cmd, src, rtHandle);
            }
            else
            {
                Blitter.BlitCameraTexture(cmd, src, rtHandle, material, 0);
            }

            lastCaptureTime = Time.time;
            CaptureComplete().Forget();
        }

        private async UniTask CaptureComplete()
        {
            await UniTask.NextFrame();
            Complete();
        }

        public void SetWidthAndHeight(int width, int height)
        {
            renderTextureDescriptor.width = width;
            renderTextureDescriptor.height = height;
        }

        public void SetMaterial(Material mat)
        {
            material = mat;
        }
        
        public override void Dispose()
        {
            method = SampleMethod.None;
            material = null;
            if (rtHandle != null)
            {
                rtHandle.Release();
                rtHandle = null;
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