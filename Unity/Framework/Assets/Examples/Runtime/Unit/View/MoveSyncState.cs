using UnityEngine;

namespace Examples
{
    public struct MoveSyncState
    {
        public Vector3 position;
        public Quaternion rotation;

        public static MoveSyncState Create(Vector3 position, Quaternion rotation)
        {
            return new MoveSyncState() { position = position, rotation = rotation };
        }

        public static MoveSyncState Lerp(in MoveSyncState a, in MoveSyncState b, float t)
        {
            var state = new MoveSyncState();
            state.position = Vector3.Lerp(a.position, b.position, t);
            state.rotation = Quaternion.Lerp(a.rotation, b.rotation, t);

            return state;
        }
    }
}