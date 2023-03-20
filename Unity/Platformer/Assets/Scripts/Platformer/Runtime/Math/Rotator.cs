using System;
using UnityEngine;

namespace Platformer
{
    [Serializable]
    public struct RotatorDamp
    {
        public SmoothDamp pitch;
        public SmoothDamp yaw;
        public SmoothDamp roll;

        public void Set(Vector3 euler)
        {
            pitch.target = euler.x;
            yaw.target = euler.y;
            roll.target = euler.z;
        }

        public void Set(Quaternion quaternion)
        {
            var euler = quaternion.eulerAngles;
            pitch.target = euler.x;
            yaw.target = euler.y;
            roll.target = euler.z;
        }

        public void AddPitch(float value)
        {
            pitch.target += value;
        }

        public void AddYaw(float value)
        {
            yaw.target += value;
        }

        public void AddRoll(float value)
        {
            roll.target += value;
        }

        public void Smooth()
        {
            pitch.Smooth();
            yaw.Smooth();
            roll.Smooth();
        }

        public void Sync()
        {
            pitch.Sync();
            yaw.Sync();
            roll.Sync();
        }

        public Vector3 Euler()
        {
            return new Vector3(pitch.current, yaw.current, roll.current);
        }

        public Quaternion Quaternion()
        {
            return UnityEngine.Quaternion.Euler(pitch.current, yaw.current, roll.current);
        }
    }
}