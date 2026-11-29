using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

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
        private RTHandle cameraColor;
        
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
            var desc = data.cameraData.cameraTargetDescriptor;
            desc.depthBufferBits = 0;
            RenderingUtils.ReAllocateIfNeeded(ref tempHandle0, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_CameraRenderPass");
            RenderingUtils.ReAllocateIfNeeded(ref tempHandle1, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_CameraRenderPass");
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
            
            BlitCameraTexture(context, cameraColor, tempHandle0);
            if (entry.HasActiveCaptures)
            {
                entry.capture.ExecuteCaptures(tempHandle0);
            }

            if (entry.HasActiveEffects)
            {
                entry.effect.ExecuteEffects(tempHandle0, tempHandle1);
                BlitCameraTexture(context, tempHandle1, cameraColor);
            }
        }
        
        private static void BlitCameraTexture(ScriptableRenderContext context, RTHandle src, RTHandle dst)
        {
            var cmd = CommandBufferPool.Get(nameof(CameraRenderPass));
            Blitter.BlitCameraTexture(cmd, src, dst);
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
