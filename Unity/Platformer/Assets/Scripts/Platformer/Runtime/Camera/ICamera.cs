using UnityEngine;

namespace Platformer
{
    public interface ICamera
    {
        public string GetName();
        public void OnUpdate(float deltaTime);
        public void SetPriority(int value);
        public int GetPriority();
        public Vector3 GetPosition();
        public void SetPosition(Vector3 position);
        public Quaternion GetRotation();
        public void SetRotation(Quaternion rotation);
        void OnBlendIn(ICamera outCamera);
        void OnBlendOut(ICamera inCamera);
    }
}