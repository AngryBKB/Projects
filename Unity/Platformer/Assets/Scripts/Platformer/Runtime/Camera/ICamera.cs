using UnityEngine;

namespace Platformer
{
    public interface ICamera
    {
        public string GetName();
        public bool CanApply(CameraBrain cameraBrain);
        public void OnUpdate(float deltaTime);
        public void SetPriority(int value);
        public int GetPriority();
        public Vector3 GetPosition();
        public void SetPosition(Vector3 position);
        public Quaternion GetRotation();
        public void SetRotation(Quaternion rotation);
        void OnBlendIn(CameraBrain cameraBrain, ICamera outCamera);
        void OnBlendOut(CameraBrain cameraBrain, ICamera inCamera);
    }
}