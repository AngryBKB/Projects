using System;

namespace Platformer
{
    [Serializable]
    public struct ControlSettings
    {
        public RotatorDamp rotatorDamp;
        public float minPitchAngle;
        public float maxPitchAngle;
        public bool inverseYawInput;
        public bool inversePitchInput;
    }
}