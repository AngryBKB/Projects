using System;

namespace Platformer
{
    [Serializable]
    public class GameSettings
    {
        public float turnSpeed = 20;
        public float turnRateSpeed = 200;
        public float minVerticalAngle = -30;
        public float maxVerticalAngle = 70;
        public bool inverseHorizontal;
        public bool inverseVertical;
        
        // public float GetTurnSpeed()
        // {
        //     return turnSpeed;
        // }
        //
        // public void SetTurnSpeed(float value)
        // {
        //     if (value > 0)
        //     {
        //         turnSpeed = value;
        //     }
        //     else
        //     {
        //         turnSpeed = 0;
        //     }
        // }
        //
        // public float GetTurnRateSpeed()
        // {
        //     return turnRateSpeed;
        // }
        //
        // public void SetTurnRateSpeed(float value)
        // {
        //     if (value > 0)
        //     {
        //         turnRateSpeed = value;
        //     }
        //     else
        //     {
        //         turnRateSpeed = 0;
        //     }
        // }
        //
        // public float GetMinVerticalAngle()
        // {
        //     return minVerticalAngle;
        // }
        //
        // public void SetMinVerticalAngle(float value)
        // {
        //     minVerticalAngle = value;
        // }
        //
        // public float GetMaxVerticalAngle()
        // {
        //     return maxVerticalAngle;
        // }
        //
        // public void SetMaxVerticalAngle(float value)
        // {
        //     maxVerticalAngle = value;
        // }
        //
        // public bool GetInverseHorizontal()
        // {
        //     return inverseHorizontal;
        // }
        //
        // public void SetInverseHorizontal(bool value)
        // {
        //     inverseHorizontal = value;
        // }
        //
        // public bool GetInverseVertical()
        // {
        //     return inverseVertical;
        // }
        //
        // public void SetInverseVertical(bool value)
        // {
        //     inverseVertical = value;
        // }

    }
}