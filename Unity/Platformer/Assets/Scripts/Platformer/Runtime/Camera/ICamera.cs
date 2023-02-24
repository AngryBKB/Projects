using UnityEngine;

namespace Platformer
{
    public interface ICamera
    {
        public string GetName();
        public bool IsActivate();
        public void OnUpdate(float deltaTime);
        public int GetPriority();
        public void SetPriority(int value);
        public void Activate();
        public void Unactivate();
        public Vector3 GetPosition();
        public Quaternion GetRotation();
        void OnBlendFrom(ICamera form);
        void OnBlendTo(ICamera to);
    }
}