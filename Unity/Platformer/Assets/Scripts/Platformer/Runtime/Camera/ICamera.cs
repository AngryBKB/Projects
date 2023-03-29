using UnityEngine;

namespace Platformer
{
    public interface ICamera
    {
        public string GetName();
        public void OnUpdate(float deltaTime);
        public int GetPriority();
        public void SetPosition(Vector3 position);
        public Vector3 GetPosition();
        public Quaternion GetRotation();
        void OnBlendIn(ICamera outCamera);
        void OnBlendOut(ICamera inCamera);
    }
}