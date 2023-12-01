using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    [DefaultExecutionOrder(-10)]
    public class CameraManager : MonoSingletonNoCreate<CameraManager>
    {
        public CameraHandler main { get; private set; }

        private readonly Dictionary<CameraType, List<CameraHandler>> cameraHandlers = new Dictionary<CameraType, List<CameraHandler>>();

        public static void Add(CameraHandler handler)
        {
            if (Instance != null)
            {
                Instance.AddInternal(handler);
            }
        }

        public void AddInternal(CameraHandler handler)
        {
            var type = handler.GetCameraType();
            if (!cameraHandlers.TryGetValue(type, out var handlers))
            {
                handlers = new List<CameraHandler>();
                cameraHandlers.Add(type, handlers);
            }

            handlers.Add(handler);
            UpdateHandlers(type, handlers);
        }

        public static void Remove(CameraHandler handler)
        {
            if (Instance != null)
            {
                Instance.RemoveInternal(handler);
            }
        }

        private void RemoveInternal(CameraHandler handler)
        {
            var type = handler.GetCameraType();
            if (cameraHandlers.TryGetValue(type, out var handlers))
            {
                handlers.Remove(handler);
                UpdateHandlers(type, handlers);
            }
        }

        private void UpdateHandlers(CameraType type, List<CameraHandler> handlers)
        {
            if (handlers.Count > 0)
            {
                var curr = 0;
                var depth = handlers[curr].GetCamera().depth;
                var count = handlers.Count;
                for (var i = 1; i < count; i++)
                {
                    var temp = handlers[i].GetCamera().depth;
                    if (temp > depth)
                    {
                        curr = i;
                        depth = temp;
                    }
                }

                if (curr != 0)
                {
                    (handlers[0], handlers[curr]) = (handlers[curr], handlers[0]);
                }
            }

            if (type == CameraType.Scene)
            {
                main = null;
                if (cameraHandlers.TryGetValue(CameraType.Scene, out handlers) && handlers.Count > 0)
                {
                    main = handlers[0];
                    var depth = main.GetCamera().depth;
                    var count = handlers.Count;
                    for (var i = 1; i < count; i++)
                    {
                        var curr = handlers[i];
                        var temp = curr.GetCamera().depth;
                        if (temp > depth)
                        {
                            main = curr;
                            depth = temp;
                        }
                    }
                }
            }
        }

        public static void AddEffect(CameraType type, CameraEffect effect)
        {
            if (Instance != null)
            {
                Instance.AddEffectInternal(type, effect);
            }
        }
        
        public void AddEffectInternal(CameraType type, CameraEffect effect)
        {
            if (cameraHandlers.TryGetValue(type, out var handlers) && handlers.Count > 0)
            {
                var handler = handlers[0];
                handler.AddEffect(effect);
            }
        }

        public static void RemoveEffect(CameraType type, CameraEffect effect)
        {
            if (Instance != null)
            {
                Instance.RemoveEffectInternal(type, effect);
            }
        }
        
        public void RemoveEffectInternal(CameraType type, CameraEffect effect)
        {
            if (cameraHandlers.TryGetValue(type, out var handlers) && handlers.Count > 0)
            {
                var handler = handlers[0];
                handler.RemoveEffect(effect);
            }
        }
        
        public CaptureOperation Capture()
        {
            return Capture(CameraType.UI, SampleMethod.ScreenShot, Screen.width, Screen.height, null);
        }
        
        public CaptureOperation Capture(CameraType type, SampleMethod method)
        {
            return Capture(type, method, Screen.width, Screen.height, null);
        }

        public CaptureOperation Capture(int width, int height)
        {
            return Capture(CameraType.UI, SampleMethod.ScreenShot, width, height, null);
        }

        public CaptureOperation Capture(CameraType type, SampleMethod method, int width, int height, Material material)
        {
            var capture = new CaptureOperation(type, method, width, height, material);
            Capture(capture);
            return capture;
        }

        public void Capture(CaptureOperation capture)
        {
            if (cameraHandlers.TryGetValue(capture.type, out var handlers) && handlers.Count > 0)
            {
                var handler = handlers[0];
                handler.Capture(capture);
            }
        }
    }
}