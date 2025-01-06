using System;
using UnityEngine;

namespace Examples
{
    public readonly struct MoveSyncState
    {
        public readonly Vector3 position;
        public readonly Quaternion rotation;

        public static MoveSyncState Create(Vector3 position, Quaternion rotation)
        {
            return new MoveSyncState(position, rotation);
        }

        public MoveSyncState(Vector3 position, Quaternion rotation)
        {
            this.position = position;
            this.rotation = rotation;
        }

        public static MoveSyncState Lerp(in MoveSyncState a, in MoveSyncState b, float t)
        {
            var position = Vector3.Lerp(a.position, b.position, t);
            var rotation = Quaternion.Lerp(a.rotation, b.rotation, t);

            return new MoveSyncState(position, rotation);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(position.GetHashCode(), rotation.GetHashCode());
        }

        public override bool Equals(object obj)
        {
            return obj is MoveSyncState state && Equals(state);
        }

        public bool Equals(MoveSyncState other)
        {
            return position.Equals(other.position) && rotation.Equals(other.rotation);
        }

        public static bool operator ==(MoveSyncState left, MoveSyncState right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(MoveSyncState left, MoveSyncState right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return string.Format("position:{0} rotation:{1}", position, rotation);
        }
    }
}