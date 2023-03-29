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

        public void OnUpdate(float deltaTime)
        {
            blend?.Update(deltaTime);
        }

        public int GetPriority()
        {
            return 0;
        }

        public void SetPosition(Vector3 position)
        {
            
        }

        public Vector3 GetPosition()
        {
            if (blend != null)
            {
                return blend.position;
            }
            
            return Vector3.zero;
        }

        public Quaternion GetRotation()
        {
            if (blend != null)
            {
                return blend.rotation;
            }

            return Quaternion.identity;
        }

        public void OnBlendIn(ICamera outCamera)
        {
            
        }

        public void OnBlendOut(ICamera inCamera)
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