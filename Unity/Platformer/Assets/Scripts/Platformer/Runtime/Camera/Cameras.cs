using System.Collections.Generic;

namespace Platformer
{
    public static class Cameras
    {
        public static readonly List<ICamera> cameras = new List<ICamera>();

        public static void Register(ICamera camera)
        {
            cameras.Add(camera);
        }

        public static void Unregister(ICamera camera)
        {
            cameras.Remove(camera);
        }
        
        public static ICamera FindMaxPriorityCamera(CameraBrain cameraBrain)
        {
            if (cameras.Count == 0)
            {
                return null;
            }

            var target = cameras[0];
            for (var i = 1; i < cameras.Count; i++)
            {
                if (cameras[i].GetPriority() > target.GetPriority())
                {
                    target = cameras[i];
                }
            }
            
            return target;
        }
    }
}