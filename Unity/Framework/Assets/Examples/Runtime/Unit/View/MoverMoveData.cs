using UnityEngine;

namespace Examples
{
    public struct MoverMoveData
    {
        public int frame;
        public Vector3 position;
        public Quaternion rotation;
        public float deltaTime;
        public float speed;
    }
}