using UnityEngine;

namespace Platformer
{
    public struct CameraBlend
    {
        public ICamera from;
        public ICamera to;
        public float blendedTime;
        public CameraBlendSetting setting;
        
        public Vector3 position;
        public Quaternion rotation;

        public bool IsComplete()
        {
            return blendedTime > 0 && (blendedTime >= setting.duration || from == null || to == null || from == to);
        }

        public bool IsFirsetCompute()
        {
            return blendedTime <= 0;
        }

        public void Compute(float deltaTime)
        {
            blendedTime += deltaTime;
            if (IsComplete())
            {
                if (to != null)
                {
                    position = to.GetPosition();
                    rotation = to.GetRotation();
                }
                else if (from != null)
                {
                    position = from.GetPosition();
                    rotation = from.GetRotation();
                }
                else
                {
                    position = Vector3.zero;
                    rotation = Quaternion.identity;
                }
            }
            else
            {
                position = LerpPosition(from.GetPosition(), to.GetPosition());
                rotation = LerpRotation(from.GetRotation(), to.GetRotation());
            }
        }
        
        private Vector3 LerpPosition(Vector3 a, Vector3 b)
        {
            switch (setting.lerpMethod)
            {
                case LerpMethod.Linear:
                    return Vector3.LerpUnclamped(a, b, blendedTime / setting.duration);
                case LerpMethod.EaseInOut:
                    return Vector3.LerpUnclamped(a, b, Math.EaseInOut(blendedTime / setting.duration));
                default:
                    Debug.LogError($"not implemented LerpMethod {setting.lerpMethod}");
                    return Vector3.zero;
            }
        }

        private Quaternion LerpRotation(Quaternion a, Quaternion b)
        {
            switch (setting.lerpMethod)
            {
                case LerpMethod.Linear:
                    return Quaternion.SlerpUnclamped(a, b, blendedTime / setting.duration);
                case LerpMethod.EaseInOut:
                    return Quaternion.SlerpUnclamped(a, b, Math.EaseInOut(blendedTime / setting.duration));
                default:
                    Debug.LogError($"not implemented LerpMethod {setting.lerpMethod}");
                    return Quaternion.identity;
            }
        }
        
        public void Clear()
        {
            from = null;
            to = null;
        }
    }
}