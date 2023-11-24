using UnityEngine;

namespace Platformer
{
    public class BlendSourceCamera : ICamera
    {
        private readonly CameraBlend blend;
        
        public BlendSourceCamera(CameraBlend blend)
        {
            this.blend = blend;
        }
        
        public string GetName()
        {
            return nameof(BlendSourceCamera);
        }

        public bool CanApply(CameraBrain cameraBrain)
        {
            return true;
        }

        public void OnUpdate(float deltaTime)
        {
            blend?.Update(deltaTime);
        }

        public void SetPriority(int value)
        {
            
        }

        public int GetPriority()
        {
            return 0;
        }

        public Vector3 GetPosition()
        {
            if (blend != null)
            {
                return blend.position;
            }
            
            return Vector3.zero;
        }

        public void SetPosition(Vector3 position)
        {
            
        }

        public Quaternion GetRotation()
        {
            if (blend != null)
            {
                return blend.rotation;
            }

            return Quaternion.identity;
        }

        public void SetRotation(Quaternion rotation)
        {
            
        }

        public void OnBlendIn(CameraBrain cameraBrain, ICamera outCamera)
        {
            
        }

        public void OnBlendOut(CameraBrain cameraBrain, ICamera inCamera)
        {
            
        }

        public bool IsActivate(ICamera camera)
        {
            if (blend != null)
            {
                return blend.IsActivate(camera);
            }
            
            return false;
        }
    }
}