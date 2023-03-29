using UnityEngine;

namespace Platformer
{
    public struct PlatformInfo
    {
        public static readonly PlatformInfo empty = new PlatformInfo();

        public Rigidbody rigidbody;
        public Vector3 position;
        public Vector3 localPosition;
        public Quaternion rotation;
        public Vector3 velocity;

        public bool isSet;

        public void Clear()
        {
            rigidbody = null;
            position = Vector3.zero;
            localPosition = Vector3.zero;
            rotation = Quaternion.identity;
            velocity = Vector3.zero;
        }

        public void Update(Vector3 point)
        {
            position = point;
            var platformTransform = rigidbody.transform;
            localPosition = platformTransform.InverseTransformPoint(position);
            rotation = platformTransform.rotation;
        }
    }
}