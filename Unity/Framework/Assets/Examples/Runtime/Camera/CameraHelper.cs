using UnityEngine;

namespace Examples
{
    public static class CameraHelper
    {
        /// <summary>
        /// URP 堆叠要求 Overlay 相机的输出属性（HDR/MSAA/视口等）与 Base 一致，
        /// 运行时整个堆叠强制使用 Base 的输出描述符。这里在注册表变化后自动对齐，
        /// 消除 Unity 的 "output properties do not match" 警告并保证语义正确。
        /// </summary>
        public static void AlignStackedCameraOutput(Camera baseCamera, Camera overlayCamera)
        {
        
            if (baseCamera == null || overlayCamera == null)
            {
                return;
            }
        
            if (overlayCamera.allowHDR != baseCamera.allowHDR)
            {
                overlayCamera.allowHDR = baseCamera.allowHDR;
            }
        
            if (overlayCamera.allowMSAA != baseCamera.allowMSAA)
            {
                overlayCamera.allowMSAA = baseCamera.allowMSAA;
            }
        
            if (overlayCamera.rect != baseCamera.rect)
            {
                overlayCamera.rect = baseCamera.rect;
            }
        
            if (overlayCamera.targetDisplay != baseCamera.targetDisplay)
            {
                overlayCamera.targetDisplay = baseCamera.targetDisplay;
            }
        
            if (overlayCamera.allowDynamicResolution != baseCamera.allowDynamicResolution)
            {
                overlayCamera.allowDynamicResolution = baseCamera.allowDynamicResolution;
            }
        }
    }
}