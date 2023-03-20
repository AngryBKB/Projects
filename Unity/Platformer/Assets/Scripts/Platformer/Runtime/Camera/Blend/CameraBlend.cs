using UnityEngine;

namespace Platformer
{
    public class CameraBlend
    {
        public ICamera cameraA;
        public ICamera cameraB;
        public float blendedTime;
        public float duration;
        public AnimationCurve curve;
        
        public Vector3 position;
        public Quaternion rotation;

        public bool IsComplete()
        {
            return blendedTime > duration || cameraA == null || cameraB == null;
        }

        public CameraBlend()
        {
            
        }
        
        public CameraBlend(CameraBlend blend)
        {
            cameraA = blend.cameraA;
            cameraB = blend.cameraB;
            blendedTime = blend.blendedTime;
            duration = blend.duration;
            curve = blend.curve;
        }

        public void Update(float deltaTime)
        {
            cameraA?.OnUpdate(deltaTime);
            cameraB?.OnUpdate(deltaTime);
            
            if (IsComplete())
            {
                if (cameraB != null)
                {
                    position = cameraB.GetPosition();
                    rotation = cameraB.GetRotation();
                }
                else
                {
                    position = Vector3.zero;
                    rotation = Quaternion.identity;
                }
            }
            else
            {
                var weight = GetBlendWeight();
                position = Vector3.LerpUnclamped(cameraA.GetPosition(), cameraB.GetPosition(), weight);
                rotation = Quaternion.SlerpUnclamped(cameraA.GetRotation(), cameraB.GetRotation(), weight);
            }
        }

        private float GetBlendWeight()
        {
            if (curve == null)
            {
                return 1;
            }

            float percent;
            if (duration > 0)
            {
                percent = blendedTime / duration;
            }
            else
            {
                percent = 1;
            }
            
            return Mathf.Clamp01(curve.Evaluate(percent));
        }

        public bool IsActivate(ICamera camera)
        {
            if (cameraA == camera || cameraB == camera)
            {
                return true;
            }

            if (cameraA is BlendSourceCamera blendSourceCamera && blendSourceCamera.IsActivate(camera))
            {
                return true;
            }
            
            blendSourceCamera = cameraB as BlendSourceCamera;
            if (blendSourceCamera != null && blendSourceCamera.IsActivate(camera))
            {
                return true;
            }
            
            return false;
        }
    }
}