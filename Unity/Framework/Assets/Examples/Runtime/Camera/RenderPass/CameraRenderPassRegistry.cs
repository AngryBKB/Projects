using System.Collections.Generic;
using UnityEngine;

namespace Examples
{
    /// <summary>
    /// URP 下 OnRenderImage 不再触发：相机后处理 Handler 改为在此注册，
    /// CameraEffectRenderFeature 每帧取出对应相机的 handler 并 EnqueuePass。
    /// Handler 的 enabled 开关语义保持不变（空表自禁用 → OnDisable → 注销）。
    /// </summary>
    public static class CameraRenderPassRegistry
    {
        public class Entry
        {
            public CameraEffectHandler effect;
            public CameraCaptureHandler capture;

            public bool HasActiveEffects => effect != null && effect.enabled && effect.HasActiveEffects;
            public bool HasActiveCaptures => capture != null && capture.enabled && capture.HasActiveCaptures;
            public bool HasWork => HasActiveEffects || HasActiveCaptures;
        }

        private static readonly Dictionary<Camera, Entry> entries = new Dictionary<Camera, Entry>();

        public static void Register(Camera camera, CameraEffectHandler handler)
        {
            if (camera == null || handler == null)
            {
                return;
            }

            if (!entries.TryGetValue(camera, out var entry))
            {
                entry = new Entry();
                entries.Add(camera, entry);
            }

            entry.effect = handler;
        }

        public static void Register(Camera camera, CameraCaptureHandler handler)
        {
            if (camera == null || handler == null)
            {
                return;
            }

            if (!entries.TryGetValue(camera, out var entry))
            {
                entry = new Entry();
                entries.Add(camera, entry);
            }

            entry.capture = handler;
        }

        public static void Unregister(Camera camera, CameraEffectHandler handler)
        {
            if (camera == null || !entries.TryGetValue(camera, out var entry) || entry.effect != handler)
            {
                return;
            }

            entry.effect = null;
            if (entry.capture == null)
            {
                entries.Remove(camera);
            }
        }

        public static void Unregister(Camera camera, CameraCaptureHandler handler)
        {
            if (camera == null || !entries.TryGetValue(camera, out var entry) || entry.capture != handler)
            {
                return;
            }

            entry.capture = null;
            if (entry.effect == null)
            {
                entries.Remove(camera);
            }
        }

        /// <summary>是否需要为该相机 enqueue 渲染 pass（AddRenderPasses 用）</summary>
        public static bool HasWork(Camera camera)
        {
            return camera != null && entries.TryGetValue(camera, out var entry) && entry.HasWork;
        }

        /// <summary>取相机当前注册的 handlers（Execute 用；引用已销毁的 handler 视为 null）</summary>
        public static bool TryGet(Camera camera, out Entry entry)
        {
            if (camera != null && entries.TryGetValue(camera, out entry))
            {
                return true;
            }

            entry = null;
            return false;
        }
    }
}
