using Platformer.Common;
using UnityEngine;

namespace Platformer2D
{
    public class MovingPlatform : PathMovement
    {
        protected override void OnMoving(Vector3 move)
        {
            base.OnMoving(move);
            Physics2D.SyncTransforms();
        }
    }
}