using System;
using UnityEngine;

namespace Platformer
{
    public struct PathPoint
    {
        public static readonly PathPoint zero = new PathPoint();
    
        public Vector3 position;
        public Vector3 forward;

        public PathPoint(Vector3 position) : this(position, Vector3.forward)
        {

        }
    
        public PathPoint(Vector3 position, Vector3 forward)
        {
            this.position = position;
            this.forward = forward;
        }

        public override bool Equals(object other)
        {
            return other is PathPoint other1 && Equals(other1);
        }

        public bool Equals(PathPoint other)
        {
            return position.Equals(other.position) && forward.Equals(other.forward);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(position, forward);
        }

        public static bool operator ==(PathPoint lhs, PathPoint rhs)
        {
            return lhs.position == rhs.position && lhs.forward == rhs.forward;
        }

        public static bool operator !=(PathPoint lhs, PathPoint rhs)
        {
            return !(lhs == rhs);
        }
    }
}
