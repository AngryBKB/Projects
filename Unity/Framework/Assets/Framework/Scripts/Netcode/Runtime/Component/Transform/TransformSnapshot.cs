using System;
using UnityEngine;

namespace Framework.Netcode
{
    public readonly struct TransformSnapshot
    {
        public readonly Vector3 position;
        public readonly Quaternion rotation;
        public readonly Vector3 scale;

        public static TransformSnapshot Create(Vector3 position, Quaternion rotation, Vector3 scale)
        {
            return new TransformSnapshot(position, rotation, scale);
        }

        public TransformSnapshot(Vector3 position, Quaternion rotation, Vector3 scale)
        {
            this.position = position;
            this.rotation = rotation;
            this.scale = scale;
        }

        public static TransformSnapshot Lerp(in TransformSnapshot a, in TransformSnapshot b, float t)
        {
            var position = Vector3.Lerp(a.position, b.position, t);
            var rotation = Quaternion.Lerp(a.rotation, b.rotation, t);
            var scale = Vector3.Lerp(a.scale, b.scale, t);

            return new TransformSnapshot(position, rotation, scale);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(position.GetHashCode(), rotation.GetHashCode(), scale.GetHashCode());
        }

        public override bool Equals(object obj)
        {
            return obj is TransformSnapshot state && Equals(state);
        }

        public bool Equals(TransformSnapshot other)
        {
            return position.Equals(other.position) && rotation.Equals(other.rotation);
        }

        public static bool operator ==(TransformSnapshot left, TransformSnapshot right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(TransformSnapshot left, TransformSnapshot right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return string.Format("position:{0} rotation:{1} scale:{2}", position, rotation, scale);
        }
    }
}