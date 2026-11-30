using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Framework.Logger;

namespace Examples
{
    public class CameraEffectRenderFeature : ScriptableRendererFeature
    {
        private CameraRenderPass effectPass;

        public override void Create()
        {
            if (effectPass == null)
            {
                effectPass = new CameraRenderPass();
            }
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            var cameraData = renderingData.cameraData;
            if (cameraData.isSceneViewCamera || cameraData.isPreviewCamera)
            {
                return;
            }

            if (!CameraRenderPassRegistry.HasWork(cameraData.camera))
            {
                return;
            }

            effectPass.ConfigureInput(ScriptableRenderPassInput.Color);
            renderer.EnqueuePass(effectPass);
        }
        
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
        {
            effectPass.Setup(renderer.cameraColorTargetHandle);
        }

        protected override void Dispose(bool disposing)
        {
            if (effectPass != null)
            {
                effectPass.Dispose();
                effectPass = null;
            }
            
            base.Dispose(disposing);
        }
    }

    public class CameraRenderPass : ScriptableRenderPass
    {
        private RTHandle tempHandle0;
        private RTHandle tempHandle1;

        private RenderTextureDescriptor desc;
        private RTHandle cameraColor;

        private const string Name0 = nameof(CameraRenderPass) + nameof(tempHandle0);
        private const string Name1 = nameof(CameraRenderPass) + nameof(tempHandle1);
        
        public CameraRenderPass()
        {
            renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
        }

        public void Setup(RTHandle color)
        {
            cameraColor = color;
        }

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData data)
        {
            desc = data.cameraData.cameraTargetDescriptor;
            desc.depthBufferBits = 0;
            RenderingUtils.ReAllocateIfNeeded(ref tempHandle0, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: Name0);
            RenderingUtils.ReAllocateIfNeeded(ref tempHandle1, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: Name1);
        }
        
        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (cameraColor == null)
            {
                return;
            }
            
            var cameraData = renderingData.cameraData;
            if (!CameraRenderPassRegistry.TryGet(cameraData.camera, out var entry))
            {
                return;
            }
            
            var cmd = CommandBufferPool.Get(nameof(CameraRenderPass));
            Blitter.BlitCameraTexture(cmd, cameraColor, tempHandle0);

            if (entry.HasActiveCaptures)
            {
                entry.capture.ExecuteCaptures(cmd, desc, tempHandle0);
            }

            if (entry.HasActiveEffects)
            {
                entry.effect.ExecuteEffects(cmd, desc, tempHandle0, tempHandle1);
                Blitter.BlitCameraTexture(cmd, tempHandle1, cameraColor);
            }
            
            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }
        
        public void Dispose()
        {
            if (tempHandle0 != null)
            {
                tempHandle0.Release();
                tempHandle0 = null;
            }
            
            if (tempHandle1 != null)
            {
                tempHandle1.Release();
                tempHandle1 = null;
            }
        }
    }
}
